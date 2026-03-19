using codecrafters_http_server.src;
using Xunit;

namespace codecrafters_http_server.tests
{
    public class RequestTests
    {
        [Fact]
        public void Create_ShouldParseFromStringCorrectly()
        {
            // Arrange
            string requestStr = "POST /submit HTTP/1.1\r\nHost: example.com\r\nUser-Agent: TestAgent/1.0\r\nContent-Type: application/json\r\nContent-Length: 18\r\nAccept-Encoding: gzip, deflate\r\nConnection: keep-alive\r\n\r\n{\"key\":\"value\"}";

            // Act
            Request request = Request.ParseFromCall(requestStr).First();

            // Assert
            Assert.Equal("POST", request.Verb);
            Assert.Equal("/submit", request.Path);
            Assert.Equal("example.com", request.Host);
            Assert.Equal("TestAgent/1.0", request.UserAgent);
            Assert.Equal("application/json", request.ContentType);
            Assert.Equal("18", request.ContentLength);
            Assert.Equal("{\"key\":\"value\"}", request.Body);
            Assert.Equal("gzip, deflate", request.AcceptEncoding);
            Assert.Equal("keep-alive", request.Connection);
        }
    }
}