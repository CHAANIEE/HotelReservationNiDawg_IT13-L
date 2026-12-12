using System;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.Forms
{
    // Adds a new staff account. New accounts start as active.
    // Closes with DialogResult.OK only when the account was saved.
    public partial class frmAdduser : Form
    {
        public frmAdduser()
        {
            InitializeComponent();
            cmbRole.SelectedItem = UserService.RoleFrontDesk;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!Session.IsAdmin)
            {
                Warn("Administrator access is required to add user accounts.");
                return;
            }

            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.SelectedItem as string;
            string password = txtPassword.Text;

            if (!UserService.IsValidUsername(username))
            {
                Warn("Username must be at least 4 characters and use only letters, numbers, dots, or underscores.");
                txtUsername.Focus();
                return;
            }

            if (!UserService.IsValidFullName(fullName))
            {
                Warn("Please enter the full name (up to 100 characters).");
                txtFullName.Focus();
                return;
            }

            if (!UserService.IsValidRole(role))
            {
                Warn("Please select a role.");
                return;
            }

            string problem = UserService.CheckPassword(password, txtConfirmPassword.Text);

            if (problem != null)
            {
                Warn(problem);
                txtPassword.Focus();
                return;
            }

            try
            {
                if (UserService.UsernameExists(username))
                {
                    Warn("That username is already taken.");
                    txtUsername.Focus();
                    return;
                }

                UserService.Create(username, fullName, role, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The account could not be saved. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Account for " + username + " added.", "User Added",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Add User", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}