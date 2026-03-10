using System;
using System.Windows.Forms;
using System.IO;
using DVLD_Business;
using DVLD_Project.Properties;
using DVLD_Project.Classes;

namespace DVLD_Project.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID;

        private clsLicense _License;

        public int LicenseID { get { return _LicenseID; } }

        public clsLicense SelectedLicenseInfo { get { return _License; } }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                pbDriverImage.Image = Resources.Male_512;
            else
                pbDriverImage.Image = Resources.Female_512;

            string ImagePath = _License.DriverInfo.PersonInfo.ImagePath;

            if (ImagePath != "")
                if (File.Exists(ImagePath))
                    pbDriverImage.Load(ImagePath);
                else
                    MessageBox.Show("Could not find this image : " + ImagePath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicense.Find(LicenseID);

            if(_License == null)
            {
                MessageBox.Show("No License with ID = " + LicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblLicenseClass.Text = _License.LicenseClassInfo.LicenseClassName;
            lblFullName.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = (_License.DriverInfo.PersonInfo.Gender == 0) ? "Male" : "Female";
            lblIssueDate.Text = clsFormat.DateToShort(_License.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_License.ExpirationDate);
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = (_License.Notes == "") ? "No Notes" : _License.Notes;
            lblIsActive.Text = (_License.IsActive) ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateToShort(_License.DriverInfo.PersonInfo.DateOfBirth);
            lblDriverID.Text = _License.DriverID.ToString();
            lblIsDetained.Text = (_License.IsDetained) ? "Yes" : "No";
            pbGenderImage.Image = (_License.DriverInfo.PersonInfo.Gender == 0) ? Resources.Man_32 : Resources.Woman_32;
            _LoadPersonImage();
        }
    }
}