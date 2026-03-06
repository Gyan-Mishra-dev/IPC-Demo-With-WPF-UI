using System.ComponentModel;
using ReceiverApp.UI.Services;

namespace ReceiverApp.UI.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private string message = "Waiting for message...";

        public string Message
        {
            get => message;
            set
            {
                message = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Message)));
            }
        }

        public MainViewModel()
        {
            StartListening();
        }

        private async void StartListening()
        {
            PipeService service = new PipeService();

            await service.StartListening((msg) =>
            {
                Message = msg;
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}