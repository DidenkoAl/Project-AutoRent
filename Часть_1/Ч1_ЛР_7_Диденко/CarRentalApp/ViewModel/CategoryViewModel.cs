using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using CarRentalApp.Data;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.View;
using Microsoft.EntityFrameworkCore;

namespace CarRentalApp.ViewModel
{
    /// <summary>
    /// Модель представления «Классы автомобилей»: данные загружаются и сохраняются
    /// через контекст модели данных CarRentalEntities (Entity Framework Core).
    /// </summary>
    public class CategoryViewModel : INotifyPropertyChanged
    {
        private Category _selectedCategory;

        public Category SelectedCategory
        {
            get { return _selectedCategory; }
            set
            {
                _selectedCategory = value;
                OnPropertyChanged("SelectedCategory");
                EditCategory.RaiseCanExecuteChanged();
                DeleteCategory.RaiseCanExecuteChanged();
            }
        }

        public ObservableCollection<Category> ListCategory { get; set; }

        public CategoryViewModel()
        {
            ListCategory = new ObservableCollection<Category>();
            // загрузка данных по классам автомобилей
            ListCategory = GetCategories();
        }

        /// <summary>
        /// Загрузка классов автомобилей из базы данных LINQ-запросом
        /// </summary>
        private ObservableCollection<Category> GetCategories()
        {
            using (var context = new CarRentalEntities())
            {
                var query = from category in context.Categories
                            orderby category.NameCategory
                            select category;
                if (query.Count() != 0)
                {
                    foreach (var c in query)
                        ListCategory.Add(c);
                }
            }
            return ListCategory;
        }

        private void Reload()
        {
            ListCategory.Clear();
            ListCategory = GetCategories();
        }

        private static void ShowError(string text)
        {
            _ = MessageBox.Show(WindowHelper.GetActiveWindow(), text, "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        #region command AddCategory
        private RelayCommand _addCategory;

        public RelayCommand AddCategory
        {
            get
            {
                return _addCategory ??
                    (_addCategory = new RelayCommand(async obj =>
                    {
                        Category newCategory = new Category();
                        WindowNewCategory wnCategory = new WindowNewCategory
                        {
                            Title = "Новый класс автомобиля",
                            DataContext = newCategory,
                        };
                        if (await wnCategory.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            using (var context = new CarRentalEntities())
                            {
                                try
                                {
                                    // код новой записи формирует база данных (автоинкремент)
                                    context.Categories.Add(newCategory);
                                    context.SaveChanges();
                                    Reload();
                                }
                                catch (Exception ex)
                                {
                                    ShowError("\nОшибка добавления данных!\n" + ex.Message);
                                }
                            }
                        }
                    }, (obj) => true));
            }
        }
        #endregion

        #region command EditCategory
        private RelayCommand _editCategory;

        public RelayCommand EditCategory
        {
            get
            {
                return _editCategory ??
                    (_editCategory = new RelayCommand(async obj =>
                    {
                        Category editCategory = SelectedCategory;
                        Category tempCategory = new Category { Id = editCategory.Id, NameCategory = editCategory.NameCategory };
                        WindowNewCategory wnCategory = new WindowNewCategory
                        {
                            Title = "Редактирование класса автомобиля",
                            DataContext = tempCategory,
                        };
                        if (await wnCategory.ShowDialog<bool>(WindowHelper.GetActiveWindow()))
                        {
                            using (var context = new CarRentalEntities())
                            {
                                Category category = context.Categories.Find(editCategory.Id);
                                if (category != null && category.NameCategory != tempCategory.NameCategory)
                                {
                                    try
                                    {
                                        category.NameCategory = tempCategory.NameCategory.Trim();
                                        context.SaveChanges();
                                        Reload();
                                    }
                                    catch (Exception ex)
                                    {
                                        ShowError("\nОшибка редактирования данных!\n" + ex.Message);
                                    }
                                }
                            }
                        }
                    }, (obj) => SelectedCategory != null && ListCategory.Count > 0));
            }
        }
        #endregion

        #region command DeleteCategory
        private RelayCommand _deleteCategory;

        public RelayCommand DeleteCategory
        {
            get
            {
                return _deleteCategory ??
                    (_deleteCategory = new RelayCommand(async obj =>
                    {
                        Category delCategory = SelectedCategory;
                        MessageBoxResult result = await MessageBox.Show(WindowHelper.GetActiveWindow(),
                            "Удалить данные по классу автомобиля: " + delCategory.NameCategory,
                            "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                        if (result == MessageBoxResult.OK)
                        {
                            using (var context = new CarRentalEntities())
                            {
                                try
                                {
                                    Category category = context.Categories.Find(delCategory.Id);
                                    if (category != null)
                                    {
                                        context.Categories.Remove(category);
                                        context.SaveChanges();
                                    }
                                    Reload();
                                }
                                catch (DbUpdateException)
                                {
                                    ShowError("Нельзя удалить класс «" + delCategory.NameCategory +
                                              "»: к нему привязаны автомобили.");
                                }
                            }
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
