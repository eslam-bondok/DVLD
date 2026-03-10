using System;
using System.IO;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Project.Classes;
using DVLD_Project.Properties;

namespace DVLD_Project.Licenses.International_Licenses.Controls
{
    public partial class ctrlDriverInternationalLicenseInfo : UserControl
    {
        private int _InternationalLicenseID;
        private clsInternationalLicense _InternationalLicense;

        public int InternationalLicenseID { get { return _InternationalLicenseID; } }
        public clsInternationalLicense SelectedInternationalLicenseInfo { get { return _InternationalLicense; } }

        public ctrlDriverInternationalLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (_InternationalLicense.PersonInfo.Gender == 0)
                pbDriverImage.Image = Resources.Male_512;
            else
                pbDriverImage.Image = Resources.Female_512;

            string ImageFile = _InternationalLicense.PersonInfo.ImagePath;

            if (ImageFile != "")
                if (File.Exists(ImageFile))
                    pbDriverImage.Load(ImageFile);
                else
                    MessageBox.Show("Cannot Find Image = " + ImageFile, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void LoadInternationalLicenseInfo(int InternationalLicenseID)
        {
           _InternationalLicense = clsInternationalLicense.Find(InternationalLicenseID);

            if(_InternationalLicense == null)
            {
                MessageBox.Show("No International License with ID = " + InternationalLicenseID, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _InternationalLicenseID = -1;
                return;
            }

            _InternationalLicenseID = InternationalLicenseID;
            lblFullName.Text = _InternationalLicense.ApplicantFullName;
            lblInternationalLicenseID.Text = _InternationalLicense.InternationalLicenseID.ToString();
            lblLocalLicenseID.Text = _InternationalLicense.LocalLicenseID.ToString();
            lblNationalNo.Text = _InternationalLicense.PersonInfo.NationalNo;
            lblGender.Text = (_InternationalLicense.PersonInfo.Gender == 0) ? "Male" : "Female";
            lblIssueDate.Text = clsFormat.DateToShort(_InternationalLicense.IssueDate);
            lblExpirationDate.Text = clsFormat.DateToShort(_InternationalLicense.ExpirationDate);
            lblApplicationID.Text = _InternationalLicense.ApplicationID.ToString();
            lblIsActive.Text = (_InternationalLicense.IsActive) ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateToShort(_InternationalLicense.PersonInfo.DateOfBirth);
            lblDriverID.Text = _InternationalLicense.DriverID.ToString();
            pbGenderImage.Image = (_InternationalLicense.PersonInfo.Gender == 0)? Resources.Man_32 : Resources.Woman_32;
            _LoadPersonImage();
        }
    }
}