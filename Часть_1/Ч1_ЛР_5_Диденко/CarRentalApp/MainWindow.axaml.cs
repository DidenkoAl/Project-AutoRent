using Avalonia.Controls;
using Avalonia.Interactivity;
using CarRentalApp.View;

namespace CarRentalApp
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.axaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public static int IdCategory { get; set; }
        public static int IdCar { get; set; }

        public MainWindow()
        {
            InitializeComponent();
        }

        private void Car_OnClick(object sender, RoutedEventArgs e)
        {
            WindowCar wCar = new WindowCar();
            wCar.Show();
        }

        private void Category_OnClick(object sender, RoutedEventArgs e)
        {
            WindowCategory wCategory = new WindowCategory();
            wCategory.Show();
        }
    }
}
