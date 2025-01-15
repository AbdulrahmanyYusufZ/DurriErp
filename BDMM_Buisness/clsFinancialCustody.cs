using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsFinancialCustody
    {

        public int ExpensesCustodyID { get; set; }
        public int CustodyID { get; set; }
        public Decimal Amount { get; set; }

        public Decimal RemainingAmount { get; set; }
        public Decimal? AmountCash{ get; set; }
        public Decimal? AmountBank { get; set; }

        public Int16? ToBankAccountID { get; set; }

        public byte? TreasuryID { get; set; }

        public byte? FromBankID { get; set; }
        public Int16 ExpenseID { get; set; }
        public Int16 UserID { get; set; }
        public string Notes { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public string ExpensesListString { get; set; }
        public short RowsCount { get; set; }


        // MergeCustody
        public string MergeCustodyIDString { get; set; }
        public short RowsCountMergeCustody { get; set; }


        public clsFinancialCustody()
        {
            this.ExpensesCustodyID = 0;
            this.CustodyID = 0;
            this.Amount = 0;
            this.ExpenseID = 0;
            this.UserID = 0;
            this.Notes = "";

            this.ExpensesListString = "";
            this.RowsCount = 0;
            this.CustodyID = -1;
            this.UserID = -1;
            this.RemainingAmount = 0;
            this.AmountCash = null;
            this.TreasuryID = null;
            this.AmountBank = null;
            this.ToBankAccountID = null;
            this.FromBankID = null;


            Mode = enMode.AddNew;
        }


        private clsFinancialCustody(int ExpensesCustodyID, int CustodyID, Decimal Amount, Int16 ExpenseID, Int16 UserID, string Notes)
        {
            this.ExpensesCustodyID = ExpensesCustodyID;
            this.CustodyID = CustodyID;
            this.Amount = Amount;
            this.ExpenseID = ExpenseID;
            this.UserID = UserID;
            this.Notes = Notes;
            Mode = enMode.UpDate;
        }

        private bool _AddNewExpensesCustod()
        {
            this.ExpensesCustodyID = BDMM_DataAccess.clsFinancialCustodyDataAccess.AddNewExpensesCustody( this.ExpensesListString, this.RowsCount, this.CustodyID, this.UserID, this.RemainingAmount,
                this.AmountCash,this.TreasuryID, this.AmountBank,this.ToBankAccountID, this.FromBankID);
            return (this.ExpensesCustodyID != -1);
        }

        private bool _UpDateExpensesCustod()
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.UpDateExpensesCustod(this.ExpensesCustodyID, this.CustodyID, this.Amount, this.ExpenseID, this.UserID, this.Notes);
        }

        public static bool IsExpensesCustodExsis(int ID)
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.IsExpensesCustodExist(ID);
        }
        public static clsFinancialCustody Find(int ID)
        {
            int CustodyID = 0;
            Decimal Amount = 0;
            Int16 ExpenseID = 0;
            Int16 UserID = 0;
            string Notes = "";
            if (BDMM_DataAccess.clsFinancialCustodyDataAccess.FindByIDExpensesCustod(ID, ref CustodyID, ref Amount, ref ExpenseID, ref UserID, ref Notes)
)
            {
                return new clsFinancialCustody(ID, CustodyID, Amount, ExpenseID, UserID, Notes)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteExpensesCustod(int ID)
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.DeleteExpensesCustod(ID);
        }
        public static DataTable GetAllExpensesCustod()
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.AllExpensesCustod();
        }

        public static DataTable GetAllFinancialCustod()
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.AllFinancialCustod();
        }
        public static DataTable GetAllCustodyByEmployeeID(short EmployeeID)
        {
            return BDMM_DataAccess.clsFinancialCustodyDataAccess.GetAllCustodyByEmployeeID(EmployeeID);
        }


        public static bool AddNewMergeCustody(int MainCustodyID, string MergeCustodyIDString,byte RowsCount,short UserID)
        {
             short TransferID = BDMM_DataAccess.clsFinancialCustodyDataAccess.AddNewMergeCustody(MergeCustodyIDString , RowsCount, MainCustodyID, UserID);
            return (TransferID != -1);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewExpensesCustod())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateExpensesCustod();
            }


            return false;
        }

    }

}
