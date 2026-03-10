using System;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Properties;
using DVLD_Project.Classes;

namespace DVLD_Project.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;

        private int _TestID = -1;
        private int _TestAppointmentID = -1;
        private int _LDLApplicationID = -1;

        private clsTestAppointment _TestAppointment;
        private clsLocalDrivingLicenseApplication _LDLApplication;

        public int TestID
        {
            get
            {
                return _TestID;
            }
        }

        public int TestAppointmentID
        {
            get
            {
                return _TestAppointmentID;
            }
        }

        public clsTestType.enTestType TestTypeID
        {
            set
            {
                _TestTypeID = value;

                switch (_TestTypeID)
                {
                    case clsTestType.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTestTypeImage.Image = Resources.Vision_512;
                        break;

                    case clsTestType.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTestTypeImage.Image = Resources.Written_Test_512;
                        break;

                    case clsTestType.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTestTypeImage.Image = Resources.driving_test_512;
                        break;
                }
            }
            get
            {
                return _TestTypeID;
            }
        }

        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

        public void LoadTestInfo(int TestAppointmentID)
        {
            _TestAppointmentID = TestAppointmentID;

            _TestAppointment = clsTestAppointment.Find(_TestAppointmentID);

            if(_TestAppointment == null)
            {
                MessageBox.Show("No Appointment with ID = " + _TestAppointmentID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _TestAppointmentID = -1;
                return;
            }

            _TestID = _TestAppointment.TestID;
            _LDLApplicationID = _TestAppointment.LDLApplicationID;

            _LDLApplication = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);

            if(_LDLApplication == null)
            {
                MessageBox.Show("No Local Driving License Application with ID = " + _LDLApplicationID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LDLApplicationID = -1;
                return;
            }

            lblLDLApplicationID.Text = _LDLApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LDLApplication.LicenseClassInfo.LicenseClassName;
            lblFullName.Text = _LDLApplication.PersonFullName;
            lblTrial.Text = _LDLApplication.TotalTrialsPerTest(_TestTypeID).ToString();
            lblTestDate.Text = clsFormat.DateToShort(_TestAppointment.AppointmentDate);
            lblFees.Text = _TestAppointment.PaidFees.ToString();
            lblTestID.Text = (_TestAppointment.TestID == -1) ? "Not Taken Yet" : _TestAppointment.TestID.ToString();
        }
    }
}