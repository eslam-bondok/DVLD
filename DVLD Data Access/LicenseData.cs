using System;
using System.Data;
using System.Data.SqlClient;

namespace DVLD_Data_Access
{
    public class clsLicenseData
    { 
        public static bool GetLicenseByID(int LicenseID, ref int ApplicationID, ref int DriverID, 
            ref int LicenseClassID, ref DateTime IssueDate, ref DateTime ExpirationDate,
            ref string Notes, ref decimal Fees, ref bool IsActive, ref int IssueReasonID, ref int UserID)
        {
            bool IsFound = false;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Licenses where LicenseID = @LicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if(reader.Read())
                {
                    IsFound = true;
                    ApplicationID = (int)reader["ApplicationID"];
                    DriverID = (int)reader["DriverID"];
                    LicenseClassID = (int)reader["LicenseClass"];
                    IssueDate = (DateTime)reader["IssueDate"];
                    ExpirationDate = (DateTime)reader["ExpirationDate"];
                    Fees = (decimal)reader["PaidFees"];
                    IsActive = (bool)reader["IsActive"];
                    IssueReasonID = (byte)reader["IssueReason"];
                    UserID = (int)reader["CreatedByUserID"];
                    Notes = (reader["Notes"] != DBNull.Value) ? (string)reader["Notes"] : "";
                }

                reader.Close();
            }
            catch(Exception ex)
            {
                IsFound = false;
            }
            finally
            {
                Connection.Close();
            }

            return IsFound;
        }

        public static int AddNewLicense(int ApplicationID, int DriverID, int LicenseClassID,
            DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive,
            int IssueReasonID, int CreatedByUserID)
        {
            int LicenseID = -1;

            SqlConnection Connecton = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Insert Into Licenses
                            (ApplicationID, DriverID, LicenseClass, IssueDate, ExpirationDate, Notes,
                             PaidFees, IsActive, IssueReason, CreatedByUserID)
                             values(@ApplicationID, @DriverID, @LicenseClassID, @IssueDate, @ExpirationDate,
                             @Notes, @PaidFees, @IsActive, @IssueReasonID, @CreatedByUserID);
                
                             select Scope_Identity();";

            SqlCommand Command = new SqlCommand(Query, Connecton);

            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@IssueReasonID", IssueReasonID);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            if (Notes == "")
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Notes", Notes);

            try
            {
                Connecton.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int InsertedID))
                    LicenseID = InsertedID;
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connecton.Close();
            }

            return LicenseID;
        }

        public static bool UpdateLicense(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID,
            DateTime IssueDate, DateTime ExpirationDate, string Notes, decimal PaidFees, bool IsActive,
            int IssueReasonID, int CreatedByUserID)
        {
            int AffectedRows = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Update Licenses
                             ApplicationID = @ApplicationID,
                             DriverID = @DriverID,
                             LicenseClass = @LicenseClassID,
                             IssueDate = @IssueDate,
                             ExpirationDate = @ExpirationDate,
                             Notes = @Notes,
                             PaidFees = @PaidFees,
                             IsActive = @IsActive,
                             IssueReason = @IssueReason,
                             CreatedByUserID = @CreatedByUserID
                             where LicenseID = @LicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);
            Command.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            Command.Parameters.AddWithValue("@DriverID", DriverID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            Command.Parameters.AddWithValue("@IssueDate", IssueDate);
            Command.Parameters.AddWithValue("@ExpirationDate", ExpirationDate);
            Command.Parameters.AddWithValue("@PaidFees", PaidFees);
            Command.Parameters.AddWithValue("@IsActive", IsActive);
            Command.Parameters.AddWithValue("@IssueReasonID", IssueReasonID);
            Command.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            if (Notes == "")
                Command.Parameters.AddWithValue("@Notes", DBNull.Value);
            else
                Command.Parameters.AddWithValue("@Notes", Notes);
            try
            {
                Connection.Open();

                AffectedRows = Command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return (AffectedRows > 0);
        }

        public static DataTable GetAllLicenses()
        {
            DataTable dtLicenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select * from Licenses;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if(reader.HasRows)
                {
                    dtLicenses.Load(reader);
                }

                reader.Close();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return dtLicenses;
        }

        public static DataTable GetDriverLicenses(int DriverID)
        {
            DataTable dtDriverLicenses = new DataTable();

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select Licenses.LicenseID, ApplicationID, LicenseClasses.ClassName, Licenses.IssueDate,
                             Licenses.ExpirationDate, Licenses.IsActive From Licenses inner join LicenseClasses
                             on Licenses.LicenseClass = LicenseClasses.LicenseClassID
                             where DriverID = @DriverID
                             order by IsActive Desc, ExpirationDate Desc;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@DriverID", DriverID);

            try
            {
                Connection.Open();

                SqlDataReader reader = Command.ExecuteReader();

                if(reader.HasRows)
                {
                    dtDriverLicenses.Load(reader);
                }

                reader.Close();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return dtDriverLicenses;
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClassID)
        {
            int LicenseID = -1;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"select LicenseID
                             from Licenses inner join Drivers
                             on Licenses.DriverID = Drivers.DriverID
                             where PersonID = @PersonID and LicenseClass = @LicenseClassID and IsActive = 1;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@PersonID", PersonID);
            Command.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);

            try
            {
                Connection.Open();

                object result = Command.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                    LicenseID = ID;
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return LicenseID;
        }

        public static bool DeactivateLicense(int LicenseID)
        {
            int AffectedRows = 0;

            SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString);

            string Query = @"Update Licenses
                             set IsActive = 0
                             where LicenseID = @LicenseID;";

            SqlCommand Command = new SqlCommand(Query, Connection);

            Command.Parameters.AddWithValue("@LicenseID", LicenseID);

            try
            {
                Connection.Open();

                AffectedRows = Command.ExecuteNonQuery();
            }
            catch(Exception ex)
            {

            }
            finally
            {
                Connection.Close();
            }

            return (AffectedRows > 0);
        }
    }
}