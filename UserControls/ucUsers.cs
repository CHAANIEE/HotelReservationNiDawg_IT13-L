using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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

            LoadSampleUsers(); // TODO: remove when the database is connected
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

            // TODO: Delete the account from your database here.

            _users.Remove(user);

            if (_editing == user)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Reload the user accounts from your database here.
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

            // TODO: Save the account to your database here.
            // On the server, use a salted password hash such as PBKDF2 or BCrypt instead of plain SHA-256.

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Account for " + user.Username + " saved for this session. Connect your database to save it permanently.",
                "User Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample accounts with a query to your database.
        private void LoadSampleUsers()
        {
            _users.Add(new UserRecord { Username = "elena.cruz", FullName = "Elena Cruz", Role = "Administrator", IsActive = true, PasswordHash = HashPassword("Password123") });
            _users.Add(new UserRecord { Username = "mark.dizon", FullName = "Mark Dizon", Role = "Manager", IsActive = true, PasswordHash = HashPassword("Password123") });
            _users.Add(new UserRecord { Username = "anna.bautista", FullName = "Anna Bautista", Role = "Front Desk", IsActive = true, PasswordHash = HashPassword("Password123") });
            _users.Add(new UserRecord { Username = "paolo.santos", FullName = "Paolo Santos", Role = "Billing", IsActive = true, PasswordHash = HashPassword("Password123") });
            _users.Add(new UserRecord { Username = "grace.flores", FullName = "Grace Flores", Role = "Housekeeping", IsActive = true, PasswordHash = HashPassword("Password123") });
            _users.Add(new UserRecord { Username = "ben.tan", FullName = "Ben Tan", Role = "Front Desk", IsActive = false, PasswordHash = HashPassword("Password123") });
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
            using (System.Security.Cryptography.SHA256 sha =
                System.Security.Cryptography.SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hash);
            }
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