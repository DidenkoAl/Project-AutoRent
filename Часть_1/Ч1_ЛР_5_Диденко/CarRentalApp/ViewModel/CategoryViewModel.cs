using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.View;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления для окна «Классы автомобилей».
    /// Вся логика добавления, редактирования и удаления перенесена сюда из кода окна.
    /// </summary>
    public class CategoryViewModel : INotifyPropertyChanged
    {
        /// <summary>
        /// выбранный в списке класс автомобиля
        /// </summary>
        private Category selectedCategory;

        /// <summary>
        /// выбранный в списке класс автомобиля
        /// </summary>
        public Category SelectedCategory
        {
            get
            {
                return selectedCategory;
            }
            set
            {
                selectedCategory = value;
                OnPropertyChanged("SelectedCategory");
                // в WPF: EditRole.CanExecute(true); здесь — явное обновление доступности кнопок
                EditCategory.RaiseCanExecuteChanged();
                DeleteCategory.RaiseCanExecuteChanged();
            }
        }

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

        #region command AddCategory
        private RelayCommand addCategory;

        /// <summary>
        /// добавление класса автомобиля
        /// </summary>
        public RelayCommand AddCategory
        {
            get
            {
                return addCategory ??
                    (addCategory = new RelayCommand(async obj =>
                    {
                        WindowNewCategory wnCategory = new WindowNewCategory
                        {
                            Title = "Новый класс автомобиля",
                        };
                        // формирование кода нового класса
                        int maxIdCategory = MaxId() + 1;
                        Category category = new Category { Id = maxIdCategory };
                        wnCategory.DataContext = category;
                        if (await wnCategory.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            ListCategory.Add(category);
                            SelectedCategory = category;
                        }
                    }));
            }
        }
        #endregion

        #region command EditCategory
        private RelayCommand editCategory;

        /// <summary>
        /// редактирование класса автомобиля
        /// </summary>
        public RelayCommand EditCategory
        {
            get
            {
                return editCategory ??
                    (editCategory = new RelayCommand(async obj =>
                    {
                        WindowNewCategory wnCategory = new WindowNewCategory
                        {
                            Title = "Редактирование класса автомобиля",
                        };
                        Category category = SelectedCategory;
                        Category tempCategory = category.ShallowCopy();
                        wnCategory.DataContext = tempCategory;
                        if (await wnCategory.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            // сохранение данных в оперативной памяти;
                            // благодаря INotifyPropertyChanged список обновится сам
                            category.NameCategory = tempCategory.NameCategory;
                        }
                    }, (obj) => SelectedCategory != null && ListCategory.Count > 0));
            }
        }
        #endregion

        #region command DeleteCategory
        private RelayCommand deleteCategory;

        /// <summary>
        /// удаление класса автомобиля
        /// </summary>
        public RelayCommand DeleteCategory
        {
            get
            {
                return deleteCategory ??
                    (deleteCategory = new RelayCommand(async obj =>
                    {
                        Category category = SelectedCategory;
                        MessageBoxResult result = await MessageBox.Show(WindowHelper.GetActiveWindow(),
                            "Удалить данные по классу автомобиля: " + category.NameCategory,
                            "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                        if (result == MessageBoxResult.OK)
                        {
                            ListCategory.Remove(category);
                        }
                    }, (obj) => SelectedCategory != null && ListCategory.Count > 0));
            }
        }
        #endregion

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = "")
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
