using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.UserControls
{
    public partial class ucUsers : UserControl
    {
        private class UserRecord
        {
            public int UserId { get; set; }
            public string Username { get; set; }
            public string FullName { get; set; }
            public string Role { get; set; }
            public bool IsActive { get; set; }
            public string PasswordHash { get; set; }
        }

        private readonly List<UserRecord> _users = new List<UserRecord>();
        private UserRecord _editing; // null while adding a new user

        public ucUsers()
        {
            InitializeComponent();

            if (!Session.IsAdmin)
            {
                Enabled = false;
                MessageBox.Show("Administrator access is required to manage user accounts.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LoadUsers();
            RefreshGrid();
            ClearDetails();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            ClearDetails();
            txtUsername.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            UserRecord user = GetSelectedUser();

            if (user == null)
            {
                MessageBox.Show(
                    "Please select a user to edit.",
                    "No User Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowUser(user);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            UserRecord user = GetSelectedUser();

            if (user == null)
            {
                MessageBox.Show(
                    "Please select a user to delete.",
                    "No User Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Deactivate the account for " + user.FullName + " (" + user.Username + ")? This preserves records referenced by reservations and payments.",
                "Confirm Deactivation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    EnsureActiveAdminRemains(connection, transaction, user, "", false);
                    using (var command = new MySqlCommand("UPDATE users SET is_active=0 WHERE user_id=@id AND is_active=1", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@id", user.UserId);
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The selected account is already inactive or no longer exists.");
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("The account could not be deactivated. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadUsers();

            if (_editing == user)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            LoadUsers();
            RefreshGrid();
        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin()) return;
            bool isNew = _editing == null;
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (isNew)
            {
                if (!IsValidUsername(username) || username.Length > 50)
                {
                    MessageBox.Show(
                        "Username must be at least 4 characters and use only letters, numbers, dots, or underscores.",
                        "Invalid Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtUsername.Focus();
                    return;
                }

                bool usernameTaken = _users.Any(u =>
                    string.Equals(u.Username, username, StringComparison.OrdinalIgnoreCase));

                if (usernameTaken)
                {
                    MessageBox.Show(
                        "That username is already taken.",
                        "Duplicate Username",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtUsername.Focus();
                    return;
                }
            }

            if (fullName.Length == 0 || fullName.Length > 100)
            {
                MessageBox.Show(
                    "Please enter the full name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtFullName.Focus();
                return;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a role.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            // New accounts always need a password. Existing accounts keep theirs unless a new one is typed.
            bool changingPassword = password.Length > 0 || confirm.Length > 0;

            if (isNew || changingPassword)
            {
                if (password.Length < 8)
                {
                    MessageBox.Show(
                        "Passwords must be at least 8 characters.",
                        "Weak Password",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtPassword.Focus();
                    return;
                }

                if (password != confirm)
                {
                    MessageBox.Show(
                        "The passwords do not match.",
                        "Password Mismatch",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    txtConfirmPassword.Focus();
                    return;
                }
            }

            string role = cmbRole.SelectedItem.ToString();
            if (role != "Admin" && role != "FrontDesk")
            {
                MessageBox.Show("Select a role defined by the database.", "Invalid Role", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            bool isActive = chkActive.Checked;
            UserRecord user = isNew ? new UserRecord { Username = username } : _editing;
            string passwordHash = isNew || changingPassword ? HashPassword(password) : null;
            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    EnsureActiveAdminRemains(connection, transaction, isNew ? null : user, role, isActive);
                    string sql = isNew
                        ? "INSERT INTO users(username,password_hash,full_name,role,is_active) VALUES(@username,@hash,@name,@role,@active)"
                        : changingPassword
                            ? "UPDATE users SET full_name=@name,role=@role,is_active=@active,password_hash=@hash WHERE user_id=@id"
                            : "UPDATE users SET full_name=@name,role=@role,is_active=@active WHERE user_id=@id";
                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        if (isNew) command.Parameters.AddWithValue("@username", username);
                        command.Parameters.AddWithValue("@name", fullName);
                        command.Parameters.AddWithValue("@role", role);
                        command.Parameters.AddWithValue("@active", isActive);
                        if (isNew || changingPassword) command.Parameters.AddWithValue("@hash", passwordHash);
                        if (!isNew) command.Parameters.AddWithValue("@id", user.UserId);
                        int changed = command.ExecuteNonQuery();
                        if (!isNew && changed != 1)
                            throw new InvalidOperationException("The selected account no longer exists.");
                        if (isNew) user.UserId = Convert.ToInt32(command.LastInsertedId);
                    }
                });
            }
            catch (Exception ex)
            {
                LoadUsers();
                RefreshGrid();
                MessageBox.Show("Account could not be saved. Check that the username is unique and the selected role is valid. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            user.FullName = fullName;
            user.Role = role;
            user.IsActive = isActive;
            if (isNew || changingPassword) user.PasswordHash = passwordHash;
            if (isNew) _users.Add(user);

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Account for " + user.Username + " saved.",
                "User Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void LoadUsers()
        {
            _users.Clear();
            DataTable table = DbHelper.GetTable("SELECT user_id,username,full_name,role,is_active,password_hash FROM users ORDER BY username");
            foreach (DataRow row in table.Rows)
                _users.Add(new UserRecord { UserId = Convert.ToInt32(row["user_id"]), Username = row["username"].ToString(), FullName = row["full_name"].ToString(), Role = row["role"].ToString(), IsActive = Convert.ToBoolean(row["is_active"]), PasswordHash = row["password_hash"].ToString() });
        }

        private void RefreshGrid()
        {
            string role = cmbRoleFilter.SelectedItem != null
                ? cmbRoleFilter.SelectedItem.ToString()
                : "All";
            string keyword = txtSearch.Text.Trim();

            dgvUsers.Rows.Clear();

            foreach (UserRecord user in _users
                .Where(u => (role == "All" || u.Role == role) && MatchesSearch(u, keyword))
                .OrderBy(u => u.Username))
            {
                int row = dgvUsers.Rows.Add(
                    user.Username,
                    user.FullName,
                    user.Role,
                    user.IsActive ? "Active" : "Inactive"
                );

                dgvUsers.Rows[row].Tag = user;
            }
        }

        private bool MatchesSearch(UserRecord user, string keyword)
        {
            if (keyword.Length == 0) return true;

            return ContainsText(user.Username, keyword)
                || ContainsText(user.FullName, keyword);
        }

        private static bool ContainsText(string text, string keyword)
        {
            return text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private bool IsActiveAdmin(UserRecord user)
        {
            return user.Role == "Admin" && user.IsActive;
        }

        private void EnsureActiveAdminRemains(MySqlConnection connection, MySqlTransaction transaction, UserRecord current, string targetRole, bool targetActive)
        {
            if (current == null || !IsActiveAdmin(current) || (targetRole == "Admin" && targetActive))
                return;

            int activeAdmins = 0;
            using (var command = new MySqlCommand("SELECT user_id FROM users WHERE role='Admin' AND is_active=1 FOR UPDATE", connection, transaction))
            using (var reader = command.ExecuteReader())
            {
                while (reader.Read()) activeAdmins++;
            }
            if (activeAdmins <= 1)
                throw new InvalidOperationException("At least one active Admin account must remain.");
        }

        private bool RequireAdmin()
        {
            if (Session.IsAdmin) return true;
            MessageBox.Show("Administrator access is required to manage user accounts.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private bool IsValidUsername(string username)
        {
            if (username.Length < 4)
                return false;

            foreach (char c in username)
            {
                if (!char.IsLetterOrDigit(c) && c != '.' && c != '_')
                    return false;
            }

            return true;
        }

        private string HashPassword(string password)
        {
            return PasswordHasher.Hash(password);
        }

        private UserRecord GetSelectedUser()
        {
            if (dgvUsers.SelectedRows.Count == 0)
                return null;

            return dgvUsers.SelectedRows[0].Tag as UserRecord;
        }

        private void ShowUser(UserRecord user)
        {
            _editing = user;

            txtUsername.Text = user.Username;
            txtUsername.ReadOnly = true; // the username is the login, so it stays fixed
            txtFullName.Text = user.FullName;
            cmbRole.SelectedItem = user.Role;
            chkActive.Checked = user.IsActive;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void ClearDetails()
        {
            _editing = null;

            txtUsername.Clear();
            txtUsername.ReadOnly = false;
            txtFullName.Clear();
            cmbRole.SelectedItem = "FrontDesk";
            chkActive.Checked = true;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }
    }
}