using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSCPingServer
{
    public partial class FormCheckServer : Form
    {
        private static Dictionary<string, DateTime> lastEmailSentDates = new Dictionary<string, DateTime>();
        private const string filePath = "ip_addresses.txt";
        private CancellationTokenSource cancellationTokenSource;
        private List<ServerInfo> servers;
        private List<ServerGroup> serverGroup;
        //string[] recipients = { "chun_sokchea@crystal-ydcl.com.kh", "von_savy@crystal-ydcl.com.kh" }; // Add your recipients here

        public FormCheckServer()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
           
        }
        private void LoadServerGroups()
        {
            //string json = File.ReadAllText("servers.json");
            //serverGroup = JsonSerializer.Deserialize<List<ServerGroup>>(json);
            var sList = servers
                        .GroupBy(s => s.ServerGroup)
                        .Select(g => new
                        {
                            GroupName = g.Key,   // the group name
                            Servers = g.ToList() // all servers in that group
                        })
                        .ToList();

            cboSGroup.DataSource = sList;
            cboSGroup.DisplayMember = "GroupName";
            cboSGroup.ValueMember = "GroupName";
        }

        private readonly int baseGroupBoxHeight = 150;
        private void LoadIPAddressesFromFile()
        {
            if (!File.Exists(filePath))
            {
                File.Create(filePath).Close();
            }

            // Clear existing UI
            flowPanel.Controls.Clear();
            lstIPAddresses.DataSource = null; // make sure no binding
            lstIPAddresses.Items.Clear();

            // Group servers by ServerGroup
            var groupedServers = servers.GroupBy(s => s.ServerGroup);

            foreach (var group in groupedServers)
            {
                // Create a GroupBox for each ServerGroup
                GroupBox groupBox = new GroupBox
                {
                    Text = group.Key,
                    Width=flowPanel.Width-40,
                    Dock = DockStyle.Top,   // stack vertically, stretch horizontally
                    Padding = new Padding(10),
                    Margin = new Padding(10),
                    Height = baseGroupBoxHeight,          // give a default height
                    //AutoSizeMode = AutoSizeMode.GrowAndShrink
                };

                FlowLayoutPanel innerFlow = new FlowLayoutPanel
                {
                    //Width = 1000,
                    Dock = DockStyle.Fill,  // fill the GroupBox
                    AutoScroll = true,      // scroll inside the group if too many panels
                    FlowDirection = FlowDirection.LeftToRight,
                    WrapContents = true,                    
                };
                //MessageBox.Show(groupBox.Width.ToString());
                groupBox.Controls.Add(innerFlow);
                flowPanel.Controls.Add(groupBox);

                int minusGroupHeight = 0;
                bool rowHasSqlIp = false;
                List<Panel> currentRowPanels = new List<Panel>();

                foreach (var server in group)
                {
                    lstIPAddresses.Items.Add(server.IPAddress);

                    Panel ipPanel = CreateIPPanel(server);
                    innerFlow.Controls.Add(ipPanel);

                    currentRowPanels.Add(ipPanel);

                    bool hasSqlIp = !string.IsNullOrWhiteSpace(server.SQLIPAddress);

                    if (hasSqlIp)
                    {
                        rowHasSqlIp = true;
                    }

                    // A row contains 13 panels
                    if (currentRowPanels.Count == 13)
                    {
                        // Only reduce panel and GroupBox heights if NO panel has a SQL IP
                        if (!rowHasSqlIp)
                        {
                            foreach (Panel panel in currentRowPanels)
                            {
                                panel.Height = Math.Max(0, panel.Height - 22);
                            }

                            minusGroupHeight -= 23;
                        }

                        // Start tracking the next row
                        currentRowPanels.Clear();
                        rowHasSqlIp = false;
                    }
                }

                // Handle an incomplete final row.
                // Reduce its panels only when it has no SQL IP.
                // No GroupBox subtraction here, matching your original full-row rule.
                if (currentRowPanels.Count > 0 && !rowHasSqlIp)
                {
                    foreach (Panel panel in currentRowPanels)
                    {
                        panel.Height = Math.Max(0, panel.Height - 22);
                    }
                }

                int c = innerFlow.Controls.Count;
                int extraHeight = c == 0 ? 0 : ((c - 1) / 13) * 100;

                groupBox.Height = baseGroupBoxHeight + extraHeight + minusGroupHeight;


                // Add each server’s panel into this group
                //foreach (var server in group)
                //{
                //    lstIPAddresses.Items.Add(server.IPAddress);
                //    Panel ipPanel = CreateIPPanel(server);
                //    innerFlow.Controls.Add(ipPanel);
                //    if (string.IsNullOrWhiteSpace(server.SQLIPAddress))
                //    {
                //        ipPanel.Height = (ipPanel.Size.Height)-22;
                //        if(innerFlow.Controls.Count > 0 &&   innerFlow.Controls.Count % 13 == 0)
                //        {
                //            minusGroupHeight -= 23;
                //        }
                //    }
                //}


                //var c = innerFlow.Controls.Count;
                //if (c > 104)                
                //    groupBox.Height = groupBox.Height + 800;                                   
                //else if(c > 91)
                //    groupBox.Height = groupBox.Height + 700;
                //else if (c > 78)
                //    groupBox.Height = groupBox.Height + 600;
                //else if(c > 65)
                //    groupBox.Height = groupBox.Height + 500;
                //else if(c > 52) 
                //    groupBox.Height = groupBox.Height + 400;
                //else if (c>39)
                //    groupBox.Height = groupBox.Height + 300;
                //else if (c > 26)
                //    groupBox.Height = groupBox.Height + 200;
                //else if (c > 13)
                //    groupBox.Height = groupBox.Height + 100;
                //var h = groupBox.Height;
            }
            
        }

        private Panel CreateIPPanel(ServerInfo server)
        {
            Panel panel = new Panel
            {
                Name = server.IPAddress,
                Tag = server.IPAddress,
                Size = new System.Drawing.Size(135, 95),                
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblIP = new Label
            {
                Name = "lblIP",
                Text = $"IP : {server.IPAddress}",
                Location = new System.Drawing.Point(10, 10),
                AutoSize = true
            };
            Label lblST = new Label
            {
                Name = "lblST",
                Text = $"PC : {server.ServerName}",
                Location = new System.Drawing.Point(10, 30),
                AutoSize = true
            };
            Label lblSate = new Label
            {
                Name = "lblSate",
                Text = $"ST :",
                Location = new System.Drawing.Point(10, 50),
                AutoSize = true
            };
            Label lblStatus = new Label
            {
                Name = "lblStatus",
                Text = "N/A",
                Location = new System.Drawing.Point(45, 50),
                AutoSize = true
            };

            Label lblRoundTripTime = new Label
            {
                Name = "lblRoundTripTime",
                Text = "N/A",
                Location = new System.Drawing.Point(80, 50),
                AutoSize = true
            };
            Label lblSTSql = new Label
            {
                Name = "lblSTSql",
                Text = "SQL :",
                Location = new System.Drawing.Point(10, 70),
                AutoSize = true
            };
            Label lblStatusSql = new Label
            {
                Name = "lblStatusSql",
                Text = "N/A",
                Location = new System.Drawing.Point(45, 70),
                AutoSize = true
            };

            Label lblRoundTripTimeSQL = new Label
            {
                Name = "lblRoundTripTimeSql",
                Text = "N/A",
                Location = new System.Drawing.Point(80, 70),
                AutoSize = true
            };

            panel.Controls.Add(lblIP);
            panel.Controls.Add(lblST);
            panel.Controls.Add(lblSate);
            panel.Controls.Add(lblStatus);
            panel.Controls.Add(lblRoundTripTime);
            panel.Controls.Add(lblSTSql);
            panel.Controls.Add(lblStatusSql);
            panel.Controls.Add(lblRoundTripTimeSQL);
            //panel.AutoSize = true;
            return panel;
        }

        private void SaveIPAddressToFile(string ipAddress)
        {
            if (!lstIPAddresses.Items.Contains(ipAddress))
            {
                using (StreamWriter sw = File.AppendText(filePath))
                {
                    sw.WriteLine(ipAddress);
                }
            }
        }
        private void btnAddIP_Click(object sender, EventArgs e)
        {
            cancellationTokenSource.Cancel();

            string ipAddress = txtAddress.Text.Trim();
            string serverName = txtServerName.Text.Trim();
            string serverGroup = cboSGroup.Text.Trim();

            if (!string.IsNullOrEmpty(ipAddress) && !servers.Any(s => s.IPAddress == ipAddress))
            {
                var newServer = new ServerInfo
                {
                    ServerGroup = serverGroup,
                    ServerName = serverName,
                    IPAddress = ipAddress
                };

                servers.Add(newServer);
                ServerStorage.SaveServers(servers);

                // Refresh ListBox binding
                lstIPAddresses.DataSource = null;
                lstIPAddresses.DataSource = servers;

                txtAddress.Clear();
                txtServerName.Clear();
                //cboSGroup.Clear();
                LoadServerGroups();

                //AddIPPanel(ipAddress);
                LoadIPAddressesFromFile();
            }

            cancellationTokenSource = new CancellationTokenSource();
            PingAllAddressesAsync();
            //cancellationTokenSource.Cancel(); // Cancel any ongoing pings
            //string ipAddress = txtAddress.Text.Trim();
            //if (!string.IsNullOrEmpty(ipAddress) && !lstIPAddresses.Items.Contains(ipAddress))
            //{                
            //    txtAddress.Clear();
            //    SaveIPAddressToFile(ipAddress);
            //    lstIPAddresses.Items.Add(ipAddress);                
            //    //PingAddressAsync(ipAddress); // Auto ping the added IP address asynchronously
            //    AddIPPanel(ipAddress); // Add panel for the new IP address                
            //}
            //cancellationTokenSource = new CancellationTokenSource(); // Reset the cancellation token source
            //PingAllAddressesAsync(); // Start pinging again with the new list
        }


        private async Task PingAddressAsync(string ipAddress,string sqlIpAddress, CancellationToken cancellationToken)
        {
            await Task.Run(() =>
            {
                Ping ping = new Ping();
                try
                {
                    PingReply reply = ping.Send(ipAddress);
                    if (reply.Status == IPStatus.Success)
                    {
                        // Update network status
                        UpdateIPPanel(ipAddress, sqlIpAddress, "Online", $"{reply.RoundtripTime} ms",true);

                        // Try SQL connection
                        if (!string.IsNullOrEmpty(sqlIpAddress))
                        {
                            if (CheckSqlConnection(sqlIpAddress, "sa", "@B05061990") != true)
                            {
                                CheckSqlConnection(sqlIpAddress, "user", "12345678");
                            }
                        }                   
                    }
                    else
                    {
                        UpdateIPPanel(ipAddress, sqlIpAddress, "Offline", "N/A",false);                        
                    }
                }
                catch (Exception ex)
                {
                    UpdateIPPanel(ipAddress, sqlIpAddress, "Error", ex.Message,false);
                }
            });
        }
        private bool CheckSqlConnection(string SQLIPAddress,string user, string pwd)
        {            
            string connectionString = $"Server={SQLIPAddress};Database=master;User Id={user};Password={pwd};Connect Timeout=2;";
            try
            {
                var stopwatch = System.Diagnostics.Stopwatch.StartNew();
                using (SqlConnection conn = new SqlConnection(connectionString))
                {       
                    conn.Open();
                    conn.Close();
                }
                stopwatch.Stop();

                // Update SQL status
                UpdateIPPanelSQL(SQLIPAddress, "Online", $"{stopwatch.ElapsedMilliseconds} ms", true);
                return true;
            }
            catch (Exception ex)
            {
                UpdateIPPanelSQL(SQLIPAddress, "SQL Error", ex.Message, false);
                return false;
            }
        }
        static bool ShouldSendEmail(string serverIp)
        {
            if (!lastEmailSentDates.ContainsKey(serverIp))
            {
                return true;
            }
            return lastEmailSentDates[serverIp] != DateTime.Today;
        }
        private void UpdateIPPanel(string ipAddress, string SQLIpAddress, string status, string roundTripTime, bool isOnline)
        {
            Invoke(new Action(() =>
            {
                foreach (Control control in flowPanel.Controls)
                {
                    if (control is GroupBox gb)
                    {
                        // Inside each group, loop through the inner flow panel
                        foreach (Control innerFlow in gb.Controls)
                        {
                            if (innerFlow is FlowLayoutPanel flp)
                            {                                
                                foreach (Control ctrl in flp.Controls)
                                {
                                    //MessageBox.Show(ctrl.Name);
                                    if (ctrl is Panel panel && panel.Tag.ToString() == ipAddress)
                                    {
                                        panel.Controls["lblStatus"].Text = $"{status}";
                                        panel.Controls["lblRoundTripTime"].Text = $"{roundTripTime}";
                                        //panel.BackColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        panel.Controls["lblRoundTripTime"].ForeColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        panel.Controls["lblStatus"].ForeColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        if (!string.IsNullOrEmpty(SQLIpAddress))
                                        {
                                            if (isOnline == false)
                                            {
                                                panel.Controls["lblStatusSql"].Text = $"{status}";
                                                panel.Controls["lblRoundTripTimeSQL"].Text = $"{roundTripTime}";
                                                panel.Controls["lblRoundTripTimeSQL"].ForeColor = System.Drawing.Color.Red;
                                                panel.Controls["lblStatusSql"].ForeColor = System.Drawing.Color.Red;
                                            }
                                        }                                        
                                        break;
                                    }
                                }
                            }
                        }
                    }
                        
                }
            }));
        }
        private void UpdateIPPanelSQL(string SQLIpAddress, string status, string roundTripTime, bool isOnline)
        {
            Invoke(new Action(() =>
            {
                foreach (Control control in flowPanel.Controls)
                {
                    if (control is GroupBox gb)
                    {
                        // Inside each group, loop through the inner flow panel
                        foreach (Control innerFlow in gb.Controls)
                        {
                            if (innerFlow is FlowLayoutPanel flp)
                            {
                                foreach (Control ctrl in flp.Controls)
                                {
                                    //MessageBox.Show(ctrl.Name);
                                    if (ctrl is Panel panel && panel.Tag.ToString() == SQLIpAddress )
                                    {
                                        panel.Controls["lblStatusSql"].Text = $"{status}";
                                        panel.Controls["lblRoundTripTimeSQL"].Text = $"{roundTripTime}";
                                        //panel.BackColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        panel.Controls["lblRoundTripTimeSQL"].ForeColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        panel.Controls["lblStatusSql"].ForeColor = isOnline ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                                        break;
                                    }                                   
                                }
                            }
                        }
                    }

                }
            }));
        }

        private void AddIPPanel(string ipAddress)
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

        //private async void PingServerAsync(object sender, EventArgs e)
        //{

        //    var ipAddresses = lstIPAddresses.Items.Cast<string>().ToList();
        //    foreach (string ipAddress in ipAddresses)
        //    {
        //        await PingAddressAsync(ipAddress, cancellationTokenSource.Token);
        //    }
        //}

        //private async Task PingAllAddressesAsync()
        //{
        //    var ipAddresses = lstIPAddresses.Items.Cast<string>().ToList();
        //    foreach (string ipAddress in ipAddresses)
        //    {
        //        await PingAddressAsync(ipAddress, cancellationTokenSource.Token);
        //    }
        //}
        private async Task PingAllAddressesAsync()
        {
            //var ipAddresses = lstIPAddresses.Items.Cast<string>().ToList();
            var semaphore = new SemaphoreSlim(10); // max 10 concurrent pings
            var tasks = servers.Select(async ip =>
            {
                await semaphore.WaitAsync();
                try
                {
                    await PingAddressAsync(ip.IPAddress,ip.SQLIPAddress, cancellationTokenSource.Token);
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(tasks);
        }



        private void btnPing_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                btnPing.Text = "Start";
            }
            else
            {
                timer1.Start();
                btnPing.Text = "Stop";
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
             PingAllAddressesAsync();
        }

        private void flowPanel_Resize(object sender, EventArgs e)
        {
            //foreach (Control ctrl in flowPanel.Controls)
            //{
            //    if (ctrl is GroupBox gb)
            //    {
            //        gb.Width = flowPanel.ClientSize.Width - 20;
            //        if (gb.Controls[0] is FlowLayoutPanel flp)
            //        {
            //            foreach (Panel ipPanel in flp.Controls.OfType<Panel>())
            //            {
            //                ipPanel.Width = flp.ClientSize.Width / 3; // adjust dynamically
            //            }
            //        }
            //    }
            //}
        }

        private void FormCheckServer_Load(object sender, EventArgs e)
        {
            servers = ServerStorage.LoadServers()
                        .OrderBy(s => s.ServerGroup) // sort by group first
                        .ThenBy(s =>
                        {
                            var parts = s.IPAddress.Split('.');
                            int lastSegment = int.Parse(parts.Last()); // last octet
                            return lastSegment;
                        })
                        .ToList();


            flowPanel.Width = this.Width-50;
            //MessageBox.Show(flowPanel.Width.ToString());
            // Bind to ListBox
            lstIPAddresses.DataSource = servers;
            LoadServerGroups();
            LoadIPAddressesFromFile();
            cancellationTokenSource = new CancellationTokenSource();
            if (timer1.Enabled)
            {
                btnPing.Text = "Stop";
            }
            else
            {
                btnPing.Text = "Start";
            }
        }

        private void btnDetail_Click(object sender, EventArgs e)
        {
            FormSQLConnection formSQLConnection = new FormSQLConnection();
            formSQLConnection.ShowDialog();
        }
    }
}
