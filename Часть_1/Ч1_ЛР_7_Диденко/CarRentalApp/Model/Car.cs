using System;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Автомобиль — сущность модели данных (таблица Cars).
    /// </summary>
    public class Car
    {
        public int Id { get; set; }                 // код
        public int CategoryId { get; set; }         // код класса (внешний ключ)
        public string Brand { get; set; }           // марка
        public string ModelName { get; set; }       // модель
        public DateTime ReleaseDate { get; set; }   // дата выпуска
        public decimal PricePerDay { get; set; }    // цена аренды за сутки

        /// <summary>
        /// навигационное свойство для связи с классом Category
        /// </summary>
        public virtual Category Category { get; set; }

        /// <summary>
        /// Копия для редактирования без изменения исходного объекта
        /// </summary>
        public Car ShallowCopy()
        {
            return (Car)this.MemberwiseClone();
        }
    }
}
