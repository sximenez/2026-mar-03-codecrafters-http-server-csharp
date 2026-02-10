using System.Net.Sockets;

namespace codecrafters_http_server.src
{
    public interface IServer
    {
        string ReadRequest(Socket socket);
        void WriteResponse(Socket socket, byte[] response);
    }
}
