namespace codecrafters_http_server.src
{
    public interface IServer
    {
        string ReadRequest();
        void WriteResponse(string response);
    }
}
