using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace BDMMSystem
{
    public class clsFormat
    {


        public static string DateToShort(DateTime Dt1)
        {
            return Dt1.ToString("dd/MMMM/yyyy");
        }
        public static string FormatDateToNumber(DateTime date)
        {
            // Format the date to "day - month - year"
            return $"{date.Day}  -  {date.Month}  -  {date.Year}";
        }
        public static string ComputeHash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                // Compute the hash value from the UTF-8 encoded input string
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(input));


                // Convert the byte array to a lowercase hexadecimal string
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }


        public static string FormatNumberWithCommas(decimal? number)
        {
            if (number == null)
                return "0.00";    

            return number.Value.ToString("N2", CultureInfo.InvariantCulture);
        }

        public static string RemoveCommas(string NumberString)
        {

            return NumberString.Replace(",", "");
        }

        public static string NumberToText(int Number)
        {
            if (Number == 0)
            {
                return "";
            }

            if (Number >= 1 && Number <= 19)
            {
                string[] arr = { "", "واحد", "اثنان", "ثلاثة", "أربعة", "خمسة", "ستة", "سبعة", "ثمانية", "تسعة", "عشرة",
                        "أحد عشر", "اثنا عشر", "ثلاثة عشر", "أربعة عشر", "خمسة عشر", "ستة عشر", "سبعة عشر", "ثمانية عشر", "تسعة عشر" };
                return arr[Number] + " ";
            }

            if (Number >= 20 && Number <= 99)
            {
                string[] arr = { "", "", "عشرون", "ثلاثون", "أربعون", "خمسون", "ستون", "سبعون", "ثمانون", "تسعون" };
                return arr[Number / 10] + " " + NumberToText(Number % 10);
            }

            if (Number >= 100 && Number <= 199)
            {
                return "مائة " + NumberToText(Number % 100);
            }

            if (Number >= 200 && Number <= 999)
            {
                return NumberToText(Number / 100) + "مائة " + NumberToText(Number % 100);
            }

            if (Number >= 1000 && Number <= 1999)
            {
                return "ألف " + NumberToText(Number % 1000);
            }

            if (Number >= 2000 && Number <= 999999)
            {
                return NumberToText(Number / 1000) + " آلاف " + NumberToText(Number % 1000);
            }

            if (Number >= 1000000 && Number <= 1999999)
            {
                return "مليون " + NumberToText(Number % 1000000);
            }

            if (Number >= 2000000 && Number <= 999999999)
            {
                return NumberToText(Number / 1000000) + " ملايين " + NumberToText(Number % 1000000);
            }

            if (Number >= 1000000000 && Number <= 1999999999)
            {
                return "مليار " + NumberToText(Number % 1000000000);
            }

            return NumberToText(Number / 1000000000) + " مليارات " + NumberToText(Number % 1000000000);
        }

        public static decimal ConvertToDecimalWithFractions(decimal number, byte CountDecimalNumber)
        {
            return Math.Round((decimal)number, 2);
        }
        public static string ConvertToDateAsString(string dateString)
        {
            DateTime dateValue;
            bool isSuccess = DateTime.TryParseExact(
                dateString,
                "yyyy - M - d",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None,
                out dateValue
            );

            if (isSuccess)
            {
                // Format the DateTime to exclude the time component
                return dateValue.ToString("M/dd/yyyy");
            }
            else
            {
                throw new FormatException("Invalid date format."); // Throw an exception or handle the error
            }
        }
        public static DateTime ConvertStringToDate(string dateString)
        {
            // Define the format that matches the input string
            string format = "yyyy - M - d";

            // Parse the string to DateTime
            DateTime date;
            if (DateTime.TryParseExact(dateString, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date))
            {
                return date;
            }
            else
            {
                throw new FormatException("Invalid date format. Please use 'yyyy - M - d'.");
            }
        }
        public static DateTime ConvertStringToDate2(string dateString)
        {
            // Define the format that matches the input string
            string format = "M/d/yyyy h:mm:ss tt";

            // Parse the string to DateTime
            DateTime date;
            if (DateTime.TryParseExact(dateString, format, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out date))
            {
                return date;
            }
            else
            {
                throw new FormatException("Invalid date format. Please use 'M/d/yyyy h:mm:ss tt'.");
            }
        }

        public static DateTime ConvertToDate(short year, byte month, byte day)
        {

            // Create a DateTime object
            DateTime date = new DateTime(year, month, day);

            return date;
        }


        public static string GetDateToTextYYMMDD(string Date)
        {
            DateTime dt = Convert.ToDateTime(Date);

            return (dt.Year + " - " + dt.Month + " - " + dt.Day).ToString();

        }
        public static string ConvertDecimalToStringRemove000(decimal number)
        {
            // Convert the decimal to string, removing trailing zeros
            return number.ToString("0.#######");
        }

        public static DataTable ConvertDataGridViewToDataTable(DataGridView dgv)
        {
            DataTable dt = new DataTable();

            // Create columns in DataTable with the same headers as DataGridView
            foreach (DataGridViewColumn column in dgv.Columns)
            {
                dt.Columns.Add(column.HeaderText, column.ValueType ?? typeof(string)); // Handle null types, default to string
            }

            // Add rows to DataTable from DataGridView
            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (!row.IsNewRow) // Avoid adding empty new row in DataGridView
                {
                    DataRow dataRow = dt.NewRow();
                    for (short i = 0; i < dgv.Columns.Count; i++)
                    {
                        dataRow[i] = row.Cells[i].Value ?? DBNull.Value; // Handle null values
                    }
                    dt.Rows.Add(dataRow);
                }
            }

            return dt;
        }


        private static readonly Dictionary<int, string> ArabicMonths = new Dictionary<int, string>
    {
        { 1, "يناير" },
        { 2, "فبراير" },
        { 3, "مارس" },
        { 4, "أبريل" },
        { 5, "مايو" },
        { 6, "يونيو" },
        { 7, "يوليو" },
        { 8, "أغسطس" },
        { 9, "سبتمبر" },
        { 10, "أكتوبر" },
        { 11, "نوفمبر" },
        { 12, "ديسمبر" }
    };

        public static string GetArabicDate(DateTime date)
        {
            // Get the Arabic month name using the month number
            string arabicMonth = ArabicMonths[date.Month];

            // Format the date as "day - Arabic month - year"
            return $"{date.Day} - {arabicMonth} - {date.Year}";
        }

        public static byte[] ImageToByteArray(string imagePath)
        {
            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
            {
                byte[] imageBytes = new byte[fs.Length];
                fs.Read(imageBytes, 0, (int)fs.Length);
                return imageBytes;
            }
        }



        public static class FormStyler
        {
    
            public static void ApplyStandardStyle(Form form)
            {
                form.AutoScaleMode = AutoScaleMode.Dpi;
                ApplyStyleToControls(form);
            }
            public static void ApplyIconButtonStyles(Form form)
            { 
            }

            private static void ApplyStyleToControls(Control parent)
            {
                foreach (Control ctrl in parent.Controls)
                {
                    if (ctrl is DataGridView dgv)
                    {
                        dgv.DefaultCellStyle.Font = new Font("Tahoma", 10);
                        dgv.RowTemplate.Height = 28;
                        dgv.Height = 455;

                        bool hasFrozenColumns = dgv.Columns.Cast<DataGridViewColumn>().Any(c => c.Frozen);
                        if (!hasFrozenColumns)
                        {
                            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                        }

                        foreach (DataGridViewColumn col in dgv.Columns)
                        {
                            if (!col.Frozen)
                                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        }
                    }
                    else if (ctrl is TextBox txt)
                    {
                        if (!txt.ReadOnly)
                        {
                            txt.BorderStyle = BorderStyle.Fixed3D;
                            txt.Multiline = false;
                        }
                    }

                    if (ctrl.HasChildren)
                        ApplyStyleToControls(ctrl);
                }
            }
            //private static void ApplyIconButtonStylesInClass(Control parent)
            //{
            //    foreach (Control ctrl in parent.Controls)
            //    {
            //        if (ctrl is FontAwesome.Sharp.IconButton iconBtn)
            //        {
            //            iconBtn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            //            iconBtn.IconSize = 42;
            //            iconBtn.ImageAlign = ContentAlignment.MiddleLeft;
            //            iconBtn.TextAlign = ContentAlignment.MiddleRight;
            //            iconBtn.TextImageRelation = TextImageRelation.Overlay;
            //            iconBtn.Padding = new Padding(0);
            //            iconBtn.UseCompatibleTextRendering = false;
            //            iconBtn.AutoSize = false; 
            //        }
                     
            //        if (ctrl.HasChildren && ctrl != parent)
            //            ApplyIconButtonStylesInClass(ctrl);
            //    }
            //}



        }
    }
}







     

 