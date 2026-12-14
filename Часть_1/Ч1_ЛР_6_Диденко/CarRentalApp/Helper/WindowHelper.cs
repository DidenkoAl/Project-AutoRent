using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Модели представления открывают диалоговые окна, а в Avalonia диалогу нужен владелец.
    /// Метод возвращает активное окно приложения.
    /// </summary>
    public static class WindowHelper
    {
        public static Window GetActiveWindow()
        {
            if (Application.Current?.ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                return desktop.Windows.FirstOrDefault(w => w.IsActive) ?? desktop.MainWindow;
            }
            return null;
        }
    }
}
