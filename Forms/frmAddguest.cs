using hotelReservation.Data;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmAddguest : Form
    {
        public frmAddguest()
        {
            InitializeComponent();

            GuestHelper.LoadLookups(cmbIdType, cmbGuestType, cmbCorporate);
            txtTotalStays.Text = "0";
            dtpDateOfBirth.Checked = false;

            btnSaveGuest.Click += BtnSaveGuest_Click;
        }

        private void BtnSaveGuest_Click(object sender, EventArgs e)
        {
            var guest = new GuestData
            {
                FullName = NameParts.Join(txtFirstName.Text, txtMiddleName.Text, txtLastName.Text),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Nationality = txtNationality.Text.Trim(),
                DateOfBirth = dtpDateOfBirth.Checked ? (DateTime?)dtpDateOfBirth.Value.Date : null,
                IdType = cmbIdType.SelectedItem as string,
                IdNumber = txtIdNumber.Text.Trim(),
                GuestType = cmbGuestType.SelectedItem as string,
                CorporateId = GuestHelper.SelectedCorporate(cmbCorporate)
            };

            if (GuestHelper.Save(guest, true))
                DialogResult = DialogResult.OK;
        }
    }

    // Keep these classes below the form class so the Designer still works.
    public class GuestData
    {
        public long Id { get; set; }
        public string GuestId { get { return "G-" + Id.ToString("0000"); } }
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
        public int TotalStays { get; set; }
    }

    internal static class GuestHelper
    {
        public static void LoadLookups(ComboBox idType, ComboBox guestType, ComboBox corporate)
        {
            LoadIdTypes(idType);

            guestType.Items.Clear();
            guestType.Items.AddRange(new object[] { "Regular", "VIP", "Corporate", "TravelAgency" });
            guestType.SelectedItem = "Regular";

            DataTable companies = DbHelper.GetTable("SELECT corporate_id, company_name FROM corporate_clients ORDER BY company_name");
            DataRow none = companies.NewRow();
            none["corporate_id"] = DBNull.Value;
            none["company_name"] = "(None)";
            companies.Rows.InsertAt(none, 0);

            corporate.DisplayMember = "company_name";
            corporate.ValueMember = "corporate_id";
            corporate.DataSource = companies;
        }

        // Reads the allowed ID types from the database column
        private static void LoadIdTypes(ComboBox combo)
        {
            object value = DbHelper.Scalar("SELECT COLUMN_TYPE FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='guests' AND COLUMN_NAME='id_type'");
            string columnType = value is byte[] bytes ? Encoding.UTF8.GetString(bytes) : Convert.ToString(value);
            combo.Items.Clear();

            if (columnType.StartsWith("enum", StringComparison.OrdinalIgnoreCase))
            {
                foreach (Match match in Regex.Matches(columnType, "'((?:[^']|'')*)'"))
                    combo.Items.Add(match.Groups[1].Value.Replace("''", "'"));
            }
            else
            {
                combo.Items.AddRange(new object[] { "Passport", "Driver's License", "National ID", "Other" });
            }

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        public static int? SelectedCorporate(ComboBox combo)
        {
            if (combo.SelectedValue == null || combo.SelectedValue == DBNull.Value)
                return null;

            return Convert.ToInt32(combo.SelectedValue);
        }

        public static bool Save(GuestData guest, bool isNew)
        {
            if (!IsValid(guest))
                return false;

            var parameters = new[]
            {
                new MySqlParameter("@name", guest.FullName),
                new MySqlParameter("@phone", guest.Phone),
                new MySqlParameter("@email", OrNull(guest.Email)),
                new MySqlParameter("@address", OrNull(guest.Address)),
                new MySqlParameter("@nationality", OrNull(guest.Nationality)),
                new MySqlParameter("@dateOfBirth", guest.DateOfBirth.HasValue ? (object)guest.DateOfBirth.Value : DBNull.Value),
                new MySqlParameter("@idType", guest.IdType),
                new MySqlParameter("@idNumber", guest.IdNumber),
                new MySqlParameter("@guestType", guest.GuestType),
                new MySqlParameter("@corporateId", guest.CorporateId.HasValue ? (object)guest.CorporateId.Value : DBNull.Value)
            };

            try
            {
                if (isNew)
                {
                    guest.Id = DbHelper.InsertAndGetId("INSERT INTO guests (full_name,phone,email,address,nationality,date_of_birth,id_type,id_number,guest_type,corporate_id) VALUES (@name,@phone,@email,@address,@nationality,@dateOfBirth,@idType,@idNumber,@guestType,@corporateId)", parameters);
                }
                else if (DbHelper.Execute("UPDATE guests SET full_name=@name,phone=@phone,email=@email,address=@address,nationality=@nationality,date_of_birth=@dateOfBirth,id_type=@idType,id_number=@idNumber,guest_type=@guestType,corporate_id=@corporateId WHERE guest_id=@id",
                    parameters.Concat(new[] { new MySqlParameter("@id", guest.Id) }).ToArray()) != 1)
                {
                    throw new InvalidOperationException("The selected guest record no longer exists.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Guest could not be saved. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Guest " + guest.GuestId + " saved.", "Guest Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private static bool IsValid(GuestData guest)
        {
            if (guest.FullName.Length == 0)
                return Warn("Please enter the guest's first and last name.");

            if (guest.FullName.Length > 120 || guest.Phone.Length > 30 || guest.Email.Length > 100 ||
                guest.Address.Length > 255 || guest.Nationality.Length > 50 || guest.IdNumber.Length > 60)
                return Warn("One or more fields are too long.");

            if (guest.Phone.Count(char.IsDigit) < 7 ||
                guest.Phone.Any(c => !char.IsDigit(c) && c != '+' && c != '-' && c != ' '))
                return Warn("Please enter a valid phone number (at least 7 digits).");

            int at = guest.Email.IndexOf('@');
            if (guest.Email.Length > 0 && !(at > 0 && guest.Email.IndexOf('.', at) > at + 1))
                return Warn("Please enter a valid email address.");

            if (guest.IdType == null || guest.IdNumber.Length == 0)
                return Warn("Please select an ID type and enter the ID number.");

            if (guest.GuestType == null)
                return Warn("Please select a guest type.");

            return true;
        }

        private static object OrNull(string text)
        {
            return string.IsNullOrEmpty(text) ? (object)DBNull.Value : text;
        }

        private static bool Warn(string message)
        {
            MessageBox.Show(message, "Check Guest Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }
    }

    // Splits and joins the single full_name column. Also used by frmEditguest.
    internal static class NameParts
    {
        private static readonly string[] Particles = { "de", "del", "dela", "delos", "la", "los", "san", "santa", "van", "von" };
        private static readonly string[] Suffixes = { "jr", "jr.", "sr", "sr.", "ii", "iii", "iv" };

        public static string Join(string first, string middle, string last)
        {
            if (string.IsNullOrWhiteSpace(first) || string.IsNullOrWhiteSpace(last))
                return ""; // the existing check then asks for the name

            string all = first + " " + middle + " " + last;
            return string.Join(" ", all.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));
        }

        public static void Split(string fullName, TextBox first, TextBox middle, TextBox last)
        {
            List<string> words = (fullName ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList();
            string suffix = "";

            if (words.Count > 2 && Suffixes.Contains(words.Last().ToLowerInvariant()))
            {
                suffix = " " + words.Last();
                words.RemoveAt(words.Count - 1);
            }

            last.Text = words.Count > 1 ? TakeSurname(words) + suffix : "";
            middle.Text = words.Count > 1 ? TakeSurname(words) : "";
            first.Text = string.Join(" ", words);
        }

        // Takes the last surname off the list, including words like "Dela" or "De la"
        private static string TakeSurname(List<string> words)
        {
            int start = words.Count - 1;
            while (start > 1 && Particles.Contains(words[start - 1].ToLowerInvariant()))
                start--;

            string surname = string.Join(" ", words.Skip(start));
            words.RemoveRange(start, words.Count - start);
            return surname;
        }
    }
}