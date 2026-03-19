using System.IO.Compression;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Xunit.Internal;

namespace codecrafters_http_server.src
{
    public class Server
    {
        public readonly TcpListener _listener;
        private readonly string _ok = $"HTTP/1.1 200 OK";
        private readonly string _created = "HTTP/1.1 201 Created";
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

        public void RunConcurrent(Func<string, string> handler)
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                Socket client = _listener.AcceptSocket();
                Task.Run(() =>
                {
                    using (client)
                    {
                        string request = ReadRequest(client);
                        string response = handler(request);
                        byte[] encodedResponse = EncodeResponse(response);

                        WriteResponse(client, encodedResponse);
                        Console.WriteLine("Response sent...");
                    }
                });
            }
        }

        public void RunConcurrent(Func<(string, string[]), string> handler, string[] args)
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                Socket client = _listener.AcceptSocket();
                Task.Run(() =>
                {
                    using (client)
                    {
                        string request = ReadRequest(client);

                        string response = handler((request, args));
                        byte[] encodedResponse = EncodeResponse(response);

                        WriteResponse(client, encodedResponse);
                        Console.WriteLine("Response sent...");
                    }
                });
            }
        }

        public void RunConcurrent(Func<(string, string[]), byte[]> handler, string[] args)
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                Socket client = _listener.AcceptSocket();
                Task.Run(() =>
                {
                    using (client)
                    {
                        string request = ReadRequest(client);
                        byte[] response = handler((request, args));

                        WriteResponse(client, response);
                        Console.WriteLine("Response sent...");
                    }
                });
            }
        }

        public void RunConcurrent(Func<(Request, string[]), byte[]> handler, string[] args)
        {
            _listener.Start();
            Console.WriteLine("Server is running...");

            while (true)
            {
                Socket client = _listener.AcceptSocket();
                Task.Run(() =>
                {
                    using (client)
                    {
                        Console.WriteLine("Client connected...");

                        Request[] requests = ReadRequests(client).ToArray();
                        foreach (var req in requests)
                        {
                            Console.WriteLine(req.Headers);
                        }

                        for (int i = 0; i < requests.Length; i++)
                        {
                            byte[] response = handler((requests[i], args));
                            Console.WriteLine(Encoding.UTF8.GetString(response));

                            bool shouldClose = requests[i].Headers.TryGetValue("Connection", out string? connectionValue) && connectionValue.Equals("close", StringComparison.OrdinalIgnoreCase);

                            if (shouldClose)
                            {
                                break;
                            }

                            WriteResponse(client, response);
                            Console.WriteLine("Response sent...");
                        }
                    }
                });
            }
        }

        internal static string ReadRequest(Socket socket)
        {
            byte[] buffer = new byte[1024];
            int bytes = socket.Receive(buffer);
            return Encoding.UTF8.GetString(buffer, 0, bytes);
        }

        private static IEnumerable<Request> ReadRequests(Socket client)
        {
            List<byte> buffer = new List<byte>();
            byte[] tempBuffer = new byte[1024];

            while (true)
            {
                Console.WriteLine("Processing request...");

                int bytes;
                try
                {
                    bytes = client.Receive(tempBuffer);
                }
                catch (SocketException)
                {
                    yield break;
                }

                if (bytes <= 0)
                {
                    yield break;
                }

                for (int i = 0; i < bytes; i++)
                {
                    buffer.Add(tempBuffer[i]);

                    // Check for end of headers
                    if (buffer.Count >= 4 &&
                        buffer[^4] == (byte)'\r' &&
                        buffer[^3] == (byte)'\n' &&
                        buffer[^2] == (byte)'\r' &&
                        buffer[^1] == (byte)'\n')
                    {
                        string requestStr = Encoding.UTF8.GetString(buffer.ToArray());
                        Console.WriteLine(requestStr);

                        yield return Request.Parse(requestStr);
                        buffer.Clear();
                    }
                }
            }
        }

        internal static void WriteResponse(Socket socket, byte[] response)
        {
            socket.Send(response);
        }

        internal static byte[] EncodeResponse(string response)
        {
            return Encoding.UTF8.GetBytes(response);
        }

        internal string ChallengeOne_RespondWith200()
        {
            return $"{_ok}\r\n\r\n";
        }

        internal string ChallengeTwo_ExtractUrlPath(string request)
        {
            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string[] target = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string response = target[1] == "/"
                ? $"{_ok}\r\n\r\n"
                : $"{_badRequest}\r\n\r\n";

            return response;
        }

        internal string ChallengeThree_RespondWithBody(string request)
        {
            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string[] target = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

            string[] path = target[1].Split("/", StringSplitOptions.RemoveEmptyEntries);
            if (path.Length == 0)
            {
                return $"{_ok}\r\n\r\n";
            }
            else if (path.Contains("echo"))
            {
                return $"{_ok}\r\nContent-Type: text/plain\r\nContent-Length: {path[1].Length}\r\n\r\n{path[1]}";
            }
            else
            {
                return $"{_badRequest}\r\nContent-Length: 0\r\n\r\n";
            }
        }

        internal byte[] ChallengeFour_ReadHeader(string request)
        {
            Console.WriteLine(request);

            string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string path = lines[0].Split(" ", StringSplitOptions.RemoveEmptyEntries)[1];

            return path switch
            {
                "/" => BuildOkResponse(),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(lines),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeFive_ConcurrentConnections(string request)
        {
            return ChallengeFour_ReadHeader(request);
        }

        internal byte[] ChallengeSix_ReturnFile((string request, string[] args) data)
        {
            string dir = string.Empty;
            for (int i = 0; i < data.args.Length - 1; i++)
            {
                if (data.args[i] == "--directory")
                {
                    dir = data.args[i + 1];
                    break;
                }
            }

            string[] lines = data.request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
            string path = lines[0].Split(" ", StringSplitOptions.RemoveEmptyEntries)[1];

            return path switch
            {
                "/" => BuildOkResponse(),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(lines),
                { } x when x.StartsWith("/files/") => BuildFileResponse(path.Substring(7), dir),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeSeven_ReadBody((string request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = string.Empty;
            for (int i = 0; i < data.args.Length - 1; i++)
            {
                if (data.args[i] == "--directory")
                {
                    dir = data.args[i + 1];
                    break;
                }
            }

            Request request = Request.Parse(data.request);

            return request.Path switch
            {
                "/" => BuildOkResponse(),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(request.Lines),
                { } x when request.HttpVerb == "GET" && x.StartsWith("/files/") => BuildFileResponse(request.Path.Substring(7), dir),
                { } x when request.HttpVerb == "POST" && x.StartsWith("/files/") => BuildBodyResponse(request.Path.Substring(7), dir, request.BodyText),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeEight_CompressionHeaders((string request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = string.Empty;
            for (int i = 0; i < data.args.Length - 1; i++)
            {
                if (data.args[i] == "--directory")
                {
                    dir = data.args[i + 1];
                    break;
                }
            }

            Request request = Request.Parse(data.request);

            return request.Path switch
            {
                "/" => BuildOkResponse(),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(request.Lines),
                { } x when request.HttpVerb == "GET" && x.StartsWith("/files/") => BuildFileResponse(request.Path.Substring(7), dir),
                { } x when request.HttpVerb == "POST" && x.StartsWith("/files/") => BuildBodyResponse(request.Path.Substring(7), dir, request.BodyText),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeNine_MultipleCompression((string request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = string.Empty;
            for (int i = 0; i < data.args.Length - 1; i++)
            {
                if (data.args[i] == "--directory")
                {
                    dir = data.args[i + 1];
                    break;
                }
            }

            Request request = Request.Parse(data.request);

            return request.Path switch
            {
                "/" => BuildOkResponse(),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(request.Lines),
                { } x when request.HttpVerb == "GET" && x.StartsWith("/files/") => BuildFileResponse(request.Path.Substring(7), dir),
                { } x when request.HttpVerb == "POST" && x.StartsWith("/files/") => BuildBodyResponse(request.Path.Substring(7), dir, request.BodyText),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeTen_GZipCompression((string request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = string.Empty;
            for (int i = 0; i < data.args.Length - 1; i++)
            {
                if (data.args[i] == "--directory")
                {
                    dir = data.args[i + 1];
                    break;
                }
            }

            Request request = Request.Parse(data.request);

            return request.Path switch
            {
                "/" => EncodeResponse($"{_ok}\r\n\r\n"),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(request.Lines),
                { } x when request.HttpVerb == "GET" && x.StartsWith("/files/") => BuildFileResponse(request.Path.Substring(7), dir),
                { } x when request.HttpVerb == "POST" && x.StartsWith("/files/") => BuildBodyResponse(request.Path.Substring(7), dir, request.BodyText),
                _ => BuildNotFoundResponse()
            };
        }

        internal byte[] ChallengeEleven_PersistentConnections((Request request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = ExtractArgument(data.args, "--directory");

            return data.request.Path switch
            {
                "/" => EncodeResponse($"{_ok}\r\n\r\n"),
                { } x when x.StartsWith("/echo/") => BuildEchoResponse(data.request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => BuildUserAgentResponse(data.request.Lines),
                { } x when data.request.HttpVerb == "GET" && x.StartsWith("/files/") => BuildFileResponse(data.request.Path.Substring(7), dir),
                { } x when data.request.HttpVerb == "POST" && x.StartsWith("/files/") => BuildBodyResponse(data.request.Path.Substring(7), dir, data.request.BodyText),
                _ => BuildNotFoundResponse()
            };
        }

        public class Request
        {
            public Dictionary<string, string> Headers { get; private set; } = new Dictionary<string, string>();
            public string HttpVerb { get; private set; } = string.Empty;
            public string[] Lines { get; private set; } = Array.Empty<string>();
            public string Path { get; private set; } = string.Empty;
            public string BodyText { get; private set; } = string.Empty;
            public string[] Compression { get; private set; } = Array.Empty<string>();

            public static Request Parse(string request)
            {
                string[] lines = request.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                string[] firstLineParts = lines[0].Split(' ', StringSplitOptions.RemoveEmptyEntries);

                return new Request
                {
                    Headers = ParseHeaders(lines),
                    HttpVerb = firstLineParts[0],
                    Path = firstLineParts[1],
                    Lines = lines,
                    BodyText = lines.Length > 1 ? lines[^1] : string.Empty,
                    Compression = lines.FirstOrDefault(line => line.StartsWith("Accept-Encoding:"))?
                        .Split(':', StringSplitOptions.RemoveEmptyEntries)[1]
                        .Split(',', StringSplitOptions.RemoveEmptyEntries)
                        .Select(s => s.Trim())
                        .ToArray() ?? Array.Empty<string>()
                };
            }

            private static Dictionary<string, string> ParseHeaders(string[] lines)
            {
                Dictionary<string, string> result = new Dictionary<string, string>();
                IEnumerable<string> headers = lines.Skip(1).TakeWhile(l => !string.IsNullOrEmpty(l));

                Console.WriteLine(string.Join("|", headers));

                foreach (var header in headers)
                {
                    int sep = header.IndexOf(':');
                    if (sep > 0)
                    {
                        string key = header.Substring(0, sep).Trim();
                        string value = header.Substring(sep + 1).Trim();
                        result[key] = value;
                    }
                }

                return result;
            }
        }

        private byte[] BuildOkResponse()
        {
            return EncodeResponse($"{_ok}\r\n\r\n");
        }

        private byte[] BuildEchoResponse(string value)
        {
            string headers = $"{_ok}\r\nContent-Type: text/plain\r\nContent-Length: {value.Length}\r\n\r\n{value}";
            return EncodeResponse(headers);
        }

        private byte[] BuildEchoResponse(Request request, string value)
        {
            if (request.Compression.Contains("gzip"))
            {
                byte[] compressedValue = CompressResponse(value);

                string headers = $"{_ok}\r\nContent-Type: text/plain\r\nContent-Encoding: gzip\r\nContent-Length: {compressedValue.Length}\r\n\r\n";

                byte[] headerBytes = EncodeResponse(headers);
                return headerBytes.Concat(compressedValue).ToArray();
            }

            return BuildEchoResponse(value);
        }

        private byte[] BuildUserAgentResponse(string[] lines)
        {
            string userAgent = lines[2].Split(" ", StringSplitOptions.RemoveEmptyEntries)[1];
            string headers = $"{_ok}\r\nContent-Type: text/plain\r\nContent-Length: {userAgent.Length}\r\n\r\n{userAgent}";
            return EncodeResponse(headers);
        }

        private byte[] BuildFileResponse(string filePath, string directory)
        {
            string fullPath = Path.Combine(directory, filePath);
            Console.WriteLine(fullPath);

            if (File.Exists(fullPath))
            {
                string content = File.ReadAllText(fullPath);
                string headers = $"{_ok}\r\nContent-Type: application/octet-stream\r\nContent-Length: {content.Length}\r\n\r\n{content}";
                return EncodeResponse(headers);
            }

            return BuildNotFoundResponse();
        }

        private byte[] BuildBodyResponse(string filePath, string directory, string body)
        {
            string fullPath = Path.Combine(directory, filePath);
            Console.WriteLine(fullPath);

            if (!File.Exists(fullPath))
            {
                File.WriteAllText(fullPath, body);
                return EncodeResponse($"{_created}\r\n\r\n");
            }

            return BuildNotFoundResponse();
        }

        private byte[] BuildNotFoundResponse()
        {
            string headers = $"{_badRequest}\r\nContent-Length: 0\r\n\r\n";
            return EncodeResponse(headers);
        }

        private static byte[] CompressResponse(string value)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(value);
            using (MemoryStream ms = new MemoryStream())
            {
                using (GZipStream gzip = new GZipStream(ms, CompressionLevel.Optimal))
                {
                    gzip.Write(inputBytes, 0, inputBytes.Length);
                }

                return ms.ToArray();
            }
        }

        private static string ExtractArgument(string[] args, string flag)
        {
            string output = string.Empty;
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == flag)
                {
                    output = args[i + 1];
                    break;
                }
            }

            return output;
        }
    }
}