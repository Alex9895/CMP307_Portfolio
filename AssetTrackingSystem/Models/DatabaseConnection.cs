using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssetTrackingSystem.Models
{
    public static class DatabaseConnection
    {
        // Stores the connection details required to connect to MySQL
        private static readonly string constring = "Server=lochnagar.abertay.ac.uk;Database=sql2512576;User=sql2512576;Password=genius-remains-shark-ryan;";

        public static MySqlConnection Connection()
        {
            MySqlConnection connection = new MySqlConnection(constring);
            connection.Open();
            return connection;

        }
    }
}
