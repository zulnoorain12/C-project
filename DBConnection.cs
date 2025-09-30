using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.SqlClient;
namespace WebApplicationProj
{
    public class DBConnection


    {
        public static SqlConnection connection;
        public static SqlConnection GetConnection()
        {
            string connectionString = $"Server=localhost;Database=mydatabase;Uid=root;Pwd=noorain123;";

            try
            {
                connection = new SqlConnection(connectionString);
                connection.Open();
                Console.WriteLine("Connection edstablished");
            }
            catch (Exception e) { 
                Console.WriteLine(e.ToString());
            }

            
            return connection;
        }
    }

}