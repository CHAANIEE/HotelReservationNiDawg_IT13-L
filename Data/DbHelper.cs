using System;
using System.Configuration;
using System.Data;
using MySql.Data.MySqlClient;

namespace hotelReservation.Data
{
    internal static class DbHelper
    {
        // Used only if App.config has no "HotelDb" entry.
        private const string DefaultConnection =
            "Server=localhost;Port=3306;Database=hotel_db;Uid=root;Pwd=;";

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
                if (parameters != null && parameters.Length > 0)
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
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static long InsertAndGetId(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                cmd.ExecuteNonQuery();
                return cmd.LastInsertedId;
            }
        }

        // Single value, such as COUNT(*)
        public static object Scalar(string sql, params MySqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new MySqlCommand(sql, conn))
            {
                if (parameters != null && parameters.Length > 0)
                    cmd.Parameters.AddRange(parameters);
                conn.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static void ExecuteInTransaction(Action<MySqlConnection, MySqlTransaction> operation)
        {
            if (operation == null)
                throw new ArgumentNullException(nameof(operation));

            using (var conn = GetConnection())
            {
                conn.Open();
                using (var transaction = conn.BeginTransaction())
                {
                    try
                    {
                        operation(conn, transaction);
                        transaction.Commit();
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}