// Лабораторная работа 10 (часть 2). Клиент веб-службы, использующий прокси-сборку.
// Перед запуском клиента нужно запустить службу: cd ../DateWebService && dotnet run
// Выполнил: Диденко А. Д., группа 241-363

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();
app.UseStaticFiles();
app.MapRazorPages();
app.Run();
