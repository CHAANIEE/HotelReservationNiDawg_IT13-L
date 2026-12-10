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
    public partial class ucRoomList : UserControl
    {
        private class RoomRecord
        {
            public string RoomNo { get; set; }
            public string RoomType { get; set; }
            public string ViewType { get; set; }
            public int Floor { get; set; }
            public string BedType { get; set; }
            public string Status { get; set; }
            public decimal Rate { get; set; }
        }

        private readonly List<RoomRecord> _rooms = new List<RoomRecord>();
        private RoomRecord _editing; // null while adding a new room

        public ucRoomList()
        {
            InitializeComponent();

            LoadLookups();
            LoadRooms();
            RefreshGrid();
            ClearDetails();
        }

        private void LoadLookups()
        {
            cmbRoomType.Items.Clear();
            cmbViewType.Items.Clear();
            cmbBedType.Items.Clear();
            cmbStatus.Items.Clear();
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("All");

            foreach (DataRow row in DbHelper.GetTable("SELECT type_name FROM room_types ORDER BY type_name").Rows)
                cmbRoomType.Items.Add(row["type_name"].ToString());
            foreach (DataRow row in DbHelper.GetTable("SELECT view_name FROM view_types ORDER BY view_name").Rows)
                cmbViewType.Items.Add(row["view_name"].ToString());
            foreach (DataRow row in DbHelper.GetTable("SELECT configuration_name FROM bed_configurations ORDER BY configuration_name").Rows)
                cmbBedType.Items.Add(row["configuration_name"].ToString());
            foreach (DataRow row in DbHelper.GetTable("SELECT status_name FROM room_status ORDER BY status_name").Rows)
            {
                string status = row["status_name"].ToString();
                cmbStatus.Items.Add(status);
                cmbStatusFilter.Items.Add(status);
            }
            if (cmbStatusFilter.Items.Count > 0) cmbStatusFilter.SelectedIndex = 0;
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void cmbStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            ClearDetails();
            txtRoomNo.Focus();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            RoomRecord room = GetSelectedRoom();

            if (room == null)
            {
                MessageBox.Show(
                    "Please select a room to edit.",
                    "No Room Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            ShowRoomDetails(room);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RoomRecord room = GetSelectedRoom();

            if (room == null)
            {
                MessageBox.Show(
                    "Please select a room to delete.",
                    "No Room Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (room.Status == "OCCUPIED" || room.Status == "RESERVED")
            {
                MessageBox.Show(
                    "Room " + room.RoomNo + " is " + room.Status.ToLower() + " and cannot be deleted.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            DialogResult result = MessageBox.Show(
                "Delete Room " + room.RoomNo + "?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            object linkedReservations = DbHelper.Scalar(
                "SELECT COUNT(*) FROM reservation_rooms rr JOIN rooms r ON r.room_id=rr.room_id WHERE r.room_number=@number",
                new MySqlParameter("@number", room.RoomNo));
            if (Convert.ToInt32(linkedReservations) > 0)
            {
                MessageBox.Show("This room has reservation history and cannot be deleted.", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DbHelper.Execute("DELETE FROM rooms WHERE room_number=@number", new MySqlParameter("@number", room.RoomNo));

            _rooms.Remove(room);

            if (_editing == room)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRooms();
            RefreshGrid();
        }

        private void btnSaveRoom_Click(object sender, EventArgs e)
        {
            string roomNo = txtRoomNo.Text.Trim();

            if (roomNo.Length == 0)
            {
                MessageBox.Show(
                    "Please enter a room number.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtRoomNo.Focus();
                return;
            }

            decimal rate;
            if (!decimal.TryParse(txtRate.Text.Trim(), out rate) || rate <= 0)
            {
                MessageBox.Show(
                    "Please enter a valid rate per night.",
                    "Invalid Rate",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtRate.Focus();
                return;
            }

            bool roomNoTaken = _rooms.Any(r => r != _editing &&
                string.Equals(r.RoomNo, roomNo, StringComparison.OrdinalIgnoreCase));

            if (roomNoTaken)
            {
                MessageBox.Show(
                    "Room " + roomNo + " already exists.",
                    "Duplicate Room",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                txtRoomNo.Focus();
                return;
            }

            bool isNew = _editing == null;
            RoomRecord room = isNew ? new RoomRecord() : _editing;

            if (cmbRoomType.SelectedItem == null || cmbViewType.SelectedItem == null || cmbBedType.SelectedItem == null || cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Room types, view types, bed configurations, and room statuses must be configured before saving.", "Missing Database Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            room.RoomNo = roomNo;
            room.RoomType = cmbRoomType.SelectedItem.ToString();
            room.ViewType = cmbViewType.SelectedItem.ToString();
            room.Floor = (int)numFloor.Value;
            room.BedType = cmbBedType.SelectedItem.ToString();
            room.Status = cmbStatus.SelectedItem.ToString();
            room.Rate = rate;

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    string sql = isNew
                        ? "INSERT INTO rooms (room_number,room_type_id,floor,bed_configuration_id,max_occupancy,view_type_id,room_status_id) SELECT @number,rt.room_type_id,@floor,bc.bed_configuration_id,rt.max_occupancy,vt.view_type_id,rs.room_status_id FROM room_types rt CROSS JOIN bed_configurations bc CROSS JOIN view_types vt CROSS JOIN room_status rs WHERE rt.type_name=@type AND bc.configuration_name=@bed AND vt.view_name=@view AND rs.status_name=@status"
                        : "UPDATE rooms r JOIN room_types rt ON rt.type_name=@type JOIN bed_configurations bc ON bc.configuration_name=@bed JOIN view_types vt ON vt.view_name=@view JOIN room_status rs ON rs.status_name=@status SET r.room_type_id=rt.room_type_id,r.floor=@floor,r.bed_configuration_id=bc.bed_configuration_id,r.max_occupancy=rt.max_occupancy,r.view_type_id=vt.view_type_id,r.room_status_id=rs.room_status_id WHERE r.room_number=@number";
                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@number", room.RoomNo);
                        command.Parameters.AddWithValue("@type", room.RoomType);
                        command.Parameters.AddWithValue("@view", room.ViewType);
                        command.Parameters.AddWithValue("@floor", room.Floor);
                        command.Parameters.AddWithValue("@bed", room.BedType);
                        command.Parameters.AddWithValue("@status", room.Status);
                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The selected room lookup data is no longer available.");
                    }
                    if (isNew)
                    {
                        using (var command = new MySqlCommand("INSERT INTO room_rates(room_type_id,rate_plan_id,base_rate,weekend_rate,extra_guest_fee,effective_from) SELECT rt.room_type_id,rp.rate_plan_id,@rate,@rate,0,CURDATE() FROM room_types rt JOIN rate_plans rp ON rp.plan_name='Standard Rate' WHERE rt.type_name=@type ON DUPLICATE KEY UPDATE base_rate=VALUES(base_rate),weekend_rate=VALUES(weekend_rate)", connection, transaction))
                        {
                            command.Parameters.AddWithValue("@rate", rate);
                            command.Parameters.AddWithValue("@type", room.RoomType);
                            command.ExecuteNonQuery();
                        }
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Room could not be saved. Check for duplicate room numbers and valid database lookups. " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Room " + roomNo + " saved.",
                "Room Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void LoadRooms()
        {
            _rooms.Clear();
            DataTable table = DbHelper.GetTable("SELECT r.room_number, rt.type_name, vt.view_name, r.floor, bc.configuration_name, rs.status_name, IFNULL((SELECT x.base_rate FROM room_rates x JOIN rate_plans rp ON rp.rate_plan_id=x.rate_plan_id WHERE x.room_type_id=r.room_type_id AND rp.plan_name='Standard Rate' AND x.effective_from<=CURDATE() ORDER BY x.effective_from DESC LIMIT 1),0) AS rate FROM rooms r JOIN room_types rt ON rt.room_type_id=r.room_type_id JOIN view_types vt ON vt.view_type_id=r.view_type_id JOIN bed_configurations bc ON bc.bed_configuration_id=r.bed_configuration_id JOIN room_status rs ON rs.room_status_id=r.room_status_id");
            foreach (DataRow row in table.Rows)
                _rooms.Add(new RoomRecord { RoomNo=row["room_number"].ToString(), RoomType=row["type_name"].ToString(), ViewType=row["view_name"].ToString(), Floor=Convert.ToInt32(row["floor"]), BedType=row["configuration_name"].ToString(), Status=row["status_name"].ToString(), Rate=Convert.ToDecimal(row["rate"]) });
        }

        private void RefreshGrid()
        {
            string keyword = txtSearch.Text.Trim();
            string status = cmbStatusFilter.SelectedItem != null
                ? cmbStatusFilter.SelectedItem.ToString()
                : "All";

            dgvRooms.Rows.Clear();

            foreach (RoomRecord room in _rooms
                .Where(r => MatchesSearch(r, keyword) && (status == "All" || r.Status == status))
                .OrderBy(r => r.RoomNo))
            {
                int row = dgvRooms.Rows.Add(
                    room.RoomNo,
                    room.RoomType,
                    room.ViewType,
                    room.Floor,
                    room.BedType,
                    room.Status,
                    FormatPeso(room.Rate)
                );

                dgvRooms.Rows[row].Tag = room;
            }
        }

        private bool MatchesSearch(RoomRecord room, string keyword)
        {
            if (keyword.Length == 0) return true;

            return room.RoomNo.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                || room.RoomType.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                || room.ViewType.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0
                || room.BedType.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private RoomRecord GetSelectedRoom()
        {
            if (dgvRooms.SelectedRows.Count == 0)
                return null;

            return dgvRooms.SelectedRows[0].Tag as RoomRecord;
        }

        private void ShowRoomDetails(RoomRecord room)
        {
            _editing = room;

            txtRoomNo.Text = room.RoomNo;
            txtRoomNo.ReadOnly = true; // the room number is the key, so it stays fixed while editing
            cmbRoomType.SelectedItem = room.RoomType;
            cmbViewType.SelectedItem = room.ViewType;
            numFloor.Value = room.Floor;
            cmbBedType.SelectedItem = room.BedType;
            cmbStatus.SelectedItem = room.Status;
            txtRate.Text = room.Rate.ToString("0.00");
        }

        private void ClearDetails()
        {
            _editing = null;

            txtRoomNo.Clear();
            txtRoomNo.ReadOnly = false;
            cmbRoomType.SelectedIndex = 0;
            cmbViewType.SelectedIndex = 0;
            numFloor.Value = 1;
            cmbBedType.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            txtRate.Clear();
        }

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}