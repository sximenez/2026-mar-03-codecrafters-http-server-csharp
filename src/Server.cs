using System.Net;
using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src
{
    public class Server : IServer
    {
        public readonly TcpListener _listener;
        private readonly string _ok = $"HTTP/1.1 200 OK";
        private readonly string _badRequest = $"HTTP/1.1 404 Not Found";

        public Server(int port = 4221)
        {
            _listener = new TcpListener(IPAddress.Any, port);
        }

        public void Run(Func<string, string> handler)
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                using Socket client = _listener.AcceptSocket();

                string request = ReadRequest(client);
                string response = handler(request);
                byte[] encodedResponse = EncodeResponse(response);

                WriteResponse(client, encodedResponse);
                Console.WriteLine("Response sent...");
            }
        }

        public string ReadRequest(Socket socket)
        {
            byte[] buffer = new byte[1024];
            int bytes = socket.Receive(buffer);
            return Encoding.UTF8.GetString(buffer, 0, bytes);
        }

        public void WriteResponse(Socket socket, byte[] response)
        {
            socket.Send(response);
        }

        internal string ChallengeOne_RespondWith200()
        {
            return _ok;
        }

        internal string ChallengeTwo_ExtractUrlPath(string request)
        {
            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string[] target = lines[0].Split(' ');

            string response = target[1] == "/"
                ? _ok
                : _badRequest;

            return response;
        }

        internal string ChallengeThree_RespondWithBody(string request)
        {
            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string[] target = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string path = target[1];
            if (!path.StartsWith("/echo"))
            {
                return $"{_badRequest}\r\n";
            }

            string subPath = path.Split("/")[2];
            string contentType = $"Content-Type: text/plain";
            string contentLength = $"Content-Length: {subPath.Length}";

            return $"{_ok}\r\n{contentType}\r\n{contentLength}\r\n\r\n{subPath}";
        }

        private byte[] EncodeResponse(string response)
        {
            return Encoding.UTF8.GetBytes(response);
        }
    }
}