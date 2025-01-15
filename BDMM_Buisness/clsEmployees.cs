using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDMM_DataAccess;

namespace BDMM_Buisness
{
    public class clsEmployee
    {

        public Int16 EmployeeID { get; set; }
        public Boolean IsActive { get; set; }


        public TimeSpan WorkEndTime { get; set; }

        public TimeSpan WorkStartTime { get; set; }

        public decimal NumberOfWorkingHours { get; set; }

        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsPerson PersonInfo;
        public clsPosition PositionInfo;

        public clsEmployee()
        {
            this.EmployeeID = 0;
            this.IsActive = true;
            this.PersonInfo = new clsPerson();
            this.PositionInfo = new clsPosition();
            this.WorkEndTime = new TimeSpan(7, 0, 0);
            this.WorkStartTime = new TimeSpan(7, 0, 0);
            this.NumberOfWorkingHours = 0 ;
            Mode = enMode.AddNew;
        }

        private clsEmployee(Int16 EmployeeID, int PersonID, short PositionID, Boolean IsActive , TimeSpan WorkStartTime, TimeSpan WorkEndTime, decimal NumberOfWorkingHours)
        {
            this.EmployeeID = EmployeeID;
            this.IsActive = IsActive;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.PositionInfo = clsPosition.Find(PositionID);
            this.WorkEndTime = WorkEndTime;
            this.WorkStartTime = WorkStartTime;
            this.NumberOfWorkingHours = NumberOfWorkingHours;
            Mode = enMode.UpDate;
        }

        private bool _AddNewEmployee()
        {
            this.EmployeeID = clsEmployeeDataLayer.AddNewEmployee(this.PositionInfo.PositionID, this.PersonInfo.Name, this.PersonInfo.PhoneNumber, this.PersonInfo.Address,
                 this.WorkStartTime, this.WorkEndTime, this. NumberOfWorkingHours);
            return (this.EmployeeID != -1);
        }

        private bool _UpDateEmployee()
        {
            return clsEmployeeDataLayer.UpDateEmployee(this.EmployeeID, this.PersonInfo.PersonID, this.PersonInfo.Name, this.PersonInfo.PhoneNumber, this.PersonInfo.Address, this.PositionInfo.PositionID,this.IsActive
                , this.WorkStartTime, this.WorkEndTime, this.NumberOfWorkingHours);
        }


        public static bool IsEmployeeExistsByName(string Name)
        {
            return clsEmployeeDataLayer.IsEmployeeExistsByName(Name);
        }
        
        public static bool IsEmployeeExistsByPhone(string Phone)
        {
            return clsEmployeeDataLayer.IsEmployeeExistsByPhone(Phone);
        }
        public static bool IsEmployeeIsActive(short EmployeeID)
        {
            return clsEmployeeDataLayer.IsEmployeeIsActive(EmployeeID);
        }
        
        public static bool IsEmployeeExsist(Int16 ID)
        {
            return clsEmployeeDataLayer.IsEmployeeExist(ID);
        }
        public static clsEmployee Find(Int16 ID)
        {
            int PersonID = -1;
            short PositionID = 0;
            Boolean IsActive = false;
            TimeSpan WorkEndTime = new TimeSpan(7, 0, 0);
            TimeSpan WorkStartTime = new TimeSpan(7, 0, 0);
            decimal NumberOfWorkingHours = 0;
            if (clsEmployeeDataLayer.FindByIDEmployee(ID, ref PersonID, ref PositionID, ref IsActive, ref WorkStartTime, ref WorkEndTime, ref NumberOfWorkingHours))
            {
                return new clsEmployee(ID, PersonID, PositionID, IsActive, WorkStartTime , WorkEndTime, NumberOfWorkingHours);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteEmployee(Int16 ID)
        {
            return clsEmployeeDataLayer.DeleteEmployee(ID);
        }
      
        public static DataTable GetAllEmployee()
        {
            return clsEmployeeDataLayer.AllEmployee();
        }

        public static DataTable GetAllEmployeeByPage(short PageNumber )
        {
            return clsEmployeeDataLayer.AllEmployeeByPage(PageNumber);
        }
        public static DataTable GetAllEmployeeByByPositionName(string PositionName)
        {
            return clsEmployeeDataLayer.AllEmployeeByByPositionName(PositionName);
        }
        public static DataTable GetAllEmployeeInWorkByByPositionName(string PositionName)
        {
            return clsEmployeeDataLayer.AllEmployeeInWorkByByPositionName(PositionName);
        }
        public static DataTable GetAllEmployeeInPosition(string PositionName)
        {
            return clsEmployeeDataLayer.GetAllEmployeeInPosition(PositionName);
        }

        public static short GetEmployeeIDByName(string Name)
        {
            return clsEmployeeDataLayer.GetEmployeeIDByName(Name);
        }

        public static DataTable GetAllEmployeeNameAndIDOnly()
        {
            return clsEmployeeDataLayer.GetAllEmployeeNameAndIDOnly();
        }
        public static DataTable GetStatisticsForEmployeeAttendance(short Year, byte Month)
        {
            return clsEmployeeDataLayer.GetStatisticsForEmployeeAttendance(Year, Month);
        }
        public static DataTable GetEmployeeAttendanceRecord(short EmployeeID,short Year, byte Month)
        {
            return clsEmployeeDataLayer.GetEmployeeAttendanceRecord(EmployeeID,Year, Month);
        }
        public static DataTable GetAllDeletedEmployees()
        {
            return clsEmployeeDataLayer.GetAllDeletedEmployees();
        }
        public static bool RecoverEmployeeByID(short EmployeeID)
        {
            return clsEmployeeDataLayer.RecoverEmployeeByID(EmployeeID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewEmployee())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.UpDate:
                    return _UpDateEmployee();
            }
            return false;
        }
    }
}
