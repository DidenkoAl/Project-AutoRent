// Лабораторная работа 4 (часть 2). Серверные элементы управления ASP.NET.
// Аналог Web Forms на ASP.NET Core Razor Pages (работает на macOS):
//   <asp:TextBox>                    -> <input asp-for="...">
//   <asp:RegularExpressionValidator> -> атрибут [RegularExpression] + <span asp-validation-for>
//   <asp:RequiredFieldValidator>     -> атрибут [Required]
//   <asp:ValidationSummary>          -> <div asp-validation-summary>
// Проверка выполняется и в браузере (jQuery Validation), и на сервере (ModelState).
// Выполнил: Диденко А. Д., группа 241-363

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
