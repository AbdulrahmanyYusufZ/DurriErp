using BDMM_Buisness;
using BDMM_System;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMMSystem
{
    internal static class clsGlobal
    {
          public static clsUser CurrentUser;
        public enum enDefaultLanguage
        {
            Arabic = 1,English = 2
        } 
        public static enDefaultLanguage CurrentLanguage = enDefaultLanguage.Arabic;

        public static string  DefaultLanguage;

        public static string CompanyName = clsMainSettings.GetValueInSetingByName("Company Name");
        public static string logoImage = clsMainSettings.GetValueInSetingByName("LogoImagePath");

        public static bool RememberUsernameAndPassword(string Username, string Password)
        {
            try
            {
                //this will get the current project directory folder.
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();


                // Define the path to the text file where you want to save the data
                string filePath = currentDirectory + "\\data.txt";

                //incase the username is empty, delete the file
                if (Username == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                // concatonate username and passwrod withe seperator.
                string dataToSave = Username + "#//#" + Password;

                // Create a StreamWriter to write to the file
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Write the data to the file
                    writer.WriteLine(dataToSave);

                    return true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }
        }

        public static bool GetStoredCredential(ref string Username, ref string Password)
        {
            //this will get the stored username and password and will return true if found and false if not found.
            try
            {
                //gets the current project's directory
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();

                // Path for the file that contains the credential.
                string filePath = currentDirectory + "\\data.txt";

                // Check if the file exists before attempting to read it
                if (File.Exists(filePath))
                {
                    // Create a StreamReader to read from the file
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        // Read data line by line until the end of the file
                        string line;
                        while ((line = reader.ReadLine()) != null)
                        {
                            Console.WriteLine(line); // Output each line of data to the console
                            string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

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
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool GetStoredCredentialByWindowsReg(ref string Username, ref string Password)
        {
            // Specify the Registry key and path
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\DVLD_Settings";
            string valueNameUserName = "User Name";
            string valueNamerdPassword = "Password";


            try
            {
                // Read the value from the Registry
                Username = Registry.GetValue(keyPath, valueNameUserName, null) as string;
                Password = Registry.GetValue(keyPath, valueNamerdPassword, null) as string;

                //  return !string.IsNullOrWhiteSpace(Username) && string.IsNullOrWhiteSpace(Password);
                if (Username != null && Password != null)
                {
                    return true;
                }
                else
                    return false;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
                return false;
            }

        }
        public static bool CheckAccessRight(Button btn)
        {
            if (!CurrentUser.CheckAccessPerimission(Convert.ToInt64(btn.Tag)))
            {
                frmShowErrorAccessDenied frm = new frmShowErrorAccessDenied();
                frm.ShowDialog();
                return false;
            }
            else
            {
                return true;
            }
        }
        public static bool CheckAccessRight(long Perimission)
        {
            if (!CurrentUser.CheckAccessPerimission(Perimission))
            {
                frmShowErrorAccessDenied frm = new frmShowErrorAccessDenied();
                frm.ShowDialog();
                return false;
            }
            else
            {
                return true;
            }
        }

 



}
}
