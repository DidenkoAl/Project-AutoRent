using System;
using Avalonia;

namespace CarRentalApp
{
    internal class Program
    {
        // Точка входа: запуск приложения Avalonia (в WPF это делает App.xaml/StartupUri)
        [STAThread]
        public static void Main(string[] args) =>
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);

        public static AppBuilder BuildAvaloniaApp() =>
            AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .WithInterFont()
                .LogToTrace();
    }
}
