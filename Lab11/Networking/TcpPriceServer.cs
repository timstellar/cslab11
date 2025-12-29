using Lab11.Data;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Lab11.Networking
{
    public class TcpPriceServer
    {
        private readonly int _port;
        private readonly CancellationTokenSource _cts = new();

        public TcpPriceServer(int port = 5000)
        {
            _port = port;
        }

        public async Task RunAsync()
        {
            DbSeeder.EnsureSeeded();

            var listener = new TcpListener(IPAddress.Loopback, _port);
            listener.Start();
            Console.WriteLine($"TCP Price Server listening on port {_port}...");

            try
            {
                while (!_cts.IsCancellationRequested)
                {
                    var client = await listener.AcceptTcpClientAsync(_cts.Token);
                    _ = HandleClientAsync(client);
                }
            }
            catch (OperationCanceledException)
            {
                // shutting down
            }
            finally
            {
                listener.Stop();
            }
        }

        public void Stop() => _cts.Cancel();

        private async Task HandleClientAsync(TcpClient client)
        {
            using (client)
            {
                try
                {
                    var stream = client.GetStream();
                    var buffer = new byte[1024];
                    int read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length));
                    if (read <= 0) return;

                    var ticker = Encoding.UTF8.GetString(buffer, 0, read).Trim();
                    Console.WriteLine($"Received ticker: '{ticker}'");

                    string response;
                    using var db = new PricesContext();
                    var last = db.StockPrices
                        .Where(s => s.Ticker == ticker)
                        .OrderByDescending(s => s.Timestamp)
                        .FirstOrDefault();

                    response = last != null ? last.Price.ToString("F2") : "NOT FOUND";

                    var respBytes = Encoding.UTF8.GetBytes(response);
                    await stream.WriteAsync(respBytes);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error handling client: {ex.Message}");
                }
            }
        }
    }
}
