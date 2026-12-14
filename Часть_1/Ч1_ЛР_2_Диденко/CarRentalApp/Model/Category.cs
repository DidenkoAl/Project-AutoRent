namespace CarRentalApp.Model
{
    /// <summary>
    /// Класс (категория) автомобиля: эконом, комфорт, бизнес... (аналог класса Role).
    /// </summary>
    public class Category
    {
        public int Id { get; set; }                 // код класса
        public string NameCategory { get; set; }    // наименование класса

        public Category() { }

        public Category(int id, string nameCategory)
        {
            this.Id = id;
            this.NameCategory = nameCategory;
        }
    }
}
