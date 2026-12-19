/*
 * Project: Asset Tracking System
 * 
 * This is the SystemInfoReader class, which contains methods for getting the computer's 
 * IP4 address and system name, model, manufacturer, and type.  
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 07/11/2026
 * 
 * 12/12/2026 - Added GetSoftwareInfo() 
 *
 */

using Microsoft.Win32;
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
        /// <summary>
        /// Get and returns the device's IP4 address
        /// Reference: https://www.youtube.com/watch?v=U-uaxv30xzc
        /// </summary>
        public string GetIpAddress()
        {
            // Stores the computer network information.
            IPHostEntry iph;

            // Empty string to store the Ip address
            string myip = "";

            // Gets the computer's host name 
            iph = Dns.GetHostEntry(Dns.GetHostName());

            // Iterates through the IP addresses 
            foreach (IPAddress ip in iph.AddressList)
            {

                // Checks if the IP address is ip4
                if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                {
                    myip = ip.ToString();
                }
            }

            return myip.ToString();
        }

        /// <summary>
        /// Get information about the computer using System information.
        /// </summary>
        /// <param name="requestedInfo">Name of requested computer information to retrieve</param>
        /// Reference: https://www.windowsscripting.com/scripts/?slug=get-computer-system-info-report-c
        /// <returns>requested info</returns>
        public string GetSystemInfo(string requestedInfo)
        {
            // Empty string to store requested information
            string systemInfo = "";

            // WMI instrument for requested information in Win32_ComputerSystem
            ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT {requestedInfo} FROM Win32_ComputerSystem");

            // Iterates through the search result
            foreach (ManagementObject item in searcher.Get())
            {
                // Gets and convert to string requested information
                systemInfo = item[requestedInfo].ToString();
            }
            return systemInfo;
        }

        /// <summary>
        /// Get information about the computer's OS.
        /// </summary>
        /// <param name="requestedInfo">Name of requested computer information to retrieve</param>
        /// Reference: https://gist.github.com/sharat/3904874
        /// <returns>requested info</returns>
        public static string GetSoftwareName(string requestedInfo)
        {
            // Empty string to store requested information
            string softwareInfo = "";


            // WMI instrument for requested information in Win32_ComputerSystem
            ManagementObjectSearcher searcher = new ManagementObjectSearcher($"SELECT {requestedInfo} FROM Win32_OperatingSystem");

            // Iterates through the search result
            foreach (ManagementObject item in searcher.Get())
            {
                // Gets and convert to string requested information
                softwareInfo = item[requestedInfo].ToString();
            }
            return softwareInfo;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="requestedInfo"></param>
        /// https://learn.microsoft.com/en-us/dotnet/api/system.console?view=net-11.0
        /// <returns></returns>
        public static string GetSoftwareVersion(string requestedInfo)
        {
            // Empty string to store requested information
            string softwareInfo = "";
            RegistryKey reg = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows NT\CurrentVersion");
            softwareInfo = reg.GetValue(requestedInfo).ToString();


            return softwareInfo;
        }
    }
}
