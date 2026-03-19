using System.Net.Sockets;
using System.Text;

namespace codecrafters_http_server.src
{
    internal class Handler
    {
        public static void Handle(Socket socket, string[] args)
        {
            IEnumerable<Request> requests = ReceiveRequests(socket);
            foreach (Request request in requests)
            {
                Response response = Handle((request, args));

                byte[] responseBytes = Encoding.UTF8.GetBytes(response.ToString()!);
                SendResponse(socket, responseBytes);

                if (response.Connection == "close")
                {
                    break;
                }
            }
        }

        internal static Response Handle((Request request, string[] args) data)
        {
            Console.WriteLine(data.request);

            string dir = ExtractArgument(data.args, "--directory");

            return data.request.Path switch
            {
                "/" => Response.Ok(data.request),
                { } x when x.StartsWith("/echo/") => Response.Echo(data.request, x.Substring(6)),
                { } x when x.StartsWith("/user-agent") => Response.User(data.request),
                { } x when data.request.Verb == "GET" && x.StartsWith("/files/") => Response.Files(data.request, dir),
                { } x when data.request.Verb == "POST" && x.StartsWith("/files/") => Response.BodyText(data.request, dir),
                _ => Response.NotFound(data.request)
            };
        }

        private static IEnumerable<Request> ReceiveRequests(Socket socket)
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int bytes = socket.Receive(buffer);
                string requestStr = Encoding.UTF8.GetString(buffer, 0, bytes);

                IEnumerable<Request> requests = Request.ParseFromCall(requestStr);
                foreach (Request request in requests)
                {
                    yield return request;
                }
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
