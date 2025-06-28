using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BDMM_Buisness
{
    public class clsSale
    {

        public int SaleID { get; set; }
        public byte SaleType { get; set; }
        public string ProcessName { get; set; }
        public int ClientID { get; set; }

        public string ClientName { get; set; }
        public Decimal TotalPrice { get; set; }

        public Decimal Tax { get; set; }

        public DateTime SaleDate { get; set; }
        public Int16 WareHouseID { get; set; }
        public Int16 UserID { get; set; }
        public string Note { get; set; }

        public bool Delivery { get; set; }
        public Decimal? TransportationExpensesPrice { get; set; }

        public short? CarID { get; set; }

        public string InvoiceString { get; set; }

        public string SourceOfTheGoodsString { get; set; }

        public short? RowsCountOfSourceOfTheGoods { get; set; }


        public decimal Discount { get; set; }

        public short CountOfInvoiceRows { get; set; }


        public string WareHouse { get; set; }

        // Cashing
        public Decimal? AmountCash { get; set; }
        public short? TreasuryID { get; set; }

        //

        // Postpaid
        public Decimal? AmountPostpaid { get; set; }
        public string Notepostpaid { get; set; }

        public DateTime? NextPaymentDateForPostPaid { get; set; }

        //

        //  Bank Transfer
        public short? FromBankAccountID { get; set; }
        public short? ToBankAccountID { get; set; }

        public Decimal? AmountBankTransfer { get; set; }

        public string NoteBankTransfer { get; set; }

        // 

        //  Cheks
        public string CheckNumber { get; set; }
        public short? FromBankIDForCheck { get; set; }

        public Decimal? AmountCheck { get; set; }

        public string NoteCheck { get; set; }

        public DateTime? CheckCashingDate { get; set; }

        public bool? CheckStatus { get; set; }


        //


        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public enum _Mode { QuickSale = 1, NotebookSale = 2, SellToClient = 3 }

        public _Mode ModeSale = _Mode.QuickSale;


        public clsCar CarInfo;

        public clsTreasury TreasuryInfo;


        public clsSale()
        {
            this.SaleID = 0;
            this.SaleType = 0;
            this.ProcessName = string.Empty;
            this.ClientName = string.Empty;
            this.TotalPrice = 0;
            this.Tax = 0;
            this.SaleDate = DateTime.MinValue;
            this.UserID = 0;
            this.Note = string.Empty;
            this.Delivery = false;
            this.TransportationExpensesPrice = null;
            this.CarID = null;
            this.Discount = 0;
            this.WareHouse = string.Empty;
            this.AmountCash = null;
            this.TreasuryID = null;
            this.AmountPostpaid = null;
            this.Notepostpaid = string.Empty;
            this.NextPaymentDateForPostPaid = null;
            this.FromBankAccountID = null;
            this.ToBankAccountID = null;
            this.AmountBankTransfer = null;
            this.NoteBankTransfer = string.Empty;
            this.CheckNumber = string.Empty;
            this.FromBankIDForCheck = null;
            this.AmountCheck = null;
            this.NoteCheck = string.Empty;
            this.CheckCashingDate = null;
            this.TreasuryInfo = new  clsTreasury();
            CarInfo = new clsCar();
            Mode = enMode.AddNew;
        }


        private clsSale(int SaleID, byte SaleType, string ProcessName, string ClientName, Decimal TotalPrice, decimal Tax, DateTime SaleDate
               , Int16 UserID, string Note,
                 bool Delivery, Decimal? TransportationExpensesPrice, short? CarID,
                 decimal Discount, string WareHouse,
                 Decimal? AmountCash, short? TreasuryID, Decimal? AmountPostpaid,
                 string Notepostpaid, DateTime? NextPaymentDateForPostPaid,
                 short? FromBankAccountID, short? ToBankAccountID, Decimal? AmountBankTransfer,
                 string NoteBankTransfer, string CheckNumber, short? FromBankAccountIDForCheck,
                 Decimal? AmountCheck, string NoteCheck, DateTime? CheckCashingDate,bool? CheckStatus = null)
        {
            this.SaleID = SaleID;
            this.SaleType = SaleType;
            this.ProcessName = ProcessName;
            this.ClientName = ClientName;
            this.TotalPrice = TotalPrice;
            this.Tax = Tax;
            this.SaleDate = SaleDate;
            this.UserID = UserID;
            this.Note = Note;

            // Initialize additional fields
            this.Delivery = Delivery;
            this.TransportationExpensesPrice = TransportationExpensesPrice;
            this.CarID = CarID;
            this.Discount = Discount;
            this.WareHouse = WareHouse;
            this.AmountCash = AmountCash;
            this.TreasuryID = TreasuryID;
            this.AmountPostpaid = AmountPostpaid;
            this.Notepostpaid = Notepostpaid;
            this.NextPaymentDateForPostPaid = NextPaymentDateForPostPaid;
            this.FromBankAccountID = FromBankAccountID;
            this.ToBankAccountID = ToBankAccountID;
            this.AmountBankTransfer = AmountBankTransfer;
            this.NoteBankTransfer = NoteBankTransfer;
            this.CheckNumber = CheckNumber;
            this.FromBankIDForCheck = FromBankAccountIDForCheck;
            this.AmountCheck = AmountCheck;
            this.NoteCheck = NoteCheck;
            this.CheckCashingDate = CheckCashingDate;
            this.CheckStatus = CheckStatus;
            if (TreasuryID != null)
            this.TreasuryInfo = clsTreasury.Find(TreasuryID ?? 0);


            if (CarID != null)
                CarInfo = clsCar.Find(CarID ?? 0);
            

            Mode = enMode.UpDate;
        }

        private bool _AddNewSale()
        {
            this.SaleID = clsSaleDataLayer.AddNewSale(this.InvoiceString,this.SourceOfTheGoodsString ,this.CountOfInvoiceRows,this.RowsCountOfSourceOfTheGoods, this.ProcessName, this.ClientName, this.TotalPrice, this.Tax, this.Delivery, this.TransportationExpensesPrice, this.CarID, this.SaleType, this.Note, this.WareHouse, this.Discount, this.UserID
                , this.AmountCash, this.TreasuryID, this.AmountPostpaid, this.Notepostpaid, this.NextPaymentDateForPostPaid, this.FromBankAccountID, this.ToBankAccountID, this.AmountBankTransfer, this.NoteBankTransfer,
                this.CheckNumber, this.FromBankIDForCheck, this.AmountCheck, this.NoteCheck, this.CheckCashingDate);
            return (this.SaleID != -1);
        }

        private bool _UpDateSale()
        {
            return clsSaleDataLayer.UpdateSale(this.SaleID, this.InvoiceString, this.SourceOfTheGoodsString, this.CountOfInvoiceRows, this.RowsCountOfSourceOfTheGoods, this.ProcessName, this.ClientName, this.TotalPrice, this.Tax, this.Delivery, this.TransportationExpensesPrice, this.CarID, this.SaleType, this.Note, this.WareHouse, this.Discount, this.UserID
                , this.AmountCash, this.TreasuryID, this.AmountPostpaid, this.Notepostpaid, this.NextPaymentDateForPostPaid, this.FromBankAccountID, this.ToBankAccountID, this.AmountBankTransfer, this.NoteBankTransfer,
                this.CheckNumber, this.FromBankIDForCheck, this.AmountCheck, this.NoteCheck, this.CheckCashingDate);
        }

        public static bool IsSaleExsis(int ID)
        {
            return clsSaleDataLayer.IsSaleExist(ID);
        }
        public static clsSale Find(int SaleID)
        {


            short SaleType = 0;
            string ProcessName = string.Empty;

            string ClientName = string.Empty;
            decimal TotalPrice = 0;
            decimal Tax = 0;
            DateTime SaleDate = DateTime.MinValue;

            short UserID = 0;
            string Note = string.Empty;
            bool Delivery = false;
            decimal? TransportationExpensesPrice = null;
            short? CarID = null;


            decimal Discount = 0;

            string WareHouse = string.Empty;
            decimal? AmountCash = null;
            short? TreasuryID = null;
            decimal? AmountPostpaid = null;
            string Notepostpaid = string.Empty;
            DateTime? NextPaymentDateForPostPaid = null;
            short? FromBankAccountID = null;
            short? ToBankAccountID = null;
            decimal? AmountBankTransfer = null;
            string NoteBankTransfer = string.Empty;
            string CheckNumber = string.Empty;
            short? FromBankAccountIDForCheck = null;
            decimal? AmountCheck = null;
            string NoteCheck = string.Empty;
            DateTime? CheckCashingDate = null;
            bool? CheckStatus = null;
            // Use the data layer to retrieve the sale information
            if (clsSaleDataLayer.FindByIDSale(

             SaleID,  ref SaleType, ref ProcessName, ref  ClientName,
                                   ref   TotalPrice, ref   Tax, ref  SaleDate,
                                   ref  Note, ref  Delivery, ref   TransportationExpensesPrice,
                                   ref  CarID, ref  Discount, ref  WareHouse,
                                   ref   AmountCash, ref   TreasuryID,
                                   ref   AmountPostpaid, ref  Notepostpaid,
                                   ref   NextPaymentDateForPostPaid, ref   FromBankAccountID,
                                   ref  ToBankAccountID, ref AmountBankTransfer,
                                   ref  NoteBankTransfer, ref  CheckNumber,
                                   ref  FromBankAccountIDForCheck, ref  AmountCheck,
                                   ref  NoteCheck, ref  CheckCashingDate ,ref CheckStatus))
            {
                // Return a new clsSale object with the retrieved values
                return new clsSale(SaleID, (byte)SaleType, ProcessName, ClientName, TotalPrice, Tax,SaleDate
               , UserID, Note,
                   Delivery, TransportationExpensesPrice, CarID,
                  Discount, WareHouse,
                  AmountCash, TreasuryID, AmountPostpaid,
                  Notepostpaid, NextPaymentDateForPostPaid,
                   FromBankAccountID, ToBankAccountID, AmountBankTransfer,
                  NoteBankTransfer, CheckNumber, FromBankAccountIDForCheck,
                  AmountCheck, NoteCheck, CheckCashingDate, CheckStatus);
            }
            
            else
            {
                // Return null if the sale was not found
                return null;
            }
        }


        public static bool DeleteSale(int ID)
        {
            return clsSaleDataLayer.DeleteSale(ID);
        }
        public static DataTable GetAllSale()
        {
            return clsSaleDataLayer.AllSale();
        }
        public static DataTable GetAllHistorySalesForClients()
        {
            return clsSaleDataLayer.GetAllHistorySalesForClients();
        }
        public static DataTable GetAllHistorySalesForClientsByPage(short PageNumber)
        {
            return clsSaleDataLayer.GetAllHistorySalesForClientsByPage(PageNumber);
        }
        public static DataTable GetAllHistorySalesForBookSale()
        {
            return clsSaleDataLayer.GetAllHistorySalesForBookSale();
        }
        public static DataTable GetAllHistorySalesForBookSaleByPage(short PageNumber)
        {
            return clsSaleDataLayer.GetAllHistorySalesForBookSaleByPage(PageNumber);
        }

        public static DataTable GetAllHistorySalesForQuickSale()
        {
            return clsSaleDataLayer.GetAllHistorySalesForQuickSale();
        }
        public static DataTable GetAllHistorySalesForQuickSaleByPage(short PageNumber)
        {
            return clsSaleDataLayer.GetAllHistorySalesForQuickSaleByPage(PageNumber);
        }
        public static DataTable GetAllHistorySalesWithForReturnGoods(byte SaleType)
        {
            return clsSaleDataLayer.GetAllHistorySalesWithForReturnGoods(SaleType);
        }
        public static DataTable GetAllHistorySalesWithForReturnGoodsByPage(short PageNumber, byte SaleType)
        {
            return clsSaleDataLayer.GetAllHistorySalesWithForReturnGoodsByPage(PageNumber, SaleType);
        }




        public static DataTable GetAllHistorySalesWithForReturnSales(byte SaleType)
        {
            return clsSaleDataLayer.GetAllHistorySalesWithForReturnSales(SaleType);
        }
        public static DataTable GetAllHistorySalesWithForReturnSalesByPage(short PageNumber, byte SaleType)
        {
            return clsSaleDataLayer.GetAllHistorySalesWithForReturnSalesByPage(PageNumber, SaleType);
        }

        public static DataTable GetAllHistorySalesWithBetwwenDateForReturnSales(byte SaleType, DateTime FromDate, DateTime ToDate)
        {
            return clsSaleDataLayer.GetAllHistorySalesWithBetwwenDateForReturnSales(SaleType, FromDate, ToDate);
        }













        public static DataTable GetAllHistorySalesBetwwenDate(byte SaleType,DateTime FromDate, DateTime ToDate)
        {
            return clsSaleDataLayer.GetAllHistorySalesBetwwenDate( SaleType,  FromDate,  ToDate);
        }

        public static DataTable GetAllHistorySalesBetwwenDateForReturnGoods(byte SaleType, DateTime FromDate, DateTime ToDate)
        {
            return clsSaleDataLayer.GetAllHistorySalesBetwwenDateForReturnGoods(SaleType, FromDate, ToDate);
        }

        public static DataTable GetAllInvoiceSaleByID(int SaleID)
        {
            return clsSaleDataLayer.GetAllInvoiceSaleByID(SaleID);
        }
        public static DataTable GetAllHistorySalesByClientID(int ClientID)
        {
            return clsSaleDataLayer.GetAllHistorySalesByClientID(ClientID);
        }
        public static DataTable GetAllHistorySalesByClientIDInThisYear(int ClientID)
        {
            return clsSaleDataLayer.GetAllHistorySalesByClientIDInThisYear(ClientID);
        }
        public static DataTable GetAllValuesOfPurchasesPerClients()
        {
            return clsSaleDataLayer.GetAllValuesOfPurchasesPerClients();
        }
        public static DataTable GetAllValuesOfPurchasesPerClientsInThisYear()
        {
            return clsSaleDataLayer.GetAllValuesOfPurchasesPerClientsInThisYear();
        }


        public static DataTable GetAllClientsPurchasesProductsByClientID(int ClientID)
        {
            return clsSaleDataLayer.GetAllClientsPurchasesProductsByClientID( ClientID);
        }
        public static DataTable GetAllClientsPurchasesProductsByClientIDInThisYear(int ClientID)
        {
            return clsSaleDataLayer.GetAllClientsPurchasesProductsByClientIDInThisYear( ClientID);
        }

        //
        public static decimal GetTransportationExpensesPrice(int SaleID, ref short CarID)
        {
            return clsSaleDataLayer.GetTransportationExpensesPrice(SaleID, ref CarID);

        }
        public static decimal GetTotalPriceInInvoiceWithTax(int SaleID, ref decimal Tax)
        {
            return clsSaleDataLayer.GetTotalPriceInInvoiceWithTax(SaleID, ref Tax);
        }
        public static short GetDurationOfDaysToReturnGoods()
        {
            return clsSaleDataLayer.GetDurationOfDaysToReturnGoods();
        }
        public static DataTable GetAllSaleInvoiceBySaleID(int SaleID)
        {
            return clsSaleDataLayer.GetAllSaleInvoiceBySaleID(SaleID);
        }
        public static DataTable GetMovementsOfGoodsSoldBySaleID(int SaleID,string ProductName)
        {
            return clsSaleDataLayer.GetMovementsOfGoodsSoldBySaleID(SaleID, ProductName);
        }


        public static bool IsProductsExistsInSaleInvoice(int SaleID, string ProductName)
        {
            return clsSaleDataLayer.IsProductsExistsInSaleInvoice(SaleID, ProductName);
        }
        public static decimal GetQuantityPreviouslySold(int SaleID, string ProductName , string ToMeasuringUnit)
        {
            return clsSaleDataLayer.GetQuantityPreviouslySold(SaleID,  ProductName, ToMeasuringUnit);
        }

        public static DataTable GetAllDetailsOldMovementsOfGoods(int SaleID, string ProductName)
        {
            return clsSaleDataLayer.GetAllDetailsOldMovementsOfGoods(SaleID, ProductName);
        }

        public static DataTable GetAllStatisticsPerUsersForSales()
        {
            return clsSaleDataLayer.GetAllStatisticsPerUsersForSales();
        }
        public static DataTable GetAllStatisticsPerUsersForSalesInSpecifiedTime(byte time)
        {
            return clsSaleDataLayer.GetAllStatisticsPerUsersForSalesInSpecifiedTime(time);
        }


        public static DataTable GetSAllSalesByUserID(short UserID)
        {
            return clsSaleDataLayer.GetSAllSalesByUserID(UserID);
        }
        public static DataTable GetSAllSalesByUserIDInThisYear(short UserID)
        {
            return clsSaleDataLayer.GetSAllSalesByUserIDInThisYear(UserID);
        }
        public static DataTable GetAllStatisticsPerUsersForOrders()
        {
            return clsSaleDataLayer.GetAllStatisticsPerUsersForOrders();
        }
        public static DataTable GetAllStatisticsPerUsersForOrdersInSpecifiedTime(byte time)
        {
            return clsSaleDataLayer.GetAllStatisticsPerUsersForOrdersInSpecifiedTime(time);
        }

        public static bool CancleSale(int OrderID, short UserID)
        {
            return clsSaleDataLayer.CancleSales(OrderID, UserID);
        }

        public static byte GetTheNumberOfInvoiceModifications(int SaleID,ref DateTime DateOfLastModification)
        {
            return clsSaleDataLayer.GetTheNumberOfInvoiceModifications(SaleID, ref DateOfLastModification);
        }

        public static DataTable GetAllInvoiceSaleByIDAndNumberInvoiceSales(int SaleID,byte NumberInvoiceSales)
        {
            return clsSaleDataLayer.GetAllInvoiceSaleByIDAndNumberInvoiceSales(SaleID, NumberInvoiceSales);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSale())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateSale();
            }


            return false;
        }

    }
}
