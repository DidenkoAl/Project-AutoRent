using System;
using System.Windows.Input;

namespace CarRentalApp.Helper
{
    /// <summary>
    /// Команда для шаблона MVVM: реализует интерфейс ICommand.
    /// В WPF событие CanExecuteChanged подписывается на CommandManager.RequerySuggested;
    /// в Avalonia такого менеджера нет, поэтому доступность команды обновляется
    /// явным вызовом RaiseCanExecuteChanged().
    /// </summary>
    public class RelayCommand : ICommand
    {
        private Action<object> execute;
        private Func<object, bool> canExecute;

        public event EventHandler CanExecuteChanged;

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public bool CanExecute(object parameter)
        {
            return this.canExecute == null || this.canExecute(parameter);
        }

        public void Execute(object parameter)
        {
            this.execute(parameter);
        }

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
