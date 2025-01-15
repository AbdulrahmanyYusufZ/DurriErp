using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsCashing
    {

        public int CashingID { get; set; }
        public decimal Amount { get; set; }
        public Int16 TreasuryID { get; set; }



        public string Note { get; set; }
        public short  UserID { get; set; }
         
        public short? SupplierID { get; set; }
        public short? ToBankAccID { get; set; }
        public short? ToTreasuryID { get; set; }
        public short? ToEmployeeID { get; set; }
        public short? ExpensesID { get; set; }

        public short? EmployeeIDForCustodyID { get; set; }
        

        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;




        public clsCashing()
        {
            this.CashingID = 0;
            this.Amount = 0;
            this.TreasuryID = 0;

            this.Note = "";
            this.UserID = 0;
            this.SupplierID = null;
            this.ToBankAccID = null;
            this.ToTreasuryID = null;
            this.ToEmployeeID = null;
            this.ExpensesID = null;
            this.EmployeeIDForCustodyID = null;
            Mode = enMode.AddNew;
        }


        private clsCashing(int CashingID, Decimal Amount, short TreasuryID, string Note, short UserID, short? SupplierID, short? ToBankAccID, short? ToTreasuryID, short? ToEmployeeID, short? ExpensesID,short? EmployeeIDForCustodyID)
        {
            this.CashingID    = CashingID;
            this.Amount       = Amount;
            this.TreasuryID   = TreasuryID;
            this.Note         = Note;
            this.UserID       = UserID;
            this.SupplierID   = SupplierID;
            this.ToBankAccID  = ToBankAccID;
            this.ToTreasuryID = ToTreasuryID;
            this.ToEmployeeID = ToEmployeeID;
            this.ExpensesID   = ExpensesID;
            this.EmployeeIDForCustodyID = EmployeeIDForCustodyID;
            Mode = enMode.UpDate;
        }

        private bool _AddNewCashing()
        {
            this.CashingID = clsCashinDataLayer.AddNewCashingToSpecified(this.TreasuryID, this.Note, this.Amount, this.UserID,this.SupplierID, this.ToBankAccID, this.ToTreasuryID, this.ToEmployeeID, this.ExpensesID,this.EmployeeIDForCustodyID);
            return (this.CashingID != -1);
        }






        private bool _UpDateCashin()
        {
            return false;// clsCashinDataLayer.UpDateCashin(this.CashingID, this.Amount, this.PaymentDate, this.TreasuryID, this.Status);
        }

       
        public static clsCashing Find(int ID)
        {
            Decimal Amount = 0;
            DateTime PaymentDate = DateTime.MinValue; ;
            Int16 TreasuryID = 0;
            Boolean Status = false;
            if (clsCashinDataLayer.FindByIDCashin(ID, ref Amount, ref PaymentDate, ref TreasuryID, ref Status)
)
            {
                return null; // new clsCashing(ID, Amount, PaymentDate, TreasuryID, Status)
;
            }
            else
            {
                return null;
            }

        }

       
        public static DataTable GetAllPreviousCashingFromMe()
        {
            return clsCashinDataLayer.GetAllPreviousCashingFromMe();
        }
        public static DataTable GetAllPreviousCashingFromMeByPage(short PageNumber)
        {
            return clsCashinDataLayer.GetAllPreviousCashingFromMeByPage(PageNumber);
        }
        public static DataTable GetAllPreviousCashingIncoming()
        {
            return clsCashinDataLayer.GetAllPreviousCashingIncoming();
        }
        public static DataTable GetAllPreviousCashingIncomingByPage(short PageNumber)
        {
            return clsCashinDataLayer.GetAllPreviousCashingIncomingByPage(PageNumber);
        }
        public static DataTable GetAllHistorySalesForClientsByPage(short PageNumber, short EmployeeID)
        {
            return clsCashinDataLayer.GetAllHistorySalesForClientsByPage(PageNumber, EmployeeID);
        }
        


        public static bool AddNewReceivingCashingSpecified(short TreasuryID, string Note, decimal Amount, short UserID, int? ClientID, short? SupplierID)
        {
            int TransferID = clsCashinDataLayer.AddNewReceivingCashingSpecified(TreasuryID, Note, Amount, UserID, ClientID, SupplierID);
            return (TransferID != -1);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCashing())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateCashin();
            }


            return false;
        }

    }
}
