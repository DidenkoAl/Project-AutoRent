using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace CarRentalApp.Model
{
    /// <summary>
    /// Класс автомобиля. Реализует INotifyPropertyChanged, чтобы представление
    /// автоматически обновлялось при изменении свойств.
    /// </summary>
    public class Category : INotifyPropertyChanged
    {
        /// <summary>
        /// код класса
        /// </summary>
        public int Id { get; set; }

        private string nameCategory;

        /// <summary>
        /// наименование класса
        /// </summary>
        public string NameCategory
        {
            get { return nameCategory; }
            set
            {
                nameCategory = value;
                OnPropertyChanged("NameCategory");
            }
        }

        public Category() { }

        public Category(int id, string nameCategory)
        {
            this.Id = id;
            this.NameCategory = nameCategory;
        }

        /// <summary>
        /// Метод поверхностного копирования
        /// </summary>
        public Category ShallowCopy()
        {
            return (Category)this.MemberwiseClone();
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
