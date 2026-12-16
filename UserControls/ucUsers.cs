using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using hotelReservation.Data;
using hotelReservation.Forms;
using hotelReservation.Helpers;

namespace hotelReservation.UserControls
{
    public partial class ucUsers : UserControl
    {
        private const string RoleAll = "All";

        private readonly List<UserAccount> _users = new List<UserAccount>();

        public ucUsers()
        {
            InitializeComponent();

            // The list refreshes itself, so the manual button is not needed
            btnRefresh.Visible = false;
        }

        // Reloads the list. Only administrators can see accounts.
        public void RefreshData()
        {
            if (Session.IsAdmin)
                LoadUsers();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
                return;

            if (!Session.IsAdmin)
            {
                Enabled = false;
                MessageBox.Show(
                    "Administrator access is required to manage user accounts.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            RefreshData();
        }

        protected override void OnParentChanged(EventArgs e)
        {
            base.OnParentChanged(e);

            if (Parent != null)
            {
                Parent.Layout -= Parent_Layout;
                Parent.Layout += Parent_Layout;
            }
        }

        // Reloads when the main form calls BringToFront on this page
        private void Parent_Layout(object sender, LayoutEventArgs e)
        {
            if (e.AffectedControl == this && e.AffectedProperty == "ChildIndex"
                && Parent.Controls.GetChildIndex(this) == 0 && Visible && !DesignMode)
                RefreshData();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible && !DesignMode)
                RefreshData();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbRoleFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void dgvUsers_SelectionChanged(object sender, EventArgs e)
        {
            UpdateButtons();
        }

        private void dgvUsers_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenDetails();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
                return;

            using (var form = new frmAdduser())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                    RefreshData();
            }
        }

        // Kept because the designer file still refers to it
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            if (!RequireAdmin())
                return;

            RefreshData();
        }

        private void OpenDetails()
        {
            if (!RequireAdmin())
                return;

            UserAccount user = SelectedUser;

            if (user == null)
            {
                Warn("Please select a user first.");
                return;
            }

            using (var form = new frmAccountdetails(user.UserId))
            {
                form.ShowDialog(this);
            }

            RefreshData();
        }

        private void LoadUsers()
        {
            _users.Clear();

            try
            {
                _users.AddRange(UserService.LoadAll());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not load user accounts. " + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            RefreshGrid();
        }

        private void RefreshGrid()
        {
            int? selectedId = SelectedUser == null
                ? (int?)null
                : SelectedUser.UserId;

            string role = cmbRoleFilter.SelectedItem as string ?? RoleAll;
            string keyword = txtSearch.Text.Trim();

            dgvUsers.Rows.Clear();

            foreach (UserAccount user in _users
                .Where(u => (role == RoleAll || u.Role == role)
                    && Matches(u, keyword))
                .OrderBy(u => u.Username))
            {
                int index = dgvUsers.Rows.Add(
                    user.Username,
                    user.FullName,
                    user.Role,
                    user.IsActive ? "Active" : "Inactive");

                dgvUsers.Rows[index].Tag = user;

                if (selectedId.HasValue &&
                    user.UserId == selectedId.Value)
                {
                    dgvUsers.Rows[index].Selected = true;
                }
            }

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            bool hasSelection = SelectedUser != null;
        }

        private UserAccount SelectedUser
        {
            get
            {
                if (dgvUsers.SelectedRows.Count == 0)
                    return null;

                return dgvUsers.SelectedRows[0].Tag as UserAccount;
            }
        }

        private static bool Matches(UserAccount user, string keyword)
        {
            return keyword.Length == 0
                || Contains(user.Username, keyword)
                || Contains(user.FullName, keyword);
        }

        private static bool Contains(string text, string keyword)
        {
            return text != null &&
                text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private static bool RequireAdmin()
        {
            if (Session.IsAdmin)
                return true;

            Warn("Administrator access is required to manage user accounts.");
            return false;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(
                message,
                "Users",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }
}