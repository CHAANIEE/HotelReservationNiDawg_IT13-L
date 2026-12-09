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

namespace hotelReservation.UserControls
{
    public partial class ucGuestList : UserControl
    {
        private class GuestRecord
        {
            public string GuestId { get; set; }
            public string FullName { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string IdType { get; set; }
            public string IdNumber { get; set; }
            public int TotalStays { get; set; }
        }

        private readonly List<GuestRecord> _guests = new List<GuestRecord>();
        private GuestRecord _editing; // null while adding a new guest
        private int _nextGuestNumber = 1007;

        public ucGuestList()
        {
            InitializeComponent();

            LoadGuests();
            RefreshGrid();
            ClearDetails();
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
            ClearDetails();
            txtFullName.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            GuestRecord guest = GetSelectedGuest();

            if (guest == null)
            {
                MessageBox.Show(
                    "Please select a guest to edit.",
                    "No Guest Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowGuest(guest);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            GuestRecord guest = GetSelectedGuest();

            if (guest == null)
            {
                MessageBox.Show(
                    "Please select a guest to delete.",
                    "No Guest Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (guest.TotalStays > 0)
            {
                MessageBox.Show(
                    "Guests with past stays are kept on record and cannot be deleted.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete guest " + guest.FullName + " (" + guest.GuestId + ")?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            int guestId;
            if (int.TryParse(guest.GuestId.Replace("G-", ""), out guestId))
                DbHelper.Execute("DELETE FROM guests WHERE guest_id = @id", new MySqlParameter("@id", guestId));

            _guests.Remove(guest);

            if (_editing == guest)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadGuests();
            RefreshGrid();
        }

        private void btnSaveGuest_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string idNumber = txtIdNumber.Text.Trim();

            if (fullName.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the guest's full name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtFullName.Focus();
                return;
            }

            if (!IsValidPhone(phone))
            {
                MessageBox.Show(
                    "Please enter a valid phone number (at least 7 digits).",
                    "Invalid Phone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtPhone.Focus();
                return;
            }

            if (email.Length > 0 && !IsValidEmail(email))
            {
                MessageBox.Show(
                    "Please enter a valid email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtEmail.Focus();
                return;
            }

            if (cmbIdType.SelectedItem == null || idNumber.Length == 0)
            {
                MessageBox.Show(
                    "Please select an ID type and enter the ID number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtIdNumber.Focus();
                return;
            }

            string phoneDigits = DigitsOnly(phone);

            bool phoneTaken = _guests.Any(g =>
                g != _editing &&
                DigitsOnly(g.Phone) == phoneDigits);

            if (phoneTaken)
            {
                MessageBox.Show(
                    "Another guest already uses this phone number.",
                    "Duplicate Phone",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtPhone.Focus();
                return;
            }

            bool isNew = _editing == null;
            GuestRecord guest = isNew
                ? new GuestRecord { TotalStays = 0 }
                : _editing;

            guest.FullName = fullName;
            guest.Phone = phone;
            guest.Email = email;
            guest.IdType = cmbIdType.SelectedItem.ToString();
            guest.IdNumber = idNumber;

            if (isNew)
                _guests.Add(guest);

            var parameters = new[]
            {
                new MySqlParameter("@name", guest.FullName), new MySqlParameter("@phone", guest.Phone),
                new MySqlParameter("@email", (object)guest.Email ?? DBNull.Value), new MySqlParameter("@idType", guest.IdType),
                new MySqlParameter("@idNumber", guest.IdNumber)
            };
            int guestId;
            if (isNew)
            {
                long id = DbHelper.InsertAndGetId("INSERT INTO guests (full_name, phone, email, id_type, id_number) VALUES (@name,@phone,@email,@idType,@idNumber)", parameters);
                guest.GuestId = "G-" + id.ToString("0000");
            }
            else if (int.TryParse(guest.GuestId.Replace("G-", ""), out guestId))
            {
                DbHelper.Execute("UPDATE guests SET full_name=@name, phone=@phone, email=@email, id_type=@idType, id_number=@idNumber WHERE guest_id=@id", parameters.Concat(new[] { new MySqlParameter("@id", guestId) }).ToArray());
            }

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Guest " + guest.GuestId + " saved.",
                "Guest Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void LoadGuests()
        {
            _guests.Clear();
            DataTable table = DbHelper.GetTable("SELECT g.guest_id, g.full_name, g.phone, g.email, g.id_type, g.id_number, COUNT(r.reservation_id) total_stays FROM guests g LEFT JOIN reservations r ON r.guest_id=g.guest_id GROUP BY g.guest_id,g.full_name,g.phone,g.email,g.id_type,g.id_number");
            foreach (DataRow row in table.Rows)
                _guests.Add(new GuestRecord { GuestId = "G-" + Convert.ToInt64(row["guest_id"]).ToString("0000"), FullName = row["full_name"].ToString(), Phone = row["phone"].ToString(), Email = row["email"].ToString(), IdType = row["id_type"].ToString(), IdNumber = row["id_number"].ToString(), TotalStays = Convert.ToInt32(row["total_stays"]) });
        }

        private void RefreshGrid()
        {
            string field = cmbSearchBy.SelectedItem != null
                ? cmbSearchBy.SelectedItem.ToString()
                : "All";
            string keyword = txtSearch.Text.Trim();

            dgvGuests.Rows.Clear();

            foreach (GuestRecord guest in _guests
                .Where(g => MatchesSearch(g, field, keyword))
                .OrderBy(g => g.FullName))
            {
                int row = dgvGuests.Rows.Add(
                    guest.GuestId,
                    guest.FullName,
                    guest.Phone,
                    string.IsNullOrEmpty(guest.Email) ? "-" : guest.Email,
                    guest.IdType,
                    guest.TotalStays
                );

                dgvGuests.Rows[row].Tag = guest;
            }
        }

        private bool MatchesSearch(GuestRecord guest, string field, string keyword)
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

        private bool IsValidPhone(string phone)
        {
            int digits = 0;

            foreach (char c in phone)
            {
                if (char.IsDigit(c))
                    digits++;
                else if (c != '+' && c != '-' && c != ' ')
                    return false;
            }

            return digits >= 7;
        }

        private bool IsValidEmail(string email)
        {
            int at = email.IndexOf('@');
            return at > 0 && email.IndexOf('.', at) > at + 1;
        }

        private string DigitsOnly(string text)
        {
            return new string(text.Where(c => char.IsDigit(c)).ToArray());
        }

        private GuestRecord GetSelectedGuest()
        {
            if (dgvGuests.SelectedRows.Count == 0)
                return null;

            return dgvGuests.SelectedRows[0].Tag as GuestRecord;
        }

        private void ShowGuest(GuestRecord guest)
        {
            _editing = guest;

            txtGuestId.Text = guest.GuestId;
            txtFullName.Text = guest.FullName;
            txtPhone.Text = guest.Phone;
            txtEmail.Text = guest.Email;
            cmbIdType.SelectedItem = guest.IdType;
            txtIdNumber.Text = guest.IdNumber;
            txtTotalStays.Text = guest.TotalStays.ToString();
        }

        private void ClearDetails()
        {
            _editing = null;

            txtGuestId.Text = "Auto-generated";
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            cmbIdType.SelectedIndex = 0;
            txtIdNumber.Clear();
            txtTotalStays.Text = "0";
        }
    }
}