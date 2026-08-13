using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Data;
using PasswordManagementSystem.Web.Models;

namespace PasswordManagementSystem.Web.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class UserCompanyAccessController : Controller
    {
        private readonly ApplicationDbContext _context;

        public UserCompanyAccessController(ApplicationDbContext context)
        {
            _context = context;
        }


        public async Task<IActionResult> Index()
        {
            var accesses = await _context.UserCompanyAccesses
                .Include(x => x.User)
                .Include(x => x.Company)
                .ToListAsync();

            return View(accesses);
        }


        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Users = new SelectList(
                _context.Users,
                "Id",
                "FullName"
            );


            ViewBag.Companies = new SelectList(
                _context.Companies,
                "Id",
                "Name"
            );


            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(UserCompanyAccess access)
        {
            var exists = await _context.UserCompanyAccesses
                .AnyAsync(x =>
                    x.UserId == access.UserId &&
                    x.CompanyId == access.CompanyId
                );


            if (exists)
            {
                ModelState.AddModelError("", "Bu yetki zaten mevcut.");
            }


            if (!ModelState.IsValid)
            {
                ViewBag.Users = new SelectList(
                    _context.Users,
                    "Id",
                    "FullName"
                );

                ViewBag.Companies = new SelectList(
                    _context.Companies,
                    "Id",
                    "Name"
                );

                return View(access);
            }


            _context.UserCompanyAccesses.Add(access);

            await _context.SaveChangesAsync();


            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Delete(int id)
        {
            var access = await _context.UserCompanyAccesses
                .FindAsync(id);


            if (access != null)
            {
                _context.UserCompanyAccesses.Remove(access);

                await _context.SaveChangesAsync();
            }


            return RedirectToAction(nameof(Index));
        }
    }
}