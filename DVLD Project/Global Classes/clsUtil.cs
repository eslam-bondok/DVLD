using System;
using System.Windows.Forms;
using System.IO;

namespace DVLD_Project.Classes
{
    public class clsUtil
    {
        public static string GenerateGUID()
        {
            Guid NewGuid = Guid.NewGuid();

            return NewGuid.ToString();
        }

        public static bool CreateFolderIfDoesNotExist(string FolderPath)
        {
            if(!Directory.Exists(FolderPath))
            {
                try
                {
                    Directory.CreateDirectory(FolderPath);

                    return true;
                }
                catch(Exception ex)
                {
                    MessageBox.Show("Error Creating Folder : " + ex.Message);

                    return false;
                }
            }

            return true;
        }

        public static string ReplaceFileNameWithGUID(string SourceFile)
        {
            FileInfo fi = new FileInfo(SourceFile);

            string Exetension = fi.Extension;

            return GenerateGUID() + Exetension;
        }

        public static bool CopyImageToProjectImagesFolder(ref string SoureceFile)
        {
            string DestinationFolder = @"C:\DVLD-People-Images\";

            if(!CreateFolderIfDoesNotExist(DestinationFolder))
            {
                return false;
            }

            string DestinationFile = DestinationFolder + ReplaceFileNameWithGUID(SoureceFile);

            try
            {
                File.Copy(SoureceFile, DestinationFile, true);
            }
            catch(IOException iox)
            {
                MessageBox.Show(iox.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }

            SoureceFile = DestinationFile;

            return true;
        }
    }
}