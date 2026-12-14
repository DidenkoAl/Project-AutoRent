using Avalonia.Controls;
using Avalonia.Interactivity;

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

        // аналог DialogResult = true в WPF: окно закрывается с результатом true
        private void BtSave_Click(object sender, RoutedEventArgs e)
        {
            Close(true);
        }

        private void BtCansel_Click(object sender, RoutedEventArgs e)
        {
            Close(false);
        }
    }
}
