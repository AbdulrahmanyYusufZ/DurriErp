using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsUser
    {

        public Int16 UserID { get; set; }
        public Int16 EmployeeID { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public Boolean IsActive { get; set; }
        public long Permission { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsEmployee EmployeeInfo;

        public clsUser()
        {
            this.UserID = 0;
            this.EmployeeID = 0;
            this.UserName = "";
            this.Password = "";
            this.IsActive = false;
            this.Permission = 0;
            EmployeeInfo = new clsEmployee();
            Mode = enMode.AddNew;
        }


        private clsUser(Int16 UserID, Int16 EmployeeID, string UserName, string Password, Boolean IsActive, long Permission)
        {
            this.UserID = UserID;
            this.EmployeeID = EmployeeID;
            this.UserName = UserName;
            this.Password = Password;
            this.IsActive = IsActive;
            this.Permission = Permission;
            EmployeeInfo = clsEmployee.Find(EmployeeID);
            Mode = enMode.UpDate;
        }
        public bool CheckAccessPerimission(long btnPermission)
        {
            if (this.Permission == -1)
            {
                return true;
            }

            if ((btnPermission & this.Permission) == btnPermission)


                return true;
            else

                return false;

        }
        private bool _AddNewUser()
        {
            this.UserID = (short)clsUserDataLayer.AddNewUser(this.EmployeeID, this.UserName, SimpleEncryptor.Encrypt(this.Password), this.IsActive, this.Permission);
            return (this.UserID != -1);
        }

        private bool _UpDateUser()
        {
            return clsUserDataLayer.UpDateUser(this.UserID, this.EmployeeID, this.UserName, SimpleEncryptor.Encrypt(this.Password), this.IsActive, this.Permission);
        }

        public static bool IsUserExsis(Int16 ID)
        {
            return clsUserDataLayer.IsUserExist(ID);
        }
        public static clsUser Find(string UserName)
        {
            Int16 EmployeeID = -1;
            short UsrtID = -1;
            string Password = "";
            Boolean IsActive = false;
            long Permission = 0;
            if (clsUserDataLayer.FindByIDUser(UserName, ref EmployeeID, ref UsrtID, ref Password, ref IsActive, ref Permission)
)
            {
                return new clsUser(UsrtID, EmployeeID, UserName, SimpleEncryptor.Decrypt(Password), IsActive, Permission)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteUser(Int16 ID)
        {
            return clsUserDataLayer.DeleteUser(ID);
        }
        public static DataTable GetAllUser()
        {
            return clsUserDataLayer.AllUser();
        }
        public static DataTable GetAllUserByUserName(string StartWith)
        {
            return clsUserDataLayer.AllUserByUserName(StartWith);
        }


        public static bool IsUserNameExsit(string UserName)
        {
            return clsUserDataLayer.IsUserNameExsit(UserName);
        }
        public static bool IsEmployeeIsUser(short EmployeeID)
        {
            return clsUserDataLayer.IsEmployeeIsUser(EmployeeID);
        }
        public static short GetUserIDByUserName(string UserName)
        {
            return clsUserDataLayer.GetUserIDByUserName(UserName);
        }
        public static string GetUserNameByUserID(short UserID)
        {
            return clsUserDataLayer.GetUserNameByUserID(UserID);
        }

        public static bool AddNewPaymentReminders(
      decimal amount,
      byte paymentDeadlineType,
      int paymentDeadlineID,
      DateTime paymentDeadline,
      bool paymentOrReceipt,
      short userID,
      string note)
        {
            int TransferID = (int)clsUserDataLayer.AddNewPaymentReminders(amount, paymentDeadlineType, paymentDeadlineID, paymentDeadline, paymentOrReceipt, userID, note);
            return (TransferID != -1);
        }


        public static DataTable GetAllPaymentReminders(bool PaymentsOrRevenues)
        {
            return clsUserDataLayer.GetAllPaymentReminders(PaymentsOrRevenues);
        }
        public static bool DeletePaymentReminders(int PaymentReminderID)
        {
            return clsUserDataLayer.DeletePaymentReminders(PaymentReminderID);
        }

        public static bool FindHomeScreenData(
     ref string TotalEmployee,
     ref string TotalSupplier,
     ref string TotalClient,
     ref string PaymentReminders,
     ref string RevenueReminder,
     ref string TotalSales,
     ref string TotalOrders,
     ref string TotalIncomingActiveCheck,
     ref string TotalIncomingActiveCheckNow,
     ref string TotalActiveChecksSent,
     ref string TotalActivechecksSentNow)
        {
            bool isSuccessful = clsUserDataLayer.FindHomeScreenData(

     ref TotalEmployee,
     ref TotalSupplier,
     ref TotalClient,
     ref PaymentReminders,
     ref RevenueReminder,
     ref TotalSales,
     ref TotalOrders,
     ref TotalIncomingActiveCheck,
     ref TotalIncomingActiveCheckNow,
     ref TotalActiveChecksSent,
     ref TotalActivechecksSentNow
            );
            return isSuccessful;

        }
        public static bool BackupDatabase(string backupPath)
        {
            return clsUserDataLayer.BackupDatabase(backupPath);
        }
        public static bool RestoreDatabase(string databaseName, string backupFilePath, ref string Error )
        {
            return clsUserDataLayer.RestoreDatabase(databaseName, backupFilePath, ref Error);
        }
        public static string GetDefaultPathForBackup()
        {
            return clsUserDataLayer.GetDefaultPathForBackup();
        }
  
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewUser())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateUser();
            }


            return false;
        }

    }


    public static class SimpleEncryptor
    {
 
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("My16ByteKey__123"); // غيّرها لمفتاحك
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("My16ByteIV___456");  // غيّرها أيضًا

        public static string Encrypt(string plainText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key, aesAlg.IV))
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] encrypted = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
                    string base64 = Convert.ToBase64String(encrypted);

                    // قلل الطول إذا أردت <= 40، مثلاً اختصر Base64 أو استخدم Base32 أو Hex
                    return base64.Length > 40 ? base64.Substring(0, 40) : base64;
                }
            }
        }

        public static string Decrypt(string cipherText)
        {
            using (Aes aesAlg = Aes.Create())
            {
                aesAlg.Key = Key;
                aesAlg.IV = IV;
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aesAlg.CreateDecryptor(aesAlg.Key, aesAlg.IV))
                {
                    // تأكد أن النص لم يُقصّ إذا كنت تعمل بـ Substring
                    byte[] cipherBytes = Convert.FromBase64String(cipherText);
                    byte[] decrypted = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(decrypted);
                }
            }
        }

    }

}

     
