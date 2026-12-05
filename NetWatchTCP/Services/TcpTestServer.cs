
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace NetWatchTCP.Services
{
    public class TcpTestServer
    {
        private TcpListener? listener;
        private bool isStopping = false;

        public async Task StartAsync(int port)
        {
            listener = new TcpListener(
                IPAddress.Loopback, port);

            isStopping = false;
            listener.Start();

            try
            {
                while (!isStopping)
                {
                    TcpClient client;

                    try
                    {
                        client = await listener.AcceptTcpClientAsync();
                    }
                    catch (SocketException) when (isStopping)
                    {
                        break;
                    }

                    client.Dispose();
                }
            }
            finally
            {
                listener?.Stop();
                listener = null;
            }
        }

        public void Stop()
        {
            isStopping = true;
            listener?.Stop();
        }
    }
}



