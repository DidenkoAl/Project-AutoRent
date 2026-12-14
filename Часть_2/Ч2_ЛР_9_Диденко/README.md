# Лабораторная работа 9 (часть 2). Разработка веб-службы в ASP.NET

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** веб-служба с тремя методами: название текущего дня недели, номер дня в месяце, номер дня в году.

> ASMX-службы (`System.Web.Services`, атрибут `[WebMethod]`) есть только в .NET Framework на Windows. На macOS SOAP-служба создана в ASP.NET Core 8 с библиотекой **SoapCore**: она так же принимает SOAP-запросы и публикует WSDL. Вместо `[WebMethod]` методы описаны интерфейсом с атрибутами `[ServiceContract]` и `[OperationContract]`.

## Что сделано
- `Services/DateService.cs` — служба `IDateService`: `GetDayOfWeek()` (`DateTime.Now.DayOfWeek`), `GetDayOfMonth()` (`DateTime.Now.Day`), `GetDayOfYear()` (`DateTime.Now.DayOfYear`).
- `Services/CalcService.cs` — пример из методички: `Binary`, `Octal`, `Hexadecimal`.
- Адреса: `/DateService.asmx`, описание WSDL — `/DateService.asmx?wsdl`; `/CalcService.asmx?wsdl`.
- `/` — тестовая страница, как у ASMX-службы: кнопка «Запуск» у каждого метода. Страница отправляет настоящий SOAP-запрос и показывает XML запроса и ответа.

## Запуск
```
cd DateWebService
dotnet run
```
Открыть http://localhost:5090
