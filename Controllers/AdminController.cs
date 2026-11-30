using AlBattanaUniversity.Data;
using AlBattanaUniversity.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AlBattanaUniversity.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly PasswordHasher<AdminAccount> _passwordHasher;
        [AllowAnonymous]
        [HttpGet]
        public async Task<IActionResult> Setup()
        {
            bool adminExists = await _context.AdminAccounts.AnyAsync();

            if (adminExists)
            {
                return NotFound();
            }

            return View();
        }
        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Setup(
    string username,
    string password,
    string fullName)
        {
            // التأكد من عدم وجود حساب مدير سابق
            bool adminExists = await _context.AdminAccounts.AnyAsync();

            if (adminExists)
            {
                return NotFound();
            }

            // التحقق من البيانات
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "يرجى إدخال جميع البيانات";
                return View();
            }

            if (password.Length < 12)
            {
                ViewBag.Error = "يجب أن تكون كلمة المرور 12 حرفاً على الأقل";
                return View();
            }

            // إنشاء حساب المدير
            var admin = new AdminAccount
            {
                AccountID = 1,
                Username = username.Trim(),
                FullName = fullName.Trim(),
                IsActive = true
            };

            // تشفير كلمة المرور
            admin.PasswordHash = _passwordHasher.HashPassword(
                admin,
                password
            );

            _context.AdminAccounts.Add(admin);
            await _context.SaveChangesAsync();

            return RedirectToAction("Login");
        }

        public AdminController(ApplicationDbContext context)
        {
            _context = context;
            _passwordHasher = new PasswordHasher<AdminAccount>();
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                ViewBag.Error = "يرجى إدخال اسم المستخدم وكلمة المرور";
                return View();
            }

            var cleanUsername = username.Trim();

            var admin = await _context.AdminAccounts
                .FirstOrDefaultAsync(a =>
                    a.Username == cleanUsername && a.IsActive);

            if (admin == null)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View();
            }

            var result = _passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                password
            );

            if (result == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "بيانات الدخول غير صحيحة";
                return View();
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, admin.Username),
                new Claim(ClaimTypes.NameIdentifier,
                    admin.AccountID.ToString()),
                new Claim(ClaimTypes.Role, "Admin")
            };

            var identity = new ClaimsIdentity(
                claims, "AdminCookie");

            var principal = new ClaimsPrincipal(identity);

            await HttpContext.SignInAsync(
                "AdminCookie",
                principal
            );

            return RedirectToAction("Dashboard");
        }

        [Authorize(Roles = "Admin")]
        public IActionResult Dashboard()
        {
            return View();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync("AdminCookie");

            return RedirectToAction("Login");
        }
    }
}