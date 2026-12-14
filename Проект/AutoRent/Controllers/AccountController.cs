using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AutoRent.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    /// <summary>
    /// Вход администратора. Логин и пароль задаются в appsettings.json (раздел Admin)
    /// или переменными окружения Admin__Login / Admin__Password на хостинге.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;

        public AccountController(IConfiguration configuration, IWebHostEnvironment env)
        {
            _configuration = configuration;
            _env = env;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            string login = _configuration["Admin:Login"] ?? "admin";
            string password = _configuration["Admin:Password"] ?? "";
            if (!SafeEquals(model.Login, login) || !SafeEquals(model.Password, password) || password.Length == 0)
            {
                ModelState.AddModelError("", "Неверный логин или пароль");
                return View(model);
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, login),
                new Claim(ClaimTypes.Role, "Admin")
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

            // переход только на локальные адреса (защита от открытого перенаправления)
            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }
            return RedirectToAction("Index", "Admin");
        }

        /// <summary>
        /// Вход без пароля — только для автоматических снимков экрана в отчёт:
        /// работает в режиме разработки, при Admin:AllowDemoLogin = true и запросе с этого же компьютера.
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> DemoLogin(string? returnUrl)
        {
            bool allowed = _env.IsDevelopment()
                           && _configuration.GetValue<bool>("Admin:AllowDemoLogin")
                           && HttpContext.Connection.RemoteIpAddress != null
                           && System.Net.IPAddress.IsLoopback(HttpContext.Connection.RemoteIpAddress);
            if (!allowed) return NotFound();

            var identity = new ClaimsIdentity(new[]
            {
                new Claim(ClaimTypes.Name, _configuration["Admin:Login"] ?? "admin"),
                new Claim(ClaimTypes.Role, "Admin")
            }, CookieAuthenticationDefaults.AuthenticationScheme);
            // постоянный cookie: сохраняется между запусками браузера, которым делаются снимки
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = true });
            return Redirect(!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // сравнение за постоянное время (не выдаёт длину совпадения по времени ответа)
        private static bool SafeEquals(string a, string b) =>
            CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(a ?? ""), Encoding.UTF8.GetBytes(b ?? ""));
    }
}
