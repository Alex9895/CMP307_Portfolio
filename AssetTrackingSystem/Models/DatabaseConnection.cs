/*
 * Project: Asset Tracking System
 * 
 * This is the DatabaseConnection class, which stores the database connection credentials
 * 
 *
 * Author: Aleksandrs Doroscenko.
 * Student number: 2512576
 * Created: 10/12/2026
 */

using MySql.Data.MySqlClient;
using Org.BouncyCastle.Tls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public static class DatabaseConnection
    {
        // stores api key required for nvd
        private static readonly string apikey = "7224FB04-C7F9-4992-99E2-238594A7F6E6";

        // Stores the connection details required to connect to MySQL
        private static readonly string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";

        public static MySqlConnection Connection()
        {
            MySqlConnection connection = new MySqlConnection(constring);
            connection.Open();
            return connection;

        }

        public static string Get_API_key()
        {
            return apikey;
        }
    }
}
