using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;
using System.Windows;

namespace SenderApp.UI
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Send_Click(object sender, RoutedEventArgs e)
        {
            await SendMessageAsync(MessageBox.Text);
            MessageBox.Text = "";
        }

        private async Task SendMessageAsync(string message)
        {
            await Task.Run(() =>
            {
                using var pipeClient =
                    new NamedPipeClientStream(".", "testpipe", PipeDirection.Out);

                pipeClient.Connect();

                using var writer = new StreamWriter(pipeClient);
                writer.AutoFlush = true;

                writer.WriteLine(message);
            });
        }
    }
}