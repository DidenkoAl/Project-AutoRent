// Лабораторная работа 8 (часть 2). XSLT-преобразование XML документа.
// Небольшое веб-приложение ASP.NET Core:
//  - раздаёт файлы из wwwroot (XML, XSL, HTML), чтобы браузер мог применить XSL сам;
//  - по адресу /server-transform выполняет преобразование на сервере (XslCompiledTransform),
//    как ASP-сценарий из методички (xml.transformNode(xsl)).
// Выполнил: Диденко А. Д., группа 241-363

using System.Text;
using System.Xml;
using System.Xml.Xsl;
using Microsoft.AspNetCore.StaticFiles;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// .xsl по умолчанию не входит в список известных типов — добавляем MIME-тип вручную
var contentTypes = new FileExtensionContentTypeProvider();
contentTypes.Mappings[".xsl"] = "text/xsl";
contentTypes.Mappings[".xml"] = "text/xml";

app.UseDefaultFiles();                      // index.html как стартовая страница
app.UseStaticFiles(new StaticFileOptions { ContentTypeProvider = contentTypes });

// Серверное XSLT-преобразование
app.MapGet("/server-transform", (IWebHostEnvironment env) =>
{
    string xmlPath = Path.Combine(env.WebRootPath, "gradeReport.xml");
    string xslPath = Path.Combine(env.WebRootPath, "gradeReport.xsl");

    var xslt = new XslCompiledTransform();
    xslt.Load(xslPath);                     // загрузка таблицы стилей

    var output = new StringBuilder();
    var settings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Ignore };
    using (XmlReader reader = XmlReader.Create(xmlPath, settings))
    using (var writer = new StringWriter(output))
    {
        xslt.Transform(reader, null, writer); // применение XSL к XML
    }
    return Results.Content(output.ToString(), "text/html; charset=utf-8");
});

app.Run();
