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
        private static readonly Color HeaderGreen = Color.FromArgb(30, 57, 50);
        private static readonly Color ButtonGreen = Color.FromArgb(0, 98, 65);
        private static readonly Color Cream = Color.FromArgb(247, 245, 240);
        private static readonly Color Beige = Color.FromArgb(235, 232, 224);

        public readonly TextBox RoomNo = new TextBox();
        public readonly ComboBox RoomType = NewCombo();
        public readonly ComboBox ViewType = NewCombo();
        public readonly NumericUpDown Floor = new NumericUpDown { Minimum = 0, Maximum = 100, Value = 1 };
        public readonly ComboBox BedType = NewCombo();
        public readonly ComboBox Status = NewCombo();
        public readonly TextBox Rate = new TextBox();

        public RoomEditor(Form form, string title, string saveText, EventHandler onSave)
        {
            bool isNew = form is frmAddroom;

            form.SuspendLayout();
            form.AutoScaleMode = AutoScaleMode.Dpi;
            form.AutoScaleDimensions = new SizeF(96F, 96F);
            form.Font = new Font("Segoe UI", 9F);
            form.BackColor = Cream;
            form.ClientSize = new Size(480, 483);

            // Header
            var header = new Panel { Location = new Point(0, 0), Size = new Size(480, 70), BackColor = HeaderGreen };
            header.Controls.Add(new Label
            {
                Text = title,
                AutoSize = true,
                Location = new Point(21, 9),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 16F, FontStyle.Bold)
            });
            header.Controls.Add(new Label
            {
                Text = isNew ? "Register a room and set its nightly rate" : "Update this room's details and nightly rate",
                AutoSize = true,
                Location = new Point(23, 43),
                ForeColor = Color.FromArgb(220, 230, 225)
            });

            // Card
            var card = new GroupBox
            {
                Text = isNew ? "New Room" : "Room Details",
                Location = new Point(20, 86),
                Size = new Size(440, 325),
                BackColor = Color.White,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold)
            };

            AddRow(card, 0, "Room Number:", RoomNo);
            AddRow(card, 1, "Room Type:", RoomType);
            AddRow(card, 2, "View Type:", ViewType);
            AddRow(card, 3, "Floor:", Floor);
            AddRow(card, 4, "Bed Type:", BedType);
            AddRow(card, 5, "Status:", Status);
            AddRow(card, 6, "Rate per Night:", Rate);

            card.Controls.Add(new Label
            {
                Text = "Room number and rate are required.\nThe rate applies to all rooms of the selected type.",
                Location = new Point(20, 276),
                Size = new Size(400, 38),
                ForeColor = Color.DimGray,
                Font = new Font("Segoe UI", 9F)
            });

            // Buttons
            var btnCancel = NewButton("Cancel", new Point(218, 427), 100, Beige, Color.FromArgb(40, 40, 40));
            btnCancel.DialogResult = DialogResult.Cancel;
            var btnSave = NewButton(saveText, new Point(330, 427), 130, ButtonGreen, Color.White);
            btnSave.Click += onSave;

            // Added in this order so Tab goes: fields, Save, Cancel
            card.TabIndex = 0;
            btnSave.TabIndex = 1;
            btnCancel.TabIndex = 2;
            form.Controls.AddRange(new Control[] { header, card, btnSave, btnCancel });

            form.Text = title;
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.StartPosition = FormStartPosition.CenterParent;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.AcceptButton = btnSave;
            form.CancelButton = btnCancel;
            form.ResumeLayout(true);

            Fill(RoomType, "SELECT type_name FROM room_types ORDER BY type_name");
            Fill(ViewType, "SELECT view_name FROM view_types ORDER BY view_name");
            Fill(BedType, "SELECT configuration_name FROM bed_configurations ORDER BY configuration_name");
            Fill(Status, "SELECT status_name FROM room_status ORDER BY status_name");
        }

        private static ComboBox NewCombo()
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        }

        private static Button NewButton(string text, Point location, int width, Color back, Color fore)
        {
            var button = new Button
            {
                Text = text,
                Location = location,
                Size = new Size(width, 40),
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }

        private static void AddRow(GroupBox card, int row, string label, Control input)
        {
            int top = 30 + row * 35;
            var regular = new Font("Segoe UI", 9F);

            card.Controls.Add(new Label
            {
                Text = label,
                Location = new Point(20, top),
                Size = new Size(108, 25),
                TextAlign = ContentAlignment.MiddleLeft,
                Font = regular
            });

            input.Location = new Point(130, top);
            input.Width = 290;
            input.Font = regular;
            input.TabIndex = row;
            card.Controls.Add(input);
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