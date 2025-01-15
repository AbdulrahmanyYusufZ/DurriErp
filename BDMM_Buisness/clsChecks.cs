using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsCheck
    {

        public int CheckID { get; set; }
        public string CheckNumber { get; set; }
        public Decimal Amount { get; set; }
        public DateTime CheckDate { get; set; }
        public DateTime DateOfCashingTheCheck { get; set; }
        public Boolean Status { get; set; }
        public bool? CheckStatus { get; set; }
        public Int16 UserID { get; set; }
        public DateTime CheckCashingDate { get; set; }

        public short SuupplierID { get; set; }
        public short? FromBankIDForCheck { get; set; }

        public string NoteCheck { get; set; }

        public string NameUser { get; set; }

        public string SupplierName { get; set; }

        public int? OrderID { get; set; }

        
        // Incoming Check

        public int? ClientID { get; set; }
        public short? ToBankAccountIDForCheck { get; set; }

        public Decimal? AmountTransferBank { get; set; }

        public short? TreasuryID { get; set; }

        public Decimal? AmountTransferCash { get; set; }

        public int? SaleID { get; set; }
        
        public string ClientName { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsCheck()
        {
            this.CheckID = 0;
            this.SuupplierID = 0;
            this.CheckNumber = "";
            this.Amount = 0;
            this.CheckDate = DateTime.MinValue; ;
            this.DateOfCashingTheCheck = DateTime.MinValue; ;
            this.Status = false;
            this.CheckStatus = false;
            this.UserID = 0;
            this.FromBankIDForCheck = 0;
            this.CheckCashingDate = DateTime.MinValue; ;
            this.NoteCheck = "";
            this.NameUser = "";
            this.OrderID = null;
            Mode = enMode.AddNew;
        }

        private clsCheck(int CheckID, short SuupplierID, string CheckNumber, Decimal Amount, DateTime CheckDate, DateTime DateOfCashingTheCheck, bool Status, bool? CheckStatus, Int16 UserID, DateTime CheckCashingDate, short? FromBankAccountIDForCheck,string NoteCheck , string NameUser , string SupplierName ,int ? OrderID)
        {
            this.CheckID = CheckID;
            this.SuupplierID = SuupplierID; 
            this.CheckNumber = CheckNumber;
            this.Amount = Amount;
            this.CheckDate = CheckDate;
            this.DateOfCashingTheCheck = DateOfCashingTheCheck;
            this.Status = Status;
            this.CheckStatus = CheckStatus;
            this.UserID = UserID;
            this.CheckCashingDate = CheckCashingDate;
            this.FromBankIDForCheck = FromBankAccountIDForCheck;
            this.NoteCheck = NoteCheck;
            this.NameUser = NameUser;
            this.SupplierName = SupplierName;
            this.OrderID = OrderID;
            Mode = enMode.UpDate;
        }
       

        private bool _AddNewCheck()
        {
            this.CheckID = clsCheckDataLayer.AddNewCheck(this.CheckNumber, this.SuupplierID, this.Amount, this.CheckStatus, this.UserID, this.CheckCashingDate,this.FromBankIDForCheck,this.NoteCheck);
            return (this.CheckID != -1);
        }

        private bool _UpDateCheck()
        {
            return clsCheckDataLayer.UpDateCheck(this.CheckID, this.CheckNumber, this.SuupplierID, this.Amount, this.CheckStatus, this.UserID, this.CheckCashingDate, this.FromBankIDForCheck, this.NoteCheck,this.OrderID);
        }

        public static bool IsCheckExsis(int ID)
        {
            return clsCheckDataLayer.IsCheckExist(ID);
        }
        public static clsCheck Find(int CheckID)
        {

            string CheckNumber = "";
            short SuupplierID = 0;
            Decimal Amount = 0;
            DateTime CheckDate = DateTime.MinValue; ;
            DateTime DateOfCashingTheCheck = DateTime.MinValue; ;
            bool Status = false;
            bool? CheckStatus = null;

            Int16 UserID = 0;
            DateTime CheckCashingDate = DateTime.MinValue; ;
            short? FromBankAccountIDForCheck = null;
            string NoteCheck = "";
            string NameUser = "";
            string SupplierName = "";
            int? OrderID = null;
            if (clsCheckDataLayer.FindCheckByID(CheckID, ref CheckNumber, ref Amount, ref CheckDate, ref DateOfCashingTheCheck, ref Status, ref CheckStatus, ref UserID, ref CheckCashingDate,ref FromBankAccountIDForCheck,ref NoteCheck,ref NameUser,ref SuupplierID , ref SupplierName,ref OrderID)
)
            {
                return new clsCheck(CheckID,  SuupplierID,  CheckNumber,  Amount,  CheckDate,  DateOfCashingTheCheck,  Status,  CheckStatus,  UserID,  CheckCashingDate,  FromBankAccountIDForCheck,  NoteCheck, NameUser,SupplierName, OrderID)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteCheck(int ID)
        {
            return clsCheckDataLayer.DeleteCheck(ID);
        }
        public static DataTable GetAllActiveChecksForSupplier()
        {
            return clsCheckDataLayer.GetAllActiveChecksForSupplier();
        }

        public static DataTable GetAllActiveChecksForSupplierByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllActiveChecksForSupplierByPage(PageNumber);
        }

        public static DataTable GetAllActiveChecksFromClient()
        {
            return clsCheckDataLayer.GetAllActiveChecksFromClient();
        }

        public static DataTable GetAllActiveChecksFromClientByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllActiveChecksFromClientByPage(PageNumber);
        }
        public static DataTable GetAllCancledChecksForSupplier()
        {
            return clsCheckDataLayer.GetAllCancledChecksForSupplier();
        }

        public static DataTable GetAllCancledChecksForSupplierByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllCancledChecksForSupplierByPage(PageNumber);
        }

        public static DataTable GetAllCancledChecksFromClient()
        {
            return clsCheckDataLayer.GetAllCancledChecksFromClient();
        }
        public static DataTable GetAllCancledChecksFromClientByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllCancledChecksFromClientByPage(PageNumber);
        }

        public static DataTable GetAllCompletedChecksForSupplier()
        {
            return clsCheckDataLayer.GetAllCompletedChecksForSupplier();
        }
        public static DataTable GetAllCompletedChecksForSupplierByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllCompletedChecksForSupplierByPage(PageNumber);
        }

        public static DataTable GetAllCompletedChecksFromClient()
        {
            return clsCheckDataLayer.GetAllCompletedChecksFromClient();
        }
        public static DataTable GetAllCompletedChecksFromClientByPage(short PageNumber)
        {
            return clsCheckDataLayer.GetAllCompletedChecksFromClientByPage(PageNumber);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCheck())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateCheck();
            }
            return false;
        }



        private bool _AddNewCheckIncoming()
        {
            this.CheckID = clsCheckDataLayer.AddNewCheckIncoming(this.CheckNumber, this.ClientID, this.Amount, this.CheckStatus, this.UserID, this.CheckCashingDate, this.FromBankIDForCheck, this.NoteCheck
             , this.ToBankAccountIDForCheck, this.AmountTransferBank, this.TreasuryID, this.AmountTransferCash);
            return (this.CheckID != -1);
        }
        private bool _UpDateCheckIncoming()
        {
            return clsCheckDataLayer.UpDateCheckIncoming(this.CheckID, this.CheckNumber, this.ClientID, this.Amount, this.CheckStatus, this.UserID, this.CheckCashingDate, this.FromBankIDForCheck, this.NoteCheck
             , this.ToBankAccountIDForCheck, this.AmountTransferBank, this.TreasuryID, this.AmountTransferCash,this.SaleID);
        }



        private clsCheck(int CheckID,int ClientID,string CheckNumber,Decimal Amount,DateTime CheckDate,DateTime DateOfCashingTheCheck,bool? CheckStatus,Int16 UserID,
            DateTime CheckCashingDate, short? FromBankIDForCheck, string NoteCheck, string NameUser, string ClientName, int? SaleID,
            short? ToBankAccountIDForCheck,decimal? AmountTransferBank,short? TreasuryID ,decimal? AmountTransferCash)
        {
            this.CheckID = CheckID;
            this.ClientID = ClientID;
            this.CheckNumber = CheckNumber;
            this.Amount = Amount;
            this.CheckDate = CheckDate;
            this.DateOfCashingTheCheck = DateOfCashingTheCheck;
            this.CheckStatus = CheckStatus;
            this.UserID = UserID;
            this.CheckCashingDate = CheckCashingDate;
            this.FromBankIDForCheck = FromBankIDForCheck;
            this.NoteCheck = NoteCheck;
            this.NameUser = NameUser;
            this.ClientName = ClientName;
            this.SaleID = SaleID;
            this.ToBankAccountIDForCheck = ToBankAccountIDForCheck;
            this.AmountTransferBank = AmountTransferBank;
            this.TreasuryID = TreasuryID;
            this.AmountTransferCash = AmountTransferCash;
            Mode = enMode.UpDate;
        }

        public static clsCheck FindIncoming(int CheckID)
        {

            string CheckNumber = "";
            int ClientID = 0;
            Decimal Amount = 0;
            DateTime CheckDate = DateTime.MinValue; ;
            DateTime DateOfCashingTheCheck = DateTime.MinValue; ;
            bool Status = false;
            bool? CheckStatus = null;

            Int16 UserID = 0;
            DateTime CheckCashingDate = DateTime.MinValue; ;
            short? FromBankIDForCheck = null;
            string NoteCheck = "";
            string NameUser = "";
            string ClientName = "";
            int? SaleID = null;
            short? ToBankAccountIDForCheck = null;
            decimal? AmountTransferBank = null;
            short? TreasuryID = null;
            decimal? AmountTransferCash = null;


            if (clsCheckDataLayer.FindCheckIncomingByID(CheckID, ref CheckNumber, ref ClientID, ref Amount, ref CheckStatus, ref UserID, ref CheckCashingDate, 
             ref DateOfCashingTheCheck, ref CheckDate   ,ref FromBankIDForCheck, ref NoteCheck,ref NameUser , ref ClientName
             , ref ToBankAccountIDForCheck, ref AmountTransferBank, ref TreasuryID, ref AmountTransferCash,ref SaleID)
)
            {
                return new clsCheck(CheckID, ClientID, CheckNumber, Amount, CheckDate, DateOfCashingTheCheck, CheckStatus, UserID,
             CheckCashingDate, FromBankIDForCheck, NoteCheck, NameUser, ClientName, SaleID,
            ToBankAccountIDForCheck, AmountTransferBank, TreasuryID, AmountTransferCash);
            }
            else
            {
                return null;
            }

        }

        public bool SaveIncoming()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCheckIncoming())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateCheckIncoming();
            }
            return false;
        }

    }
}
