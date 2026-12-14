# Лабораторная работа 6 (часть 2). Структура XML документа. XML схемы

**Выполнил:** Диденко Александр Дмитриевич, группа 241-363

**Контрольное задание:** описать экзаменационную ведомость `gradeReport` с помощью DTD и XML Schema и проверить обе схемы валидаторами.

## Файлы (`XmlSchemaValidator/Data`)
| Файл | Назначение |
|---|---|
| `gradeReport.dtd` | DTD-схема: порядок элементов, обязательные атрибуты `id`, минимум одна запись `gradeRecord+` |
| `gradeReport.xsd` | XML Schema: дата по шаблону ДД-ММ-ГГГГ, оценка — целое 2..5, непустые строки, уникальность `id` записей (`xs:unique`) |
| `gradeReport_dtd.xml` | ведомость со ссылкой `<!DOCTYPE gradeReport SYSTEM "gradeReport.dtd">` |
| `gradeReport_xsd.xml` | ведомость со ссылкой `xsi:noNamespaceSchemaLocation="gradeReport.xsd"` |
| `gradeReport_invalid.xml` | намеренно ошибочный документ, чтобы показать сообщения валидатора |

## Программа-валидатор
`Program.cs` проверяет документы классом `XmlReader` с `ValidationType.DTD` и `ValidationType.Schema` и выводит все ошибки с номерами строк.
```
cd XmlSchemaValidator
dotnet run
```
Обе схемы также проверены валидатором xmllint: корректные документы проходят проверку, ошибочный — нет (отсутствует `examiner`, неверный формат даты, оценка 7).
