using System.Net.Sockets;
using System.Text;

namespace Lab11.Networking
{
    public static class TcpPriceClient
    {
        public static async Task RunInteractiveAsync(int port = 5000)
        {
            Console.WriteLine($"TCP Price Client. Will connect to 127.0.0.1:{port}");
            while (true)
            {
                Console.Write("Enter ticker (or empty to exit): ");
                var ticker = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(ticker)) break;

                try
                {
                    using var client = new TcpClient();
                    await client.ConnectAsync("127.0.0.1", port);
                    var stream = client.GetStream();
                    var bytes = Encoding.UTF8.GetBytes(ticker);
                    await stream.WriteAsync(bytes);

                    var buffer = new byte[1024];
                    int read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length));
                    var resp = Encoding.UTF8.GetString(buffer, 0, read);
                    Console.WriteLine($"Server response: {resp}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}

