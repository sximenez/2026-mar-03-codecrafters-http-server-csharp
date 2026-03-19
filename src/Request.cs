namespace codecrafters_http_server.src
{
    internal class Request
    {
        public string Verb { get; private set; } = string.Empty;
        public string Path { get; private set; } = string.Empty;
        public string Host { get; private set; } = string.Empty;
        public string UserAgent { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public string ContentLength { get; private set; } = string.Empty;
        public string Body { get; private set; } = string.Empty;
        public string AcceptEncoding { get; private set; } = string.Empty;
        public string Connection { get; private set; } = string.Empty;

        private Request() { }

        public static IEnumerable<Request> ParseFromCall(string requestStr)
        {
            string[] calls = requestStr.Split("\r\n\r\n", StringSplitOptions.RemoveEmptyEntries);
            foreach (string call in calls)
            {
                Console.WriteLine($"Received call: {call}");
            }

            List<Request> requests = new List<Request>();

            foreach (string call in calls)
            {
                string[] rows = call.Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
                Request request = new Request
                {
                    Verb = rows[0].Split(' ')[0],
                    Path = rows[0].Split(' ')[1],
                    Host = rows.FirstOrDefault(r => r.StartsWith("Host:"))?.Split(':', 2)[1].Trim() ?? string.Empty,
                    UserAgent = rows.FirstOrDefault(r => r.StartsWith("User-Agent:"))?.Split(':', 2)[1].Trim() ?? string.Empty,
                    ContentType = rows.FirstOrDefault(r => r.StartsWith("Content-Type:"))?.Split(':', 2)[1].Trim() ?? string.Empty,
                    ContentLength = rows.FirstOrDefault(r => r.StartsWith("Content-Length:"))?.Split(':', 2)[1].Trim() ?? string.Empty,
                    Body = rows.Length > 1 ? rows[^1] : string.Empty,
                    AcceptEncoding = rows.FirstOrDefault(r => r.StartsWith("Accept-Encoding:"))?.Split(':', 2)[1].Trim() ?? string.Empty,
                    Connection = rows.FirstOrDefault(r => r.StartsWith("Connection:"))?.Split(':', 2)[1].Trim() ?? string.Empty
                };

                requests.Add(request);
            }

            return requests;
        }
    }
}
