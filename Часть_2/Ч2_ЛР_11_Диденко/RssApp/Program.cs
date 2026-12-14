// Лабораторная работа 11 (часть 2). Разработка RSS-источников и RSS-ридеров.
// Контрольное задание: сценарий, генерирующий RSS документ с описанием веб-страниц
// локального веб-сайта. В методичке — PHP; здесь сценарий на C# (ASP.NET Core),
// PHP-версия лежит в папке ../php для сравнения.
//   /rss.xml           — RSS по файлам *.html сайта (функции файловой системы)
//   /rss-from-file.xml — RSS по текстовому файлу pages.txt
//   /rss/demo.rss      — статический файл, сохранённый при запуске (как $dfeed->save('demo.rss'))
// Выполнил: Диденко А. Д., группа 241-363

using System.Xml;
using RssApp.Rss;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

var app = builder.Build();

string SiteUrl(HttpRequest r) => $"{r.Scheme}://{r.Host}/";

// RSS-поток, формируемый «на лету» по содержимому папки wwwroot/site
app.MapGet("/rss.xml", (HttpRequest request, IWebHostEnvironment env) =>
{
    List<PageInfo> pages = PageSource.FromFileSystem(env.WebRootPath);
    XmlDocument doc = RssBuilder.Build(SiteUrl(request), pages);
    return Results.Text(RssBuilder.ToText(doc), "application/rss+xml; charset=utf-8");
});

// RSS-поток по текстовому файлу
app.MapGet("/rss-from-file.xml", (HttpRequest request, IWebHostEnvironment env) =>
{
    List<PageInfo> pages = PageSource.FromTextFile(Path.Combine(env.ContentRootPath, "pages.txt"));
    XmlDocument doc = RssBuilder.Build(SiteUrl(request), pages);
    return Results.Text(RssBuilder.ToText(doc), "application/rss+xml; charset=utf-8");
});

// Публикация: сохраняем RSS-файл в веб-каталог при запуске приложения
{
    IWebHostEnvironment hostEnv = app.Environment;
    string rssDir = Path.Combine(hostEnv.WebRootPath, "rss");
    Directory.CreateDirectory(rssDir);
    XmlDocument demoDoc = RssBuilder.Build("http://localhost:5110/", PageSource.FromFileSystem(hostEnv.WebRootPath));
    File.WriteAllText(Path.Combine(rssDir, "demo.rss"), RssBuilder.ToText(demoDoc));
}

var contentTypes = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
contentTypes.Mappings[".rss"] = "application/rss+xml";
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypes });
app.MapRazorPages();
app.Run();
