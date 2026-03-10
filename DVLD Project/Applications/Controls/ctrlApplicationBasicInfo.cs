using System;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.People;
using DVLD_Project.Classes;

namespace DVLD_Project.Applications.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private int _ApplicationID = -1;
        private clsApplication _Application;

        public int ApplicationID { get { return _ApplicationID; } }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void ResetApplicationInfo()
        {
            _ApplicationID = -1;
            lblApplicationID.Text = "????";
            lblStatus.Text = "????";
            lblFees.Text = "????";
            lblApplicationType.Text = "????";
            lblApplicantName.Text = "????";
            lblApplicationDate.Text = "????";
            lblLastStatusDate.Text = "????";
            lblCreatedByUserName.Text = "????";
            lblViewPersonInfo.Enabled = false;
        }

        private void _FillApplicationInfo()
        {
            _ApplicationID = _Application.ApplicationID;
            lblApplicationID.Text = _Application.ApplicationID.ToString();
            lblStatus.Text = _Application.StatusText;
            lblFees.Text = _Application.PaidFees.ToString();
            lblApplicationType.Text = _Application.ApplicationTypeInfo.ApplicationTypeTitle;
            lblApplicantName.Text = _Application.ApplicantFullName;
            lblApplicationDate.Text = clsFormat.DateToShort(_Application.ApplicationDate);
            lblLastStatusDate.Text = clsFormat.DateToShort(_Application.LastStatusDate);
            lblCreatedByUserName.Text = _Application.CreatedByUserInfo.UserName;
            lblViewPersonInfo.Enabled = true;
        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _Application = clsApplication.FindBaseApplication(ApplicationID);

            if(_Application == null)
            {
                MessageBox.Show("No Application with ID = " + ApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ResetApplicationInfo();
                return;
            }

            _FillApplicationInfo();
        }

        private void lblViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo Form = new frmShowPersonInfo(_Application.ApplicantPersonID);

            Form.ShowDialog();

            LoadApplicationInfo(_ApplicationID);
        }
    }
}