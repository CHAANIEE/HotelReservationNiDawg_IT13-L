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
            ClearDetails();
            txtUsername.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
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

            if (IsActiveAdmin(user) && CountActiveAdmins() == 1)
            {
                MessageBox.Show(
                    "This is the only active Administrator. Make another Administrator active before deleting this account.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete the account for " + user.FullName + " (" + user.Username + ")?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            // Keep the account row: reservations and charges may reference this user.
            DbHelper.Execute("UPDATE users SET is_active=0 WHERE username=@username", new MySqlParameter("@username", user.Username));

            _users.Remove(user);

            if (_editing == user)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadUsers();
            RefreshGrid();
        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            bool isNew = _editing == null;
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirmPassword.Text;

            if (isNew)
            {
                if (!IsValidUsername(username))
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

            if (fullName.Length == 0)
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
            bool isActive = chkActive.Checked;

            bool isLastAdmin = _editing != null && IsActiveAdmin(_editing) && CountActiveAdmins() == 1;
            bool staysAdmin = role == "Administrator" && isActive;

            if (isLastAdmin && !staysAdmin)
            {
                MessageBox.Show(
                    "At least one active Administrator must remain. Make another Administrator active before changing this account.",
                    "Cannot Change Account",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            UserRecord user = isNew ? new UserRecord { Username = username } : _editing;

            user.FullName = fullName;
            user.Role = role;
            user.IsActive = isActive;

            if (isNew || changingPassword)
                user.PasswordHash = HashPassword(password);

            if (isNew)
                _users.Add(user);

            string dbRole = role == "Administrator" ? "Admin" : "FrontDesk";
            if (isNew)
                DbHelper.Execute("INSERT INTO users(username,password_hash,full_name,role,is_active) VALUES(@username,@hash,@name,@role,@active)", new MySqlParameter("@username", user.Username), new MySqlParameter("@hash", user.PasswordHash), new MySqlParameter("@name", user.FullName), new MySqlParameter("@role", dbRole), new MySqlParameter("@active", user.IsActive));
            else if (changingPassword)
                DbHelper.Execute("UPDATE users SET full_name=@name,role=@role,is_active=@active,password_hash=@hash WHERE username=@username", new MySqlParameter("@name", user.FullName), new MySqlParameter("@role", dbRole), new MySqlParameter("@active", user.IsActive), new MySqlParameter("@hash", user.PasswordHash), new MySqlParameter("@username", user.Username));
            else
                DbHelper.Execute("UPDATE users SET full_name=@name,role=@role,is_active=@active WHERE username=@username", new MySqlParameter("@name", user.FullName), new MySqlParameter("@role", dbRole), new MySqlParameter("@active", user.IsActive), new MySqlParameter("@username", user.Username));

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
            DataTable table=DbHelper.GetTable("SELECT username,full_name,role,is_active,password_hash FROM users ORDER BY username");
            foreach(DataRow row in table.Rows) _users.Add(new UserRecord { Username=row["username"].ToString(),FullName=row["full_name"].ToString(),Role=row["role"].ToString()=="Admin"?"Administrator":"Front Desk",IsActive=Convert.ToBoolean(row["is_active"]),PasswordHash=row["password_hash"].ToString() });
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
            return user.Role == "Administrator" && user.IsActive;
        }

        private int CountActiveAdmins()
        {
            return _users.Count(u => IsActiveAdmin(u));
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
            cmbRole.SelectedItem = "Front Desk";
            chkActive.Checked = true;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }
    }
}