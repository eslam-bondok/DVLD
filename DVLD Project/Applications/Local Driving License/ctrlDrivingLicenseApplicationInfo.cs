using System;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Licenses.Local_Licenses;

namespace DVLD_Project.Applications.Local_Driving_License
{
    public partial class ctrlDrivingLicenseApplicationInfo : UserControl
    {
        private int _LDLApplicationID = -1;
        private int _LicenseID = -1;
        private clsLocalDrivingLicenseApplication _LocalApplication;

        public int LDLApplicationID { get { return _LDLApplicationID; } }

        public ctrlDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

        public void ResetLocalApplicationInfo()
        {
            ctrlApplicationBasicInfo1.ResetApplicationInfo();
            _LDLApplicationID = -1;
            _LicenseID = -1;
            lblDLAppID.Text = "[????]";
            lblLicenseClass.Text = "[????]";
            lblPassedTests.Text = "0";
            lblShowLicenseInfo.Enabled = false;
        }

        private void _FillLocalDrivingLicenseApplicationInfo()
        {
            _LDLApplicationID = _LocalApplication.LocalDrivingLicenseApplicationID;

            ctrlApplicationBasicInfo1.LoadApplicationInfo(_LocalApplication.ApplicationID);
            lblDLAppID.Text = _LocalApplication.LocalDrivingLicenseApplicationID.ToString();
            lblLicenseClass.Text = _LocalApplication.LicenseClassInfo.LicenseClassName;
            lblPassedTests.Text = _LocalApplication.GetPassedTestsCount().ToString() + "/3";

            _LicenseID = _LocalApplication.GetActiveLicenseID();

            lblShowLicenseInfo.Enabled = (_LicenseID != -1);
        }

        public void LoadApplicationInfoByLocalDrivingAppID(int LDLApplicationID)
        {
            _LocalApplication = clsLocalDrivingLicenseApplication.Find(LDLApplicationID);

            if(_LocalApplication == null)
            {
                MessageBox.Show("No Application with ID = " + LDLApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetLocalApplicationInfo();
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }

        public void LoadApplicationInfoByApplicationID(int ApplicationID)
        {
            _LocalApplication = clsLocalDrivingLicenseApplication.FindByApplicationID(ApplicationID);

            if (_LocalApplication == null)
            {
                MessageBox.Show("No Application with ID = " + ApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetLocalApplicationInfo();
                return;
            }

            _FillLocalDrivingLicenseApplicationInfo();
        }

        private void lblShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo Form = new frmShowLicenseInfo(_LicenseID);

            Form.ShowDialog();
        }
    }
}