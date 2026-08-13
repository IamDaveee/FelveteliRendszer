using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FelvételiRendszer
{
    internal class Database
    {
        //private static string conn = "server=xxx.xxx.xxx.xxx;port=0000;database=;uid=;pwd=;";
        private static string conn = "server=localhost;user=root;password=;database=felvetelirendszer;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(conn);
        }

        /* //Anywhere in the app
         
            using (MySqlConnection connection = Database.GetConnection())
            {
                connection.Open();

                // SQL code here
            }

         */

    }
}
