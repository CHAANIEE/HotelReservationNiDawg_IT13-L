using System;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmEditroom : Form
    {
        private readonly RoomEditor _editor;

        public frmEditroom(string roomNo, string roomType, string viewType, int floor,
            string bedType, string status, decimal rate)
        {
            InitializeComponent();
            _editor = new RoomEditor(this, "Edit Room", "Edit Room", btnEdit_Click);

            // Fill the fields with the selected room's data
            _editor.RoomNo.Text = roomNo;
            _editor.RoomNo.ReadOnly = true; // room number is the key
            _editor.RoomType.SelectedItem = roomType;
            _editor.ViewType.SelectedItem = viewType;
            _editor.Floor.Value = Math.Max(_editor.Floor.Minimum, Math.Min(_editor.Floor.Maximum, floor));
            _editor.BedType.SelectedItem = bedType;
            _editor.Status.SelectedItem = status;
            _editor.Rate.Text = rate.ToString("0.00");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_editor.IsValid() && _editor.Save(false))
                DialogResult = DialogResult.OK;
        }
    }
}