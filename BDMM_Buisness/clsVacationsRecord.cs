using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsVacationsRecord
    {

        public int VacationsRecordID { get; set; }
        public short EmployeeID { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime ActualReturnDate { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

      public  clsEmployee EmployeeInfo;

        public clsVacationsRecord()
        {
            this.VacationsRecordID = 0;
            this.EmployeeID = 0;
            this.StartDate = DateTime.MinValue; ;
            this.EndDate = DateTime.MinValue; ;
            this.ActualReturnDate = DateTime.MinValue; ;
            Mode = enMode.AddNew;
        }


        private clsVacationsRecord(int VacationsRecordID, Int16 EmployeeID, DateTime StartDate, DateTime EndDate, DateTime ActualReturnDate)
        {
            this.VacationsRecordID = VacationsRecordID;
            this.EmployeeID = EmployeeID;
            this.StartDate = StartDate;
            this.EndDate = EndDate;
            this.ActualReturnDate = ActualReturnDate; 
            EmployeeInfo = clsEmployee.Find(EmployeeID);
            Mode = enMode.UpDate;
        }

        private bool _AddNewVacationsRecord()
        {
            this.VacationsRecordID = clsVacationsRecordDataLayer.AddNewVacationsRecord(this.EmployeeID, this.StartDate, this.EndDate);
            return (this.VacationsRecordID != -1);
        }

        private bool _UpDateVacationsRecord()
        {
            return clsVacationsRecordDataLayer.UpDateVacationsRecord(this.VacationsRecordID, this.EmployeeID, this.StartDate, this.EndDate, this.ActualReturnDate);
        }

        public static bool IsVacationsRecordExsis(int ID)
        {
            return clsVacationsRecordDataLayer.IsVacationsRecordExist(ID);
        }
        public static clsVacationsRecord Find(int ID)
        {
            short EmployeeID = -1;
            DateTime StartDate = DateTime.MinValue; 
            DateTime EndDate = DateTime.MinValue; 
            DateTime ActualReturnDate = DateTime.MinValue; 
            if (clsVacationsRecordDataLayer.FindByIDVacationsRecord(ID, ref EmployeeID, ref StartDate, ref EndDate, ref ActualReturnDate)
)
            {
                return new clsVacationsRecord(ID, EmployeeID, StartDate, EndDate, ActualReturnDate)
;
            }
            else
            {
                return null;
            }

        }

        public static bool CancleVacation(int VacationsRecordID)
        {
            return clsVacationsRecordDataLayer.CancleVacation(VacationsRecordID);
        }

        public static DataTable GetAllVacationsRecord()
        {
            return clsVacationsRecordDataLayer.AllVacationsRecord();
        }

        public static DataTable GetAllVacationsRecordByBage(short PageNumber)
        {
            return clsVacationsRecordDataLayer.AllVacationsRecordByBage(PageNumber);
        }
        public static DataTable GetAllPreviousVacationsRecordHistory()
        {
            return clsVacationsRecordDataLayer.AllVacationsPreviousRecordHistory();
        }

        public static DataTable GetAllPreviousVacationsRecordHistoryByPage(short PageNumber)
        {
            return clsVacationsRecordDataLayer.AllVacationsPreviousRecordHistoryByPage(PageNumber);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewVacationsRecord())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateVacationsRecord();
            }


            return false;
        }

    }
}
