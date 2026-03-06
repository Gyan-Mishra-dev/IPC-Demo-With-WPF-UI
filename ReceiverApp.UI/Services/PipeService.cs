using System.IO;
using System.IO.Pipes;
using System.Threading.Tasks;

namespace ReceiverApp.UI.Services
{
    public class PipeService
    {
        public async Task StartListening(System.Action<string> onMessageReceived)
        {
            while (true)
            {
                using var pipeServer =
                    new NamedPipeServerStream("testpipe", PipeDirection.In);

                await pipeServer.WaitForConnectionAsync();

                using var reader = new StreamReader(pipeServer);

                string message = await reader.ReadLineAsync();

                if (!string.IsNullOrEmpty(message))
                {
                    onMessageReceived(message);
                }
            }
        }
    }
}