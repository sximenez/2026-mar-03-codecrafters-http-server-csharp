using System.Net;
using System.Net.Sockets;
using System.Text;
using codecrafters_http_server.src;

Server.TestTwo(new Server());

namespace codecrafters_http_server.src
{
    public class Server : IServer
    {
        private readonly Socket _socket;

        public Server(Socket? socket = null)
        {
            _socket = socket ?? StartServer(port: 4221);
        }

        public string ReadRequest()
        {
            byte[] buffer = new byte[1024];
            int bytes = _socket.Receive(buffer);
            return Encoding.UTF8.GetString(buffer, 0, bytes); // TCP ?
        }

        public void WriteResponse(string response)
        {
            _socket.Send(Encoding.UTF8.GetBytes(response));
        }

        internal static Socket StartServer(int port)
        {
            TcpListener server = new TcpListener(IPAddress.Any, port);
            server.Start();
            return server.AcceptSocket();
        }

        internal static byte[] TestOne()
        {
            return Encoding.UTF8.GetBytes("HTTP/1.1 200 OK\r\n\r\n");
        }

        internal static byte[] TestTwo(IServer server)
        {
            string request = server.ReadRequest();
            Console.WriteLine(request);

            string path = request.Split("\r\n")[1].Split('/')[1];

            string response = path == string.Empty
                ? "HTTP/1.1 200 OK\r\n\r\n"
                : "HTTP/1.1 404 Not Found\r\n\r\n";

            return Encoding.UTF8.GetBytes(response);
        }

        private static void StopServer(Socket socket)
        {
            socket.Close();
        }
    }
}