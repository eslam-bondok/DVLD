using System;
using System.Data;
using DVLD_Data_Access;

namespace DVLD_Business
{
    public class clsLicenseClass
    { 
        private enum enMode { AddNew = 0, Update = 1}

        private enMode _Mode;
        public int LicenseClassID { get; set; }
        public string LicenseClassName { get; set; }
        public string ClassDescription { get; set; }
        public int MinimumAllowedAge { get; set; }
        public int DefaultValidityLength { get; set; }
        public decimal ClassFees { get; set; }

        public clsLicenseClass()
        {
            this.LicenseClassID = -1;
            this.LicenseClassName = "";
            this.ClassDescription = "";
            this.MinimumAllowedAge = 18;
            this.DefaultValidityLength = 10;
            this.ClassFees = 0;
            this._Mode = enMode.AddNew;
        }

        private clsLicenseClass(int LicenseClassID, string LicenseClassName, string ClassDescription,
            int MinimumAllowedAge, int DefaultValidityLength, decimal ClassFees)
        {
            this.LicenseClassID = LicenseClassID;
            this.LicenseClassName = LicenseClassName;
            this.ClassDescription = ClassDescription;
            this.MinimumAllowedAge = MinimumAllowedAge;
            this.DefaultValidityLength = DefaultValidityLength;
            this.ClassFees = ClassFees;
            this._Mode = enMode.Update;
        }

        public static clsLicenseClass Find(int LicenseClassID)
        {
            string LicenseClassName = "", ClassDescription = "";
            int MinimumAllowedAge = 18, DefaultValidityLength = 10;
            decimal ClassFees = 0;

            bool IsFound = clsLicenseClassData.GetLicenseClassByID(LicenseClassID, ref LicenseClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees);

            if (IsFound)
                return new clsLicenseClass(LicenseClassID, LicenseClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);
            else
                return null;
        }

        public static clsLicenseClass Find(string LicenseClassName)
        {
            int LicenseClassID = -1, MinimumAllowedAge = 18, DefaultValidityLength = 10;
            string ClassDescription = "";
            decimal ClassFees = 0;

            bool IsFound = clsLicenseClassData.GetLicenseClassByName(LicenseClassName, ref LicenseClassID,
                ref ClassDescription, ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFees);

            if (IsFound)
                return new clsLicenseClass(LicenseClassID, LicenseClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFees);
            else
                return null;
        }

        public static DataTable GetAllLicenseClasses()
        {
            return clsLicenseClassData.GetAllLicenseClasses();
        }

        private bool _AddNew()
        {
            this.LicenseClassID = clsLicenseClassData.AddNewLicenseClass(this.LicenseClassName, this.ClassDescription, this.MinimumAllowedAge,
                this.DefaultValidityLength, this.ClassFees);

            return (this.LicenseClassID != -1);
        }

        private bool _Update()
        {
            return clsLicenseClassData.UpdateLicenseClass(this.LicenseClassID, this.LicenseClassName, this.ClassDescription, this.MinimumAllowedAge,
                this.DefaultValidityLength, this.ClassFees);
        }

        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNew())
                    {
                        _Mode = enMode.Update;

                        return true;
                    }
                    else
                        return false;

                case enMode.Update:
                    return _Update();
            }

            return false;
        }
    }
}