# Проектирование интернет-приложений 2 — лабораторные работы и проект AutoRent

[![Сборка и тесты](https://github.com/DidenkoAl/Project-AutoRent/actions/workflows/build.yml/badge.svg)](https://github.com/DidenkoAl/Project-AutoRent/actions/workflows/build.yml)

**Студент:** Диденко Александр Дмитриевич, группа 241-363
**Итоговый проект:** веб-приложение для аренды автомобилей AutoRent — папка [`Проект`](Проект)

Все работы выполнены на macOS в .NET 8. Технологии методички, которые есть только на Windows,
заменены кроссплатформенными аналогами:

| В методичке | Здесь |
|---|---|
| WPF (часть 1) | Avalonia UI 11 — тот же XAML и MVVM |
| Entity Framework 6 / EDM + SQL Server LocalDB | Entity Framework Core 8 + SQLite |
| ASP.NET Web Forms (`.aspx`, серверные элементы) | ASP.NET Core Razor Pages (`.cshtml`, тег-хелперы) |
| ASMX веб-службы, Add Web Reference | SOAP-служба на SoapCore, прокси на `ClientBase<T>` (WCF-клиент) |
| MS Access + OleDb | SQLite + ADO.NET (Microsoft.Data.Sqlite) |
| PHP-сценарии (RSS, AJAX) | ASP.NET Core (для RSS дополнительно приложен `rss.php`) |

## Структура
- `Часть_1/Ч1_ЛР_N_Диденко` — лабораторные 1–8 части 1 (приложение «Прокат автомобилей»).
- `Часть_2/Ч2_ЛР_N_Диденко` — лабораторные 1–13 части 2.
- `Проект` — итоговый проект «Аренда автомобилей».

В каждой папке есть `README.md`: задание, что сделано, как запустить.

## Сборка всего сразу
```
bash build_all.sh
```
Требуется .NET 8 SDK. Результат — в `build_log.txt`.

Проверка работы (после сборки): `bash smoke_test.sh` — запускает каждое веб-приложение,
открывает его страницы, вызывает API и SOAP-службу, оформляет тестовую бронь в AutoRent.

При каждом `push` всё это выполняет GitHub Actions (`.github/workflows/build.yml`):
собирает все проекты, запускает модульные тесты, проверяет работу приложений и делает снимки экрана сайта AutoRent
(их можно скачать во вкладке **Actions** → последний запуск → **Artifacts**).
