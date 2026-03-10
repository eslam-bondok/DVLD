using System;
using System.Data;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Classes;

namespace DVLD_Project.Applications.Local_Driving_License
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        private enum enMode { AddNew = 0, Update = 1};

        private enMode _Mode;
        private int _LDLApplicationID;
        private clsLocalDrivingLicenseApplication _LocalApplication;
        private int _SelectedPersonID;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();

            this._Mode = enMode.AddNew;
        }

        public frmAddUpdateLocalDrivingLicenseApplication(int LDLApplicationID)
        {
            InitializeComponent();

            this._LDLApplicationID = LDLApplicationID;
            this._Mode = enMode.Update;
        }

        private void _FillComboboxWithLicenseClasses()
        {
            DataTable dtLicenseClasses = clsLicenseClass.GetAllLicenseClasses();

            foreach(DataRow Record in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(Record["ClassName"]);
            }
        }

        private void _ResetDefaultValues()
        {
            _FillComboboxWithLicenseClasses();

            if(_Mode == enMode.AddNew)
            {
                lblTitle.Text = "New Local Driving License Application";
                this.Text = "New Local Driving License Application";
                _LocalApplication = new clsLocalDrivingLicenseApplication();
                ctrlPersonCardWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblApplicationFees.Text = clsApplicationType.Find((int)clsApplication.enApplicationType.NewLocalLicenseApplication).ApplicationTypeFees.ToString();
                lblCreatedByUserName.Text = clsGlobal.CurrentUser.UserName;
                cbLicenseClass.SelectedIndex = 2;
            }

            if(_Mode == enMode.Update)
            {
                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                ctrlPersonCardWithFilter1.FilterEnabled = false;
                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }
        }

        private void _LoadData()
        {
            _LocalApplication = clsLocalDrivingLicenseApplication.Find(_LDLApplicationID);

            if(_LocalApplication == null)
            {
                MessageBox.Show("This Application is not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalApplication.ApplicantPersonID);
            lblDLApplicationID.Text = _LocalApplication.LocalDrivingLicenseApplicationID.ToString();
            lblApplicationDate.Text = _LocalApplication.ApplicationDate.ToShortDateString();
            lblCreatedByUserName.Text = _LocalApplication.CreatedByUserInfo.UserName;
            lblApplicationFees.Text = _LocalApplication.PaidFees.ToString();
            cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(_LocalApplication.LicenseClassInfo.LicenseClassName);
            _SelectedPersonID = ctrlPersonCardWithFilter1.PersonID;
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                tpApplicationInfo.Enabled = true;
                tcLocalApplication.SelectedTab = tcLocalApplication.TabPages["tpApplicationInfo"];
                btnSave.Enabled = true;
                return;
            }

            if(ctrlPersonCardWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcLocalApplication.SelectedTab = tcLocalApplication.TabPages["tpApplicationInfo"];

            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenseClass.Find(cbLicenseClass.Text).LicenseClassID;

            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplication.enApplicationType.NewLocalLicenseApplication, LicenseClassID);

            if(ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected person already has an active Application with ID = " + ActiveApplicationID, "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                cbLicenseClass.Focus();
                return;
            }

            if(clsLicense.IsLicenseExistByPersonID(_SelectedPersonID, LicenseClassID))
            {
                MessageBox.Show("Person already has a license with the same applied driving Application", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _LocalApplication.LicenseClassID = LicenseClassID;
            
            if(_Mode == enMode.AddNew)
            {
                _LocalApplication.ApplicantPersonID = _SelectedPersonID;
                _LocalApplication.ApplicationTypeID = (int)clsApplication.enApplicationType.NewLocalLicenseApplication;
                _LocalApplication.PaidFees = clsApplicationType.Find((int)clsApplication.enApplicationType.NewLocalLicenseApplication).ApplicationTypeFees;
                _LocalApplication.ApplicationDate = DateTime.Now;
                _LocalApplication.CreatedByUserID = clsGlobal.CurrentUser.UserID;
                _LocalApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;
                _LocalApplication.LastStatusDate = DateTime.Now;
            }

            if(_LocalApplication.Save())
            {
                lblDLApplicationID.Text = _LocalApplication.LocalDrivingLicenseApplicationID.ToString();

                _Mode = enMode.Update;

                lblTitle.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
            }
            else
            {
                MessageBox.Show("Failed to Save Data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ctrlPersonCardWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonCardWithFilter1.FilterFocus();
        }
    }
}