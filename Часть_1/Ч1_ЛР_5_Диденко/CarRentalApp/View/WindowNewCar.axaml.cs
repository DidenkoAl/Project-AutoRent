using Avalonia.Controls;
using Avalonia.Interactivity;
using CarRentalApp.Helper;

namespace CarRentalApp.View
{
    /// <summary>
    /// Окно ввода/редактирования данных автомобиля
    /// </summary>
    public partial class WindowNewCar : Window
    {
        public WindowNewCar()
        {
            InitializeComponent();
        }

        private async void BtSave_Click(object sender, RoutedEventArgs e)
        {
            // простая проверка ввода перед сохранением
            if (CbCategory.SelectedItem == null)
            {
                await MessageBox.Show(this, "Выберите класс автомобиля", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(TbBrand.Text) || string.IsNullOrWhiteSpace(TbModel.Text))
            {
                await MessageBox.Show(this, "Укажите марку и модель автомобиля", "Предупреждение",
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
