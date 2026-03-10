using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Project.Properties;
using DVLD_Business;

namespace DVLD_Project.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtTestAppointments;

        private int _LDLApplicationID = -1;
        private clsTestType.enTestType _TestTypeID;

        public frmListTestAppointments(int LDLApplicationID, clsTestType.enTestType TestTypeID)
        {
            InitializeComponent();

            this._LDLApplicationID = LDLApplicationID;
            this._TestTypeID = TestTypeID;
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch (_TestTypeID)
            {
                case clsTestType.enTestType.VisionTest:
                    lblTitle.Text = "Vision Test Appointments";
                    pbTestTypeImage.Image = Resources.Vision_512;
                    break;

                case clsTestType.enTestType.WrittenTest:
                    lblTitle.Text = "Written Test Appointments";
                    pbTestTypeImage.Image = Resources.Written_Test_512;
                    break;

                case clsTestType.enTestType.StreetTest:
                    lblTitle.Text = "Street Test Appointments";
                    pbTestTypeImage.Image = Resources.driving_test_512;
                    break;
            }
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();

            _dtTestAppointments = clsTestAppointment.GetTestAppointmentsByLDLApplicationID(_LDLApplicationID, _TestTypeID);

            dgvTestAppointments.DataSource = _dtTestAppointments;

            lblNumberOfRecords.Text = dgvTestAppointments.Rows.Count.ToString();

            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LDLApplicationID);

            if(dgvTestAppointments.Rows.Count > 0)
            {
                dgvTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvTestAppointments.Columns[0].Width = 130;

                dgvTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvTestAppointments.Columns[1].Width = 120;

                dgvTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvTestAppointments.Columns[2].Width = 100;

                dgvTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvTestAppointments.Columns[3].Width = 100;
            }
        }

        private void btnAddNewTestAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplication LDLApplication = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);

            if(LDLApplication.IsthereAnActiveScheduledTest(_TestTypeID))
            {
                MessageBox.Show("Person already has an active appointment for this test, You cannot add a new appointment.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTest LastTest = LDLApplication.GetLastTestPerTestType(_TestTypeID);

            if(LastTest == null)
            {
                frmScheduleTest Form = new frmScheduleTest(_LDLApplicationID, _TestTypeID);

                Form.ShowDialog();

                frmListTestAppointments_Load(null, null);

                return;
            }

            if(LastTest.TestResult == true)
            {
                MessageBox.Show("This Person already passed this test before, You can only retake failed test.", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmScheduleTest Form2 = new frmScheduleTest(LastTest.TestAppointmentInfo.LDLApplicationID, _TestTypeID);

            Form2.ShowDialog();

            frmListTestAppointments_Load(null, null);
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;

            frmScheduleTest Form = new frmScheduleTest(_LDLApplicationID, _TestTypeID, AppointmentID);

            Form.ShowDialog();

            frmListTestAppointments_Load(null, null);
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int AppointmentID = (int)dgvTestAppointments.CurrentRow.Cells[0].Value;

            frmTakeTest Form = new frmTakeTest(AppointmentID, _TestTypeID);

            Form.ShowDialog();

            frmListTestAppointments_Load(null, null);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}