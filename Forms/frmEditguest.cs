using System;
using System.Data;
using System.Windows.Forms;

namespace hotelReservation.Forms
{
    public partial class frmEditguest : Form
    {
        private readonly long _id;

        public frmEditguest(GuestData guest)
        {
            InitializeComponent();

            GuestHelper.LoadLookups(cmbIdType, cmbGuestType, cmbCorporate);
            _id = guest.Id;

            txtGuestId.Text = guest.GuestId;
            NameParts.Split(guest.FullName, txtFirstName, txtMiddleName, txtLastName);
            txtPhone.Text = guest.Phone;
            txtEmail.Text = guest.Email;
            txtAddress.Text = guest.Address;
            txtNationality.Text = guest.Nationality;

            if (guest.DateOfBirth.HasValue)
                dtpDateOfBirth.Value = guest.DateOfBirth.Value;
            dtpDateOfBirth.Checked = guest.DateOfBirth.HasValue;

            if (!cmbIdType.Items.Contains(guest.IdType) && guest.IdType.Length > 0)
                cmbIdType.Items.Add(guest.IdType);
            cmbIdType.SelectedItem = guest.IdType;

            txtIdNumber.Text = guest.IdNumber;
            cmbGuestType.SelectedItem = guest.GuestType;
            SelectCorporate(guest.CorporateId);
            txtTotalStays.Text = guest.TotalStays.ToString();

            btnSaveGuest.Click += btnSaveGuest_Click;
        }

        private void SelectCorporate(int? corporateId)
        {
            var companies = (DataTable)cmbCorporate.DataSource;
            cmbCorporate.SelectedIndex = 0; // (None)

            for (int i = 1; i < companies.Rows.Count; i++)
            {
                if (corporateId == Convert.ToInt32(companies.Rows[i]["corporate_id"]))
                    cmbCorporate.SelectedIndex = i;
            }
        }

        private void btnSaveGuest_Click(object sender, EventArgs e)
        {
            var guest = new GuestData
            {
                Id = _id,
                FullName = NameParts.Join(txtFirstName.Text, txtMiddleName.Text, txtLastName.Text),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                Nationality = txtNationality.Text.Trim(),
                DateOfBirth = dtpDateOfBirth.Checked ? (DateTime?)dtpDateOfBirth.Value.Date : null,
                IdType = cmbIdType.SelectedItem as string,
                IdNumber = txtIdNumber.Text.Trim(),
                GuestType = cmbGuestType.SelectedItem as string,
                CorporateId = GuestHelper.SelectedCorporate(cmbCorporate)
            };

            if (GuestHelper.Save(guest, false))
                DialogResult = DialogResult.OK;
        }
    }
}