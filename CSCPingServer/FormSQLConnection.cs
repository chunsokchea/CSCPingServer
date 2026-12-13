using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CSCPingServer
{
    public partial class FormSQLConnection : Form
    {
        private List<ServerInfo> servers;
        private Dictionary<string, string> connectionStrings = new Dictionary<string, string>();
        public FormSQLConnection()
        {
            InitializeComponent();
        }
      
        private void ClearInputs()
        {
            txtServerIP.Clear();
            txtGroup.Clear();
            txtServerIP.Clear();
            cbIsMsSql.Checked=false;
        }

        private void btnCheck_Click(object sender, EventArgs e)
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
            dgvList.DataSource = servers;
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            ServerInfo addedServer;
            string errorMessage;

            bool saved = ServerStorage.TryAddServer(
                txtGroup.Text,
                txtServer.Text,
                txtServerIP.Text,
                cbIsMsSql.Checked ? txtServerIP.Text : "",
                out addedServer,
                out errorMessage
            );

            if (!saved)
            {
                MessageBox.Show(errorMessage, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Clear input boxes after saving
            txtGroup.Clear();
            txtServer.Clear();
            txtServerIP.Clear();
            cbIsMsSql.Checked = false;
            txtServer.Focus();

            // Refresh your UI grid/list if needed
            RefreshServerList();

            MessageBox.Show("Saved '" + addedServer.ServerName + "' to servers.json.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearInputs();
        }
        private void RefreshServerList()
        {
            List<ServerInfo> servers = ServerStorage.LoadServers();
            // Example for DataGridView:
            dgvList.DataSource = null;
            dgvList.DataSource = servers;
        }

        private void FormSQLConnection_Load(object sender, EventArgs e)
        {
            RefreshServerList();
        }
    }
}
