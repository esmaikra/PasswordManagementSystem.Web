using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PasswordManagementSystem.Web.Data;
using PasswordManagementSystem.Web.Models;
using PasswordManagementSystem.Web.Models.ViewModels;
using System.Security.Claims;

namespace PasswordManagementSystem.Web.Controllers
{
    public class AccountController : Controller
    {
        private const string AuthScheme = "CookieAuth";

        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        [AllowAnonymous]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Username == model.Username);

            // Şimdilik PasswordHash alanı düz metin olarak karşılaştırılıyor.
            if (user == null || user.PasswordHash != model.Password)
            {
                model.ErrorMessage = "Kullanıcı adı veya şifre hatalı.";
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Name, user.FullName),
                new Claim(ClaimTypes.Role, user.Role.Name)
            };

            var claimsIdentity = new ClaimsIdentity(claims, AuthScheme);
            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            await HttpContext.SignInAsync(AuthScheme, claimsPrincipal);

            // Login Log Kaydı
            var loginLog = new Log
            {
                UserId = user.Id,
                Action = "Login",
                Description = "Kullanıcı sisteme giriş yaptı.",
                CreatedAt = DateTime.Now
            };

            _context.Logs.Add(loginLog);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", "Home");
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            var userId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!
            );

            // Logout Log Kaydı
            var logoutLog = new Log
            {
                UserId = userId,
                Action = "Logout",
                Description = "Kullanıcı sistemden çıkış yaptı.",
                CreatedAt = DateTime.Now
            };

            _context.Logs.Add(logoutLog);
            await _context.SaveChangesAsync();

            await HttpContext.SignOutAsync(AuthScheme);

            return RedirectToAction("Login", "Account");
        }
    }
}