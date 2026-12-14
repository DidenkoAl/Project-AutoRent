using Avalonia.Controls;
using CarRentalApp.ViewModel;

namespace CarRentalApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowCar.axaml
    /// </summary>
    public partial class WindowCar : Window
    {
        public WindowCar()
        {
            InitializeComponent();
            DataContext = new CarViewModel();
        }
    }
}
