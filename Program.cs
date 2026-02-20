using codecrafters_http_server.src;

namespace codecrafters_http_server
{
    class Program
    {
        static void Main()
        {
            Server server = new Server();
            server.RunConcurrent(server.ChallengeFive_ConcurrentConnections);
        }
    }
}
