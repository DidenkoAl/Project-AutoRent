// Лабораторная работа 5 (часть 2). Работа с источниками данных в ASP.NET.
// Контрольное задание: веб-приложение, отображающее таблицу Exam
// (идентификатор, фамилия студента, дисциплина, оценка) — аналоги GridView и DataList.
// Выполнил: Диденко А. Д., группа 241-363

using ExamDataApp.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

// строка подключения к файлу базы данных берётся из appsettings.json
string connectionString = builder.Configuration.GetConnectionString("ExamDb")
                          ?? "Data Source=exam.db";
builder.Services.AddSingleton(new ExamRepository(connectionString));

var app = builder.Build();

// создаём таблицу Exam и начальные записи, если базы ещё нет
app.Services.GetRequiredService<ExamRepository>().EnsureCreated();

app.UseStaticFiles();
app.MapRazorPages();
app.Run();
