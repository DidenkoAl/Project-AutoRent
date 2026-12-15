// Итоговый проект по дисциплине «Проектирование интернет-приложений».
// Веб-приложение «AutoRent» — аренда автомобилей.
// ASP.NET Core MVC (.NET 8), доступ к базе данных SQLite через ADO.NET (Microsoft.Data.Sqlite).
// Выполнил: Диденко Александр Дмитриевич, группа 241-363

using System.Globalization;
using System.Text.Encodings.Web;
using System.Text.Unicode;
using AutoRent.Data;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Localization;

var builder = WebApplication.CreateBuilder(args);

// русский текст в HTML выводится как есть, а не кодами &#x...;
builder.Services.Configure<Microsoft.Extensions.WebEncoders.WebEncoderOptions>(o =>
    o.TextEncoderSettings = new TextEncoderSettings(UnicodeRanges.All));

// MVC: необязательные строковые поля моделей не считаются обязательными автоматически
builder.Services.AddControllersWithViews(options =>
{
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Слой доступа к данным (ADO.NET)
builder.Services.AddSingleton<Db>();
builder.Services.AddScoped<CarRepository>();
builder.Services.AddScoped<BookingRepository>();
builder.Services.AddScoped<DirectoryRepository>();
builder.Services.AddScoped<EmployeeRepository>();
builder.Services.AddScoped<MaintenanceRepository>();

// Аутентификация сотрудников по cookie (учётные записи — в таблице Employees)
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.AccessDeniedPath = "/Account/Denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(8);
        options.Cookie.Name = "AutoRent.Admin";
    });
builder.Services.AddAuthorization();

var app = builder.Build();

// Создание базы данных и начальных данных при первом запуске
DbInitializer.Initialize(app.Services.GetRequiredService<Db>(), app.Configuration);

// Русская культура: формат дат и чисел (19.11.2026, 4 800 ₽)
var ru = new CultureInfo("ru-RU");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(ru),
    SupportedCultures = new[] { ru },
    SupportedUICultures = new[] { ru }
});

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStatusCodePagesWithReExecute("/Home/Error", "?code={0}");

app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
