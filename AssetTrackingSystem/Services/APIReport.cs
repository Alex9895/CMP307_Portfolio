/*
 * Project: Asset Tracking System
 * 
 * This is the Api report class, which retrieves software vulnerbility information
 * from the National Vulnerability Database api. 
 * and manages asset information.
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * 
 * References:
 * Created: 16/12/2026
 */
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;
using AssetTrackingSystem.Models;

namespace AssetTrackingSystem.Services
{
    internal class APIReport
    {
        
        /// <summary>
        /// Retrieves software vulnerability reports from nvd
        /// </summary>
        /// <param name="request">Contains the software name and version used to search for vulnerabilities</param>
        /// <param name="risk_lavel"></param>
        /// <returns>JSON string with vulnerability information from NVD api</returns>
        public async static Task<String> GetReportAsync(Software request, string risk_lavel)
        {
            
            // empty "OS_required_fromat" string to store formated OS name
            string OS_required_fromat = "";

            // Split the software name into separate parts 
            string[] os_parts = request.softwareName.Split(" ");

            // Checks if the software name contains more than 2 parts
            if (os_parts.Length > 2 )
            {
                // Combine spaces with underscore
                OS_required_fromat = os_parts[0] + "_" + os_parts[1];
            }
            else
            {
                // Replace spaces with underscore
                OS_required_fromat = request.softwareName.Replace(" ", "_");
            }

            string URL = $"https://services.nvd.nist.gov/rest/json/cves/2.0?virtualMatchString=cpe:2.3:o:microsoft:{OS_required_fromat}_{request.softwareVersion}&cvssV3Severity={risk_lavel}";

            // Creates HTTP client to communicate with the NVD API
            using (HttpClient Apiclient = new HttpClient())
            {

                Apiclient.DefaultRequestHeaders.Add("apiKey", DatabaseConnection.Get_API_key());

                Uri endpoint = new Uri(URL);

                // Send GET request and retrieve api response
                string result = await Apiclient.GetStringAsync(endpoint);

                // One second delay before returning result
                await Task.Delay(1000);

                // Return json response
                return result;
            }
           
        }
    }
}
