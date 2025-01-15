using BDMM_DataAccess;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace BDMM_Buisness
{
    public class clsAttendanceAndDepartureDail
    {

        public int AttendanceAndDepartureDailyID { get; set; }
        public int MainAttendanceID { get; set; }
        public Int16 EmployeeID { get; set; }
        public DateTime AttendanceDate { get; set; }
        public DateTime TimeIn { get; set; }
        public DateTime TimeOut { get; set; }
        public Int16 UserIDForEntry { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime ExitDate { get; set; }
        public Int16 UserIDForExit { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsAttendanceAndDepartureDail()
        {
            this.AttendanceAndDepartureDailyID = 0;
            this.MainAttendanceID = 0;
            this.EmployeeID = 0;
            this.AttendanceDate = DateTime.MinValue; ;
            this.TimeIn = DateTime.MinValue;
            this.TimeOut = DateTime.MinValue;
            this.UserIDForEntry = 0;
            this.EntryDate = DateTime.MinValue;
            this.ExitDate = DateTime.MinValue;
            this.UserIDForExit = 0;
            Mode = enMode.AddNew;
        }
        private clsAttendanceAndDepartureDail(int AttendanceAndDepartureDailyID, int MainAttendanceID, Int16 EmployeeID, DateTime AttendanceDate, DateTime TimeIn, DateTime TimeOut, Int16 UserIDForEntry, DateTime EntryDate, DateTime ExitDate, Int16 UserIDForExit)
        {
            this.AttendanceAndDepartureDailyID = AttendanceAndDepartureDailyID;
            this.MainAttendanceID = MainAttendanceID;
            this.EmployeeID = EmployeeID;
            this.AttendanceDate = AttendanceDate;
            this.TimeIn = TimeIn;
            this.TimeOut = TimeOut;
            this.UserIDForEntry = UserIDForEntry;
            this.EntryDate = EntryDate;
            this.ExitDate = ExitDate;
            this.UserIDForExit = UserIDForExit;
            Mode = enMode.UpDate;
        }

        private bool _AddNewAttendanceAndDepartureDail()
        {
            this.AttendanceAndDepartureDailyID = clsAttendanceAndDepartureDailDataLayer.AddNewAttendanceAndDepartureDail(this.MainAttendanceID, this.EmployeeID, this.AttendanceDate, this.TimeIn, this.TimeOut, this.UserIDForEntry, this.EntryDate, this.ExitDate, this.UserIDForExit);
            return (this.AttendanceAndDepartureDailyID != -1);
        }

        private bool _UpDateAttendanceAndDepartureDail()
        {
            return clsAttendanceAndDepartureDailDataLayer.UpDateAttendanceAndDepartureDail(this.AttendanceAndDepartureDailyID, this.MainAttendanceID, this.EmployeeID, this.AttendanceDate, this.TimeIn, this.TimeOut, this.UserIDForEntry, this.EntryDate, this.ExitDate, this.UserIDForExit);
        }

      
        public static clsAttendanceAndDepartureDail Find(int ID)
        {
            int MainAttendanceID = 0;
            Int16 EmployeeID = 0;
            DateTime AttendanceDate = DateTime.MinValue; ;
            DateTime TimeIn = DateTime.MinValue;
            DateTime TimeOut = DateTime.MinValue;
            Int16 UserIDForEntry = 0;
            DateTime EntryDate = DateTime.MinValue;
            DateTime ExitDate = DateTime.MinValue;
            Int16 UserIDForExit = 0;
            if (clsAttendanceAndDepartureDailDataLayer.FindByIDAttendanceAndDepartureDail(ID, ref MainAttendanceID, ref EmployeeID, ref AttendanceDate, ref TimeIn, ref TimeOut, ref UserIDForEntry, ref EntryDate, ref ExitDate, ref UserIDForExit)
)
            {
                return new clsAttendanceAndDepartureDail(ID, MainAttendanceID, EmployeeID, AttendanceDate, TimeIn, TimeOut, UserIDForEntry, EntryDate, ExitDate, UserIDForExit)
;
            }
            else
            {
                return null;
            }

        }

       
        public static DataTable GetAllDailyAttendanceScheduleForEmployees()
        {
            return clsAttendanceAndDepartureDailDataLayer.GetAllEmployeeForAttendanceAndDeparture();
        }
        public static DataTable GetAllEmployeeAttendanceScheduleNow()
        {
            return clsAttendanceAndDepartureDailDataLayer.GetAllEmployeeAttendanceScheduleNow();
        }
        

         public static DataTable GetAllYourFurloughedEmployeesToday()
        {
            return clsAttendanceAndDepartureDailDataLayer.GetAllYourFurloughedEmployeesToday();
        }
        public static DataTable GetAllDailyAttendanceScheduleOfAbsentEmployees()
        {
            return clsAttendanceAndDepartureDailDataLayer.GetAllDailyAttendanceScheduleOfAbsentEmployees();
        }

        public static bool InsertToDaysDate(bool IsItAWorkingDay)
        {
            return clsAttendanceAndDepartureDailDataLayer.InsertToDaysDate(IsItAWorkingDay);
        }

        public static bool GetTodaysStatusIfItIsAWorkingDay()
        {
            return clsAttendanceAndDepartureDailDataLayer.GetTodaysStatusIfItIsAWorkingDay();
        }
        public static bool RecordingEmployeeAttendance(string EmployeesIDString,short RowsCount, short UserID)
        {
            return clsAttendanceAndDepartureDailDataLayer.RecordingEmployeeAttendance(EmployeesIDString , RowsCount,UserID);

        }
        public static bool RegisteringEmployeesDeparture(string EmployeesIDString, short RowsCount, short UserID)
        {
            return clsAttendanceAndDepartureDailDataLayer.RegisteringEmployeesDeparture(EmployeesIDString, RowsCount, UserID);

        }
        public static bool IsEmployeePresentAtWorkNow(short EmployeesID)
        {
            return clsAttendanceAndDepartureDailDataLayer.IsEmployeePresentAtWorkNow( EmployeesID);
        }
        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewAttendanceAndDepartureDail())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateAttendanceAndDepartureDail();
            }


            return false;
        }

    }
}
