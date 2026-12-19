/*
 * Project: Asset Tracking System
 * 
 * This is the VulnerabilitiesProcesses class, which processes JSON response from NVD api.
 * 
 * References : https://zetcode.com/csharp/json/
 *              https://kevsoft.net/2021/12/19/traversing-json-with-jsondocument.html
 *              
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 10/12/2026
 */
using AssetTrackingSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Services
{
    internal class VulnerabilitiesProcesses
    {
        /// <summary>
        /// This method iterates through json nodes, extracts  required vulnerabilities ,
        ///  populates vulnerability object and stores them in the list
        /// </summary>
        /// <param name="json">JSON response with vulnerability information</param>
        /// <param name="current_software">The software object containing software info</param>
        /// <returns>list of vulnerabilities</returns>
        public static List<Vulnerabilities> ReadVulnerabilities(string json, Software current_software)
        {
            // Prepares empty list to store vulnerabilities records
            List<Vulnerabilities> report = new List<Vulnerabilities>();

            // Parse json string into JsonDocument for data extraction
            JsonDocument jsonFile = JsonDocument.Parse(json);

            // Retrieves base vulnerabilities array from json element
            JsonElement vulnerabilities_base = jsonFile.RootElement.GetProperty("vulnerabilities");

            // Iterate through vulnearbility record in json array
            foreach (JsonElement vulnResult in vulnerabilities_base.EnumerateArray())
            {
                // New Vulnerability object to store info about cve
                Vulnerabilities vulnerabilities = new Vulnerabilities();

                // Extract the cve identifier
                JsonElement cve_section = vulnResult.GetProperty("cve");

                // extracts information
                vulnerabilities.cveID = cve_section.GetProperty("id").ToString();
                vulnerabilities.v_pub_date = cve_section.GetProperty("lastModified").ToString();
                vulnerabilities.v_description = cve_section.GetProperty("descriptions")[0].GetProperty("value").ToString();

                // asociate the vulnerability with the current selected software name
                vulnerabilities.softwareName = current_software.softwareName;

                // asociate the vulnerability with the current selected software id
                vulnerabilities.softwareID =current_software.softwareID;

                // retrieve all metric versions and combine their into one object
                var versions = cve_section.GetProperty("metrics").EnumerateObject().SelectMany(version =>version.Value.EnumerateArray());

                // iterate through cvss versions 
                foreach (JsonElement version in versions)
                {
                    // checks if current metric contains cvssData 
                    if (version.TryGetProperty("cvssData", out JsonElement notexpactedversion) == false) 
                    {
                        continue; // skip if not
                    }

                    // extract vulnerability levels (high, critical, and etc.)
                    vulnerabilities.risk_type = version.GetProperty("cvssData").GetProperty("baseSeverity").ToString();

                    // extract cvss score
                    vulnerabilities.risk_score = version.GetProperty("cvssData").GetProperty("baseScore").ToString();
                }
                // add to velnerability list the object of vulberability  
                report.Add(vulnerabilities);
              
            }

            return report;
        }
    }
}
