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

        /// <summary>
        /// Поверхностная копия — используется при редактировании,
        /// чтобы при отмене не изменять исходный объект.
        /// </summary>
        public Category ShallowCopy()
        {
            return (Category)this.MemberwiseClone();
        }
    }
}
