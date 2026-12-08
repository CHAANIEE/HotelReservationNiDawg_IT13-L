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
            catch (Exception ex)
            {
                ShowWarning("Database error: " + ex.Message);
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

            if (!PasswordHasher.Verify(password, row["password_hash"].ToString()))
                return null;

            User user;

            if (row["role"].ToString() == "Admin")
                user = new HotelManager();
            else
                user = new FrontDeskStaff();

            user.UserId = Convert.ToInt32(row["user_id"]);
            user.Username = row["username"].ToString();
            user.FullName = row["full_name"].ToString();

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
    }
}