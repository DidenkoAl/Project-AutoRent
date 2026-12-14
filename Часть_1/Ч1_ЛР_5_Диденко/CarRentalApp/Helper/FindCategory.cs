using CarRentalApp.Model;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Предикат для поиска класса автомобиля по коду (аналог FindRole).
    /// </summary>
    public class FindCategory
    {
        int id;

        public FindCategory(int id)
        {
            this.id = id;
        }

        public bool CategoryPredicate(Category category)
        {
            return category.Id == id;
        }
    }
}
