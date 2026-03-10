using System;
using System.Windows.Forms;
using DVLD_Project.People;
using DVLD_Project.User;
using DVLD_Project.Login;
using DVLD_Project.Classes;
using DVLD_Project.Applications.Application_Types;
using DVLD_Project.Tests.Test_Types;
using DVLD_Project.Applications.Local_Driving_License;
using DVLD_Project.Applications.Renew_Local_License;
using DVLD_Project.Applications.Replace_Lost_Or_Damaged_License;
using DVLD_Project.Drivers;
using DVLD_Project.Licenses.Detain_License;
using DVLD_Project.Applications.Release_Detained_License;
using DVLD_Project.Applications.International_License;

namespace DVLD_Project
{
    public partial class frmMain : Form
    {
        private frmLogin _LoginForm;
        public frmMain(frmLogin LoginForm)
        {
            InitializeComponent();

            this._LoginForm = LoginForm;
        }

        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsGlobal.CurrentUser = null;
            _LoginForm.Show();
            this.Close();
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople Form = new frmListPeople();

            Form.ShowDialog();
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListUsers Form = new frmListUsers();

            Form.ShowDialog();
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmUserInfo Form = new frmUserInfo(clsGlobal.CurrentUser.UserID);

            Form.ShowDialog();
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword Form = new frmChangePassword(clsGlobal.CurrentUser.UserID);

            Form.ShowDialog();
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListApplicationTypes Form = new frmListApplicationTypes();

            Form.ShowDialog();
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListTestTypes Form = new frmListTestTypes();  

            Form.ShowDialog();
        }

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication Form = new frmAddUpdateLocalDrivingLicenseApplication();

            Form.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications Form = new frmListLocalDrivingLicenseApplications();

            Form.ShowDialog();
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDrivers Form = new frmListDrivers();

            Form.ShowDialog();
        }

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplication Form = new frmInternationalLicenseApplication();

            Form.ShowDialog();
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListInternationalLicenseApplications Form = new frmListInternationalLicenseApplications();

            Form.ShowDialog();
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmRenewLocalDrivingLicenseApplication Form = new frmRenewLocalDrivingLicenseApplication();

            Form.ShowDialog();
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReplaceLostOrDamagedLicenseApplication Form = new frmReplaceLostOrDamagedLicenseApplication();

            Form.ShowDialog();
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDetainLicense Form = new frmDetainLicense();

            Form.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication Form = new frmReleaseDetainedLicenseApplication();

            Form.ShowDialog();
        }

        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListDetainedLicenses Form = new frmListDetainedLicenses();

            Form.ShowDialog();
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication Form = new frmReleaseDetainedLicenseApplication();

            Form.ShowDialog();
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplications Form = new frmListLocalDrivingLicenseApplications();

            Form.ShowDialog();
        }
    }
}