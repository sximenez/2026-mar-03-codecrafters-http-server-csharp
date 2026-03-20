using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src
{
    internal class Handler
    {
        public static void HandleMultiple(Socket socket, string[] args)
        {
            foreach (Request request in ReceiveRequest(socket))
            {
                Response response = HandleSingle(request, args);

                byte[] responseBytes = Encoding.UTF8.GetBytes(response.ToString()!);
                SendResponse(socket, responseBytes);

                if (response.Connection == "close")
                {
                    break;
                }
            }
        }

        internal static Response HandleSingle(Request request, string[] args)
        {
            Console.WriteLine(request);

            string dir = ExtractArgument(args, "--directory");

            return request.Path switch
            {
                "/" => Response.Ok(request),
                { } x when x.StartsWith("/echo/") => Response.Echo(request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => Response.User(request),
                { } x when request.Verb == "GET" && x.StartsWith("/files/") => Response.Files(request, dir),
                { } x when request.Verb == "POST" && x.StartsWith("/files/") => Response.BodyText(request, dir),
                _ => Response.NotFound(request)
            };
        }

        internal static IEnumerable<Request> ParseRequest(string raw)
        {
            foreach (string chunk in raw.Split(new string[] { "\r\n\r\n" }, StringSplitOptions.RemoveEmptyEntries))
            {
                yield return Request.ParseFromString(chunk);
            }
        }

        private static IEnumerable<Request> ReceiveRequest(Socket socket)
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int bytes = socket.Receive(buffer);

                if (bytes == 0)
                {
                    yield break;
                }

                string raw = Encoding.UTF8.GetString(buffer, 0, bytes);
                yield return Request.ParseFromString(raw);
            }
        }

        private static void SendResponse(Socket socket, byte[] response)
        {
            socket.Send(response);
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
