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

            LoadSampleGuests(); // TODO: remove when the database is connected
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

            // TODO: Delete the guest from your database here.

            _guests.Remove(guest);

            if (_editing == guest)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Reload the guests from your database here.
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
                ? new GuestRecord { GuestId = NextGuestId(), TotalStays = 0 }
                : _editing;

            guest.FullName = fullName;
            guest.Phone = phone;
            guest.Email = email;
            guest.IdType = cmbIdType.SelectedItem.ToString();
            guest.IdNumber = idNumber;

            if (isNew)
                _guests.Add(guest);

            // TODO: Save the guest to your database here.

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Guest " + guest.GuestId + " saved for this session. Connect your database to save it permanently.",
                "Guest Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample guests with a query to your database.
        private void LoadSampleGuests()
        {
            _guests.Add(new GuestRecord { GuestId = "G-0001", FullName = "Maria Santos", Phone = "0917 555 0101", Email = "maria.santos@email.com", IdType = "Driver's License", IdNumber = "N01-12-345678", TotalStays = 3 });
            _guests.Add(new GuestRecord { GuestId = "G-0002", FullName = "Juan dela Cruz", Phone = "0918 555 0102", Email = "juan.delacruz@email.com", IdType = "UMID", IdNumber = "0123-4567890-1", TotalStays = 1 });
            _guests.Add(new GuestRecord { GuestId = "G-0003", FullName = "Liza Mendoza", Phone = "0919 555 0103", Email = "liza.mendoza@email.com", IdType = "PhilSys ID", IdNumber = "1234-5678-9012", TotalStays = 2 });
            _guests.Add(new GuestRecord { GuestId = "G-0004", FullName = "Carlo Ramos", Phone = "0920 555 0104", Email = "carlo.ramos@email.com", IdType = "Passport", IdNumber = "P1234567B", TotalStays = 1 });
            _guests.Add(new GuestRecord { GuestId = "G-0005", FullName = "Rosa Lim", Phone = "0921 555 0105", Email = "", IdType = "Driver's License", IdNumber = "D12-34-567890", TotalStays = 2 });
            _guests.Add(new GuestRecord { GuestId = "G-0006", FullName = "Dan Villanueva", Phone = "0922 555 0106", Email = "dan.villanueva@email.com", IdType = "Other", IdNumber = "ID-7788", TotalStays = 0 });
        }

        private string NextGuestId()
        {
            return "G-" + (_nextGuestNumber++).ToString("0000");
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