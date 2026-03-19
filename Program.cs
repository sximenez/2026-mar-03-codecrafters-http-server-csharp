using codecrafters_http_server.src;

namespace codecrafters_http_server
{
    class Program
    {
        static void Main(string[] args)
        {
            Server server = new Server();
            server.RunConcurrentOpen(server.ChallengeEleven_PersistentConnections, args);
        }
    }
}
