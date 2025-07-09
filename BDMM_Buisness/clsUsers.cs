using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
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
            EmployeeInfo =  clsEmployee.Find(EmployeeID);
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
            this.UserID = (short)clsUserDataLayer.AddNewUser(this.EmployeeID, this.UserName, this.Password, this.IsActive, this.Permission);
            return (this.UserID != -1);
        }

        private bool _UpDateUser()
        {
            return clsUserDataLayer.UpDateUser(this.UserID, this.EmployeeID, this.UserName, this.Password, this.IsActive, this.Permission);
        }
        
        public static bool IsUserExsis(Int16 ID)
        {
            return clsUserDataLayer.IsUserExist(ID);
        }
        public static clsUser Find(string UserName)
        {
            Int16 EmployeeID = 0;
            short UsrtID = -1;
            string Password = "";
            Boolean IsActive = false;
            long Permission = 0;
            if (clsUserDataLayer.FindByIDUser(UserName, ref EmployeeID, ref UsrtID, ref Password, ref IsActive, ref Permission)
)
            {
                return new clsUser(UsrtID, EmployeeID, UserName, Password, IsActive, Permission)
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
        public static bool DeletePaymentReminders(int PaymentReminderID )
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

     ref   TotalEmployee,
     ref   TotalSupplier,
     ref   TotalClient,
     ref   PaymentReminders,
     ref   RevenueReminder,
     ref   TotalSales,
     ref   TotalOrders,
     ref   TotalIncomingActiveCheck,
     ref   TotalIncomingActiveCheckNow,
     ref   TotalActiveChecksSent,
     ref   TotalActivechecksSentNow
            );
            return isSuccessful;

        }
        public static bool BackupDatabase(string backupPath)
        {
            return clsUserDataLayer.BackupDatabase(backupPath);
        }
        public static bool RestoreDatabase(string databaseName, string backupFilePath)
        {
            return clsUserDataLayer.RestoreDatabase(databaseName, backupFilePath);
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
}
