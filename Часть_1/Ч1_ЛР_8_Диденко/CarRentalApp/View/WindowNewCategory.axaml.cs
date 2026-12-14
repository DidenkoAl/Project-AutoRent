using Avalonia.Controls;
using Avalonia.Interactivity;
using CarRentalApp.Helper;

namespace CarRentalApp.View
{
    /// <summary>
    /// Окно ввода/редактирования класса автомобиля
    /// </summary>
    public partial class WindowNewCategory : Window
    {
        public WindowNewCategory()
        {
            InitializeComponent();
        }

        private async void BtSave_Click(object sender, RoutedEventArgs e)
        {
            // наименование класса обязательно (в базе данных поле NOT NULL)
            if (string.IsNullOrWhiteSpace(TbCategory.Text))
            {
                await MessageBox.Show(this, "Введите наименование класса", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            Close(true);
        }

        private void BtCansel_Click(object sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}
