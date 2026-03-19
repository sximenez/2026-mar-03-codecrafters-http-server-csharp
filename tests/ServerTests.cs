using codecrafters_http_server.src;
using Xunit;

namespace codecrafters_http_server.tests
{
    public class ServerTests
    {
        private readonly Server _sut = new Server();

        [Theory]
        [InlineData("/abcdefg", "HTTP/1.1 404 Not Found\r\n\r\n")]
        [InlineData("/", "HTTP/1.1 200 OK\r\n\r\n")]
        public void ChallengeTwo_ExtractUrlPath_ShouldReturnExpected(string input, string expected)
        {
            // Arrange
            string request = $"GET {input} HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n";

            // Act
            string actual = _sut.ChallengeTwo_ExtractUrlPath(request);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("GET /echo/abc HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\n\r\nabc")]
        [InlineData("GET /abc HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\n\r\n")]
        [InlineData("GET / HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 200 OK\r\n\r\n")]
        public void ChallengeThree_RespondWithBody_ShouldReturnExpected(string request, string expected)
        {
            // Act
            string actual = _sut.ChallengeThree_RespondWithBody(request);

            // Assert
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData("GET /echo/abc HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 3\r\n\r\nabc")]
        [InlineData("GET /abc HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 404 Not Found\r\nContent-Length: 0\r\n\r\n")]
        [InlineData("GET / HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 200 OK\r\n\r\n")]
        [InlineData("GET /user-agent HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: foobar/1.2.3\r\nAccept: */*\r\n\r\n",
            "HTTP/1.1 200 OK\r\nContent-Type: text/plain\r\nContent-Length: 12\r\n\r\nfoobar/1.2.3")]
        public void ChallengeFour_ReadHeader_ShouldReturnExpected(string request, string expected)
        {
            // Act
            byte[] actual = _sut.ChallengeFour_ReadHeader(request);

            // Assert
            Assert.Equal(Server.EncodeResponse(expected), actual);
        }
    }
}