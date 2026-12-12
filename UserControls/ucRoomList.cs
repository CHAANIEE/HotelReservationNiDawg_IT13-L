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
using hotelReservation.Forms;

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

        public ucRoomList()
        {
            InitializeComponent();

            // Clicking any cell selects the whole row
            dgvRooms.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRooms.MultiSelect = false;
            dgvRooms.CellDoubleClick += dgvRooms_CellDoubleClick;

            LoadStatusFilter();
            LoadRooms();
            RefreshGrid();
        }

        private void LoadStatusFilter()
        {
            cmbStatusFilter.Items.Clear();
            cmbStatusFilter.Items.Add("All");

            foreach (DataRow row in DbHelper.GetTable("SELECT status_name FROM room_status ORDER BY status_name").Rows)
                cmbStatusFilter.Items.Add(row["status_name"].ToString());

            cmbStatusFilter.SelectedIndex = 0;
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
            using (var form = new frmAddroom())
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadRooms();
                    RefreshGrid();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            OpenEditForm();
        }

        private void dgvRooms_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // ignore the column headers
                OpenEditForm();
        }

        private void OpenEditForm()
        {
            RoomRecord room = GetSelectedRoom();

            if (room == null)
            {
                MessageBox.Show("Please select a room to edit.", "No Room Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (var form = new frmEditroom(room.RoomNo, room.RoomType, room.ViewType,
                room.Floor, room.BedType, room.Status, room.Rate))
            {
                if (form.ShowDialog(this) == DialogResult.OK)
                {
                    LoadRooms();
                    RefreshGrid();
                }
            }
        }

        // Kept so the Designer still compiles if the old Save button is on the control.
        private void btnSaveRoom_Click(object sender, EventArgs e)
        {
            OpenEditForm();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            RoomRecord room = GetSelectedRoom();

            if (room == null)
            {
                MessageBox.Show("Please select a room to delete.", "No Room Selected",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (room.Status == "OCCUPIED" || room.Status == "RESERVED")
            {
                MessageBox.Show(
                    "Room " + room.RoomNo + " is " + room.Status.ToLower() + " and cannot be deleted.",
                    "Cannot Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Delete Room " + room.RoomNo + "?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            object linkedReservations = DbHelper.Scalar(
                "SELECT COUNT(*) FROM reservation_rooms rr JOIN rooms r ON r.room_id=rr.room_id WHERE r.room_number=@number",
                new MySqlParameter("@number", room.RoomNo));

            if (Convert.ToInt32(linkedReservations) > 0)
            {
                MessageBox.Show("This room has reservation history and cannot be deleted.", "Cannot Delete",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DbHelper.Execute("DELETE FROM rooms WHERE room_number=@number",
                new MySqlParameter("@number", room.RoomNo));

            _rooms.Remove(room);
            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadRooms();
            RefreshGrid();
        }

        private void LoadRooms()
        {
            _rooms.Clear();

            DataTable table = DbHelper.GetTable("SELECT r.room_number, rt.type_name, vt.view_name, r.floor, bc.configuration_name, rs.status_name, IFNULL((SELECT x.base_rate FROM room_rates x JOIN rate_plans rp ON rp.rate_plan_id=x.rate_plan_id WHERE x.room_type_id=r.room_type_id AND rp.plan_name='Standard Rate' AND x.effective_from<=CURDATE() ORDER BY x.effective_from DESC LIMIT 1),0) AS rate FROM rooms r JOIN room_types rt ON rt.room_type_id=r.room_type_id JOIN view_types vt ON vt.view_type_id=r.view_type_id JOIN bed_configurations bc ON bc.bed_configuration_id=r.bed_configuration_id JOIN room_status rs ON rs.room_status_id=r.room_status_id");

            foreach (DataRow row in table.Rows)
            {
                _rooms.Add(new RoomRecord
                {
                    RoomNo = row["room_number"].ToString(),
                    RoomType = row["type_name"].ToString(),
                    ViewType = row["view_name"].ToString(),
                    Floor = Convert.ToInt32(row["floor"]),
                    BedType = row["configuration_name"].ToString(),
                    Status = row["status_name"].ToString(),
                    Rate = Convert.ToDecimal(row["rate"])
                });
            }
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
                int row = dgvRooms.Rows.Add(room.RoomNo, room.RoomType, room.ViewType,
                    room.Floor, room.BedType, room.Status, FormatPeso(room.Rate));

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

        private string FormatPeso(decimal amount)
        {
            return "\u20B1" + amount.ToString("N2");
        }
    }
}