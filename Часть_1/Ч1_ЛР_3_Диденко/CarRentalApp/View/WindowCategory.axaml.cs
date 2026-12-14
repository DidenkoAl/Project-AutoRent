using Avalonia.Controls;
using Avalonia.Interactivity;
using CarRentalApp.Helper;
using CarRentalApp.Model;
using CarRentalApp.ViewModel;

namespace CarRentalApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowCategory.axaml
    /// </summary>
    public partial class WindowCategory : Window
    {
        private CategoryViewModel vmCategory;

        public WindowCategory()
        {
            InitializeComponent();
            vmCategory = new CategoryViewModel();
            dgCategory.ItemsSource = vmCategory.ListCategory;
        }

        /// <summary>
        /// Добавление нового класса автомобиля
        /// </summary>
        private async void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            WindowNewCategory wnCategory = new WindowNewCategory
            {
                Title = "Новый класс автомобиля"
            };
            // формирование кода нового класса: максимальный код + 1
            int maxIdCategory = vmCategory.MaxId() + 1;
            Category category = new Category
            {
                Id = maxIdCategory
            };
            wnCategory.DataContext = category;
            // ShowDialog в Avalonia асинхронный и принимает окно-владелец (Owner = this в WPF)
            if (await wnCategory.ShowDialog<bool>(this))
            {
                vmCategory.ListCategory.Add(category);
            }
        }

        /// <summary>
        /// Редактирование выбранного класса автомобиля
        /// </summary>
        private async void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            WindowNewCategory wnCategory = new WindowNewCategory
            {
                Title = "Редактирование класса автомобиля"
            };
            Category category = dgCategory.SelectedItem as Category;
            if (category != null)
            {
                Category tempCategory = category.ShallowCopy();
                wnCategory.DataContext = tempCategory;
                if (await wnCategory.ShowDialog<bool>(this))
                {
                    // сохранение данных и обновление привязки списка
                    category.NameCategory = tempCategory.NameCategory;
                    dgCategory.ItemsSource = null;
                    dgCategory.ItemsSource = vmCategory.ListCategory;
                }
            }
            else
            {
                await MessageBox.Show(this, "Необходимо выбрать класс автомобиля для редактирования",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        /// <summary>
        /// Удаление выбранного класса автомобиля
        /// </summary>
        private async void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            Category category = (Category)dgCategory.SelectedItem;
            if (category != null)
            {
                MessageBoxResult result = await MessageBox.Show(this,
                    "Удалить данные по классу автомобиля: " + category.NameCategory,
                    "Предупреждение", MessageBoxButton.OKCancel, MessageBoxImage.Warning);
                if (result == MessageBoxResult.OK)
                {
                    vmCategory.ListCategory.Remove(category);
                }
            }
            else
            {
                await MessageBox.Show(this, "Необходимо выбрать класс автомобиля для удаления",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}
