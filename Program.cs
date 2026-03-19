using System.Net;
using System.Net.Sockets;
using codecrafters_http_server.src;

namespace codecrafters_http_server
{
    class Program
    {
        static void Main(string[] args)
        {
            TcpListener server = new TcpListener(IPAddress.Any, 4221);
            server.Start();
            Console.WriteLine("Server started...");

            while (true)
            {
                Socket client = server.AcceptSocket();
                Console.WriteLine("Client connected...");

                Task.Run(() =>
                {
                    try
                    {
                        using (client)
                        {
                            Handler.Handle(client, args);
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error handling client: {ex.Message}");
                    }
                    finally
                    {
                        client.Close();
                        Console.WriteLine("Client disconnected...");
                    }
                });
            }
        }
    }
}
