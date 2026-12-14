using Avalonia.Controls;
using CarRentalApp.ViewModel;

namespace CarRentalApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowCategory.axaml.
    /// После перехода на MVVM в коде окна только инициализация и контекст данных.
    /// </summary>
    public partial class WindowCategory : Window
    {
        public WindowCategory()
        {
            InitializeComponent();
            DataContext = new CategoryViewModel();
        }
    }
}
