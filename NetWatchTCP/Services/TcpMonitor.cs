
using System;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace NetWatchTCP.Services
{
    public class TcpMonitor
    {
        public async Task<bool> CheckConnectionAsync(
            string ipAddress,
            int port)
        {
            try
            {
                using TcpClient client = new TcpClient();

                await client.ConnectAsync(ipAddress, port)
                    .WaitAsync(TimeSpan.FromSeconds(3));

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

