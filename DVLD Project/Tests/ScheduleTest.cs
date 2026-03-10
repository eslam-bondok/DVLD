using System;
using System.Windows.Forms;
using DVLD_Business;

namespace DVLD_Project.Tests
{
    public partial class frmScheduleTest : Form
    {
        private int _LDLApplicationID = -1;
        private int _AppointmentID = -1;
        private clsTestType.enTestType _TestTypeID = clsTestType.enTestType.VisionTest;
        public frmScheduleTest(int LDLApplicationID, clsTestType.enTestType TestTypeID, int AppointmentID = -1)
        {
            InitializeComponent();

            this._LDLApplicationID = LDLApplicationID;
            this._TestTypeID = TestTypeID;
            this._AppointmentID = AppointmentID;
        }

        private void frmScheduleTest_Load(object sender, EventArgs e)
        {
            ctrlScheduleTest1.TestTypeID = _TestTypeID;
            ctrlScheduleTest1.LoadInfo(_LDLApplicationID, _AppointmentID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}