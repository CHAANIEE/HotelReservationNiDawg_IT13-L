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
    public partial class ucRates : UserControl
    {
        private class RateRecord
        {
            public string RoomType { get; set; }
            public decimal BaseRate { get; set; }
            public decimal WeekendRate { get; set; }
            public decimal ExtraGuestFee { get; set; }
            public DateTime EffectiveFrom { get; set; }
        }

        private readonly List<RateRecord> _rates = new List<RateRecord>();
        private RateRecord _editing; // null while adding a new rate

        public ucRates()
        {
            InitializeComponent();

            LoadSampleRates(); // TODO: remove when the database is connected
            RefreshGrid();
            ClearDetails();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearDetails();
            cmbRoomType.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            RateRecord rate = GetSelectedRate();

            if (rate == null)
            {
                MessageBox.Show(
                    "Please select a rate to edit.",
                    "No Rate Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (GetStatus(rate) != "Scheduled")
            {
                MessageBox.Show(
                    "Only scheduled rates can be edited. Current and past rates are kept as history.",
                    "Cannot Edit",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowRate(rate);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RateRecord rate = GetSelectedRate();

            if (rate == null)
            {
                MessageBox.Show(
                    "Please select a rate to delete.",
                    "No Rate Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (GetStatus(rate) != "Scheduled")
            {
                MessageBox.Show(
                    "Only scheduled rates can be deleted. Current and past rates are kept as history.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete the " + rate.RoomType + " rate starting " + rate.EffectiveFrom.ToString("MMM dd, yyyy") + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            // TODO: Delete the rate from your database here.

            _rates.Remove(rate);

            if (_editing == rate)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Reload the rates from your database here.
            RefreshGrid();
        }

        private void btnSaveRate_Click(object sender, EventArgs e)
        {
            if (cmbRoomType.SelectedItem == null)
            {
                MessageBox.Show(
                    "Please select a room type.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            decimal baseRate;
            if (!decimal.TryParse(txtBaseRate.Text.Trim(), out baseRate) || baseRate <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid base rate.",
                    "Invalid Rate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtBaseRate.Focus();
                return;
            }

            decimal weekendRate;
            if (!decimal.TryParse(txtWeekendRate.Text.Trim(), out weekendRate) || weekendRate <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid weekend rate.",
                    "Invalid Rate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtWeekendRate.Focus();
                return;
            }

            decimal extraGuestFee;
            if (!decimal.TryParse(txtExtraFee.Text.Trim(), out extraGuestFee) || extraGuestFee < 0)
            {
                MessageBox.Show(
                    "Please enter a valid extra guest fee (0 or more).",
                    "Invalid Fee",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtExtraFee.Focus();
                return;
            }

            string roomType = cmbRoomType.SelectedItem.ToString();
            DateTime effectiveFrom = dtpEffective.Value.Date;

            if (effectiveFrom < DateTime.Today)
            {
                MessageBox.Show(
                    "The effective date must be today or later. Past rates are kept as history.",
                    "Invalid Date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                dtpEffective.Focus();
                return;
            }

            bool sameDateExists = _rates.Any(r =>
                r != _editing &&
                r.RoomType == roomType &&
                r.EffectiveFrom.Date == effectiveFrom);

            if (sameDateExists)
            {
                MessageBox.Show(
                    "A " + roomType + " rate already starts on " + effectiveFrom.ToString("MMM dd, yyyy") + ".",
                    "Duplicate Rate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            bool isNew = _editing == null;
            RateRecord rate = isNew ? new RateRecord() : _editing;

            rate.RoomType = roomType;
            rate.BaseRate = baseRate;
            rate.WeekendRate = weekendRate;
            rate.ExtraGuestFee = extraGuestFee;
            rate.EffectiveFrom = effectiveFrom;

            if (isNew)
                _rates.Add(rate);

            // TODO: Save the rate to your database here.

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "The " + roomType + " rate was saved for this session. Connect your database to save it permanently.",
                "Rate Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample rates with a query to your database.
        private void LoadSampleRates()
        {
            _rates.Add(new RateRecord { RoomType = "Standard", BaseRate = 2300m, WeekendRate = 2600m, ExtraGuestFee = 300m, EffectiveFrom = DateTime.Today.AddDays(-395) });
            _rates.Add(new RateRecord { RoomType = "Standard", BaseRate = 2500m, WeekendRate = 2800m, ExtraGuestFee = 300m, EffectiveFrom = DateTime.Today.AddDays(-30) });
            _rates.Add(new RateRecord { RoomType = "Deluxe", BaseRate = 4000m, WeekendRate = 4500m, ExtraGuestFee = 500m, EffectiveFrom = DateTime.Today.AddDays(-30) });
            _rates.Add(new RateRecord { RoomType = "Deluxe", BaseRate = 4800m, WeekendRate = 5300m, ExtraGuestFee = 500m, EffectiveFrom = DateTime.Today.AddDays(30) });
            _rates.Add(new RateRecord { RoomType = "Family", BaseRate = 5000m, WeekendRate = 5500m, ExtraGuestFee = 400m, EffectiveFrom = DateTime.Today.AddDays(-30) });
            _rates.Add(new RateRecord { RoomType = "Suite", BaseRate = 6500m, WeekendRate = 7200m, ExtraGuestFee = 800m, EffectiveFrom = DateTime.Today.AddDays(-30) });
        }

        private void RefreshGrid()
        {
            string filter = cmbFilterType.SelectedItem != null
                ? cmbFilterType.SelectedItem.ToString()
                : "All";

            dgvRates.Rows.Clear();

            foreach (RateRecord rate in _rates
                .Where(r => filter == "All" || r.RoomType == filter)
                .OrderBy(r => r.RoomType)
                .ThenByDescending(r => r.EffectiveFrom))
            {
                int row = dgvRates.Rows.Add(
                    rate.RoomType,
                    FormatPeso(rate.BaseRate),
                    FormatPeso(rate.WeekendRate),
                    FormatPeso(rate.ExtraGuestFee),
                    rate.EffectiveFrom.ToString("MMM dd, yyyy"),
                    GetStatus(rate)
                );

                dgvRates.Rows[row].Tag = rate;
            }
        }

        // Current = the latest rate that has started for its room type.
        // Past = a rate that has started but was replaced by a newer one.
        // Scheduled = a rate that starts in the future.
        private string GetStatus(RateRecord rate)
        {
            if (rate.EffectiveFrom.Date > DateTime.Today)
                return "Scheduled";

            bool replaced = _rates.Any(r =>
                r.RoomType == rate.RoomType &&
                r.EffectiveFrom.Date <= DateTime.Today &&
                r.EffectiveFrom.Date > rate.EffectiveFrom.Date);

            return replaced ? "Past" : "Current";
        }

        private RateRecord GetSelectedRate()
        {
            if (dgvRates.SelectedRows.Count == 0)
                return null;

            return dgvRates.SelectedRows[0].Tag as RateRecord;
        }

        private void ShowRate(RateRecord rate)
        {
            _editing = rate;

            cmbRoomType.SelectedItem = rate.RoomType;
            txtBaseRate.Text = rate.BaseRate.ToString("0.00");
            txtWeekendRate.Text = rate.WeekendRate.ToString("0.00");
            txtExtraFee.Text = rate.ExtraGuestFee.ToString("0.00");
            dtpEffective.Value = rate.EffectiveFrom;
        }

        private void ClearDetails()
        {
            _editing = null;

            cmbRoomType.SelectedIndex = 0;
            txtBaseRate.Clear();
            txtWeekendRate.Clear();
            txtExtraFee.Text = "0.00";
            dtpEffective.Value = DateTime.Today;
        }

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}