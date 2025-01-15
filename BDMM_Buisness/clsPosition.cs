using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsPosition
    {

        public short PositionID { get; set; }
        public string Name { get; set; }
        public byte SectionsID { get; set; }
        public Decimal? Salary { get; set; }
        public byte? NumberOfWorkingDays { get; set; }
        public byte? NumberOfVacationsDays { get; set; }

        public byte NumberOfWorkingHours { get; set; }

        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;





       public clsSection SectionInfo;

        public clsPosition()
        {
            this.PositionID = 0;
            this.Name = "";
            this.SectionsID = 0;
            this.Salary = null;
            this.NumberOfWorkingDays = null;
            this.NumberOfVacationsDays = null;
            this.NumberOfWorkingHours = 0;
            Mode = enMode.AddNew;
        }


        private clsPosition(short PositionID, string Name, byte SectionsID, Decimal? Salary, byte? NumberOfWorkingDays, byte? NumberOfVacationsDays, byte NumberOfWorkingHours)
        {
            this.PositionID = PositionID;
            this.Name = Name;
            this.SectionsID = SectionsID;
            this.Salary = Salary;
            this.NumberOfWorkingDays = NumberOfWorkingDays;
            this.NumberOfVacationsDays = NumberOfVacationsDays;
            this.SectionInfo = clsSection.Find(SectionsID);
            this.NumberOfWorkingHours = NumberOfWorkingHours;
            Mode = enMode.UpDate;
        }

        private bool _AddNewPosition()
        {
            this.PositionID = (short)clsPositionDataLayer.AddNewPosition(this.Name, this.SectionsID, this.Salary, this.NumberOfWorkingDays, this.NumberOfVacationsDays,this.NumberOfWorkingHours);
            return (this.PositionID != -1);
        }

        private bool _UpDatePosition()
        {
            return clsPositionDataLayer.UpdatePosition(this.PositionID, this.Name, this.SectionsID, this.Salary, this.NumberOfWorkingDays, this.NumberOfVacationsDays,this.NumberOfWorkingHours);
        }

        public static bool IsPositionExsis(short ID)
        {
            return clsPositionDataLayer.IsPositionExist(ID);
        }
        public static bool IsPositionExistsByName(string Name)
        {
            return clsPositionDataLayer.IsPositionExistsByName(Name);
        }

        public static clsPosition Find(short ID)
        {
            string Name = "";
            byte SectionsID = 0;
            Decimal? Salary = null;
            byte? NumberOfWorkingDays = null;
            byte? NumberOfVacationsDays = null;
            byte NumberOfWorkingHours = 0;
            if (clsPositionDataLayer.FindByIDPosition(ID, ref Name, ref SectionsID, ref Salary, ref NumberOfWorkingDays, ref NumberOfVacationsDays,ref NumberOfWorkingHours))
            {
                return new clsPosition(ID, Name, SectionsID, Salary, NumberOfWorkingDays, NumberOfVacationsDays, NumberOfWorkingHours);
            }
            else
            {
                return null;
            }
        }

        public static bool DeletePosition(short ID)
        {
            return clsPositionDataLayer.DeletePosition(ID);
        }
        public static DataTable GetAllPosition()
        {
            return clsPositionDataLayer.AllPosition();
        }
        public static DataTable GetAllPositionBySectionName(string SectionName)
        {
            return clsPositionDataLayer.AllPositionBySectionName(SectionName);
        }
        public static short GetPositionIDByName(string PositionName)
        {
            return clsPositionDataLayer.GetPositionIDByName(PositionName);
        }

        public static bool ISExistsPositionByName(string Name)
        {
            return clsPositionDataLayer.ISExistsPositionByName(Name);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPosition())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.UpDate:
                    return _UpDatePosition();
            }
            return false;
        }

    }

}
