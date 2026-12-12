using System;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmEditreservation : Form
    {
        private readonly ComboBox cmbGuestName;
        private readonly string _bookingNo;
        private readonly string _originalRoom;
        private readonly DateTime _originalCheckIn;

        public frmEditreservation(string bookingNo, string guestName, string roomNo,
            DateTime checkIn, DateTime checkOut, int guests, string status)
        {
            InitializeComponent();

            _bookingNo = bookingNo;
            _originalRoom = roomNo;
            _originalCheckIn = checkIn.Date;

            Text = "Edit Reservation";
            StartPosition = FormStartPosition.CenterParent;
            AutoSize = true;

            cmbGuestName = ReservationData.CreateGuestPicker(txtGuestName);
            cmbGuestName.Text = guestName;

            txtBookingNo.Text = bookingNo;
            txtBookingNo.ReadOnly = true;
            dtpCheckIn.Value = checkIn;
            dtpCheckOut.Value = checkOut;
            numGuests.Value = Math.Max(numGuests.Minimum, Math.Min(numGuests.Maximum, guests));

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add(status);
            cmbStatus.SelectedIndex = 0;
            cmbStatus.Enabled = false;

            btnSaveReservation.Text = "Edit Reservation";
            btnSaveReservation.Click += btnSaveReservation_Click;

            dtpCheckIn.ValueChanged += DatesChanged;
            dtpCheckOut.ValueChanged += DatesChanged;
            DatesChanged(this, EventArgs.Empty);
        }

        private void DatesChanged(object sender, EventArgs e)
        {
            string current = cmbRoomNo.SelectedItem as string ?? _originalRoom;
            ReservationData.LoadRooms(cmbRoomNo, dtpCheckIn.Value.Date, dtpCheckOut.Value.Date, _bookingNo, current);
        }

        private void btnSaveReservation_Click(object sender, EventArgs e)
        {
            if (ReservationData.Save(false, _bookingNo, cmbGuestName.Text.Trim(), cmbRoomNo.SelectedItem as string,
                dtpCheckIn.Value.Date, dtpCheckOut.Value.Date, (int)numGuests.Value, _originalCheckIn))
            {
                DialogResult = DialogResult.OK;
            }
        }
    }
}