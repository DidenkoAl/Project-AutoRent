using System.Security.Claims;
using AutoRent.Data;
using AutoRent.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;

namespace AutoRent.Controllers
{
    /// <summary>
    /// Вход сотрудников. Учётные записи хранятся в таблице Employees (пароль — хэш PBKDF2 с солью).
    /// Первый администратор создаётся при запуске из настроек Admin:Login / Admin:Password
    /// (на хостинге — переменные окружения Admin__Login, Admin__Password).
    /// </summary>
    public class AccountController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _env;
        private readonly EmployeeRepository _employees;

        public AccountController(IConfiguration configuration, IWebHostEnvironment env, EmployeeRepository employees)
        {
            _configuration = configuration;
            _env = env;
            _employees = employees;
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

            Employee? employee = _employees.Authenticate(model.Login, model.Password);
            if (employee == null)
            {
                ModelState.AddModelError("", "Неверный логин или пароль");
                return View(model);
            }

            await SignInAsync(employee, persistent: false);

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
            Employee? employee = allowed ? _employees.GetByLogin(_configuration["Admin:Login"] ?? "admin") : null;
            if (employee == null || !employee.IsActive) return NotFound();

            // постоянный cookie: сохраняется между запусками браузера, которым делаются снимки
            await SignInAsync(employee, persistent: true);
            return Redirect(!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl) ? returnUrl : "/Admin");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Index", "Home");
        }

        // недостаточно прав (например, менеджер открыл раздел «Сотрудники»)
        public IActionResult Denied()
        {
            Response.StatusCode = StatusCodes.Status403Forbidden;
            return View();
        }

        /// <summary>Cookie с идентификатором, именем и ролью сотрудника.</summary>
        private Task SignInAsync(Employee employee, bool persistent)
        {
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, employee.Id.ToString()),
                new Claim(ClaimTypes.Name, employee.FullName),
                new Claim(ClaimTypes.Role, employee.Role)
            };
            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            return HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity),
                new AuthenticationProperties { IsPersistent = persistent });
        }
    }
}
