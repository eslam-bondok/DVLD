using System;
using System.Data;
using System.IO;
using System.ComponentModel;
using System.Windows.Forms;
using DVLD_Project.Properties;
using DVLD_Project.Classes;
using DVLD_Business;

namespace DVLD_Project.People
{
    public partial class frmAddEditPerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int PersonID);

        public event DataBackEventHandler DataBack;

        private enum enMode { AddNew = 0, Update = 1}
        private enum enGender { Male = 0, Female = 1}

        private int _PersonID;
        private enMode _Mode;
        private clsPerson _Person;

        public frmAddEditPerson()
        {
            InitializeComponent();

            this._Mode = enMode.AddNew;
        }

        public frmAddEditPerson(int PersonID)
        {
            InitializeComponent();

            this._PersonID = PersonID;
            this._Mode = enMode.Update;
        }

        private void _FillComboboxWithCountries()
        {
            DataTable dtCountries = clsCountry.GetAllCountries();

            foreach(DataRow Record in dtCountries.Rows)
            {
                cbCountry.Items.Add(Record["CountryName"]);
            }
        }

        private void _SelectGender()
        {
            if (_Person.Gender == 0)
                rbMale.Checked = true;
            else
                rbFemale.Checked = true;
        }

        private void _LoadPersonData()
        {
            _Person = clsPerson.Find(_PersonID);

            if(_Person == null)
            {
                MessageBox.Show("This Person is not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lblPersonID.Text = _Person.PersonID.ToString();
            txtFirstName.Text = _Person.FirstName;
            txtSecondName.Text = _Person.SecondName;
            txtThirdName.Text = _Person.ThirdName;
            txtLastName.Text = _Person.LastName;
            txtNationalNo.Text = _Person.NationalNo;
            dtpDateOfBirth.Value = _Person.DateOfBirth;
            txtPhone.Text = _Person.Phone;
            txtEmail.Text = _Person.Email;
            txtAddress.Text = _Person.Address;
            cbCountry.SelectedIndex = cbCountry.FindString(_Person.CountryInfo.CountryName);

            _SelectGender();

            if (_Person.ImagePath != "")
            {
                pbPersonImage.ImageLocation = _Person.ImagePath;
                lblRemove.Visible = true;
            }
        }

        private void _SavePersonData()
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields are not Valid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }

            if (!_HandlePersonImage())
                return;

            _Person.NationalNo = txtNationalNo.Text.Trim();
            _Person.FirstName = txtFirstName.Text.Trim();
            _Person.SecondName = txtSecondName.Text.Trim();
            _Person.ThirdName = txtThirdName.Text.Trim();
            _Person.LastName = txtLastName.Text.Trim();
            _Person.Address = txtAddress.Text.Trim();
            _Person.Phone = txtPhone.Text.Trim();
            _Person.Email = txtEmail.Text.Trim();
            _Person.DateOfBirth = dtpDateOfBirth.Value;
            _Person.Gender = (rbMale.Checked) ? (short)enGender.Male : (short)enGender.Female;
            _Person.NationalityCountryID = clsCountry.Find(cbCountry.Text).CountryID;
            _Person.CountryInfo = clsCountry.Find(_Person.NationalityCountryID);

            if (pbPersonImage.ImageLocation != null)
                _Person.ImagePath = pbPersonImage.ImageLocation;
            else
                _Person.ImagePath = "";

            if(_Person.Save())
            {
                lblPersonID.Text = _Person.PersonID.ToString();

                lblTitle.Text = "Update Person";

                _Mode = enMode.Update;

                MessageBox.Show("Data Saved Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);

                DataBack?.Invoke(this, _Person.PersonID);
            }
            else
            {
                MessageBox.Show("Failed to Save Data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _SetTitleAndPerson()
        {
            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = "Add New Person";

                _Person = new clsPerson();
            }
            else
            {
                lblTitle.Text = "Update Person";
            }
        }

        private void _SetDefaultImage()
        {
            if (rbMale.Checked)
                pbPersonImage.Image = Resources.Male_512;
            else
                pbPersonImage.Image = Resources.Female_512;

            lblRemove.Visible = (pbPersonImage.ImageLocation != null);
        }

        private void _SetCorrectDateOfBirthRange()
        {
            dtpDateOfBirth.MaxDate = DateTime.Now.AddYears(-18);
            dtpDateOfBirth.MinDate = DateTime.Now.AddYears(-100);
            dtpDateOfBirth.Value = dtpDateOfBirth.MaxDate;
        }

        private void _InitializeControlsWithDefaultValues()
        {
            cbCountry.SelectedIndex = cbCountry.FindString("United States");
            txtFirstName.Text = "";
            txtSecondName.Text = "";
            txtThirdName.Text = "";
            txtLastName.Text = "";
            txtNationalNo.Text = "";
            txtPhone.Text = "";
            txtEmail.Text = "";
            txtAddress.Text = "";
            rbMale.Checked = true;
        }

        private void _ResetDefaultValues()
        {
            _FillComboboxWithCountries();
            _SetTitleAndPerson();
            _SetDefaultImage();
            _SetCorrectDateOfBirthRange();
            _InitializeControlsWithDefaultValues();
        }

        private void AddEditPerson_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();

            if(_Mode == enMode.Update)
                _LoadPersonData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            _SavePersonData();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private bool _HandlePersonImage()
        {
            if(_Person.ImagePath != pbPersonImage.ImageLocation)
            {
                if(_Person.ImagePath != "")
                {
                    try
                    {
                        File.Delete(_Person.ImagePath);
                    }
                    catch(IOException)
                    {

                    }
                }
            }

            if(pbPersonImage.ImageLocation != null)
            {
                string SourceImageFile = pbPersonImage.ImageLocation.ToString();

                if(clsUtil.CopyImageToProjectImagesFolder(ref SourceImageFile))
                {
                    pbPersonImage.ImageLocation = SourceImageFile;
                    return true;
                }
                else
                {
                    MessageBox.Show("Error Copying Image File", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }

        private void lblRemove_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbPersonImage.ImageLocation = null;
            _SetDefaultImage();
            lblRemove.Visible = false;
        }

        private void lblSetImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Title = "Choose an Image";
            openFileDialog1.FileName = "";
            openFileDialog1.Filter = "Image Files|*.jpg;*.png;*.jpeg;*.gif;*.bmp";

            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string SelectedFilePath = openFileDialog1.FileName;

                pbPersonImage.ImageLocation = SelectedFilePath;

                lblRemove.Visible = true;
            }
        }

        private void ValidateEmptyTextBox(object sender, CancelEventArgs e)
        {
            TextBox Temp = (TextBox)sender;

            if(string.IsNullOrEmpty(Temp.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(Temp, "This Field is required.");
            }
            else
            {
                errorProvider1.SetError(Temp, null);
            }
        }

        private void txtEmail_Validating(object sender, CancelEventArgs e)
        {
            if (txtEmail.Text.Trim() == "")
                return;

            if(!clsValidation.ValidateEmail(txtEmail.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtEmail, "This Email is not Valid");
            }
            else
            {
                errorProvider1.SetError(txtEmail, null);
            }
        }

        private void txtNationalNo_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "This Field is required.");
                return;
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }

            if(txtNationalNo.Text.Trim() != _Person.NationalNo && clsPerson.IsPersonExist(txtNationalNo.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtNationalNo, "National Number is used for another person!");
            }
            else
            {
                errorProvider1.SetError(txtNationalNo, null);
            }
        }

        private void GenderSelected(object sender, EventArgs e)
        {
            if (pbPersonImage.ImageLocation == null)
                _SetDefaultImage();
        }
    }
}