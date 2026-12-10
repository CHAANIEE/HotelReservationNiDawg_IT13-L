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

            LoadLookups();
            LoadRates();
            RefreshGrid();
            ClearDetails();
        }

        private void LoadLookups()
        {
            cmbRoomType.Items.Clear();
            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("All");
            foreach (DataRow row in DbHelper.GetTable("SELECT type_name FROM room_types ORDER BY type_name").Rows)
            {
                string typeName = row["type_name"].ToString();
                cmbRoomType.Items.Add(typeName);
                cmbFilterType.Items.Add(typeName);
            }
            cmbFilterType.SelectedIndex = 0;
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

            DbHelper.Execute("DELETE rr FROM room_rates rr JOIN room_types rt ON rt.room_type_id=rr.room_type_id WHERE rt.type_name=@type AND rr.effective_from=@date", new MySqlParameter("@type", rate.RoomType), new MySqlParameter("@date", rate.EffectiveFrom));

            _rates.Remove(rate);

            if (_editing == rate)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRates();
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
            string originalRoomType = isNew ? null : rate.RoomType;
            DateTime originalEffectiveFrom = isNew ? DateTime.MinValue : rate.EffectiveFrom;

            rate.RoomType = roomType;
            rate.BaseRate = baseRate;
            rate.WeekendRate = weekendRate;
            rate.ExtraGuestFee = extraGuestFee;
            rate.EffectiveFrom = effectiveFrom;

            if (isNew)
                _rates.Add(rate);

            if (isNew)
            {
                DbHelper.Execute("INSERT INTO room_rates(room_type_id,rate_plan_id,base_rate,weekend_rate,extra_guest_fee,effective_from) SELECT rt.room_type_id,rp.rate_plan_id,@base,@weekend,@extra,@date FROM room_types rt CROSS JOIN rate_plans rp WHERE rt.type_name=@type AND rp.plan_name='Standard Rate'", new MySqlParameter("@base", rate.BaseRate), new MySqlParameter("@weekend", rate.WeekendRate), new MySqlParameter("@extra", rate.ExtraGuestFee), new MySqlParameter("@date", rate.EffectiveFrom), new MySqlParameter("@type", rate.RoomType));
            }
            else
            {
                DbHelper.Execute("UPDATE room_rates rr JOIN room_types rt ON rt.room_type_id=rr.room_type_id JOIN rate_plans rp ON rp.rate_plan_id=rr.rate_plan_id SET rr.room_type_id=(SELECT room_type_id FROM room_types WHERE type_name=@type),rr.base_rate=@base,rr.weekend_rate=@weekend,rr.extra_guest_fee=@extra,rr.effective_from=@date WHERE rt.type_name=@oldType AND rp.plan_name='Standard Rate' AND rr.effective_from=@oldDate", new MySqlParameter("@type", rate.RoomType), new MySqlParameter("@base", rate.BaseRate), new MySqlParameter("@weekend", rate.WeekendRate), new MySqlParameter("@extra", rate.ExtraGuestFee), new MySqlParameter("@date", rate.EffectiveFrom), new MySqlParameter("@oldType", originalRoomType), new MySqlParameter("@oldDate", originalEffectiveFrom));
            }

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "The " + roomType + " rate was saved.",
                "Rate Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void LoadRates()
        {
            _rates.Clear(); DataTable table=DbHelper.GetTable("SELECT rt.type_name,rr.base_rate,rr.weekend_rate,rr.extra_guest_fee,rr.effective_from FROM room_rates rr JOIN room_types rt ON rt.room_type_id=rr.room_type_id JOIN rate_plans rp ON rp.rate_plan_id=rr.rate_plan_id WHERE rp.plan_name='Standard Rate'");
            foreach(DataRow row in table.Rows) _rates.Add(new RateRecord { RoomType=row["type_name"].ToString(),BaseRate=Convert.ToDecimal(row["base_rate"]),WeekendRate=Convert.ToDecimal(row["weekend_rate"]),ExtraGuestFee=Convert.ToDecimal(row["extra_guest_fee"]),EffectiveFrom=Convert.ToDateTime(row["effective_from"]) });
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