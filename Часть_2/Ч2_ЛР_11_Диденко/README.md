# Лабораторная работа 11 (часть 2). RSS-источники и RSS-ридеры

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** сценарий, генерирующий RSS-документ с описанием веб-страниц локального сайта; источник — текстовый файл или функции работы с файловой системой.

## Что сделано
- `RssApp/Rss/RssBuilder.cs` — RSS 2.0 формируется через DOM XML (`XmlDocument`: `CreateElement`, `SetAttribute`, `AppendChild`), как PHP-сценарий методички с `DOMDocument`. Есть обязательные элементы `channel` (title, link, description) и `item`, а также language, pubDate (RFC 822), lastBuildDate, ttl, image, guid.
- Два источника данных (оба варианта из задания):
  - `/rss.xml` — **файловая система**: обход `wwwroot/site/*.html`, заголовок из `<title>`, описание из `<meta name="description">`, дата — время изменения файла;
  - `/rss-from-file.xml` — **текстовый файл** `pages.txt`.
- Публикация: при запуске файл сохраняется в `wwwroot/rss/demo.rss` (как `$dfeed->save('demo.rss')`), на странице есть «кнопка» RSS и `<link rel="alternate" type="application/rss+xml">`.
- `/Reader` — RSS-ридер: загружает любой поток по адресу и выводит записи.
- `php/rss.php` — тот же сценарий на PHP для сравнения (запуск: `php -S localhost:8080 -t .` из папки работы, если установлен PHP).

## Запуск
```
cd RssApp
dotnet run
```
Открыть http://localhost:5110
