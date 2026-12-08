using Org.BouncyCastle.Asn1.Cmp;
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

            LoadSampleRooms(); // TODO: remove when the database is connected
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

            // TODO: Delete the room from your database here.

            _rooms.Remove(room);

            if (_editing == room)
                ClearDetails();

            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            // TODO: Reload the rooms from your database here.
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

            // TODO: Save the room to your database here.

            ClearDetails();
            RefreshGrid();

            MessageBox.Show(
                "Room " + roomNo + " saved for this session. Connect your database to save it permanently.",
                "Room Saved",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // TODO: Replace the sample rooms with a query to your database.
        private void LoadSampleRooms()
        {
            _rooms.Add(new RoomRecord { RoomNo = "101", RoomType = "Standard", Floor = 1, BedType = "Double", Status = "Occupied", Rate = 2500m });
            _rooms.Add(new RoomRecord { RoomNo = "102", RoomType = "Standard", Floor = 1, BedType = "Twin", Status = "Available", Rate = 2500m });
            _rooms.Add(new RoomRecord { RoomNo = "205", RoomType = "Deluxe", Floor = 2, BedType = "Queen", Status = "Occupied", Rate = 4000m });
            _rooms.Add(new RoomRecord { RoomNo = "206", RoomType = "Deluxe", Floor = 2, BedType = "Queen", Status = "Available", Rate = 4000m });
            _rooms.Add(new RoomRecord { RoomNo = "301", RoomType = "Family", Floor = 3, BedType = "Double", Status = "Reserved", Rate = 5000m });
            _rooms.Add(new RoomRecord { RoomNo = "312", RoomType = "Suite", Floor = 3, BedType = "King", Status = "Maintenance", Rate = 6500m });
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