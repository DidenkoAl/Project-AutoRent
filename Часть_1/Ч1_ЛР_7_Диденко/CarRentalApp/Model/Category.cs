using System.Collections.Generic;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Класс автомобиля — сущность модели данных (таблица Categories).
    /// </summary>
    public class Category
    {
        public int Id { get; set; }
        public string NameCategory { get; set; }

        public Category()
        {
            this.Cars = new HashSet<Car>();
        }

        /// <summary>
        /// навигационное свойство: автомобили этого класса (связь «один ко многим»)
        /// </summary>
        public virtual ICollection<Car> Cars { get; set; }
    }
}
