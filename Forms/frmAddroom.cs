using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using hotelReservation.Data;

namespace hotelReservation.Forms
{
    public partial class frmAddroom : Form
    {
        private readonly RoomEditor _editor;

        public frmAddroom()
        {
            InitializeComponent();
            _editor = new RoomEditor(this, "Add Room", "Add Room", btnSave_Click);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_editor.IsValid()) return;

            object count = DbHelper.Scalar("SELECT COUNT(*) FROM rooms WHERE room_number=@number",
                new MySqlParameter("@number", _editor.RoomNo.Text.Trim()));

            if (Convert.ToInt32(count) > 0)
            {
                MessageBox.Show("Room " + _editor.RoomNo.Text.Trim() + " already exists.", "Duplicate Room",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _editor.RoomNo.Focus();
                return;
            }

            if (_editor.Save(true))
                DialogResult = DialogResult.OK;
        }
    }

    // Shared by frmAddroom and frmSaveroom. Keep it below the form class so the Designer still works.
    internal class RoomEditor
    {
        public readonly TextBox RoomNo = new TextBox();
        public readonly ComboBox RoomType = NewCombo();
        public readonly ComboBox ViewType = NewCombo();
        public readonly NumericUpDown Floor = new NumericUpDown { Minimum = 0, Maximum = 100, Value = 1 };
        public readonly ComboBox BedType = NewCombo();
        public readonly ComboBox Status = NewCombo();
        public readonly TextBox Rate = new TextBox();

        public RoomEditor(Form form, string title, string saveText, EventHandler onSave)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(16),
                ColumnCount = 2,
                RowCount = 9
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            AddRow(layout, 0, "Room Number", RoomNo);
            AddRow(layout, 1, "Room Type", RoomType);
            AddRow(layout, 2, "View Type", ViewType);
            AddRow(layout, 3, "Floor", Floor);
            AddRow(layout, 4, "Bed Type", BedType);
            AddRow(layout, 5, "Status", Status);
            AddRow(layout, 6, "Rate per Night", Rate);

            var btnSave = new Button { Text = saveText, Width = 110, Height = 32 };
            var btnCancel = new Button { Text = "Cancel", Width = 90, Height = 32, DialogResult = DialogResult.Cancel };
            btnSave.Click += onSave;

            var buttons = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft };
            buttons.Controls.Add(btnCancel);
            buttons.Controls.Add(btnSave);
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));
            layout.Controls.Add(buttons, 0, 7);
            layout.SetColumnSpan(buttons, 2);

            form.Controls.Add(layout);
            form.Text = title;
            form.ClientSize = new Size(400, 320);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.AcceptButton = btnSave;
            form.CancelButton = btnCancel;

            Fill(RoomType, "SELECT type_name FROM room_types ORDER BY type_name");
            Fill(ViewType, "SELECT view_name FROM view_types ORDER BY view_name");
            Fill(BedType, "SELECT configuration_name FROM bed_configurations ORDER BY configuration_name");
            Fill(Status, "SELECT status_name FROM room_status ORDER BY status_name");
        }

        private static ComboBox NewCombo()
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        }

        private static void AddRow(TableLayoutPanel layout, int row, string label, Control input)
        {
            input.Dock = DockStyle.Fill;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row);
            layout.Controls.Add(input, 1, row);
        }

        private static void Fill(ComboBox combo, string sql)
        {
            foreach (DataRow row in DbHelper.GetTable(sql).Rows)
                combo.Items.Add(row[0].ToString());

            if (combo.Items.Count > 0)
                combo.SelectedIndex = 0;
        }

        public bool IsValid()
        {
            if (RoomNo.Text.Trim().Length == 0)
            {
                Warn("Please enter a room number.");
                RoomNo.Focus();
                return false;
            }

            decimal rate;
            if (!decimal.TryParse(Rate.Text.Trim(), out rate) || rate <= 0)
            {
                Warn("Please enter a valid rate per night.");
                Rate.Focus();
                return false;
            }

            if (RoomType.SelectedItem == null || ViewType.SelectedItem == null ||
                BedType.SelectedItem == null || Status.SelectedItem == null)
            {
                Warn("Room types, view types, bed configurations, and room statuses must be set up first.");
                return false;
            }

            return true;
        }

        public bool Save(bool isNew)
        {
            string type = RoomType.SelectedItem.ToString();
            decimal rate = decimal.Parse(Rate.Text.Trim());

            try
            {
                DbHelper.ExecuteInTransaction((connection, transaction) =>
                {
                    string sql = isNew
                        ? "INSERT INTO rooms (room_number,room_type_id,floor,bed_configuration_id,max_occupancy,view_type_id,room_status_id) SELECT @number,rt.room_type_id,@floor,bc.bed_configuration_id,rt.max_occupancy,vt.view_type_id,rs.room_status_id FROM room_types rt CROSS JOIN bed_configurations bc CROSS JOIN view_types vt CROSS JOIN room_status rs WHERE rt.type_name=@type AND bc.configuration_name=@bed AND vt.view_name=@view AND rs.status_name=@status"
                        : "UPDATE rooms r JOIN room_types rt ON rt.type_name=@type JOIN bed_configurations bc ON bc.configuration_name=@bed JOIN view_types vt ON vt.view_name=@view JOIN room_status rs ON rs.status_name=@status SET r.room_type_id=rt.room_type_id,r.floor=@floor,r.bed_configuration_id=bc.bed_configuration_id,r.max_occupancy=rt.max_occupancy,r.view_type_id=vt.view_type_id,r.room_status_id=rs.room_status_id WHERE r.room_number=@number";

                    using (var command = new MySqlCommand(sql, connection, transaction))
                    {
                        command.Parameters.AddWithValue("@number", RoomNo.Text.Trim());
                        command.Parameters.AddWithValue("@type", type);
                        command.Parameters.AddWithValue("@view", ViewType.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@floor", (int)Floor.Value);
                        command.Parameters.AddWithValue("@bed", BedType.SelectedItem.ToString());
                        command.Parameters.AddWithValue("@status", Status.SelectedItem.ToString());

                        if (command.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("The selected room data is no longer available.");
                    }

                    using (var command = new MySqlCommand("INSERT INTO room_rates(room_type_id,rate_plan_id,base_rate,weekend_rate,extra_guest_fee,effective_from) SELECT rt.room_type_id,rp.rate_plan_id,@rate,@rate,0,CURDATE() FROM room_types rt JOIN rate_plans rp ON rp.plan_name='Standard Rate' WHERE rt.type_name=@type ON DUPLICATE KEY UPDATE base_rate=VALUES(base_rate),weekend_rate=VALUES(weekend_rate)", connection, transaction))
                    {
                        command.Parameters.AddWithValue("@rate", rate);
                        command.Parameters.AddWithValue("@type", type);
                        command.ExecuteNonQuery();
                    }
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Room could not be saved. " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            MessageBox.Show("Room " + RoomNo.Text.Trim() + " saved.", "Room Saved",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return true;
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Check Room Details", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}