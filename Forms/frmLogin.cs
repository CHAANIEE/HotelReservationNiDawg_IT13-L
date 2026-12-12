using System;
using System.Data;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Helpers;
using hotelReservation.Models;
using MySql.Data.MySqlClient;

namespace hotelReservation.Forms
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
            AcceptButton = btnSignin;   // Enter key signs in
        }

        private void btnSignin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (!Validator.IsRequired(username) || !Validator.IsRequired(password))
            {
                ShowWarning("Please enter your username and password.");
                return;
            }

            User user;

            try
            {
                user = FindUser(username, password);
            }
            catch
            {
                ShowWarning("Unable to connect to the database. Please check the database configuration and try again.");
                return;
            }

            if (user == null)
            {
                ShowWarning("Incorrect username or password.");
                txtPassword.Clear();
                txtPassword.Focus();
                return;
            }

            Session.Login(user);
            OpenMainForm();
        }

        // Returns null if the username or password is wrong
        private User FindUser(string username, string password)
        {
            DataTable table = DbHelper.GetTable(
                "SELECT user_id, username, password_hash, full_name, role " +
                "FROM users WHERE username = @username AND is_active = 1",
                new MySqlParameter("@username", username));

            if (table.Rows.Count == 0)
                return null;

            DataRow row = table.Rows[0];

            string storedHash = row["password_hash"].ToString();

            bool passwordMatches = PasswordHasher.Verify(password, storedHash);

            if (!passwordMatches)
                return null;

            User user;
            string role = row["role"].ToString();
            if (role == "Admin")
                user = new HotelManager();
            else if (role == "FrontDesk")
                user = new FrontDeskStaff();
            else
                return null;

            user.UserId = Convert.ToInt32(row["user_id"]);
            user.Username = row["username"].ToString();
            user.FullName = row["full_name"].ToString();
            user.IsActive = true;

            if (PasswordHasher.NeedsUpgrade(storedHash))
            {
                try
                {
                    DbHelper.Execute("UPDATE users SET password_hash=@hash WHERE user_id=@id AND password_hash=@oldHash",
                        new MySqlParameter("@hash", PasswordHasher.Hash(password)),
                        new MySqlParameter("@id", user.UserId),
                        new MySqlParameter("@oldHash", storedHash));
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Your password was verified, but the stored password hash could not be upgraded. Contact an administrator if this continues.\n\n" + ex.Message,
                        "Password Hash Upgrade",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }

            return user;
        }

        private void OpenMainForm()
        {
            Hide();

            using (var main = new frmMain())
            {
                main.ShowDialog();
            }

            if (Session.IsLoggedIn)
            {
                Close();    // main window was closed, so exit
            }
            else
            {
                txtPassword.Clear();
                Show();     // user logged out
                txtUsername.Focus();
            }
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void linkForgot_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            MessageBox.Show(
                "Please contact your administrator to reset your password.",
                "Forgot Password",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void linkFirstTimeSetup_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                long userCount = Convert.ToInt64(DbHelper.Scalar("SELECT COUNT(*) FROM users"));
                if (userCount != 0)
                {
                    ShowWarning("Initial administrator setup is available only before any user account has been created. Contact an existing administrator.");
                    return;
                }

                using (var setup = new frmInitialAdmin())
                {
                    if (setup.ShowDialog(this) == DialogResult.OK)
                    {
                        txtUsername.Text = setup.CreatedUsername;
                        txtPassword.Clear();
                        txtPassword.Focus();
                        MessageBox.Show("The initial administrator account was created. Sign in with the password you just set.",
                            "Setup Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowWarning("Could not check or initialize the user database. Verify that MySQL is running, hotel_db has been created from Database/schema.sql, and App.config has the correct credentials. Details: " + ex.Message);
            }
        }

        private sealed class frmInitialAdmin : Form
        {
            private readonly TextBox txtUsername = new TextBox();
            private readonly TextBox txtFullName = new TextBox();
            private readonly TextBox txtPassword = new TextBox();
            private readonly TextBox txtConfirmPassword = new TextBox();

            public string CreatedUsername { get; private set; }

            public frmInitialAdmin()
            {
                Text = "Create Initial Administrator";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ClientSize = new System.Drawing.Size(420, 330);
                Font = new System.Drawing.Font("Segoe UI", 9F);

                AddField("Username", txtUsername, 20);
                AddField("Full name", txtFullName, 75);
                AddField("Password (at least 8 characters)", txtPassword, 130);
                AddField("Confirm password", txtConfirmPassword, 185);
                txtPassword.UseSystemPasswordChar = true;
                txtConfirmPassword.UseSystemPasswordChar = true;

                var create = new Button
                {
                    Text = "Create Administrator",
                    Location = new System.Drawing.Point(190, 250),
                    Size = new System.Drawing.Size(210, 38)
                };
                create.Click += Create_Click;
                var cancel = new Button
                {
                    Text = "Cancel",
                    Location = new System.Drawing.Point(20, 250),
                    Size = new System.Drawing.Size(100, 38),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(create);
                Controls.Add(cancel);
                AcceptButton = create;
                CancelButton = cancel;
            }

            private void AddField(string caption, TextBox textBox, int top)
            {
                Controls.Add(new Label
                {
                    Text = caption,
                    AutoSize = true,
                    Location = new System.Drawing.Point(20, top)
                });
                textBox.Location = new System.Drawing.Point(20, top + 20);
                textBox.Size = new System.Drawing.Size(380, 24);
                Controls.Add(textBox);
            }

            private void Create_Click(object sender, EventArgs e)
            {
                string username = txtUsername.Text.Trim();
                string fullName = txtFullName.Text.Trim();
                string password = txtPassword.Text;

                if (!IsValidUsername(username))
                {
                    ShowWarning("Username must be 4-50 characters and contain only letters, numbers, dots, or underscores.");
                    txtUsername.Focus();
                    return;
                }
                if (fullName.Length == 0 || fullName.Length > 100)
                {
                    ShowWarning("Enter a full name of no more than 100 characters.");
                    txtFullName.Focus();
                    return;
                }
                if (password.Length < 8 || password != txtConfirmPassword.Text)
                {
                    ShowWarning(password.Length < 8 ? "Password must be at least 8 characters." : "The passwords do not match.");
                    txtPassword.Focus();
                    return;
                }

                try
                {
                    using (var connection = DbHelper.GetConnection())
                    {
                        connection.Open();
                        using (var lockCommand = new MySqlCommand("SELECT GET_LOCK('hotelReservation.initial-admin', 10)", connection))
                        {
                            object lockResult = lockCommand.ExecuteScalar();
                            if (lockResult == null || lockResult == DBNull.Value || Convert.ToInt32(lockResult) != 1)
                                throw new InvalidOperationException("Could not acquire the initial setup lock. Try again.");
                        }

                        try
                        {
                            using (var countCommand = new MySqlCommand("SELECT COUNT(*) FROM users", connection))
                            {
                                if (Convert.ToInt64(countCommand.ExecuteScalar()) != 0)
                                    throw new InvalidOperationException("A user account was created while setup was in progress. Initial setup is now closed.");
                            }

                            using (var insertCommand = new MySqlCommand(
                                "INSERT INTO users(username,password_hash,full_name,role,is_active) VALUES(@username,@hash,@name,'Admin',1)", connection))
                            {
                                insertCommand.Parameters.AddWithValue("@username", username);
                                insertCommand.Parameters.AddWithValue("@hash", PasswordHasher.Hash(password));
                                insertCommand.Parameters.AddWithValue("@name", fullName);
                                insertCommand.ExecuteNonQuery();
                            }
                        }
                        finally
                        {
                            using (var releaseCommand = new MySqlCommand("SELECT RELEASE_LOCK('hotelReservation.initial-admin')", connection))
                                releaseCommand.ExecuteScalar();
                        }
                    }

                    CreatedUsername = username;
                    DialogResult = DialogResult.OK;
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, "Could not create the initial administrator. " + ex.Message,
                        "Setup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            private static bool IsValidUsername(string username)
            {
                if (username.Length < 4 || username.Length > 50)
                    return false;
                foreach (char character in username)
                {
                    if (!char.IsLetterOrDigit(character) && character != '.' && character != '_')
                        return false;
                }
                return true;
            }

            private void ShowWarning(string message)
            {
                MessageBox.Show(this, message, "Initial Administrator Setup", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                txtPassword.UseSystemPasswordChar = false; // Show password
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true; // Hide password
            }
        }
    }
}