# Лабораторная работа 8 (часть 2). Форматирование и преобразование XML документа с помощью XSL

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** построить XSL-файл для XSLT-преобразования экзаменационной ведомости в HTML-страницу с заголовком ведомости и таблицей «номер, студент, оценка».

## Файлы (`XsltDemo/wwwroot`)
- `gradeReport.xsl` — таблица стилей: шаблоны `xsl:template`, `xsl:apply-templates`, `xsl:for-each`, `xsl:value-of`, `xsl:if` (подсветка «5» и «2»), подсчёт количества и среднего балла (`count`, `sum`, `format-number`).
- `gradeReport.xml` — ведомость с инструкцией `<?xml-stylesheet type="text/xsl" href="gradeReport.xsl"?>`.
- `transform_js.html` — преобразование в JavaScript объектом `XSLTProcessor`.

## Три способа преобразования (как в методичке)
1. **В браузере** по инструкции `xml-stylesheet`: открыть http://localhost:5080/gradeReport.xml (работает в Safari и Firefox).
2. **JavaScript**: http://localhost:5080/transform_js.html. В новых версиях Chrome объект `XSLTProcessor` удалён, поэтому на такой случай страница показывает предупреждение и подгружает результат серверного преобразования.
3. **На сервере** (аналог ASP-сценария `xml.transformNode(xsl)`): http://localhost:5080/server-transform. Используется C#-класс `XslCompiledTransform`.

## Запуск
```
cd XsltDemo
dotnet run
```
Затем открыть http://localhost:5080.
