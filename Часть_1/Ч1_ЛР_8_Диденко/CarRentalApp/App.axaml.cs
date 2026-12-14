using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using CarRentalApp.Data;

namespace CarRentalApp
{
    public partial class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            // создание базы данных по модели (Code First), если её ещё нет
            using (var context = new CarRentalEntities())
            {
                context.Database.EnsureCreated();
            }

            // главное окно приложения (аналог StartupUri="MainWindow.xaml")
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                desktop.MainWindow = new MainWindow();
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}
