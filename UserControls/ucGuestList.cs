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
            public string Address { get; set; }
            public string Nationality { get; set; }
            public DateTime? DateOfBirth { get; set; }
            public string IdType { get; set; }
            public string IdNumber { get; set; }
            public string GuestType { get; set; }
            public int? CorporateId { get; set; }
            public string CorporateName { get; set; }
            public int TotalStays { get; set; }
        }

        private readonly List<GuestRecord> _guests = new List<GuestRecord>();
        private GuestRecord _editing; // null while adding a new guest
        public ucGuestList()
        {
            InitializeComponent();

            LoadLookups();
            LoadGuests();
            RefreshGrid();
            ClearDetails();
        }

        private void LoadLookups()
        {
            cmbGuestType.Items.Clear();
            cmbGuestType.Items.AddRange(new object[] { "Regular", "VIP", "Corporate", "TravelAgency" });
            cmbCorporate.DisplayMember = "company_name";
            cmbCorporate.ValueMember = "corporate_id";
            DataTable companies = DbHelper.GetTable("SELECT corporate_id, company_name FROM corporate_clients ORDER BY company_name");
            DataRow none = companies.NewRow();
            none["corporate_id"] = DBNull.Value;
            none["company_name"] = "(None)";
            companies.Rows.InsertAt(none, 0);
            cmbCorporate.DataSource = companies;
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
            if (!int.TryParse(guest.GuestId.Replace("G-", ""), out guestId))
                return;

            try
            {
                if (DbHelper.Execute("DELETE FROM guests WHERE guest_id = @id", new MySqlParameter("@id", guestId)) != 1)
                    throw new InvalidOperationException("The selected guest record no longer exists.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Guest could not be deleted. The record may be referenced by a reservation. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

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
            string address = txtAddress.Text.Trim();
            string nationality = txtNationality.Text.Trim();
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

            if (fullName.Length > 120 || phone.Length > 30 || email.Length > 100 || address.Length > 255 || nationality.Length > 50 || idNumber.Length > 60)
            {
                MessageBox.Show("One or more guest fields exceed the maximum length defined by the database.", "Invalid Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (cmbGuestType.SelectedItem == null)
            {
                MessageBox.Show("Please select a guest type.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            bool isNew = _editing == null;
            GuestRecord guest = isNew
                ? new GuestRecord { TotalStays = 0 }
                : _editing;

            guest.FullName = fullName;
            guest.Phone = phone;
            guest.Email = email;
            guest.Address = address;
            guest.Nationality = nationality;
            guest.DateOfBirth = dtpDateOfBirth.Checked ? (DateTime?)dtpDateOfBirth.Value.Date : null;
            guest.IdType = cmbIdType.SelectedItem.ToString();
            guest.IdNumber = idNumber;
            guest.GuestType = cmbGuestType.SelectedItem.ToString();
            guest.CorporateId = cmbCorporate.SelectedValue == null || cmbCorporate.SelectedValue == DBNull.Value
                ? (int?)null
                : Convert.ToInt32(cmbCorporate.SelectedValue);

            var parameters = new[]
            {
                new MySqlParameter("@name", guest.FullName), new MySqlParameter("@phone", guest.Phone),
                new MySqlParameter("@email", string.IsNullOrEmpty(guest.Email) ? (object)DBNull.Value : guest.Email),
                new MySqlParameter("@address", string.IsNullOrEmpty(guest.Address) ? (object)DBNull.Value : guest.Address),
                new MySqlParameter("@nationality", string.IsNullOrEmpty(guest.Nationality) ? (object)DBNull.Value : guest.Nationality),
                new MySqlParameter("@dateOfBirth", guest.DateOfBirth.HasValue ? (object)guest.DateOfBirth.Value : DBNull.Value),
                new MySqlParameter("@idType", guest.IdType), new MySqlParameter("@idNumber", guest.IdNumber),
                new MySqlParameter("@guestType", guest.GuestType),
                new MySqlParameter("@corporateId", guest.CorporateId.HasValue ? (object)guest.CorporateId.Value : DBNull.Value)
            };
            try
            {
                if (isNew)
                {
                    long id = DbHelper.InsertAndGetId("INSERT INTO guests (full_name, phone, email, address, nationality, date_of_birth, id_type, id_number, guest_type, corporate_id) VALUES (@name,@phone,@email,@address,@nationality,@dateOfBirth,@idType,@idNumber,@guestType,@corporateId)", parameters);
                    guest.GuestId = "G-" + id.ToString("0000");
                    _guests.Add(guest);
                }
                else
                {
                    int guestId;
                    if (!int.TryParse(guest.GuestId.Replace("G-", ""), out guestId) ||
                        DbHelper.Execute("UPDATE guests SET full_name=@name, phone=@phone, email=@email, address=@address, nationality=@nationality, date_of_birth=@dateOfBirth, id_type=@idType, id_number=@idNumber, guest_type=@guestType, corporate_id=@corporateId WHERE guest_id=@id", parameters.Concat(new[] { new MySqlParameter("@id", guestId) }).ToArray()) != 1)
                        throw new InvalidOperationException("The selected guest record no longer exists.");
                }
            }
            catch (Exception ex)
            {
                LoadGuests();
                RefreshGrid();
                MessageBox.Show("Guest could not be saved. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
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
            DataTable table = DbHelper.GetTable("SELECT g.guest_id,g.full_name,g.phone,g.email,g.address,g.nationality,g.date_of_birth,g.id_type,g.id_number,g.guest_type,g.corporate_id,c.company_name,(SELECT COUNT(*) FROM reservations r WHERE r.guest_id=g.guest_id) total_stays FROM guests g LEFT JOIN corporate_clients c ON c.corporate_id=g.corporate_id ORDER BY g.full_name");
            foreach (DataRow row in table.Rows)
                _guests.Add(new GuestRecord { GuestId = "G-" + Convert.ToInt64(row["guest_id"]).ToString("0000"), FullName = row["full_name"].ToString(), Phone = row["phone"].ToString(), Email = row["email"].ToString(), Address = row["address"].ToString(), Nationality = row["nationality"].ToString(), DateOfBirth = row["date_of_birth"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(row["date_of_birth"]), IdType = row["id_type"].ToString(), IdNumber = row["id_number"].ToString(), GuestType = row["guest_type"].ToString(), CorporateId = row["corporate_id"] == DBNull.Value ? (int?)null : Convert.ToInt32(row["corporate_id"]), CorporateName = row["company_name"].ToString(), TotalStays = Convert.ToInt32(row["total_stays"]) });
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
                    guest.GuestType,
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
            txtAddress.Text = guest.Address;
            txtNationality.Text = guest.Nationality;
            dtpDateOfBirth.Checked = guest.DateOfBirth.HasValue;
            if (guest.DateOfBirth.HasValue) dtpDateOfBirth.Value = guest.DateOfBirth.Value;
            cmbIdType.SelectedItem = guest.IdType;
            txtIdNumber.Text = guest.IdNumber;
            cmbGuestType.SelectedItem = guest.GuestType;
            cmbCorporate.SelectedValue = guest.CorporateId.HasValue ? (object)guest.CorporateId.Value : DBNull.Value;
            txtTotalStays.Text = guest.TotalStays.ToString();
        }

        private void ClearDetails()
        {
            _editing = null;

            txtGuestId.Text = "Auto-generated";
            txtFullName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtNationality.Clear();
            dtpDateOfBirth.Value = DateTime.Today;
            dtpDateOfBirth.Checked = false;
            cmbIdType.SelectedIndex = 0;
            txtIdNumber.Clear();
            cmbGuestType.SelectedItem = "Regular";
            cmbCorporate.SelectedIndex = 0;
            txtTotalStays.Text = "0";
        }
    }
}