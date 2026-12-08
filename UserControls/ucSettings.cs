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

            _saved = LoadSampleSettings(); // TODO: load the saved settings from your database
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

            if (!IsValidTin(tin))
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

            _saved = ReadSettings();

            // TODO: Save the settings to your database here.

            MessageBox.Show(
                "Settings saved for this session. Connect your database to save them permanently.",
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

        // TODO: Replace the sample settings with a query to your database.
        private SettingsData LoadSampleSettings()
        {
            return new SettingsData
            {
                HotelName = "Lumina Hotel",
                Address = "123 Sample Street, Sample City",
                Phone = "+63 82 555 0100",
                Email = "frontdesk@luminahotel.com",
                Tin = "123-456-789-000",
                CheckInTime = new TimeSpan(14, 0, 0),
                CheckOutTime = new TimeSpan(12, 0, 0),
                VatRate = 12m,
                DefaultPaymentMethod = "Cash",
                FreeCancelDays = 2,
                ReceiptFooter = "Thank you for staying with us!"
            };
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