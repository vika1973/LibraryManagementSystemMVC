using LibraryManagementSystemMVC.Logic;
using LibraryManagementSystemMVC.Models;
using LibraryManagementSystemMVC.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace LibraryManagementSystemMVC.Controllers
{
    public class AccountController : Controller
    {
        private readonly LibraryDbContext _context;
        public AccountController(LibraryDbContext context)
        {
            _context = context;
        }

        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (ModelState.IsValid)
            {
                var user = new User
                {
                    UserId = Guid.NewGuid(),
                    UserName = model.UserName,
                    Email = model.Email,
                    PasswordHash = PasswordHasher.HashPassword(model.Password),
                    Role = UserRole.User
                };

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Користувач «{model.UserName}» успішно зареєстрований!";
                return RedirectToAction("Index", "Home");
            }

            return View(model);
        }

        public IActionResult Login()
        {
            ViewBag.Username = User.Identity.Name;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = await _context.Users.FirstOrDefaultAsync(x => x.UserName == model.UserName);
            if (user != null)
            {
                var isCorrectPassword = PasswordHasher.IsCorrectPassword(user, model.Password);
                if (isCorrectPassword)
                {
                    await SignInAsync(user);
                    HttpContext.Session.SetString("UserName", model.UserName);
                    return RedirectToAction("Index", "Books");
                }
            }

            ModelState.AddModelError("", "Неправильний логін або пароль");
            return View(model);
        }

        private async Task SignInAsync(User user)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, user.UserId.ToString()), // для ідентифікації
                new Claim(ClaimTypes.Name, user.UserName),
                 new Claim(ClaimTypes.Role, user.Role.ToString())
                 };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme,
                ClaimTypes.Name,
                ClaimTypes.Role);

            var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);

            var authProperties = new AuthenticationProperties
            {
                IsPersistent = true, // зберігає cookie після закриття браузера
                ExpiresUtc = DateTime.UtcNow.AddDays(7) // термін дії куки
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                claimsPrincipal,
                authProperties);
        }

        public async Task<IActionResult> SignOut()
        {
            await HttpContext.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
