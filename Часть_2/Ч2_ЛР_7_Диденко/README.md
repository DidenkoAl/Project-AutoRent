# Лабораторная работа 7 (часть 2). Обработка XML документов с помощью XML DOM

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** методами DOM XML 1) сформировать HTML-страницу с таблицей «номер, студент, оценка»; 2) заменить цифровые оценки словесными («4» → «good»).

## Веб-вариант (JavaScript, как в методичке) — папка `web`
- `loadxmldoc.js` — функция `loadXMLDoc()`. Вместо `ActiveXObject("Microsoft.XMLDOM")` (работал только в Internet Explorer) используется `XMLHttpRequest.responseXML`.
- `task1_table.html` — таблица строится через `getElementsByTagName`, `getAttribute`, `childNodes[0].nodeValue`, `createElement`, `appendChild`.
- `task2_words.html` — замена значений через `textNode.nodeValue = "good"`, вывод таблиц «до» и «после» и изменённого XML (`XMLSerializer`).
- Открыть `web/index.html` в браузере. Если браузер не даёт загрузить XML с диска (file://), страница берёт встроенную копию документа. Через сервер: `cd web && python3 -m http.server 8000`, затем http://localhost:8000.

## Вариант на C# (`XmlDomConsole`)
То же самое классом `XmlDocument`: создаёт `result_table.html` и `gradeReport_words.xml`.
```
cd XmlDomConsole
dotnet run
```
