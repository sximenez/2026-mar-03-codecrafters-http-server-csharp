using System.Text;
using codecrafters_http_server.src;
using Moq;
using Xunit;

namespace codecrafters_http_server.tests
{
    public class ServerTests
    {
        [Theory]
        [InlineData(@"/abcdefg", "HTTP/1.1 404 Not Found\r\n\r\n")]
        [InlineData("/", "HTTP/1.1 200 OK\r\n\r\n")]
        public void TestTwo_ShouldReturnExpected(string input, string expected)
        {
            // Arrange
            string request = $"GET {input} HTTP/1.1\r\nHost: localhost:4221\r\nUser-Agent: curl/7.64.1\r\nAccept: */*\r\n\r\n";

            Mock<IServer> sut = new Mock<IServer>();
            sut.Setup(s => s.ReadRequest()).Returns(request);

            // Act
            byte[] result = Server.TestTwo(sut.Object);
            string actual = Encoding.UTF8.GetString(result);

            // Assert
            Assert.Equal(expected, actual);
        }
    }
}