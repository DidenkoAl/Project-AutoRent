# Лабораторная работа 10 (часть 2). Веб-служба ASP.NET. Создание прокси-сборки

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** прокси-сборка на C# для веб-службы с методами «день недели», «день месяца», «день года»; выбор метода через форму с ListBox или RadioButton.

## Состав решения `DateServiceSolution.sln`
| Проект | Назначение |
|---|---|
| `DateWebService` | веб-служба из ЛР 9 (SOAP, порт 5090) |
| `DateServiceProxy` | **прокси-сборка** (библиотека классов `DateServiceProxy.dll`): классы `DateServiceClient` и `CalcServiceClient` на основе `ClientBase<T>` — то же, что генерирует «Add Service Reference» / dotnet-svcutil (в методичке — «Add Web Reference», класс `localhost.Service`) |
| `DateClientWeb` | клиент (Razor Pages, порт 5100): выбор метода переключателем RadioButton или списком ListBox, вызов через прокси, вывод результата; страница `/Calc` повторяет пример WebProxy из методички (Operand, Base, Convert) |

> На macOS нет Windows Forms и ASMX, поэтому клиент сделан веб-страницей, а служба — на ASP.NET Core с SoapCore. Принцип тот же: клиент вызывает методы службы как обычные методы C#, а SOAP и XML скрыты в прокси.

## Запуск (два терминала)
```
cd DateWebService && dotnet run
cd DateClientWeb && dotnet run
```
Открыть http://localhost:5100
