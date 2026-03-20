using codecrafters_http_server.src;
using Xunit;

namespace codecrafters_http_server.tests
{
    public class HandlerTests
    {
        internal class TempFile : IDisposable
        {
            public string Path { get; }
            public TempFile(string path, string content = "")
            {
                Path = path;
                File.WriteAllText(Path, content);
            }

            public void Dispose()
            {
                if (File.Exists(Path))
                {
                    File.Delete(Path);
                }
            }
        }

        private readonly string _requestStr = "GET / HTTP/1.1\r\nHost: example.com\r\nUser-Agent: TestAgent/1.0\r\nContent-Type: text/plain\r\nContent-Length: 0\r\nAccept-Encoding: gzip, deflate\r\nConnection: keep-alive\r\n\r\n";

        [Fact]
        public void Handle_ShouldReturnOkResponseForRootPath()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr);
            string[] args = new string[] { };

            // Act
            Response response = Handler.HandleSingle(request, args);

            // Assert
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("OK", response.StatusMessage);
        }

        [Fact]
        public void Handle_ShouldReturnNotFoundResponseForUnknownPath()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/unknown "));
            string[] args = new string[] { };

            // Act
            Response response = Handler.HandleSingle(request, args);

            // Assert
            Assert.Equal(404, response.StatusCode);
            Assert.Equal("Not Found", response.StatusMessage);
        }

        [Fact]
        public void Handle_ShouldReturnEchoResponseForEchoPath()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/echo/hello ").Replace("Accept-Encoding: gzip, deflate", ""));
            string[] args = new string[] { };

            // Act
            Response response = Handler.HandleSingle(request, args);

            // Assert
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("OK", response.StatusMessage);
            Assert.Equal("hello", response.Body);
        }

        [Fact]
        public void Handle_ShouldReturnCompressedEchoResponseWhenAcceptEncodingContainsGzip()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/echo/hello ").Replace("Accept-Encoding: gzip, deflate", "Accept-Encoding: gzip"));
            string[] args = new string[] { };

            // Act
            Response response = Handler.HandleSingle(request, args);

            // Assert
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("OK", response.StatusMessage);
            Assert.Equal("gzip", response.ContentEncoding);
        }

        [Fact]
        public void Handle_ShouldReturnUserResponseForUserAgentPath()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/user-agent "));
            string[] args = new string[] { };
            // Act
            Response response = Handler.HandleSingle(request, args);
            // Assert
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("OK", response.StatusMessage);
            Assert.Equal("TestAgent/1.0", response.Body);
        }

        [Fact]
        public void Handle_ShouldReturnOkResponseForFilesPathWithGetVerb()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/files/test.txt ").Replace("GET", "GET"));
            string[] args = new string[] { "--directory", Path.GetTempPath() };

            string fullPath = Path.Combine(args[1], request.Path.Substring(7));
            using (var tempFile = new TempFile(fullPath, "This is a test file."))
            {
                // Act
                Response response = Handler.HandleSingle(request, args);

                // Assert
                Assert.Equal(200, response.StatusCode);
                Assert.Equal("OK", response.StatusMessage);
                Assert.Equal("This is a test file.", response.Body);
            }
        }

        [Fact]
        public void Handle_ShouldReturnBodyTextResponseForFilesPathWithPostVerb()
        {
            // Arrange
            Request request = Request.ParseFromString(_requestStr.Replace("/ ", "/files/test.txt ").Replace("GET", "POST").Replace("Content-Length: 0", "Content-Length: 20").Replace("\r\n\r\n", "\r\n\r\nThis is a test body."));
            string[] args = new string[] { "--directory", Path.GetTempPath() };

            // Act
            Response response = Handler.HandleSingle(request, args);

            string fullPath = Path.Combine(args[1], request.Path.Substring(7));
            using (var tempFile = new TempFile(fullPath, ""))
            {
                // Assert
                Assert.Equal(201, response.StatusCode);
                Assert.Equal("Created", response.StatusMessage);
                Assert.Equal("This is a test body.", response.Body);
            }
        }

        [Fact]
        public void ParseRequests_ShouldReturnOneRequestPerChunk()
        {
            string raw = _requestStr.Replace("/ ", "/echo/hello ") + _requestStr.Replace("/ ", "/user-agent ");

            List<Request> requests = Handler.ParseRequest(raw).ToList();

            Assert.Equal(2, requests.Count);
            Assert.Equal("/echo/hello", requests[0].Path);
            Assert.Equal("/user-agent", requests[1].Path);
        }
    }
}