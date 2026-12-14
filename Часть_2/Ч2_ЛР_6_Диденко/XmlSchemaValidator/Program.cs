// Лабораторная работа 6 (часть 2). Структура XML документа. XML схемы.
// Программа-валидатор: проверяет экзаменационную ведомость по DTD-схеме и по XML Schema.
// Выполнил: Диденко А. Д., группа 241-363

using System.Text;
using System.Xml;
using System.Xml.Schema;

namespace XmlSchemaValidator
{
    internal class Program
    {
        static string DataDir => Path.Combine(AppContext.BaseDirectory, "Data");

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== 1. Проверка по DTD-схеме (gradeReport.dtd) ===");
            ValidateWithDtd(Path.Combine(DataDir, "gradeReport_dtd.xml"));

            Console.WriteLine();
            Console.WriteLine("=== 2. Проверка по XML Schema (gradeReport.xsd) ===");
            ValidateWithXsd(Path.Combine(DataDir, "gradeReport_xsd.xml"),
                            Path.Combine(DataDir, "gradeReport.xsd"));

            Console.WriteLine();
            Console.WriteLine("=== 3. Ошибочный документ (gradeReport_invalid.xml) ===");
            Console.WriteLine("-- по XML Schema:");
            ValidateWithXsd(Path.Combine(DataDir, "gradeReport_invalid.xml"),
                            Path.Combine(DataDir, "gradeReport.xsd"));

            // Произвольный файл можно передать аргументами:
            // dotnet run -- путь/к/файлу.xml путь/к/схеме.xsd
            if (args.Length == 2)
            {
                Console.WriteLine();
                Console.WriteLine($"=== Проверка {args[0]} по {args[1]} ===");
                ValidateWithXsd(args[0], args[1]);
            }
        }

        /// <summary>
        /// Проверка документа по DTD, указанной в объявлении DOCTYPE.
        /// </summary>
        static void ValidateWithDtd(string xmlPath)
        {
            var settings = new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Parse,  // разрешаем разбор DTD
                ValidationType = ValidationType.DTD,  // и проверку по ней
                XmlResolver = new XmlUrlResolver()     // чтобы загрузить внешний файл .dtd
            };
            Run(xmlPath, settings);
        }

        /// <summary>
        /// Проверка документа по XML Schema (XSD).
        /// </summary>
        static void ValidateWithXsd(string xmlPath, string xsdPath)
        {
            var settings = new XmlReaderSettings
            {
                ValidationType = ValidationType.Schema
            };
            // схема без пространства имён (targetNamespace не задан)
            settings.Schemas.Add(null, xsdPath);
            settings.ValidationFlags |= XmlSchemaValidationFlags.ReportValidationWarnings;
            Run(xmlPath, settings);
        }

        /// <summary>
        /// Чтение документа валидирующим XmlReader и вывод всех найденных ошибок.
        /// </summary>
        static void Run(string xmlPath, XmlReaderSettings settings)
        {
            int errors = 0;
            settings.ValidationEventHandler += (sender, e) =>
            {
                errors++;
                string kind = e.Severity == XmlSeverityType.Error ? "Ошибка" : "Предупреждение";
                Console.WriteLine($"  {kind} (строка {e.Exception.LineNumber}, " +
                                  $"позиция {e.Exception.LinePosition}): {e.Message}");
            };

            try
            {
                using XmlReader reader = XmlReader.Create(xmlPath, settings);
                while (reader.Read()) { } // проход по всему документу
            }
            catch (XmlException ex)
            {
                // документ не является правильно построенным (well-formed)
                errors++;
                Console.WriteLine($"  Документ построен неправильно: {ex.Message}");
            }

            Console.WriteLine(errors == 0
                ? $"  {Path.GetFileName(xmlPath)}: документ ВАЛИДЕН"
                : $"  {Path.GetFileName(xmlPath)}: найдено ошибок — {errors}");
        }
    }
}
