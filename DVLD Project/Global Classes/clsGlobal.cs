using System;
using System.Windows.Forms;
using System.IO;
using DVLD_Business;

namespace DVLD_Project.Classes
{
    public class clsGlobal
    {
        public static clsUser CurrentUser;
        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
            try
            {
                string CurrentDirectory = Directory.GetCurrentDirectory();

                string FilePath = CurrentDirectory + "\\data.txt";

                if(Username == "" && File.Exists(FilePath))
                {
                    File.Delete(FilePath);

                    return false;
                }

                string DataToSave = Username + "#//#" + Password;

                using(StreamWriter Writer = new StreamWriter(FilePath))
                {
                    Writer.WriteLine(DataToSave);

                    return true;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An Error Occured: {ex.Message}");

                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            try
            {
                string CurrentDirectory = Directory.GetCurrentDirectory();

                string FilePath = CurrentDirectory + "\\data.txt";

                if(File.Exists(FilePath))
                {
                    using(StreamReader reader = new StreamReader(FilePath))
                    {
                        string Line;

                        while((Line = reader.ReadLine()) != null)
                        {
                            string[] result = Line.Split(new string[] { "#//#"}, StringSplitOptions.None);

                            Username = result[0];
                            Password = result[1];
                        }

                        return true;
                    }
                }
                else
                {
                    return false;
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"An Error Occurred: {ex.Message}");

                return false;
            }
        }
    }
}