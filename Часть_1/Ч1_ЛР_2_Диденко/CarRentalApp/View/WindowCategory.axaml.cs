using Avalonia.Controls;
using CarRentalApp.ViewModel;

namespace CarRentalApp.View
{
    /// <summary>
    /// Логика взаимодействия для WindowCategory.axaml
    /// </summary>
    public partial class WindowCategory : Window
    {
        public WindowCategory()
        {
            InitializeComponent();
            CategoryViewModel vmCategory = new CategoryViewModel();
            dgCategory.ItemsSource = vmCategory.ListCategory;
        }
    }
}
