
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Data;
using PasswordManagementSystem.Models;
using System.Diagnostics;
using System.Security.Claims;

namespace PasswordManagementSystem.Controllers
{
    [Authorize]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(
            ILogger<HomeController> logger,
            ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            // SuperAdmin tüm şirketleri görebilir.
            if (User.IsInRole("SuperAdmin"))
            {
                var allCompanies = await _context.Companies
                    .Where(c => c.IsActive)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = allCompanies;
            }
            else
            {
                // Supervisor ve TechnicalStaff
                // sadece kendilerine atanmış şirketleri görebilir.
                var assignedCompanies = await _context.UserCompanyAccesses
                    .Where(x =>
                        x.UserId == userId &&
                        x.Company.IsActive)
                    .Include(x => x.Company)
                    .Select(x => x.Company)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                ViewBag.Companies = assignedCompanies;
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error()
        {
            return View(
                new ErrorViewModel
                {
                    RequestId = Activity.Current?.Id
                        ?? HttpContext.TraceIdentifier
                });
        }
    }
}

