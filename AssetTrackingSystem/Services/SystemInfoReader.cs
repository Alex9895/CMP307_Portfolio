using System;
using System.Collections.Generic;
using System.Linq;
using System.Management;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Services
{
    internal class SystemInfoReader
    {
        public string GetIpAddress()
        {
            IPHostEntry iph;
            string myip = "";
            iph = Dns.GetHostEntry(Dns.GetHostName());
            foreach (IPAddress ip in iph.AddressList)
            {
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    myip = ip.ToString();
                }
            }

            return myip.ToString();
        }
        public string GetSystemInfo(string requestedInfo)
        {
            string systemInfo = "";
            ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT {requestedInfo} FROM Win32_ComputerSystem");

            foreach (ManagementObject item in searcher.Get())
            {
                systemInfo = item[requestedInfo].ToString();
            }
            return systemInfo;
        }
    }
}
