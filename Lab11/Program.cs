using Lab11.Networking;
using Lab11.WebApi;
using Lab11.Data;

await MainAsync();

static async Task MainAsync()
{
    var cmdArgs = Environment.GetCommandLineArgs();
    if (cmdArgs.Length > 1)
    {
        var cmd = cmdArgs[1].ToLowerInvariant();
        switch (cmd)
        {
            case "demo-webapi":
                {
                    // Start web API host, run client demo, then stop
                    var webHost = new WebApiHost();
                    using var cts = new CancellationTokenSource();
                    var hostTask = webHost.RunAsync(cts.Token);
                    // Give server a moment to start
                    await Task.Delay(500);
                    await WebApiClient.RunDemoAsync("http://localhost:5100");
                    cts.Cancel();
                    await hostTask;
                    return;
                }

            case "demo-tcp":
                {
                    // Start TCP server, run a small client demo, then stop
                    var tcpServer = new TcpPriceServer();
                    var serverTask = tcpServer.RunAsync();
                    // Ensure DB seeded and server started
                    DbSeeder.EnsureSeeded();
                    await Task.Delay(300);

                    // simple client: query a few tickers
                    using (var client = new System.Net.Sockets.TcpClient())
                    {
                        try
                        {
                            await client.ConnectAsync("127.0.0.1", 5000);
                            var stream = client.GetStream();
                            var ticker = "MSFT";
                            var bytes = System.Text.Encoding.UTF8.GetBytes(ticker);
                            await stream.WriteAsync(bytes);
                            var buffer = new byte[1024];
                            int read = await stream.ReadAsync(buffer.AsMemory(0, buffer.Length));
                            var resp = System.Text.Encoding.UTF8.GetString(buffer, 0, read);
                            Console.WriteLine($"TCP demo - sent '{ticker}', received: {resp}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"TCP demo error: {ex.Message}");
                        }
                    }

                    tcpServer.Stop();
                    await serverTask;
                    return;
                }

            default:
                Console.WriteLine($"Unknown command '{cmd}'. Falling back to interactive mode.");
                break;
        }
    }

    while (true)
    {
        Console.WriteLine();
        Console.WriteLine("Lab11 - TCP & WebAPI demos");
        Console.WriteLine("1) Run TCP Price Server (blocks, press Enter to stop)");
        Console.WriteLine("2) Run TCP Price Client (interactive)");
        Console.WriteLine("3) Run Web API Server (blocks, press Enter to stop)");
        Console.WriteLine("4) Run Web API Client Demo");
        Console.WriteLine("5) Exit");
        Console.Write("Choice: ");
        var choice = Console.ReadLine();

        switch (choice)
        {
            case "1":
                var tcpServer = new TcpPriceServer();
                var serverTask = tcpServer.RunAsync();
                Console.WriteLine("Press Enter to stop the TCP server...");
                Console.ReadLine();
                tcpServer.Stop();
                await serverTask;
                break;
            case "2":
                await TcpPriceClient.RunInteractiveAsync();
                break;
            case "3":
                {
                    var webHost = new WebApiHost();
                    using var cts = new CancellationTokenSource();
                    var hostTask = webHost.RunAsync(cts.Token);
                    Console.WriteLine("Press Enter to stop the Web API server...");
                    Console.ReadLine();
                    cts.Cancel();
                    await hostTask;
                }
                break;
            case "4":
                await WebApiClient.RunDemoAsync();
                break;
            case "5":
                return;
            default:
                Console.WriteLine("Unknown choice");
                break;
        }
    }
}
