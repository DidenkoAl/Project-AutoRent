using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using CarRentalApp.Helper;
using Newtonsoft.Json;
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
        /// место хранения json-данных по классам автомобилей
        /// </summary>
        readonly string path = DataPath.Get("CategoryData.json");

        /// <summary>
        /// сообщение об ошибке при чтении или записи файла
        /// </summary>
        public string Error { get; set; }

        string _jsonCategories = String.Empty;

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
            ListCategory = LoadCategory();
        }

        /// <summary>
        /// Загрузка данных из json-файла (десериализация)
        /// </summary>
        public ObservableCollection<Category> LoadCategory()
        {
            try
            {
                _jsonCategories = File.ReadAllText(path);
            }
            catch (IOException e)
            {
                Error = "Ошибка чтения json файла\n" + e.Message;
                return new ObservableCollection<Category>();
            }
            if (_jsonCategories != null)
            {
                ListCategory = JsonConvert.DeserializeObject<ObservableCollection<Category>>(_jsonCategories)
                               ?? new ObservableCollection<Category>();
                return ListCategory;
            }
            return null;
        }

        /// <summary>
        /// Сохранение изменённых данных в json-файле (сериализация)
        /// </summary>
        private void SaveChanges(ObservableCollection<Category> listCategory)
        {
            var jsonCategory = JsonConvert.SerializeObject(listCategory, Formatting.Indented);
            try
            {
                using (StreamWriter writer = File.CreateText(path))
                {
                    writer.Write(jsonCategory);
                }
            }
            catch (IOException e)
            {
                Error = "Ошибка записи json файла\n" + e.Message;
            }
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
                            SaveChanges(ListCategory);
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
                            SaveChanges(ListCategory);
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
                            SaveChanges(ListCategory);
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
