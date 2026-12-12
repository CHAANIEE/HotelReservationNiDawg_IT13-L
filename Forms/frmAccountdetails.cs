using System;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Helpers;

namespace hotelReservation.Forms
{
    // Shows one staff account and saves changes to it.
    // Closes with DialogResult.OK only when the changes were saved.
    public partial class frmAccountdetails : Form
    {
        private readonly int _userId;
        private UserAccount _account;   // Loaded from the database when the form opens

        // Used by the Visual Studio designer. The app opens the form with a user id.
        public frmAccountdetails() : this(0)
        {
        }

        public frmAccountdetails(int userId)
        {
            InitializeComponent();
            _userId = userId;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (!DesignMode)
                LoadAccount();
        }

        // Reads the account fresh, so the form never saves over changes made since the list was loaded
        private void LoadAccount()
        {
            try
            {
                _account = UserService.Find(_userId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not load this account. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                Close();
                return;
            }

            if (_account == null)
            {
                MessageBox.Show("This account could not be found.", "Account Details",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                return;
            }

            txtUsername.Text = _account.Username;
            txtFullName.Text = _account.FullName;
            cmbRole.SelectedItem = _account.Role;
            chkActive.Checked = _account.IsActive;
            txtPassword.Clear();
            txtConfirmPassword.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_account == null)
                return;

            if (!Session.IsAdmin)
            {
                Warn("Administrator access is required to change user accounts.");
                return;
            }

            string fullName = txtFullName.Text.Trim();
            string role = cmbRole.SelectedItem as string;
            bool isActive = chkActive.Checked;

            // Existing accounts keep their password unless a new one is typed in both boxes
            bool changingPassword = txtPassword.Text.Length > 0 || txtConfirmPassword.Text.Length > 0;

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

            if (changingPassword)
            {
                string problem = UserService.CheckPassword(txtPassword.Text, txtConfirmPassword.Text);

                if (problem != null)
                {
                    Warn(problem);
                    txtPassword.Focus();
                    return;
                }
            }

            try
            {
                UserService.Update(_account.UserId, fullName, role, isActive,
                    changingPassword ? txtPassword.Text : null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("The account could not be saved. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show("Account for " + _account.Username + " saved.", "User Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Account Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}