using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;
using System.Collections.Generic;
using MySql.Data.MySqlClient;
using hotelReservation.Data;

namespace hotelReservation.UserControls
{
    public partial class ucSettings : UserControl
    {
        private class SettingsData
        {
            public string HotelName { get; set; }
            public string Address { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string Tin { get; set; }
            public TimeSpan CheckInTime { get; set; }
            public TimeSpan CheckOutTime { get; set; }
            public decimal VatRate { get; set; }
            public string DefaultPaymentMethod { get; set; }
            public int FreeCancelDays { get; set; }
            public string ReceiptFooter { get; set; }
        }

        private SettingsData _saved; // last saved values, used by Reset

        public ucSettings()
        {
            InitializeComponent();

            _saved = LoadSettings();
            ShowSettings(_saved);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string hotelName = txtHotelName.Text.Trim();
            string address = txtAddress.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string tin = txtTin.Text.Trim();

            if (hotelName.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the hotel name.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtHotelName.Focus();
                return;
            }

            if (address.Length == 0)
            {
                MessageBox.Show(
                    "Please enter the hotel address.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtAddress.Focus();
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

            if (tin.Length > 0 && !IsValidTin(tin))
            {
                MessageBox.Show(
                    "Please enter a valid TIN (9 to 12 digits), for example 123-456-789-000.",
                    "Invalid TIN",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtTin.Focus();
                return;
            }

            SettingsData settings = ReadSettings();
            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    SaveSetting(connection, transaction, "hotel_name", settings.HotelName);
                    SaveSetting(connection, transaction, "hotel_address", settings.Address);
                    SaveSetting(connection, transaction, "hotel_phone", settings.Phone);
                    SaveSetting(connection, transaction, "hotel_email", settings.Email);
                    SaveSetting(connection, transaction, "hotel_tin", settings.Tin);
                    SaveSetting(connection, transaction, "check_in_time", settings.CheckInTime.ToString());
                    SaveSetting(connection, transaction, "check_out_time", settings.CheckOutTime.ToString());
                    SaveSetting(connection, transaction, "tax_rate", settings.VatRate.ToString(CultureInfo.InvariantCulture));
                    SaveSetting(connection, transaction, "default_payment_method", settings.DefaultPaymentMethod);
                    SaveSetting(connection, transaction, "free_cancel_days", settings.FreeCancelDays.ToString(CultureInfo.InvariantCulture));
                    SaveSetting(connection, transaction, "receipt_footer", settings.ReceiptFooter);
                });
                _saved = settings;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Settings could not be saved. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            MessageBox.Show(
                "Settings saved.",
                "Settings Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Discard your changes and restore the last saved settings?",
                "Reset Settings",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            ShowSettings(_saved);
        }

        private SettingsData LoadSettings()
        {
            DataTable table = DbHelper.GetTable("SELECT setting_key, setting_value FROM settings");
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in table.Rows)
                values[row["setting_key"].ToString()] = row["setting_value"].ToString();

            TimeSpan checkIn;
            TimeSpan checkOut;
            decimal taxRate;
            int freeCancelDays;
            TimeSpan.TryParse(Get(values, "check_in_time", "14:00"), out checkIn);
            TimeSpan.TryParse(Get(values, "check_out_time", "12:00"), out checkOut);
            decimal.TryParse(Get(values, "tax_rate", "12"), NumberStyles.Number, CultureInfo.InvariantCulture, out taxRate);
            int.TryParse(Get(values, "free_cancel_days", "0"), out freeCancelDays);
            return new SettingsData
            {
                HotelName = Get(values, "hotel_name", ""),
                Address = Get(values, "hotel_address", ""),
                Phone = Get(values, "hotel_phone", ""),
                Email = Get(values, "hotel_email", ""),
                Tin = Get(values, "hotel_tin", ""),
                CheckInTime = checkIn,
                CheckOutTime = checkOut,
                VatRate = taxRate,
                DefaultPaymentMethod = Get(values, "default_payment_method", "Cash"),
                FreeCancelDays = freeCancelDays,
                ReceiptFooter = Get(values, "receipt_footer", "")
            };
        }

        private static string Get(Dictionary<string, string> values, string key, string fallback)
        {
            string value;
            return values.TryGetValue(key, out value) ? value : fallback;
        }

        private static void SaveSetting(MySqlConnection connection, MySqlTransaction transaction, string key, string value)
        {
            using (var command = new MySqlCommand("INSERT INTO settings(setting_key,setting_value) VALUES(@key,@value) ON DUPLICATE KEY UPDATE setting_value=VALUES(setting_value)", connection, transaction))
            {
                command.Parameters.AddWithValue("@key", key);
                command.Parameters.AddWithValue("@value", value ?? string.Empty);
                command.ExecuteNonQuery();
            }
        }

        private void ShowSettings(SettingsData settings)
        {
            txtHotelName.Text = settings.HotelName;
            txtAddress.Text = settings.Address;
            txtPhone.Text = settings.Phone;
            txtEmail.Text = settings.Email;
            txtTin.Text = settings.Tin;
            dtpCheckInTime.Value = DateTime.Today.Add(settings.CheckInTime);
            dtpCheckOutTime.Value = DateTime.Today.Add(settings.CheckOutTime);
            numVatRate.Value = settings.VatRate;
            cmbDefaultPayment.SelectedItem = settings.DefaultPaymentMethod;
            numFreeCancelDays.Value = settings.FreeCancelDays;
            txtReceiptFooter.Text = settings.ReceiptFooter;
        }

        private SettingsData ReadSettings()
        {
            return new SettingsData
            {
                HotelName = txtHotelName.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Tin = txtTin.Text.Trim(),
                CheckInTime = dtpCheckInTime.Value.TimeOfDay,
                CheckOutTime = dtpCheckOutTime.Value.TimeOfDay,
                VatRate = numVatRate.Value,
                DefaultPaymentMethod = cmbDefaultPayment.SelectedItem != null
                    ? cmbDefaultPayment.SelectedItem.ToString()
                    : "Cash",
                FreeCancelDays = (int)numFreeCancelDays.Value,
                ReceiptFooter = txtReceiptFooter.Text.Trim()
            };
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

        private bool IsValidTin(string tin)
        {
            int digits = 0;

            foreach (char c in tin)
            {
                if (char.IsDigit(c))
                    digits++;
                else if (c != '-')
                    return false;
            }

            return digits >= 9 && digits <= 12;
        }
    }
}