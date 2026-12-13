using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSCPingServer
{
    class PingService
    {
        private void AddIPPanel(string ipAddress, FlowLayoutPanel flowPanel)
        {
            Panel panel = new Panel
            {
                Tag = ipAddress,
                Size = new System.Drawing.Size(130, 75),
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblIP = new Label
            {
                Name = "lblIP",
                Text = $"IP : {ipAddress}",
                Location = new System.Drawing.Point(10, 10),
                AutoSize = true
            };
            Label lblST = new Label
            {
                Name = "lblST",
                Text = "PC :",
                Location = new System.Drawing.Point(10, 30),
                AutoSize = true
            };

            Label lblStatus = new Label
            {
                Name = "lblStatus",
                Text = "N/A",
                Location = new System.Drawing.Point(40, 30),
                AutoSize = true
            };

            Label lblRoundTripTime = new Label
            {
                Name = "lblRoundTripTime",
                Text = "N/A",
                Location = new System.Drawing.Point(80, 30),
                AutoSize = true
            };
            Label lblSTSql = new Label
            {
                Name = "lblSTSql",
                Text = "SQL :",
                Location = new System.Drawing.Point(10, 50),
                AutoSize = true
            };
            Label lblStatusSql = new Label
            {
                Name = "lblStatusSql",
                Text = "N/A",
                Location = new System.Drawing.Point(40, 50),
                AutoSize = true
            };

            Label lblRoundTripTimeSQL = new Label
            {
                Name = "lblRoundTripTimeSql",
                Text = "N/A",
                Location = new System.Drawing.Point(80, 50),
                AutoSize = true
            };

            panel.Controls.Add(lblIP);
            panel.Controls.Add(lblST);
            panel.Controls.Add(lblStatus);
            panel.Controls.Add(lblRoundTripTime);
            panel.Controls.Add(lblSTSql);
            panel.Controls.Add(lblStatusSql);
            panel.Controls.Add(lblRoundTripTimeSQL);

            flowPanel.Controls.Add(panel);
        }
        static void RunApplication(string applicationPath)
        {
            try
            {
                Process.Start(applicationPath);
                Console.WriteLine($"Application started: {applicationPath}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to start application: {ex.Message}");
            }
        }        
       
        private async Task<bool> PingAddressAsync(string ipAddress, CancellationToken cancellationToken)
        {
            //await Task.Run(() =>
            //{
            Ping ping = new Ping();
            try
            {
                //    PingReply reply = ping.Send(ipAddress);
                PingReply reply = await ping.SendPingAsync(ipAddress);
                if (reply.Status == IPStatus.Success)
                {
                    //UpdateIPPanel(ipAddress, "Online", $"{reply.RoundtripTime} ms", true);
                    return true;
                }
                else
                {
                    //UpdateIPPanel(ipAddress, "Offline", "N/A", false);

                    //if (ShouldSendEmail(ipAddress))
                    //{                            
                    //    lastEmailSentDates[ipAddress] = DateTime.Today;
                    //    SendMailService.SendEmailNotification(ipAddress, recipients);
                    //}
                    return false;
                }
            }
            catch (Exception ex)
            {
                //UpdateIPPanel(ipAddress, "Error", ex.Message, false);
                return false;
            }
            //});
        }
           
        private void LoadIPAddressesFromFile(string filePath, ListBox lstIPAddresses,FlowLayoutPanel flowLayout)
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            var ipAddresses = File.ReadAllLines(filePath).Distinct();
            foreach (var ipAddress in ipAddresses)
            {
                lstIPAddresses.Items.Add(ipAddress);
                AddIPPanel(ipAddress, flowLayout); // Add panel for each IP address
            }
        }

        private void SaveIPAddressToFile(string filePath, string ipAddress, ListBox lstIPAddresses)
        {
            if (!lstIPAddresses.Items.Contains(ipAddress))
            {
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine(ipAddress);
                }
            }
        }
    }
}
