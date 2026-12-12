using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
using hotelReservation.Data;

namespace hotelReservation.Helpers
{
    // One staff account as shown on the Users page
    public class UserAccount
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
    }

    // The rules and database work for staff accounts. The Users page and its two forms use these,
    // so each rule is written in one place.
    public static class UserService
    {
        public const string RoleAdmin = "Admin";
        public const string RoleFrontDesk = "FrontDesk";

        private const int MinPasswordLength = 8;

        public static List<UserAccount> LoadAll()
        {
            var users = new List<UserAccount>();
            DataTable table = DbHelper.GetTable(
                "SELECT user_id, username, full_name, role, is_active FROM users ORDER BY username");

            foreach (DataRow row in table.Rows)
                users.Add(ToAccount(row));

            return users;
        }

        public static UserAccount Find(int userId)
        {
            DataTable table = DbHelper.GetTable(
                "SELECT user_id, username, full_name, role, is_active FROM users WHERE user_id = @id",
                new MySqlParameter("@id", userId));

            return table.Rows.Count == 0 ? null : ToAccount(table.Rows[0]);
        }

        public static bool UsernameExists(string username)
        {
            object count = DbHelper.Scalar("SELECT COUNT(*) FROM users WHERE username = @username",
                new MySqlParameter("@username", username));

            return Convert.ToInt32(count) > 0;
        }

        public static bool IsValidUsername(string username)
        {
            if (username.Length < 4 || username.Length > 50)
                return false;

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '.' && c != '_')
                    return false;
            }

            return true;
        }

        public static bool IsValidFullName(string fullName)
        {
            return fullName.Length > 0 && fullName.Length <= 100;
        }

        public static bool IsValidRole(string role)
        {
            return role == RoleAdmin || role == RoleFrontDesk;
        }

        // Returns a message describing the password problem, or null when the password is acceptable
        public static string CheckPassword(string password, string confirm)
        {
            if (password.Length < MinPasswordLength)
                return "Passwords must be at least " + MinPasswordLength + " characters.";

            if (password != confirm)
                return "The passwords do not match.";

            return null;
        }

        public static void Create(string username, string fullName, string role, string password)
        {
            string hash = PasswordHasher.Hash(password);

            DbHelper.ExecuteInTransaction((connection, transaction) =>
            {
                using (var command = new MySqlCommand(
                    "INSERT INTO users (username, password_hash, full_name, role, is_active) " +
                    "VALUES (@username, @hash, @name, @role, 1)", connection, transaction))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@hash", hash);
                    command.Parameters.AddWithValue("@name", fullName);
                    command.Parameters.AddWithValue("@role", role);
                    command.ExecuteNonQuery();
                }
            });
        }

        // Saves changes to an existing account. Pass null for newPassword to keep the current password.
        public static void Update(int userId, string fullName, string role, bool isActive, string newPassword)
        {
            string hash = newPassword == null ? null : PasswordHasher.Hash(newPassword);

            DbHelper.ExecuteInTransaction((connection, transaction) =>
            {
                EnsureAnActiveAdminRemains(connection, transaction, userId, role == RoleAdmin && isActive);

                string sql = hash == null
                    ? "UPDATE users SET full_name = @name, role = @role, is_active = @active WHERE user_id = @id"
                    : "UPDATE users SET full_name = @name, role = @role, is_active = @active, password_hash = @hash WHERE user_id = @id";

                using (var command = new MySqlCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@name", fullName);
                    command.Parameters.AddWithValue("@role", role);
                    command.Parameters.AddWithValue("@active", isActive);
                    command.Parameters.AddWithValue("@id", userId);

                    if (hash != null)
                        command.Parameters.AddWithValue("@hash", hash);

                    command.ExecuteNonQuery();
                }
            });
        }

        // Deactivates an account. Its records are kept, and the account can no longer be used.
        public static void Deactivate(int userId)
        {
            DbHelper.ExecuteInTransaction((connection, transaction) =>
            {
                EnsureAnActiveAdminRemains(connection, transaction, userId, false);

                using (var command = new MySqlCommand(
                    "UPDATE users SET is_active = 0 WHERE user_id = @id AND is_active = 1", connection, transaction))
                {
                    command.Parameters.AddWithValue("@id", userId);

                    if (command.ExecuteNonQuery() != 1)
                        throw new InvalidOperationException("The account is already inactive or no longer exists.");
                }
            });
        }

        // Stops the last active Admin from being deactivated or demoted. The admin rows are locked
        // until the transaction ends, so two windows cannot both remove the last admin at the same time.
        private static void EnsureAnActiveAdminRemains(MySqlConnection connection, MySqlTransaction transaction,
            int userId, bool willBeActiveAdmin)
        {
            var activeAdminIds = new List<int>();

            using (var command = new MySqlCommand(
                "SELECT user_id FROM users WHERE role = 'Admin' AND is_active = 1 FOR UPDATE", connection, transaction))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read())
                    activeAdminIds.Add(Convert.ToInt32(reader["user_id"]));
            }

            bool isActiveAdminNow = activeAdminIds.Contains(userId);
            bool removesLastAdmin = isActiveAdminNow && !willBeActiveAdmin && activeAdminIds.Count == 1;

            if (removesLastAdmin)
                throw new InvalidOperationException("At least one active Admin account must remain.");
        }

        private static UserAccount ToAccount(DataRow row)
        {
            return new UserAccount
            {
                UserId = Convert.ToInt32(row["user_id"]),
                Username = row["username"].ToString(),
                FullName = row["full_name"].ToString(),
                Role = row["role"].ToString(),
                IsActive = Convert.ToBoolean(row["is_active"])
            };
        }
    }
}