using System.IO.Compression;
using System.Text;

namespace codecrafters_http_server.src
{
    internal class Response
    {
        public string Version { get; } = "HTTP/1.1";
        public int StatusCode { get; private set; } = 200;
        public string StatusMessage { get; private set; } = string.Empty;
        public string UserAgent { get; private set; } = string.Empty;
        public string ContentType { get; private set; } = string.Empty;
        public string ContentLength { get; private set; } = string.Empty;
        public string ContentEncoding { get; private set; } = string.Empty;
        public string Connection { get; private set; } = string.Empty;
        public string Body { get; private set; } = string.Empty;
        public byte[]? BodyBytes { get; private set; } = null;

        private Response() { }

        public static Response Ok(Request request)
        {
            return new Response
            {
                StatusCode = 200,
                StatusMessage = "OK",
                Connection = request.Connection
            };
        }

        public static Response Created(Request request)
        {
            return new Response
            {
                StatusCode = 201,
                StatusMessage = "Created",
                UserAgent = request.UserAgent,
                ContentType = request.ContentType,
                ContentLength = request.ContentLength,
                ContentEncoding = request.AcceptEncoding,
                Connection = request.Connection,
                Body = request.Body
            };
        }

        public static Response NotFound(Request request)
        {
            return new Response
            {
                StatusCode = 404,
                StatusMessage = "Not Found",
                UserAgent = request.UserAgent,
                ContentType = request.ContentType,
                ContentLength = request.ContentLength,
                ContentEncoding = request.AcceptEncoding,
                Connection = request.Connection,
                Body = request.Body
            };
        }

        public static Response Echo(Request request, string message)
        {
            if (request.AcceptEncoding.Contains("gzip"))
            {
                byte[] compressed = CompressResponse(message);
                return new Response
                {
                    StatusCode = 200,
                    StatusMessage = "OK",
                    ContentType = "text/plain",
                    ContentEncoding = "gzip",
                    ContentLength = compressed.Length.ToString(),
                    Connection = request.Connection,
                    BodyBytes = compressed
                };
            }

            return new Response
            {
                StatusCode = 200,
                StatusMessage = "OK",
                ContentType = "text/plain",
                ContentLength = message.Length.ToString(),
                Connection = request.Connection,
                Body = message
            };
        }

        public static Response User(Request request)
        {
            return new Response
            {
                StatusCode = 200,
                StatusMessage = "OK",
                UserAgent = request.UserAgent,
                ContentType = "text/plain",
                ContentLength = request.UserAgent.Length.ToString(),
                ContentEncoding = string.Empty,
                Connection = request.Connection,
                Body = request.UserAgent
            };
        }

        public static Response Files(Request request, string dir)
        {
            string fullPath = Path.Combine(dir, request.Path.Substring(7));
            if (!File.Exists(fullPath))
            {
                return NotFound(request);
            }

            string content = File.ReadAllText(fullPath);
            return new Response
            {
                StatusCode = 200,
                StatusMessage = "OK",
                UserAgent = request.UserAgent,
                ContentType = "application/octet-stream",
                ContentLength = content.Length.ToString(),
                ContentEncoding = request.AcceptEncoding,
                Connection = request.Connection,
                Body = content
            };
        }

        public static Response BodyText(Request request, string dir)
        {
            string fullPath = Path.Combine(dir, request.Path.Substring(7));
            if (File.Exists(fullPath))
            {
                return NotFound(request);
            }

            File.WriteAllText(fullPath, request.Body);
            return Created(request);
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

        public byte[] ToBytes()
        {
            var sb = new StringBuilder();
            sb.Append($"{Version} {StatusCode} {StatusMessage}\r\n");

            if (!string.IsNullOrEmpty(ContentType))
                sb.Append($"Content-Type: {ContentType}\r\n");

            if (!string.IsNullOrEmpty(ContentEncoding))
                sb.Append($"Content-Encoding: {ContentEncoding}\r\n");

            if (!string.IsNullOrEmpty(ContentLength))
                sb.Append($"Content-Length: {ContentLength}\r\n");

            if (!string.IsNullOrEmpty(Connection))
                sb.Append($"Connection: {Connection}\r\n");

            sb.Append("\r\n");

            byte[] headerBytes = Encoding.UTF8.GetBytes(sb.ToString());

            if (BodyBytes != null)
                return headerBytes.Concat(BodyBytes).ToArray();

            if (!string.IsNullOrEmpty(Body))
                return headerBytes.Concat(Encoding.UTF8.GetBytes(Body)).ToArray();

            return headerBytes;
        }
    }
}
