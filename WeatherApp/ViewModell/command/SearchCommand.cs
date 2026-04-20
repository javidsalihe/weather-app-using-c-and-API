using System.Windows.Input;

namespace WeatherApp.ViewModell.command
{
    public class SearchCommand : ICommand
    {
        public WeatherVM VM { get; set; }

        public SearchCommand(WeatherVM vm)
        {
            VM = vm;
        }

        public event EventHandler? CanExecuteChanged;

        public bool CanExecute(object? parameter)
        {

            string query = parameter as string;
            if (string.IsNullOrWhiteSpace(query))
                return false;
            return true;
        }

        public void Execute(object? parameter)
        {
                VM.MakeQuery();
        }
    }
}
