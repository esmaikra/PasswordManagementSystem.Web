
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Data;
using PasswordManagementSystem.Web.Models;
using System.Security.Claims;

namespace PasswordManagementSystem.Web.Controllers
{
    [Authorize]
    public class PasswordEntryController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PasswordEntryController(ApplicationDbContext context)
        {
            _context = context;
        }

        // PASSWORD LIST
        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            IQueryable<PasswordEntry> query = _context.PasswordEntries
                .Include(p => p.Company);

            // SuperAdmin tüm şifreleri görebilir.
            if (User.IsInRole("SuperAdmin"))
            {
                var passwords = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .ToListAsync();

                return View(passwords);
            }

            // Supervisor ve TechnicalStaff
            // sadece yetkili oldukları şirketlerin şifrelerini görebilir.
            var allowedCompanyIds = await _context.UserCompanyAccesses
                .Where(x => x.UserId == userId)
                .Select(x => x.CompanyId)
                .ToListAsync();

            var allowedPasswords = await query
                .Where(p => allowedCompanyIds.Contains(p.CompanyId))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(allowedPasswords);
        }

        // CREATE - GET
        [Authorize(Roles = "SuperAdmin,Supervisor")]
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (User.IsInRole("SuperAdmin"))
            {
                ViewBag.Companies = new SelectList(
                    await _context.Companies
                        .Where(c => c.IsActive)
                        .OrderBy(c => c.Name)
                        .ToListAsync(),
                    "Id",
                    "Name"
                );
            }
            else
            {
                var allowedCompanies = await _context.UserCompanyAccesses
                    .Where(x => x.UserId == userId && x.Company.IsActive)
                    .Include(x => x.Company)
                    .Select(x => x.Company)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = new SelectList(
                    allowedCompanies,
                    "Id",
                    "Name"
                );
            }

            return View();
        }

        // CREATE - POST
        [Authorize(Roles = "SuperAdmin,Supervisor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PasswordEntry passwordEntry)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            // Supervisor yalnızca yetkili olduğu şirkete kayıt ekleyebilir.
            if (User.IsInRole("Supervisor"))
            {
                var hasAccess = await _context.UserCompanyAccesses
                    .AnyAsync(x =>
                        x.UserId == userId &&
                        x.CompanyId == passwordEntry.CompanyId &&
                        x.Company.IsActive);

                if (!hasAccess)
                {
                    return Forbid();
                }
            }

            // SuperAdmin için şirketin gerçekten var olup olmadığını kontrol ediyoruz.
            if (User.IsInRole("SuperAdmin"))
            {
                var companyExists = await _context.Companies
                    .AnyAsync(c =>
                        c.Id == passwordEntry.CompanyId &&
                        c.IsActive);

                if (!companyExists)
                {
                    return BadRequest();
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadCompaniesForCreate(userId, passwordEntry.CompanyId);

                return View(passwordEntry);
            }

            passwordEntry.CreatedAt = DateTime.Now;

            _context.PasswordEntries.Add(passwordEntry);
            await _context.SaveChangesAsync();

            _context.Logs.Add(new Log
            {
                UserId = userId,
                Action = "Password Create",
                Description = $"'{passwordEntry.PlatformName}' şifresi oluşturuldu.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // EDIT - GET
        [Authorize(Roles = "SuperAdmin,Supervisor")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var passwordEntry = await _context.PasswordEntries
                .Include(p => p.Company)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (passwordEntry == null)
            {
                return NotFound();
            }

            // Supervisor sadece yetkili olduğu şirketin kaydını düzenleyebilir.
            if (User.IsInRole("Supervisor"))
            {
                var hasAccess = await _context.UserCompanyAccesses
                    .AnyAsync(x =>
                        x.UserId == userId &&
                        x.CompanyId == passwordEntry.CompanyId &&
                        x.Company.IsActive);

                if (!hasAccess)
                {
                    return Forbid();
                }
            }

            await LoadCompaniesForEdit(userId, passwordEntry.CompanyId);

            return View(passwordEntry);
        }

        // EDIT - POST
        [Authorize(Roles = "SuperAdmin,Supervisor")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PasswordEntry passwordEntry)
        {
            if (id != passwordEntry.Id)
            {
                return NotFound();
            }

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var existingPassword = await _context.PasswordEntries
                .FirstOrDefaultAsync(p => p.Id == id);

            if (existingPassword == null)
            {
                return NotFound();
            }

            // Supervisor mevcut kaydın bulunduğu şirkete erişebilmeli.
            if (User.IsInRole("Supervisor"))
            {
                var hasOldCompanyAccess = await _context.UserCompanyAccesses
                    .AnyAsync(x =>
                        x.UserId == userId &&
                        x.CompanyId == existingPassword.CompanyId &&
                        x.Company.IsActive);

                if (!hasOldCompanyAccess)
                {
                    return Forbid();
                }

                // Supervisor kaydı başka bir yetkisiz şirkete taşıyamaz.
                var hasNewCompanyAccess = await _context.UserCompanyAccesses
                    .AnyAsync(x =>
                        x.UserId == userId &&
                        x.CompanyId == passwordEntry.CompanyId &&
                        x.Company.IsActive);

                if (!hasNewCompanyAccess)
                {
                    return Forbid();
                }
            }

            // SuperAdmin için seçilen şirketin mevcut ve aktif olması gerekir.
            if (User.IsInRole("SuperAdmin"))
            {
                var companyExists = await _context.Companies
                    .AnyAsync(c =>
                        c.Id == passwordEntry.CompanyId &&
                        c.IsActive);

                if (!companyExists)
                {
                    return BadRequest();
                }
            }

            if (!ModelState.IsValid)
            {
                await LoadCompaniesForEdit(userId, passwordEntry.CompanyId);

                return View(passwordEntry);
            }

            existingPassword.CompanyId = passwordEntry.CompanyId;
            existingPassword.PlatformName = passwordEntry.PlatformName;
            existingPassword.Username = passwordEntry.Username;
            existingPassword.Password = passwordEntry.Password;
            existingPassword.Url = passwordEntry.Url;
            existingPassword.Description = passwordEntry.Description;
            existingPassword.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();

            _context.Logs.Add(new Log
            {
                UserId = userId,
                Action = "Password Edit",
                Description = $"'{existingPassword.PlatformName}' şifresi güncellendi.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // DETAILS
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var passwordEntry = await _context.PasswordEntries
                .Include(p => p.Company)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (passwordEntry == null)
            {
                return NotFound();
            }

            // SuperAdmin tüm kayıtları görebilir.
            if (User.IsInRole("SuperAdmin"))
            {
                return View(passwordEntry);
            }

            // Supervisor ve TechnicalStaff sadece yetkili şirketin kaydını görebilir.
            var hasAccess = await _context.UserCompanyAccesses
                .AnyAsync(x =>
                    x.UserId == userId &&
                    x.CompanyId == passwordEntry.CompanyId &&
                    x.Company.IsActive);

            if (!hasAccess)
            {
                return Forbid();
            }

            return View(passwordEntry);
        }

        // DELETE - GET
        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var passwordEntry = await _context.PasswordEntries
                .Include(p => p.Company)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (passwordEntry == null)
            {
                return NotFound();
            }

            return View(passwordEntry);
        }

        // DELETE - POST
        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, PasswordEntry passwordEntry)
        {
            var existingPassword = await _context.PasswordEntries
                .FindAsync(id);

            if (existingPassword == null)
            {
                return NotFound();
            }

            var platformName = existingPassword.PlatformName;

            _context.PasswordEntries.Remove(existingPassword);
            await _context.SaveChangesAsync();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            _context.Logs.Add(new Log
            {
                UserId = userId,
                Action = "Password Delete",
                Description = $"'{platformName}' şifresi silindi.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // CREATE için şirketleri yükler.
        private async Task LoadCompaniesForCreate(int userId, int selectedCompanyId)
        {
            if (User.IsInRole("SuperAdmin"))
            {
                var companies = await _context.Companies
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = new SelectList(
                    companies,
                    "Id",
                    "Name",
                    selectedCompanyId
                );
            }
            else
            {
                var companies = await _context.UserCompanyAccesses
                    .Where(x =>
                        x.UserId == userId &&
                        x.Company.IsActive)
                    .Include(x => x.Company)
                    .Select(x => x.Company)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = new SelectList(
                    companies,
                    "Id",
                    "Name",
                    selectedCompanyId
                );
            }
        }

        // EDIT için şirketleri yükler.
        private async Task LoadCompaniesForEdit(int userId, int selectedCompanyId)
        {
            if (User.IsInRole("SuperAdmin"))
            {
                var companies = await _context.Companies
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = new SelectList(
                    companies,
                    "Id",
                    "Name",
                    selectedCompanyId
                );
            }
            else
            {
                var companies = await _context.UserCompanyAccesses
                    .Where(x =>
                        x.UserId == userId &&
                        x.Company.IsActive)
                    .Include(x => x.Company)
                    .Select(x => x.Company)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = new SelectList(
                    companies,
                    "Id",
                    "Name",
                    selectedCompanyId
                );
            }
        }
    }
}
