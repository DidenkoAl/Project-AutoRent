using ExamDataApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExamDataApp.Pages
{
    public class DataListModel : PageModel
    {
        private readonly ExamRepository _repository;

        public DataListModel(ExamRepository repository)
        {
            _repository = repository;
        }

        [BindProperty(SupportsGet = true)] public string? Subject { get; set; }
        [BindProperty(SupportsGet = true)] public int? Selected { get; set; }

        public List<ExamRecord> Records { get; private set; } = new();
        public List<string> Subjects { get; private set; } = new();

        public void OnGet()
        {
            List<ExamRecord> all = _repository.GetAll("LastName");
            Subjects = all.Select(r => r.Subject).Distinct().OrderBy(s => s).ToList();
            Records = string.IsNullOrEmpty(Subject)
                ? all
                : all.Where(r => r.Subject == Subject).ToList();
        }

        public static string Word(int grade) => grade switch
        {
            5 => "отлично",
            4 => "хорошо",
            3 => "удовлетворительно",
            _ => "неудовлетворительно"
        };
    }
}
