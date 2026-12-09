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

            LoadRooms();
            RefreshGrid();
            ClearDetails();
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

            object linkedReservations = DbHelper.Scalar(
                "SELECT COUNT(*) FROM reservation_rooms rr JOIN rooms r ON r.room_id=rr.room_id WHERE r.room_number=@number",
                new MySqlParameter("@number", room.RoomNo));
            if (Convert.ToInt32(linkedReservations) > 0)
            {
                MessageBox.Show("This room has reservation history and cannot be deleted.", "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (room.Status == "Occupied" || room.Status == "Reserved")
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

            room.RoomNo = roomNo;
            room.RoomType = cmbRoomType.SelectedItem.ToString();
            room.Floor = (int)numFloor.Value;
            room.BedType = cmbBedType.SelectedItem.ToString();
            room.Status = cmbStatus.SelectedItem.ToString();
            room.Rate = rate;

            if (isNew)
                _rooms.Add(room);

            object typeId = DbHelper.Scalar("SELECT room_type_id FROM room_types WHERE type_name=@type", new MySqlParameter("@type", room.RoomType));
            if (typeId == null || typeId == DBNull.Value)
            {
                MessageBox.Show("The selected room type is not configured in the database.", "Room Type", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (isNew)
                DbHelper.Execute("INSERT INTO rooms (room_number,room_type_id,floor,bed_config,max_occupancy,status) SELECT @number,room_type_id,@floor,@bed,max_occupancy,@status FROM room_types WHERE room_type_id=@type", new MySqlParameter("@number", room.RoomNo), new MySqlParameter("@type", typeId), new MySqlParameter("@floor", room.Floor), new MySqlParameter("@bed", room.BedType), new MySqlParameter("@status", room.Status));
            else
                DbHelper.Execute("UPDATE rooms SET room_type_id=@type,floor=@floor,bed_config=@bed,status=@status WHERE room_number=@number", new MySqlParameter("@type", typeId), new MySqlParameter("@floor", room.Floor), new MySqlParameter("@bed", room.BedType), new MySqlParameter("@status", room.Status), new MySqlParameter("@number", room.RoomNo));

            DbHelper.Execute("INSERT INTO room_rates(room_type_id,rate_plan_id,base_rate,weekend_rate,extra_guest_fee,effective_from) SELECT rt.room_type_id,rp.rate_plan_id,@rate,@rate,0,CURDATE() FROM room_types rt CROSS JOIN rate_plans rp WHERE rt.room_type_id=@type AND rp.plan_name='Standard' ON DUPLICATE KEY UPDATE base_rate=VALUES(base_rate),weekend_rate=VALUES(weekend_rate)", new MySqlParameter("@rate", rate), new MySqlParameter("@type", typeId));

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
            DataTable table = DbHelper.GetTable("SELECT r.room_number, rt.type_name, r.floor, r.bed_config, r.status, IFNULL((SELECT x.base_rate FROM room_rates x JOIN rate_plans rp ON rp.rate_plan_id=x.rate_plan_id WHERE x.room_type_id=r.room_type_id AND rp.plan_name='Standard' AND x.effective_from<=CURDATE() ORDER BY x.effective_from DESC LIMIT 1),0) AS rate FROM rooms r JOIN room_types rt ON rt.room_type_id=r.room_type_id");
            foreach (DataRow row in table.Rows)
                _rooms.Add(new RoomRecord { RoomNo=row["room_number"].ToString(), RoomType=row["type_name"].ToString(), Floor=Convert.ToInt32(row["floor"]), BedType=row["bed_config"].ToString(), Status=row["status"].ToString(), Rate=Convert.ToDecimal(row["rate"]) });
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