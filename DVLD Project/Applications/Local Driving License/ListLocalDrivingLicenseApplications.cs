using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Tests;
using DVLD_Project.Licenses.Local_Licenses;
using DVLD_Project.Licenses;

namespace DVLD_Project.Applications.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {
        private DataTable _dtLocalLicenseApplications;
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void _UpdateNumberOfRecords()
        {
            lblNumberOfRecords.Text = dgvLocalLicenseApplications.Rows.Count.ToString();
        }

        private void frmListLocalDrivingLicenseApplications_Load(object sender, EventArgs e)
        {
            _dtLocalLicenseApplications = clsLocalDrivingLicenseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLocalLicenseApplications.DataSource = _dtLocalLicenseApplications;

            cbFilter.SelectedIndex = 0;

            _UpdateNumberOfRecords();

            if(dgvLocalLicenseApplications.Rows.Count > 0)
            {
                dgvLocalLicenseApplications.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLocalLicenseApplications.Columns[0].Width = 90;

                dgvLocalLicenseApplications.Columns[1].HeaderText = "Driving Class";
                dgvLocalLicenseApplications.Columns[1].Width = 200;

                dgvLocalLicenseApplications.Columns[2].HeaderText = "National No.";
                dgvLocalLicenseApplications.Columns[2].Width = 100;

                dgvLocalLicenseApplications.Columns[3].HeaderText = "Full Name";
                dgvLocalLicenseApplications.Columns[3].Width = 250;

                dgvLocalLicenseApplications.Columns[4].HeaderText = "Application Date";
                dgvLocalLicenseApplications.Columns[4].Width = 150;

                dgvLocalLicenseApplications.Columns[5].HeaderText = "Passed Tests";
                dgvLocalLicenseApplications.Columns[5].Width = 100;

                dgvLocalLicenseApplications.Columns[6].HeaderText = "Status";
                dgvLocalLicenseApplications.Columns[6].Width = 100;
            }
        }

        private void cbFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilter.Visible = (cbFilter.Text != "None");

            txtFilter.Text = "";
            txtFilter.Focus();
        }

        private void txtFilter_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilter.Text)
            {
                case "L.D.L AppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;

                case "National No.":
                    FilterColumn = "NationalNo";
                    break;

                case "Full Name":
                    FilterColumn = "FullName";
                    break;

                case "Status":
                    FilterColumn = "Status";
                    break;

                default:
                    FilterColumn = "None";
                    break;
            }

            if(FilterColumn == "None" || txtFilter.Text.Trim() == "")
            {
                _dtLocalLicenseApplications.DefaultView.RowFilter = "";
                _UpdateNumberOfRecords();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
                _dtLocalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilter.Text);
            else
                _dtLocalLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] Like '{1}%'", FilterColumn, txtFilter.Text);

            _UpdateNumberOfRecords();
        }

        private void txtFilter_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(cbFilter.Text == "L.D.L AppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication Form = new frmAddUpdateLocalDrivingLicenseApplication();

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmLocalDrivingLicenseApplicationInfo Form = new frmLocalDrivingLicenseApplicationInfo(LDLApplicationID);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmAddUpdateLocalDrivingLicenseApplication Form = new frmAddUpdateLocalDrivingLicenseApplication(LDLApplicationID);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            if(MessageBox.Show("Are you sure you want to delete this Application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(clsLocalDrivingLicenseApplication.Delete(LDLApplicationID))
                {
                    MessageBox.Show("Application Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    frmListLocalDrivingLicenseApplications_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to Delete Application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApplication = clsLocalDrivingLicenseApplication.Find(LDLApplicationID);

            if (LDLApplication == null)
                return;

            if (MessageBox.Show("Are you sure you want to Cancel this Application?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                if(LDLApplication.Cancel())
                {
                    MessageBox.Show("Application Cancelled Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
                    frmListLocalDrivingLicenseApplications_Load(null, null);
                }
                else
                {
                    MessageBox.Show("Failed to Cancel Application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmIssueDriverLicenseFirstTime Form = new frmIssueDriverLicenseFirstTime(LDLApplicationID);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApplication = clsLocalDrivingLicenseApplication.Find(LDLApplicationID);

            int LicenseID = LDLApplication.GetActiveLicenseID();

            if(LicenseID != -1)
            {
                frmShowLicenseInfo Form = new frmShowLicenseInfo(LicenseID);

                Form.ShowDialog();
            }
            else
            {
                MessageBox.Show("This Application does not have an active license.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApplication = clsLocalDrivingLicenseApplication.Find(LDLApplicationID);

            frmShowPersonLicenseHistory Form = new frmShowPersonLicenseHistory(LDLApplication.ApplicantPersonID);

            Form.ShowDialog();
        }

        private void ScheduleVisionTesttoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments Form = new frmListTestAppointments(LDLApplicationID, clsTestType.enTestType.VisionTest);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void ScheduleWrittenTesttoolStripMenuItem1_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments Form = new frmListTestAppointments(LDLApplicationID, clsTestType.enTestType.WrittenTest);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void ScheduleStreetTesttoolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            frmListTestAppointments Form = new frmListTestAppointments(LDLApplicationID, clsTestType.enTestType.StreetTest);

            Form.ShowDialog();

            frmListLocalDrivingLicenseApplications_Load(null, null);
        }

        private void cmsLocalLicenseApplications_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            int LDLApplicationID = (int)dgvLocalLicenseApplications.CurrentRow.Cells[0].Value;

            clsLocalDrivingLicenseApplication LDLApplication = clsLocalDrivingLicenseApplication.Find(LDLApplicationID);

            int TotalPassedTests = (int)dgvLocalLicenseApplications.CurrentRow.Cells[5].Value;

            bool LicenseExists = LDLApplication.IsLicenseIssued();

            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassedTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;

            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (LDLApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            scheduleTestsToolStripMenuItem.Enabled = !LicenseExists;

            cancelApplicationToolStripMenuItem.Enabled = (LDLApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            deleteApplicationToolStripMenuItem.Enabled = (LDLApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            bool PassedVisionTest = LDLApplication.DoesPassTestType(clsTestType.enTestType.VisionTest);
            bool PassedWrittenTest = LDLApplication.DoesPassTestType(clsTestType.enTestType.WrittenTest);
            bool PassedStreetTest = LDLApplication.DoesPassTestType(clsTestType.enTestType.StreetTest);

            scheduleTestsToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (LDLApplication.ApplicationStatus == clsApplication.enApplicationStatus.New);

            if(scheduleTestsToolStripMenuItem.Enabled)
            {
                ScheduleVisionTesttoolStripMenuItem.Enabled = !PassedVisionTest;
                ScheduleWrittenTesttoolStripMenuItem1.Enabled = PassedVisionTest && !PassedWrittenTest;
                ScheduleStreetTesttoolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}