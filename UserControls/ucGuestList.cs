using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;
using hotelReservation.Forms;

namespace hotelReservation.UserControls
{
    public partial class ucGuestList : UserControl
    {
        private readonly List<GuestData> _guests = new List<GuestData>();

        public ucGuestList()
        {
            InitializeComponent();

            dgvGuests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvGuests.MultiSelect = false;
            dgvGuests.CellDoubleClick += dgvGuests_CellDoubleClick;

            LoadGuests();
            RefreshGrid();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbSearchBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var form = new frmAddguest())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadGuests();
                    RefreshGrid();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            OpenEditForm();
        }

        private void dgvGuests_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenEditForm();
        }

        private void OpenEditForm()
        {
            GuestData guest = GetSelectedGuest();

            if (guest == null)
            {
                MessageBox.Show("Please select a guest to edit.", "No Guest Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new frmEditguest(guest))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadGuests();
                    RefreshGrid();
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            GuestData guest = GetSelectedGuest();

            if (guest == null)
            {
                MessageBox.Show("Please select a guest to delete.", "No Guest Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (guest.TotalStays > 0)
            {
                MessageBox.Show("Guests with past stays are kept on record and cannot be deleted.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete guest " + guest.FullName + " (" + guest.GuestId + ")?",
                "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                if (DbHelper.Execute("DELETE FROM guests WHERE guest_id=@id", new MySqlParameter("@id", guest.Id)) != 1)
                    throw new InvalidOperationException("The selected guest record no longer exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Guest could not be deleted. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LoadGuests();
            RefreshGrid();
        }

        private void LoadGuests()
        {
            _guests.Clear();

            DataTable table = DbHelper.GetTable("SELECT g.guest_id,g.full_name,g.phone,g.email,g.address,g.nationality,g.date_of_birth,g.id_type,g.id_number,g.guest_type,g.corporate_id,(SELECT COUNT(*) FROM reservations r WHERE r.guest_id=g.guest_id) total_stays FROM guests g ORDER BY g.full_name");

            foreach (DataRow row in table.Rows)
            {
                _guests.Add(new GuestData
                {
                    Id = Convert.ToInt64(row["guest_id"]),
                    FullName = row["full_name"].ToString(),
                    Phone = row["phone"].ToString(),
                    Email = row["email"].ToString(),
                    Address = row["address"].ToString(),
                    Nationality = row["nationality"].ToString(),
                    DateOfBirth = row["date_of_birth"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["date_of_birth"]),
                    IdType = row["id_type"].ToString(),
                    IdNumber = row["id_number"].ToString(),
                    GuestType = row["guest_type"].ToString(),
                    CorporateId = row["corporate_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["corporate_id"]),
                    TotalStays = Convert.ToInt32(row["total_stays"])
                });
            }
        }

        private void RefreshGrid()
        {
            string field = cmbSearchBy.SelectedItem != null
                ? cmbSearchBy.SelectedItem.ToString()
                : "All";
            string keyword = txtSearch.Text.Trim();

            dgvGuests.Rows.Clear();

            foreach (GuestData guest in _guests
                .Where(g => MatchesSearch(g, field, keyword))
                .OrderBy(g => g.FullName))
            {
                int row = dgvGuests.Rows.Add(
                    guest.GuestId,
                    guest.FullName,
                    guest.Phone,
                    string.IsNullOrEmpty(guest.Email) ? "-" : guest.Email,
                    guest.IdType,
                    guest.GuestType,
                    guest.TotalStays);

                dgvGuests.Rows[row].Tag = guest;
            }
        }

        private bool MatchesSearch(GuestData guest, string field, string keyword)
        {
            if (keyword.Length == 0) return true;

            switch (field)
            {
                case "Guest ID":
                    return ContainsText(guest.GuestId, keyword);
                case "Name":
                    return ContainsText(guest.FullName, keyword);
                case "Phone":
                    return ContainsText(guest.Phone, keyword);
                case "Email":
                    return ContainsText(guest.Email, keyword);
                default:
                    return ContainsText(guest.GuestId, keyword)
                        || ContainsText(guest.FullName, keyword)
                        || ContainsText(guest.Phone, keyword)
                        || ContainsText(guest.Email, keyword);
            }
        }

        private static bool ContainsText(string text, string keyword)
        {
            return text.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private GuestData GetSelectedGuest()
        {
            if (dgvGuests.SelectedRows.Count == 0)
                return null;

            return dgvGuests.SelectedRows[0].Tag as GuestData;
        }

        private void ucGuestList_Load(object sender, EventArgs e)
        {

        }
    }
}