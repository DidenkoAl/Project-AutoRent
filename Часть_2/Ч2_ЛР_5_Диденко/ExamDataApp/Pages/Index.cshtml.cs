using ExamDataApp.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ExamDataApp.Pages
{
    public class IndexModel : PageModel
    {
        private const int PageSize = 6;
        private readonly ExamRepository _repository;

        public IndexModel(ExamRepository repository)
        {
            _repository = repository;
        }

        [BindProperty(SupportsGet = true)] public string Sort { get; set; } = "Id";
        [BindProperty(SupportsGet = true)] public bool Desc { get; set; }
        [BindProperty(SupportsGet = true, Name = "p")] public int PageNumber { get; set; } = 1;
        [BindProperty(SupportsGet = true, Name = "edit")] public int? EditId { get; set; }

        [BindProperty] public ExamRecord? NewRecord { get; set; }
        [BindProperty] public ExamRecord? Edit { get; set; }

        public List<ExamRecord> PageRows { get; private set; } = new();
        public int TotalRows { get; private set; }
        public int TotalPages { get; private set; }
        public double Average { get; private set; }
        public string? Message { get; private set; }

        public void OnGet()
        {
            Load();
        }

        public IActionResult OnPostInsert()
        {
            if (NewRecord == null || string.IsNullOrWhiteSpace(NewRecord.LastName) ||
                string.IsNullOrWhiteSpace(NewRecord.Subject) || NewRecord.Grade < 2 || NewRecord.Grade > 5)
            {
                ModelState.AddModelError("", "Заполните фамилию, дисциплину и оценку от 2 до 5");
                Load();
                return Page();
            }
            _repository.Insert(NewRecord);
            return RedirectToPage(new { sort = "Id", desc = true, p = 1 });
        }

        public IActionResult OnPostUpdate()
        {
            if (Edit != null && Edit.Grade >= 2 && Edit.Grade <= 5 && !string.IsNullOrWhiteSpace(Edit.LastName))
            {
                _repository.Update(Edit);
            }
            return RedirectToPage(new { sort = Sort, desc = Desc, p = PageNumber });
        }

        public IActionResult OnPostDelete(int id)
        {
            _repository.Delete(id);
            return RedirectToPage(new { sort = Sort, desc = Desc, p = PageNumber });
        }

        private void Load()
        {
            List<ExamRecord> all = _repository.GetAll(Sort, Desc);
            TotalRows = all.Count;
            TotalPages = Math.Max(1, (int)Math.Ceiling(all.Count / (double)PageSize));
            PageNumber = Math.Clamp(PageNumber, 1, TotalPages);
            PageRows = all.Skip((PageNumber - 1) * PageSize).Take(PageSize).ToList();
            Average = all.Count == 0 ? 0 : all.Average(r => r.Grade);
        }
    }
}
