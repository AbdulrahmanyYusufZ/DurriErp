using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace BDMMSystem.Global_Classes
{
    public class clsValidatoin
    {


        public static void TextBoxCharactersOnly(KeyPressEventArgs e)
        {
     
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        public static bool IsTextBoxCharactersOnly(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar))
                return true;

            else
                return false;
        }
        public static void TextBoxNumberOnly(KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }


        public static void TextBoxNumberOnlyWithDecimalPoint(KeyPressEventArgs e, TextBox textBox)
        {
            // Allow control keys, digits, and a single decimal point
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true; // Disallow all other characters
            }
            else if (e.KeyChar == '.' && textBox.Text.Contains("."))
            {
                e.Handled = true; // Disallow multiple decimal points
            }
        }



        public static void TextBoxNumberOnlyWithOutDecimalPoint(KeyPressEventArgs e)
        {

            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        public static bool IsTextBoxNumberOnly(KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                return true;

            else
                return false;
        }


        public static bool IsTextEmpty(TextBox e)
        {
            return e.Text == "";
        }
        public static bool IsTextEmpty(TextBox e, TextBox ee)
        {
            if (e.Text == "" || ee.Text == "")
                return true;

            else
                return false;
        }
        public static bool ValidateEmail(string emailAddress)
        {
            var pattern = @"^[a-zA-Z0-9.!#$%&'*+-/=?^_`{|}~]+@[a-zA-Z0-9-]+(?:\.[a-zA-Z0-9-]+)*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(emailAddress);
        }

        public static bool ValidateInteger(string Number)
        {
            var pattern = @"^[0-9]*$";

            var regex = new Regex(pattern);

            return regex.IsMatch(Number);
        }

        public static bool ValidateFloat(string Number)
        {
            // Return false if the string is exactly "."
            if (Number == ".")
            {
                return false;
            }

            // Define the regex pattern for a valid float
            var pattern = @"^[0-9]*(?:\.[0-9]*)?$";

            var regex = new Regex(pattern);

            return regex.IsMatch(Number);
        }

        public static bool IsNumber(string Number)
        {
            return (ValidateInteger(Number) || ValidateFloat(Number));
        }

        public static decimal GetOnlyNumberFromTextDecimal(string Text)
        {
            string numericText = new string(Text.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());

            if (decimal.TryParse(numericText, out decimal result))
            {
                return result;
            }
            else
            {
                return -1;
            }
        }
        public static int GetOnlyNumberFromTextInt(string Text)
        {
             string numericText = new string(Text.Where((c, index) => char.IsDigit(c) || (c == '-' && index == 0)).ToArray());
            if (int.TryParse(numericText, out int result))
            {
                return result;
            }
            else
            {
                return -1;
            }
        }


        public static bool IsTextHaveNumber(string Text)
        {
            string numericText = new string(Text.Where(c => char.IsDigit(c) || c == '.' || c == '-').ToArray());

            if (numericText != "")
                return true;
            else
                return false;
        }
        public static decimal CalculateNewPriceByPercentage(decimal percentage, decimal price)
        {
            decimal AddedValue = (percentage / 100) * price;
            return price + AddedValue;
            
        }
        public static void AdjustFontSize(TextBox txt)
        {
            //byte Length = Convert.ToByte( txt.Text.Length);
            //if (txt.Text.Length > 15)
            //    txt.Font = new Font(txt.Font.FontFamily, Length / 2 .25f, txt.Font.Style);

            //else
            //    txt.Font = new Font(txt.Font.FontFamily, Length / 1.25f, txt.Font.Style);



            byte length = (byte)txt.MaxLength;
            float Size = txt.Size.Width / 10;


            if (txt.Text.Length > Size)
                txt.Font = new Font(txt.Font.FontFamily, length, txt.Font.Style);

            else
                txt.Font = new Font(txt.Font.FontFamily, length, txt.Font.Style);


        }


        public static int GetMaximumDayOfMonth(short year, byte month)
        {
            // Ensure valid month range
            if (month < 1 || month > 12)
                throw new ArgumentOutOfRangeException(nameof(month), "Month must be between 1 and 12.");

            // Ensure valid year range
            if (year < 1)
                throw new ArgumentOutOfRangeException(nameof(year), "Year must be a positive number.");

            return DateTime.DaysInMonth(year, month);
        }


        public static bool IsValidPath(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return false;

            try
            {
                // Check for invalid characters in the path
                string fullPath = Path.GetFullPath(path);
                string root = Path.GetPathRoot(path);

                // Check if the root is valid (e.g., "C:\" or "\\server\share")
                return !string.IsNullOrWhiteSpace(root) && Directory.Exists(root);
            }
            catch (Exception)
            {
                // Any exception indicates an invalid path
                return false;
            }
        }

        public static bool CheckPathExists(string path)
    {
        // Check if the path is a file
        if (File.Exists(path))
        {
            return true;
        }

        // Check if the path is a directory
        if (Directory.Exists(path))
        {
            return true;
        }

        // If neither file nor directory exists, return false
        return false;
    }
}
}
