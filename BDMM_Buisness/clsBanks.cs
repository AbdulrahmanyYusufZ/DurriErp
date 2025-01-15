using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsBankAccount
    {

        public byte BankID { get; set; }
        public string Name { get; set; }

        public short AccountID { get; set; }
        public string BankName { get; set; }
        public string PersonName { get; set; }
        public string AccountNumber { get; set; }
        public string IBAN { get; set; }

        public decimal Balance { get; set; }

        public bool IsAccountPersonal { get; set; }


        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsBankAccount()
        {
            this.AccountID = -1;
            this.BankName = "";
            this.PersonName = "";
            this.AccountNumber = "";
            this.Balance = -1;
            this.IBAN = "";
            this.IsAccountPersonal = false;
            Mode = enMode.AddNew;
        }


        private clsBankAccount(Int16 AccountID, string BankName, string PersonName, string AccountNumber, string IBAN, decimal Balance, bool IsAccountPersonal)
        {
            this.AccountID = AccountID;
            this.BankName = BankName;
            this.PersonName = PersonName;
            this.AccountNumber = AccountNumber;
            this.Balance = Balance;
            this.IBAN = IBAN;
            this.IsAccountPersonal = IsAccountPersonal;
            Mode = enMode.UpDate;
        }

        private bool _AddNewBankAccount()
        {
            this.AccountID = (short)clsBankDataLayer.AddNewAccountBank(this.BankName,this.PersonName,this.AccountNumber,this.IBAN,this.Balance,this.IsAccountPersonal);
            return (this.AccountID != -1);
        }

        private bool _UpDateBankAccount()
        {
            return clsBankDataLayer.UpdateBankAccount(this.AccountID,this.BankName, this.PersonName, this.AccountNumber, this.IBAN, this.Balance, this.IsAccountPersonal);
        }

        public static clsBankAccount Find(short AccountID)
        {
            string BankName = "";
            string PersonName = "";
            string AccountNumber = "";
            string IBAN = ""; 
            Decimal Balance = -1;
            bool IsAccountPersonal = false;

            if (clsBankDataLayer.FindByIDBank(AccountID, ref BankName, ref PersonName, ref AccountNumber, ref IBAN, ref Balance, ref IsAccountPersonal))
            { 
                return new clsBankAccount(AccountID,  BankName,  PersonName,  AccountNumber,  IBAN,  Balance,  IsAccountPersonal);
            } 
            else 
            {
                return null;
            }
        }

      
        public static DataTable GetAllMyPersonalBankAccounts()
        {
            return clsBankDataLayer.AllMyPersonalBankAccounts();
        }
        public static DataTable GetAllClientBankAccounts()
        {
            return clsBankDataLayer.AllClientBankAccounts();
        }
        public static DataTable GetAllSupplierBankAccounts()
        {
            return clsBankDataLayer.AllSupplierBankAccounts();
        }
        public static DataTable GetAllEmployeeBankAccounts()
        {
            return clsBankDataLayer.GetAllEmployeeBankAccounts();
        }

        public static DataTable GetAllMyPersonalBankAccountsDeleted()
        {
            return clsBankDataLayer.AllMyPersonalBankAccountsDeleted();
        }
        public static DataTable GetAllClientBankAccountsDeleted()
        {
            return clsBankDataLayer.AllClientBankAccountsDeleted();
        }
        public static DataTable GetAllSupplierBankAccountsDeleted()
        {
            return clsBankDataLayer.AllSupplierBankAccountsDeleted();
        }
        public static DataTable GetAllEmployeesBankAccountsDeleted()
        {
            return clsBankDataLayer.GetAllEmployeesBankAccountsDeleted();
        }
        public static DataTable GetAllNameBanks()
        {
            return clsBankDataLayer.GetAllNameBanks();
        }
        public static DataTable GetAllNameBanksWithID()
        {
            return clsBankDataLayer.GetAllNameBanksWithID();
        }
       
        public static string GetIBANByAccouuntID(short AccountID)
        {
            string IBAN = "";

            if (clsBankDataLayer.GetIBANByAccountID(AccountID, ref IBAN))
                return IBAN;
            else
                return null;
            
        }

        public static bool DeleteBankAccount(short ID)
        {
            return clsBankDataLayer.DeleteBankAccount(ID);
        }
        public static bool RecovereBankAccountByAccountID(int ProductID)
        {
            return clsBankDataLayer.RecovereBankAccountByAccountID(ProductID);
        }
        public static bool IsIBANExists(string IBAN)
        {
            return clsBankDataLayer.IsIBANExists(IBAN);
        }
        public static bool IsAccountnNumberExists(string AccountnNumber, string BankName)
        {
            return clsBankDataLayer.IsAccountnNumberExists(AccountnNumber, BankName);
        }
        public static DataTable GetAllBanks()
        {
            return clsBankDataLayer.AllBanks();
        }
        public static DataTable GetAllBankBranches(string BankName)
        {
            return clsBankDataLayer.GetAllBankBranches(BankName);
        }
        public static bool IsBankExists(string BankName)
        {
            return clsBankDataLayer.IsBankxists(BankName);
        }
        public static bool AddNewBank(string BankName)
        {
            sbyte BankID = (sbyte)clsBankDataLayer.AddNewBank(BankName);
            return (BankID != -1);
        }
        public static bool UpDateBank(string OldBankName , string NewBankName)
        {
            return clsBankDataLayer.UpDateBank(OldBankName , NewBankName);
        }
        public static bool AddNewBankBranchName(string BankName , string BranchName, string Location)
        {
            short BankID = (short)clsBankDataLayer.AddNewBankBranchName(BankName,BranchName,Location);
            return (BankID != -1);
        }
        public static bool UpDateBankBranchName(short BankLocationID, string BranchName, string Location)
        {
            return clsBankDataLayer.UpdateBankBranchName( BankLocationID,  BranchName,  Location);
        }
        public static bool DeleteBankBranchByID(short ID)
        {
            return clsBankDataLayer.DeleteBankBranchByID(ID);
        }
        public static bool DeleteBank(byte ID)
        {
            return clsBankDataLayer.DeleteBank(ID);
        }

        public static decimal GetBalanceInAccount(short AccountID)
        {
            return clsBankDataLayer.GetBalanceInAccount(AccountID);
        }
       

        public static string GetBankNamByID(byte BankID)
        {
            return clsBankDataLayer.GetBankNamByID(BankID);
        }

        public static bool AddNewReceivingBankTransfers(int? ClientID, byte BankID, decimal Amount , short ToBankAccontID, short UserID, string  Note, short? SupplierID)
        {
            int TransferID = (int)clsBankDataLayer.AddNewReceivingBankTransfers(ClientID, BankID, Amount, ToBankAccontID, UserID, Note, SupplierID);
            return (TransferID != -1);
        }
        public static bool AddNewBankTransferToSpecified(decimal Amount, short FromBankAccountID, short UserID, short? TreasuryID, short? ExpensesID, short? SupplierID,short? EmployeeIDForCustodyID , short? EmployeeID,short? ToBankAccountID, string Note)
        {
            int TransferID = (int)clsBankDataLayer.AddNewBankTransferToSpecified(Amount, FromBankAccountID, UserID, TreasuryID, ExpensesID, SupplierID, EmployeeIDForCustodyID, EmployeeID, ToBankAccountID,Note);
            return (TransferID != -1);
        }
        public static byte GetBankIDByName(string BankName)
        {
            return clsBankDataLayer.GetBankIDByName(BankName);
        }
        public static DataTable GetAllPreviousBankTransferFromMe()
        {
            return clsBankDataLayer.GetAllPreviousBankTransferFromMe();
        }
        public static DataTable GetAllPreviousBankTransferFromMeByPage(short PageNumber)
        {
            return clsBankDataLayer.GetAllPreviousBankTransferFromMeByPage(PageNumber);
        }

        public static DataTable GetAllPreviousBankTransferIncoming()
        {
            return clsBankDataLayer.GetAllPreviousBankTransferIncoming();
        }
        public static DataTable GetAllPreviousBankTransferIncomingByPage(short PageNumber)
        {
            return clsBankDataLayer.GetAllPreviousBankTransferIncomingByPage(PageNumber);
        }



        public static DataTable GetAllSalaryHistoryBankTransferForEmployeeByIDByPage(short PageNumber, short EmployeeID)
        {
            return clsBankDataLayer.GetAllSalaryHistoryBankTransferForEmployeeByIDByPage(PageNumber, EmployeeID);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewBankAccount())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.UpDate:
                    return _UpDateBankAccount();
            }
            return false;
        }
    }
}
