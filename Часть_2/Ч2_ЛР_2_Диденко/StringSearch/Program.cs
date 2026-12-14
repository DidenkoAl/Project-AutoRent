// Лабораторная работа 2 (часть 2). Массивы и строки. Интерфейсы и коллекции.
// Контрольное задание: ввод с клавиатуры массива строк и поиск среди них строк,
// содержащих заданный фрагмент (метод IndexOf).
// Выполнил: Диденко А. Д., группа 241-363

using System.Text;

namespace StringSearch
{
    /// <summary>
    /// Результат поиска: номер строки в массиве, сама строка и позиция фрагмента.
    /// </summary>
    public record SearchResult(int Index, string Text, int Position);

    /// <summary>
    /// Интерфейс поиска фрагмента в массиве строк.
    /// </summary>
    public interface IStringSearcher
    {
        List<SearchResult> Find(string[] lines, string fragment);
    }

    /// <summary>
    /// Поиск с учётом регистра: используется IndexOf(string) — как в задании.
    /// </summary>
    public class CaseSensitiveSearcher : IStringSearcher
    {
        public List<SearchResult> Find(string[] lines, string fragment)
        {
            var results = new List<SearchResult>();
            for (int i = 0; i < lines.Length; i++)
            {
                int pos = lines[i].IndexOf(fragment, StringComparison.Ordinal);
                if (pos != -1)
                {
                    results.Add(new SearchResult(i, lines[i], pos));
                }
            }
            return results;
        }
    }

    /// <summary>
    /// Поиск без учёта регистра (вторая реализация того же интерфейса).
    /// </summary>
    public class CaseInsensitiveSearcher : IStringSearcher
    {
        public List<SearchResult> Find(string[] lines, string fragment)
        {
            var results = new List<SearchResult>();
            for (int i = 0; i < lines.Length; i++)
            {
                int pos = lines[i].IndexOf(fragment, StringComparison.OrdinalIgnoreCase);
                if (pos != -1)
                {
                    results.Add(new SearchResult(i, lines[i], pos));
                }
            }
            return results;
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.WriteLine("Поиск строк, содержащих заданный фрагмент");
            Console.WriteLine();

            int count = ReadCount();
            string[] lines = new string[count]; // одномерный массив строк
            for (int i = 0; i < count; i++)
            {
                Console.Write($"Строка {i + 1}: ");
                lines[i] = Console.ReadLine() ?? string.Empty;
            }

            Console.Write("\nВведите искомый фрагмент: ");
            string fragment = Console.ReadLine() ?? string.Empty;
            if (fragment.Length == 0)
            {
                Console.WriteLine("Фрагмент пустой — его содержит любая строка.");
            }

            Console.Write("Учитывать регистр букв? (д/н): ");
            string? caseAnswer = Console.ReadLine()?.Trim().ToLower();
            IStringSearcher searcher = caseAnswer == "н" || caseAnswer == "n"
                ? new CaseInsensitiveSearcher()
                : new CaseSensitiveSearcher();

            List<SearchResult> found = searcher.Find(lines, fragment);

            Console.WriteLine();
            if (found.Count == 0)
            {
                Console.WriteLine($"Строк, содержащих «{fragment}», не найдено.");
            }
            else
            {
                Console.WriteLine($"Найдено строк: {found.Count} из {lines.Length}");
                foreach (SearchResult r in found)
                {
                    Console.WriteLine($"  №{r.Index + 1}: \"{r.Text}\" (фрагмент с позиции {r.Position})");
                }
            }

            // Дополнительно: статистика по массиву с использованием коллекций
            var lengths = new Dictionary<string, int>();
            foreach (string s in lines)
            {
                lengths[s] = s.Length;
            }
            string longest = lines.OrderByDescending(s => s.Length).FirstOrDefault() ?? "";
            Console.WriteLine();
            Console.WriteLine($"Уникальных строк: {lengths.Count}, самая длинная: \"{longest}\" ({longest.Length} симв.)");
        }

        static int ReadCount()
        {
            while (true)
            {
                Console.Write("Сколько строк ввести? ");
                string? input = Console.ReadLine();
                if (input == null) Environment.Exit(0);
                if (int.TryParse(input, out int n) && n > 0 && n <= 1000)
                {
                    return n;
                }
                Console.WriteLine("Введите целое число от 1 до 1000.");
            }
        }
    }
}
