using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsSupplier
    {

        public Int16 SupplierID { get; set; }
        private int PersonID { get; set; }
        public Decimal TotalDebt { get; set; }
        public short SupplierTypeID { get; set; }
        public Boolean IsActive { get; set; }
        public string Note { get; set; }
        public Decimal PayableAddNew { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsPerson PersonInfo;
        public clsSupplierType SupplierTypeInfo;

        public clsSupplier()
        {
            this.SupplierID = 0;
            this.PersonID = 0;
            this.TotalDebt = -1; ;
            this.SupplierTypeID = 0;
            this.IsActive = false;
            this.Note = "";
            this.PayableAddNew = 0;
            Mode = enMode.AddNew;
            this.PersonInfo = new clsPerson();
            this.SupplierTypeInfo = new clsSupplierType();
        }

        private clsSupplier(Int16 SupplierID, int PersonID, Decimal TotalDebt, short SupplierTypeID, Boolean IsActive, string Note)
        {
            this.SupplierID = SupplierID;
            this.PersonID = PersonID;
            this.TotalDebt = TotalDebt;
            this.SupplierTypeID = SupplierTypeID;
            this.IsActive = IsActive; 
            this.Note = Note;

            Mode = enMode.UpDate;
            this.PersonInfo = clsPerson.Find(PersonID);
            this.SupplierTypeInfo = clsSupplierType.Find(SupplierTypeID);
        }
        private bool _AddNewSupplier()
        {
            this.SupplierID =  Convert.ToInt16( clsSupplierDataLayer.AddNewSupplier(this.PersonInfo.Name, this.PersonInfo.PhoneNumber, this.PersonInfo.Address,
                 this.SupplierTypeID, this.Note ,this.PayableAddNew));
            return (this.SupplierID != -1);
        }

        private bool _UpDateSupplier()
        {
            return clsSupplierDataLayer.UpDateSupplier(this.SupplierID, this.PersonInfo.PersonID, this.PersonInfo.Name, this.PersonInfo.PhoneNumber,
                this.PersonInfo.Address, this.SupplierTypeID,this.Note);
        }

        public static bool IsSupplierExsis(Int16 ID)
        {
            return clsSupplierDataLayer.IsSupplierExist(ID);
        }
        public static clsSupplier Find(Int16 ID)
        {
            int PersonID = 0;
            Decimal TotalDebt = -1; ;
            short SupplierTypeID = 0;
            Boolean IsActive = false;
            string Note = "";
            if (clsSupplierDataLayer.FindByIDSupplier(ID, ref PersonID, ref TotalDebt, ref SupplierTypeID, ref IsActive,ref Note)
)
            {
                return new clsSupplier(ID, PersonID, TotalDebt, SupplierTypeID, IsActive, Note)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteSupplier(Int16 ID)
        {
            return clsSupplierDataLayer.DeleteSupplier(ID);
        }
        public static DataTable GetAllSupplierByPage(short PageNumber)
        {
            return clsSupplierDataLayer.AllSupplierByPage(PageNumber);
        }
        public static DataTable GetAllSupplier()
        {
            return clsSupplierDataLayer.AllSupplier();
        }
        
        public static bool IsSupplierExistsByName(string Name)
        {
            return clsSupplierDataLayer.IsSupplierExistsByName(Name);
        }
        public static DataTable GetAllDeletedSupplier()
        {
            return clsSupplierDataLayer.AllDeletedSupplier();
        }
        public static DataTable GetAllDeletedSuppliertByPage(short PageNumber)
        {
            return clsSupplierDataLayer.AllDeletedSupplierByPage(PageNumber);
        }
        public static bool RecoverSupplierByID(short SupplierID)
        {
            return clsSupplierDataLayer.RecoverSupplierByID(SupplierID);
        }
        public static DataTable GetAllSupplierBNameAndIDOnly()
        {
            return clsSupplierDataLayer.GetAllSupplierBNameAndIDOnly();
        }
        public static bool IsSupplierHasBankAccount(short SupplierID)
        {
            return clsSupplierDataLayer.IsSupplierHasBankAccount(SupplierID);
        }
        public static short GetSupplierIDByName(string SupplierName)
        {
            return clsSupplierDataLayer.GetSupplierIDByName(SupplierName);
        }
        public static decimal GetDeptAmountForSupllierByID(short SupplierID)
        {
            return clsSupplierDataLayer.GetDeptAmountForSupllierByID(SupplierID);
        }
        public static DataTable GetAllSupplierAccountStatementByDate(short Supplier, DateTime startDate, DateTime EndDate)
        {
            return clsSupplierDataLayer.GetAllSupplierAccountStatementByDate(Supplier, startDate, EndDate);
        }
        public static DataTable GetAllSupplierAccountStatement(short Supplier)
        {
            return clsSupplierDataLayer.GetAllSupplierAccountStatement(Supplier);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSupplier())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateSupplier();
            }


            return false;
        }

    }
}
