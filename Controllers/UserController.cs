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
    public class UserController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // USER LIST
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var users = await _context.Users
                .Include(u => u.Role)
                .Include(u => u.UserCompanyAccesses)
                    .ThenInclude(uca => uca.Company)
                .OrderBy(u => u.FullName)
                .ToListAsync();

            return View(users);
        }

        // =========================================================
        // CREATE USER
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Roles = new SelectList(
                _context.Roles,
                "Id",
                "Name"
            );

            return View();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(User user)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(
                    _context.Roles,
                    "Id",
                    "Name",
                    user.RoleId
                );

                return View(user);
            }

            user.CreatedAt = DateTime.Now;
            user.IsActive = true;

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var currentUserId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            _context.Logs.Add(new Log
            {
                UserId = currentUserId,
                Action = "User Create",
                Description = $"'{user.FullName}' kullanıcısı oluşturuldu.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // EDIT USER
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            ViewBag.Roles = new SelectList(
                _context.Roles,
                "Id",
                "Name",
                user.RoleId
            );

            return View(user);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, User user)
        {
            if (id != user.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Roles = new SelectList(
                    _context.Roles,
                    "Id",
                    "Name",
                    user.RoleId
                );

                return View(user);
            }

            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound();
            }

            existingUser.FullName = user.FullName;
            existingUser.Username = user.Username;
            existingUser.RoleId = user.RoleId;
            existingUser.IsActive = user.IsActive;

            if (!string.IsNullOrWhiteSpace(user.PasswordHash))
            {
                existingUser.PasswordHash = user.PasswordHash;
            }

            await _context.SaveChangesAsync();

            var currentUserId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            _context.Logs.Add(new Log
            {
                UserId = currentUserId,
                Action = "User Edit",
                Description = $"'{existingUser.FullName}' kullanıcısı güncellendi.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // DELETE USER
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            return View(user);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, User user)
        {
            var existingUser = await _context.Users.FindAsync(id);

            if (existingUser == null)
            {
                return NotFound();
            }

            var deletedUserName = existingUser.FullName;

            // Önce kullanıcının firma yetkilerini sil
            var companyAccesses = await _context.UserCompanyAccesses
                .Where(x => x.UserId == id)
                .ToListAsync();

            if (companyAccesses.Any())
            {
                _context.UserCompanyAccesses.RemoveRange(companyAccesses);
            }

            _context.Users.Remove(existingUser);

            await _context.SaveChangesAsync();

            var currentUserId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            _context.Logs.Add(new Log
            {
                UserId = currentUserId,
                Action = "User Delete",
                Description = $"'{deletedUserName}' kullanıcısı silindi.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // ASSIGN COMPANIES
        // KULLANICIYA FİRMA YETKİSİ VERME
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> AssignCompanies(int id)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            var companies = await _context.Companies
                .OrderBy(c => c.Name)
                .ToListAsync();

            var assignedCompanyIds = await _context.UserCompanyAccesses
                .Where(x => x.UserId == id)
                .Select(x => x.CompanyId)
                .ToListAsync();

            ViewBag.User = user;
            ViewBag.Companies = companies;
            ViewBag.AssignedCompanyIds = assignedCompanyIds;

            return View();
        }

        // =========================================================
        // SAVE COMPANY ASSIGNMENTS
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AssignCompanies(
            int id,
            List<int> companyIds)
        {
            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
            {
                return NotFound();
            }

            // Kullanıcının mevcut firma yetkilerini getir
            var existingAccesses = await _context.UserCompanyAccesses
                .Where(x => x.UserId == id)
                .ToListAsync();

            // Eski yetkileri temizle
            if (existingAccesses.Any())
            {
                _context.UserCompanyAccesses.RemoveRange(existingAccesses);
            }

            // Yeni yetkileri ekle
            if (companyIds != null && companyIds.Any())
            {
                // Sadece veritabanında gerçekten bulunan şirketleri al
                var validCompanyIds = await _context.Companies
                    .Where(c => companyIds.Contains(c.Id))
                    .Select(c => c.Id)
                    .ToListAsync();

                foreach (var companyId in validCompanyIds)
                {
                    _context.UserCompanyAccesses.Add(
                        new UserCompanyAccess
                        {
                            UserId = id,
                            CompanyId = companyId
                        }
                    );
                }
            }

            await _context.SaveChangesAsync();

            // İşlemi yapan SuperAdmin'in ID'si
            var currentUserId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            var selectedCompanyCount = companyIds?.Count ?? 0;

            _context.Logs.Add(new Log
            {
                UserId = currentUserId,
                Action = "Company Authorization",
                Description =
                    $"'{user.FullName}' kullanıcısının firma yetkileri güncellendi. " +
                    $"{selectedCompanyCount} firma yetkisi verildi.",
                CreatedAt = DateTime.Now
            });

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}