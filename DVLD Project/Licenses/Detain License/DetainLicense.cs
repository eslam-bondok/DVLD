using System;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Classes;
using DVLD_Project.Licenses.Local_Licenses;

namespace DVLD_Project.Licenses.Detain_License
{
    public partial class frmDetainLicense : Form
    {
        private int _SelectedLicenseID;
        private int _DetainID;
        public frmDetainLicense()
        {
            InitializeComponent();
        }

        private void frmDetainLicense_Load(object sender, EventArgs e)
        {
            lblDetainDate.Text = clsFormat.DateToShort(DateTime.Now);
            lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            _SelectedLicenseID = obj;

            lblShowLicensesHistory.Enabled = (_SelectedLicenseID != -1);

            if (_SelectedLicenseID == -1)
                return;

            lblLicenseID.Text = _SelectedLicenseID.ToString();

            if(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsDetained)
            {
                MessageBox.Show("This License is already detained.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnDetainLicense.Enabled = false;
                return;
            }

            txtFineFees.Focus();
            btnDetainLicense.Enabled = true;
        }

        private void txtFineFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar); 
        }

        private void txtFineFees_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtFineFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtFineFees, "This Field is required.");
            }
            else
            {
                errorProvider1.SetError(txtFineFees, null);
            }
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to detain this License?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are not Valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _DetainID = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.Detain(Convert.ToDecimal(txtFineFees.Text), clsGlobal.CurrentUser.UserID);

            if(_DetainID == -1)
            {
                MessageBox.Show("Failed to Detain this License.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            
            lblDetainID.Text = _DetainID.ToString();

            MessageBox.Show("License Detained Successfully with ID = " + _DetainID, "License Detaiend", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

            btnDetainLicense.Enabled = false;
            lblShowLicenseInfo.Enabled = true;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            txtFineFees.Enabled = false;
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo Form = new frmShowLicenseInfo(_SelectedLicenseID);

            Form.ShowDialog();
        }

        private void lblShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory Form = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);

            Form.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}