using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace CSCPingServer
{
    public static class ServerStorage
    {
        public static string jsonFilePath = "servers.json";

        //public static List<ServerInfo> LoadServers()
        //{
        //    if (File.Exists(jsonFilePath))
        //    {
        //        string json = File.ReadAllText(jsonFilePath);
        //        return JsonSerializer.Deserialize<List<ServerInfo>>(json) ?? new List<ServerInfo>();
        //    }
        //    return new List<ServerInfo>();
        //}
        public static List<ServerInfo> LoadServers()
        {
            if (!File.Exists(jsonFilePath))
            {
                var defaultServers = GetDefaultServers();
                string defaultJson = JsonSerializer.Serialize(
                    defaultServers,
                    new JsonSerializerOptions { WriteIndented = true }
                );
                File.WriteAllText(jsonFilePath, defaultJson);
                return defaultServers;
            }

            string json = File.ReadAllText(jsonFilePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<ServerInfo>();
            }

            return JsonSerializer.Deserialize<List<ServerInfo>>(json) ?? new List<ServerInfo>();
        }
        private static List<ServerInfo> GetDefaultServers()
        {
            return new List<ServerInfo>
        {
            new ServerInfo
            {
                ServerGroup = "Host",
                ServerName = "HostPC",
                IPAddress = "127.0.0.1",
                SQLIPAddress = ""
            }            
        };
        }

    public static bool TryAddServer(
        string serverGroup,
        string serverName,
        string ipAddress,
        string sqlIpAddress,
        out ServerInfo addedServer,
        out string errorMessage)
        {
            addedServer = null;
            errorMessage = null;
            string cleanIp;
            string cleanSqlIp;
            IpAddressHelper.TryNormalizeIp(ipAddress, out cleanIp, out errorMessage);
            if(ipAddress!=cleanIp)
            {
               ipAddress=cleanIp;
            }
            if(ipAddress != sqlIpAddress)
            {
                IpAddressHelper.TryNormalizeIp(sqlIpAddress, out cleanSqlIp, out errorMessage);
                sqlIpAddress = cleanSqlIp;
            }
            string group = (serverGroup ?? string.Empty).Trim();
            string name = (serverName ?? string.Empty).Trim();
            string ip = (ipAddress ?? string.Empty).Trim();
            string sqlIp = (sqlIpAddress ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(group))
            {
                errorMessage = "Server Group is required.";
                return false;
            }

            if (string.IsNullOrEmpty(name))
            {
                errorMessage = "Server Name is required.";
                return false;
            }

            if (string.IsNullOrEmpty(ip))
            {
                errorMessage = "IP Address is required.";
                return false;
            }

            List<ServerInfo> servers = LoadServers();

            addedServer = new ServerInfo
            {
                ServerGroup = group,
                ServerName = name,
                IPAddress = ip,
                SQLIPAddress = sqlIp
            };

            servers.Add(addedServer);
            SaveServers(servers);
            return true;
        }

        public static bool TryDeleteServer(string serverName, string ipAddress, out string errorMessage)
        {
            errorMessage = null;

            string targetName = (serverName ?? string.Empty).Trim();
            string targetIp = (ipAddress ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(targetName) && string.IsNullOrEmpty(targetIp))
            {
                errorMessage = "Please select a server to delete.";
                return false;
            }

            List<ServerInfo> servers = LoadServers();
            int removedCount = 0;

            for (int i = servers.Count - 1; i >= 0; i--)
            {
                bool matchName = !string.IsNullOrEmpty(targetName) &&
                                 string.Equals(servers[i].ServerName, targetName, StringComparison.OrdinalIgnoreCase);

                bool matchIp = !string.IsNullOrEmpty(targetIp) &&
                               string.Equals(servers[i].IPAddress, targetIp, StringComparison.OrdinalIgnoreCase);

                if (matchName || matchIp)
                {
                    servers.RemoveAt(i);
                    removedCount++;
                }
            }

            if (removedCount == 0)
            {
                errorMessage = "Server not found in servers.json.";
                return false;
            }

            SaveServers(servers);
            return true;
        }

        //public static void SaveServers(List<ServerInfo> servers)
        //{
        //    string json = JsonSerializer.Serialize(servers, new JsonSerializerOptions { WriteIndented = true });
        //    File.WriteAllText(jsonFilePath, json);
        //}
        public static void SaveServers(List<ServerInfo> servers)
        {
            string json = JsonSerializer.Serialize(
                servers ?? new List<ServerInfo>(),
                new JsonSerializerOptions { WriteIndented = true }
            );
            File.WriteAllText(jsonFilePath, json);
        }
    }
}
