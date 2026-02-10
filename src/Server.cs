using System.Net;
using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src
{
    public class Server : IServer
    {
        public readonly TcpListener _listener;

        public Server(int port = 4221)
        {
            _listener = new TcpListener(IPAddress.Any, port);
        }

        static void Main()
        {
            Server server = new Server();
            server.Run();
        }

        public void Run()
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                using Socket client = _listener.AcceptSocket();

                string request = ReadRequest(client);
                byte[] response = TestTwo(request);

                WriteResponse(client, response);
                Console.WriteLine("Response sent...");
            }
        }

        public string ReadRequest(Socket socket)
        {
            byte[] buffer = new byte[1024];
            int bytes = socket.Receive(buffer);
            return Encoding.UTF8.GetString(buffer, 0, bytes); // TCP ?
        }

        public void WriteResponse(Socket socket, byte[] response)
        {
            socket.Send(response);
        }

        internal static byte[] TestOne()
        {
            return Encoding.UTF8.GetBytes("HTTP/1.1 200 OK\r\n\r\n");
        }

        internal static byte[] TestTwo(string request)
        {
            byte[] ok = Encoding.UTF8.GetBytes("HTTP/1.1 200 OK\r\n\r\n");
            byte[] badRequest = Encoding.UTF8.GetBytes("HTTP/1.1 404 Not Found\r\n\r\n");

            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string[] target = lines[0].Split(' ');
            string path = target[1];

            byte[] response = path == "/"
                ? ok
                : badRequest;

            return response;
        }
    }
}