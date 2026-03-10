using System;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Classes;

namespace DVLD_Project.Licenses.Local_Licenses
{
    public partial class frmIssueDriverLicenseFirstTime : Form
    {
        private int _LDLApplicationID;

        private clsLocalDrivingLicenseApplication _LDLApplication;

        public frmIssueDriverLicenseFirstTime(int LDLApplicationID)
        {
            InitializeComponent();

            this._LDLApplicationID = LDLApplicationID;
        }

        private void btnIssueDriverLicenseFirstTime_Load(object sender, EventArgs e)
        {
            txtNotes.Focus();

            _LDLApplication = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);

            if(_LDLApplication == null)
            {
                MessageBox.Show("No Application with ID = " + _LDLApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if(!_LDLApplication.PassedAllTests())
            {
                MessageBox.Show("Person Should Pass All Tests First", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            int LicenseID = _LDLApplication.GetActiveLicenseID();

            if(LicenseID != -1)
            {
                MessageBox.Show("This Application already has an Active License with ID = " + LicenseID, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLApplicationID);
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            int LicenseID = _LDLApplication.IssueLicenseForFirstTime(txtNotes.Text.Trim(), clsGlobal.CurrentUser.UserID);

            if(LicenseID != -1)
            {
                MessageBox.Show("License Issued Successfully with ID = " + LicenseID, "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to Issue a License", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}