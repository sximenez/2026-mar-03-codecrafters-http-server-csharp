using codecrafters_http_server.src;
using Xunit;

namespace codecrafters_http_server.tests
{
    public class ResponseTests
    {
        private readonly string _requestStr = "POST /submit HTTP/1.1\r\nHost: example.com\r\nUser-Agent: TestAgent/1.0\r\nContent-Type: application/json\r\nContent-Length: 18\r\nAccept-Encoding: gzip, deflate\r\nConnection: keep-alive\r\n\r\n{\"key\":\"value\"}";

        [Fact]
        public void Ok_ShouldCreateResponseWithStatus200()
        {
            // Arrange
            Request request = Request.ParseFromCall(_requestStr).First();

            // Act
            Response response = Response.Ok(request);
            
            // Assert
            Assert.Equal(200, response.StatusCode);
            Assert.Equal("OK", response.StatusMessage);
            Assert.Equal("TestAgent/1.0", response.UserAgent);
            Assert.Equal("application/json", response.ContentType);
            Assert.Equal("18", response.ContentLength);
            Assert.Equal("gzip, deflate", response.ContentEncoding);
            Assert.Equal("keep-alive", response.Connection);
            Assert.Equal("{\"key\":\"value\"}", response.Body);
        }

        [Fact]
        public void Created_ShouldCreateResponseWithStatus201()
        {
            // Arrange
            Request request = Request.ParseFromCall(_requestStr).First();

            // Act
            Response response = Response.Created(request);
            
            // Assert
            Assert.Equal(201, response.StatusCode);
            Assert.Equal("Created", response.StatusMessage);
        }

        [Fact]
        public void NotFound_ShouldCreateResponseWithStatus404()
        {
            // Arrange
            Request request = Request.ParseFromCall(_requestStr).First();

            // Act
            Response response = Response.NotFound(request);
            
            // Assert
            Assert.Equal(404, response.StatusCode);
            Assert.Equal("Not Found", response.StatusMessage);
        }
    }
}