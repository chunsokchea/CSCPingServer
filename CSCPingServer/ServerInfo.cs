using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSCPingServer
{
    public class ServerInfo
    {
        public string ServerGroup { get; set; }
        public string ServerName { get; set; }
        public string IPAddress { get; set; }
        public string SQLIPAddress { get; set; } = string.Empty;       
        public override string ToString()
        {
            // This controls how it appears in a ListBox or ComboBox
            return $"{ServerGroup} - {ServerName} ({IPAddress})";
        }
    }


}
