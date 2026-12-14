using System.Collections.ObjectModel;
using CarRentalApp.Model;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления: коллекция классов автомобилей.
    /// </summary>
    public class CategoryViewModel
    {
        public ObservableCollection<Category> ListCategory { get; set; } = new ObservableCollection<Category>();

        public CategoryViewModel()
        {
            this.ListCategory.Add(new Category { Id = 1, NameCategory = "Эконом" });
            this.ListCategory.Add(new Category { Id = 2, NameCategory = "Комфорт" });
            this.ListCategory.Add(new Category { Id = 3, NameCategory = "Бизнес" });
            this.ListCategory.Add(new Category { Id = 4, NameCategory = "Кроссовер" });
        }

        /// <summary>
        /// Нахождение максимального Id
        /// </summary>
        public int MaxId()
        {
            int max = 0;
            foreach (var r in this.ListCategory)
            {
                if (max < r.Id)
                {
                    max = r.Id;
                }
            }
            return max;
        }
    }
}
