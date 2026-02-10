using System.Net;
using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src
{
    public class Server : IServer
    {
        public readonly TcpListener _listener;
        private readonly string _ok = $"HTTP/1.1 200 OK{Environment.NewLine}";
        private readonly string _badRequest = $"HTTP/1.1 404 Not Found{Environment.NewLine}";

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
            string[] target = lines[0].Split(' ');
            string path = target[1];
            string subPath = path.Split("/")[2];

            string contentType = $"Content-Type: text/plain{Environment.NewLine}";
            string contentLength = $"Content-Length: {subPath.Length}{Environment.NewLine}{Environment.NewLine}";

            return $"{_ok}{contentType}{contentLength}{subPath}";
        }

        private byte[] EncodeResponse(string response)
        {
            return Encoding.UTF8.GetBytes(response);
        }
    }
}