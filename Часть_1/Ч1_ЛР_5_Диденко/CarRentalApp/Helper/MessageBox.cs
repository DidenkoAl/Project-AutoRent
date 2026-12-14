using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Media;

namespace CarRentalApp.Helper
{
    public enum MessageBoxButton { OK, OKCancel }

    public enum MessageBoxImage { None, Information, Warning }

    public enum MessageBoxResult { OK, Cancel }

    /// <summary>
    /// В Avalonia нет стандартного MessageBox, как в WPF, поэтому окно сообщения
    /// создаётся программно. Вызов похож на WPF: MessageBox.Show(текст, заголовок, кнопки, значок),
    /// но выполняется асинхронно (await) и требует окно-владелец.
    /// </summary>
    public static class MessageBox
    {
        public static async Task<MessageBoxResult> Show(Window owner, string text, string caption,
            MessageBoxButton buttons = MessageBoxButton.OK, MessageBoxImage image = MessageBoxImage.None)
        {
            var window = new Window
            {
                Title = caption,
                Width = 400,
                SizeToContent = SizeToContent.Height,
                CanResize = false,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            var ok = new Button { Content = "OK", IsDefault = true, MinWidth = 90 };
            ok.Click += (s, e) => window.Close(MessageBoxResult.OK);
            var cancel = new Button { Content = "Отмена", IsCancel = true, MinWidth = 90 };
            cancel.Click += (s, e) => window.Close(MessageBoxResult.Cancel);

            var buttonsPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right,
                Spacing = 8
            };
            buttonsPanel.Children.Add(ok);
            if (buttons == MessageBoxButton.OKCancel)
            {
                buttonsPanel.Children.Add(cancel);
            }

            var icon = new TextBlock
            {
                Text = image == MessageBoxImage.Warning ? "⚠" : image == MessageBoxImage.Information ? "ℹ" : "",
                FontSize = 28,
                Foreground = image == MessageBoxImage.Warning ? Brushes.DarkOrange : Brushes.SteelBlue,
                Margin = new Thickness(0, 0, 12, 0),
                VerticalAlignment = VerticalAlignment.Top
            };
            var message = new TextBlock { Text = text, TextWrapping = TextWrapping.Wrap, MaxWidth = 300 };

            var body = new StackPanel { Orientation = Orientation.Horizontal };
            body.Children.Add(icon);
            body.Children.Add(message);

            var root = new StackPanel { Margin = new Thickness(18), Spacing = 18 };
            root.Children.Add(body);
            root.Children.Add(buttonsPanel);
            window.Content = root;

            // если окно закрыто крестиком, результат — Cancel
            MessageBoxResult? result = await window.ShowDialog<MessageBoxResult?>(owner);
            return result ?? MessageBoxResult.Cancel;
        }
    }
}
