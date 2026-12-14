// Лабораторная работа 9 (часть 2). Разработка веб-службы в ASP.NET.
// ASMX-службы (System.Web.Services) есть только в .NET Framework под Windows.
// На macOS веб-служба SOAP создаётся в ASP.NET Core с библиотекой SoapCore:
// она так же принимает SOAP-запросы и публикует описание службы в формате WSDL.
//   /DateService.asmx       — контрольное задание (день недели, день месяца, день года)
//   /DateService.asmx?wsdl  — описание службы (WSDL)
//   /CalcService.asmx       — пример из методички (перевод чисел в системы счисления)
//   /                       — тестовая страница, как у ASMX-службы
// Выполнил: Диденко А. Д., группа 241-363

using DateWebService.Services;
using SoapCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSoapCore();
builder.Services.AddSingleton<IDateService, DateService>();
builder.Services.AddSingleton<ICalcService, CalcService>();
builder.Services.AddRazorPages();
builder.Services.AddHttpClient();

var app = builder.Build();

app.UseStaticFiles();
app.UseRouting();

// Публикация SOAP-конечных точек (SOAP 1.1, document/literal, как у ASMX).
// WebApplication одновременно IApplicationBuilder и IEndpointRouteBuilder,
// поэтому явно выбираем вариант SoapCore для конвейера (middleware).
var soap = (IApplicationBuilder)app;
soap.UseSoapEndpoint<IDateService>("/DateService.asmx", new SoapEncoderOptions(), SoapSerializer.DataContractSerializer);
soap.UseSoapEndpoint<ICalcService>("/CalcService.asmx", new SoapEncoderOptions(), SoapSerializer.DataContractSerializer);

app.MapRazorPages();
app.Run();
