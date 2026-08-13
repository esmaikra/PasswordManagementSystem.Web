using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Data;
using PasswordManagementSystem.Web.Models;
using System.Security.Claims;

namespace PasswordManagementSystem.Web.Controllers
{
    [Authorize]
    public class CompanyController : Controller
    {
        private readonly ApplicationDbContext _context;

        public CompanyController(ApplicationDbContext context)
        {
            _context = context;
        }

        // =========================================================
        // COMPANY LIST
        // =========================================================

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // SuperAdmin bütün şirketleri görebilir.
            if (User.IsInRole("SuperAdmin"))
            {
                var allCompanies = await _context.Companies
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                return View(allCompanies);
            }

            // Giriş yapan kullanıcının ID'sini al.
            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (!int.TryParse(userIdValue, out int userId))
            {
                return Forbid();
            }

            // Supervisor ve TechnicalStaff
            // sadece yetkili oldukları şirketleri görebilir.
            var companies = await _context.UserCompanyAccesses
                .Where(x => x.UserId == userId)
                .Include(x => x.Company)
                .Select(x => x.Company)
                .Where(c => c.IsActive)
                .OrderBy(c => c.Name)
                .ToListAsync();

            return View(companies);
        }

        // =========================================================
        // CREATE COMPANY
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Company company)
        {
            if (!ModelState.IsValid)
            {
                return View(company);
            }

            company.CreatedAt = DateTime.Now;
            company.IsActive = true;

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(userIdValue, out int userId))
            {
                _context.Logs.Add(new Log
                {
                    UserId = userId,
                    Action = "Company Create",
                    Description =
                        $"'{company.Name}' firması oluşturuldu.",
                    CreatedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // EDIT COMPANY
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Company company)
        {
            if (id != company.Id)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return View(company);
            }

            var existingCompany = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id);

            if (existingCompany == null)
            {
                return NotFound();
            }

            existingCompany.Name = company.Name;
            existingCompany.Description = company.Description;
            existingCompany.IsActive = company.IsActive;

            await _context.SaveChangesAsync();

            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(userIdValue, out int userId))
            {
                _context.Logs.Add(new Log
                {
                    UserId = userId,
                    Action = "Company Edit",
                    Description =
                        $"'{existingCompany.Name}' firması güncellendi.",
                    CreatedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================================================
        // DELETE COMPANY
        // SADECE SUPERADMIN
        // =========================================================

        [Authorize(Roles = "SuperAdmin")]
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound();
            }

            return View(company);
        }

        [Authorize(Roles = "SuperAdmin")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var company = await _context.Companies
                .FirstOrDefaultAsync(c => c.Id == id);

            if (company == null)
            {
                return NotFound();
            }

            var companyName = company.Name;

            // Bu şirkete ait kullanıcı yetkilerini de temizle.
            var companyAccesses = await _context.UserCompanyAccesses
                .Where(x => x.CompanyId == id)
                .ToListAsync();

            if (companyAccesses.Any())
            {
                _context.UserCompanyAccesses.RemoveRange(companyAccesses);
            }

            _context.Companies.Remove(company);

            await _context.SaveChangesAsync();

            var userIdValue = User.FindFirstValue(
                ClaimTypes.NameIdentifier
            );

            if (int.TryParse(userIdValue, out int userId))
            {
                _context.Logs.Add(new Log
                {
                    UserId = userId,
                    Action = "Company Delete",
                    Description =
                        $"'{companyName}' firması silindi.",
                    CreatedAt = DateTime.Now
                });

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}