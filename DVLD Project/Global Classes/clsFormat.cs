using System;

namespace DVLD_Project.Classes
{
    public class clsFormat
    {
        public static string DateToShort(DateTime Date)
        {
            return Date.ToString("dd/MMM/yyyy");
        }
    }
}