using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace hotelReservation.Data
{
    internal static class DbHelper
    {
        // Used only if App.config has no "HotelDb" entry (XAMPP defaults)
        private const string DefaultConnection =
            "server=localhost;port=3306;database=hotel_db;uid=root;pwd=;";

        private static string ConnectionString
        {
            get
            {
                var setting = ConfigurationManager.ConnectionStrings["HotelDb"];
                return setting != null ? setting.ConnectionString : DefaultConnection;
            }
        }

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }

        // SELECT: returns rows, ready for a DataGridView
        public static DataTable GetTable(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            using (var adapter = new MySqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        // INSERT, UPDATE, DELETE: returns the number of rows affected
        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Single value, such as COUNT(*)
        public static object Scalar(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
    }
}