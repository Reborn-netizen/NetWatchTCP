

using System.Diagnostics;
using System.Net;
using System.Windows;
using System.Windows.Media;
using NetWatchTCP.Services;

namespace NetWatchTCP
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private async void CheckConnectionButton_Click(
            object sender, RoutedEventArgs e)
        {
            // Read the values entered by the user
            string ipAddress = IpAddressBox.Text.Trim();
            string portText = PortBox.Text.Trim();

            // Validate the IP address
            if (!IPAddress.TryParse(ipAddress, out _))
            {
                ConnectionStatusText.Text =
                    "Invalid IP address.";

                ConnectionStatusText.Foreground =
                    Brushes.OrangeRed;

                return;
            }

            // Validate the TCP port
            if (!int.TryParse(portText, out int port)
                || port < 1 || port > 65535)
            {
                ConnectionStatusText.Text =
                    "Invalid TCP port.";

                ConnectionStatusText.Foreground =
                    Brushes.OrangeRed;

                return;
            }

            // Prevent repeated clicks during monitoring
            CheckConnectionButton.IsEnabled = false;

            ConnectionStatusText.Text =
                "Checking TCP connection...";

            ConnectionStatusText.Foreground =
                Brushes.LightBlue;

            try
            {
                // Create the monitoring service
                TcpMonitor monitor = new TcpMonitor();

                // Measure connection response time
                Stopwatch stopwatch = Stopwatch.StartNew();

                // Perform the TCP connection test
                bool connected =
                    await monitor.CheckConnectionAsync(
                        ipAddress, port);

                stopwatch.Stop();

                // Display the monitoring result
                if (connected)
                {
                    ConnectionStatusText.Text =
                        $"ONLINE - {stopwatch.ElapsedMilliseconds} ms";

                    ConnectionStatusText.Foreground =
                        Brushes.LightGreen;
                }
                else
                {
                    ConnectionStatusText.Text =
                        "CONNECTION FAILED - Service unavailable";

                    ConnectionStatusText.Foreground =
                        Brushes.OrangeRed;
                }
            }
            finally
            {
                CheckConnectionButton.IsEnabled = true;
            }
        }
    }
}

