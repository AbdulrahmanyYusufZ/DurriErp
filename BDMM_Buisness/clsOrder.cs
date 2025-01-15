using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsOrder
    {

        public int OrderID { get; set; }
        public string ProcessName { get; set; }
        public Int16 SupplierID { get; set; }
        public string SupplierName { get; set; }
        public Decimal TotalPrice { get; set; }
        public bool? Delivery { get; set; }
        public Decimal? TransportationExpensesPrice { get; set; }
        public bool? ItWasReceived { get; set; }
        

        public short? CarID { get; set; }

        public DateTime DateOfOrder { get; set; }
        public DateTime ExpectedDeliveryDate { get; set; }
        public DateTime? ActualReceiptDate { get; set; }
        public bool? ReceivingStatus { get; set; }

        
        public bool ReturnTheGoods { get; set; }
        public byte PaymentMethodID { get; set; }

        public string WareHouse { get; set; }

        public string PaymentMethod { get; set; }
        public string Note { get; set; }

        public int Discount { get; set; }

        public short CountOfInvoiceRows { get; set; }

        public short UserID { get; set; }


        // Cashing
        public Decimal? AmountCash { get; set; }
        public short?  TreasuryID { get; set; }

        //

        // Postpaid
        public Decimal? AmountPostpaid { get; set; }
        public  string Notepostpaid { get; set; }

        public DateTime ? NextPaymentDateForPostPaid { get; set; }

        //

        //  Bank Transfer
        public short? FromBankAccountID { get; set; }
        public short? ToBankAccountID { get; set; }

        public Decimal? AmountBankTransfer { get; set; }

        public string NoteBankTransfer { get; set; }

        // 
        
        //  Cheks
        public string CheckNumber { get; set; }
        public short? FromBankAccountIDForCheck { get; set; }

        public Decimal? AmountCheck { get; set; }

        public bool? CheckStatus { get; set; }
        public string NoteCheck { get; set; }

        public DateTime? CheckCashingDate { get; set; }

        //


        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsCar CarInfo;

        public clsTreasury TreasuryInfo;



        public Decimal TotalPriceAll { get; set; }


        public string InvoiceString { get; set; }
        public clsOrder()
        {
            this.OrderID = 0;
            this.ProcessName = string.Empty;
            this.SupplierID = 0;
            this.SupplierName = string.Empty;
            this.TotalPrice = 0;
            this.Delivery = false;
            this.TransportationExpensesPrice = null;
            this.CarID = null;
            this.DateOfOrder = DateTime.MinValue;
            this.ExpectedDeliveryDate = DateTime.MinValue;
            this.ActualReceiptDate = null;
            this.ReceivingStatus = false;
            this.PaymentMethodID = 0;
            this.WareHouse = string.Empty;
            this.PaymentMethod = string.Empty;
            this.NextPaymentDateForPostPaid = null;
            this.Note = string.Empty;
            this.Discount = 0;
            this.CountOfInvoiceRows = 0;
            this.UserID = 0;
            this.TotalPriceAll = 0;
            this.AmountCash = null;
            this.TreasuryID = null;
            this.CarInfo = new clsCar();
            this.TreasuryInfo = new clsTreasury();
            this.ReturnTheGoods = false;
            this.ItWasReceived = false;
            Mode = enMode.AddNew;
        }

        private clsOrder(
     int OrderID,
     string ProcessName,
     string SupplierName,
     decimal TotalPrice,
     bool? Delivery,
     decimal? TransportationExpensesPrice,
     short? CarID,
     DateTime ExpectedDeliveryDate,
     DateTime? ActualReceiptDate,
     bool? ReceivingStatus,
     string PaymentMethod,
     string Note,
     string WareHouse,
     int Discount,
     short? TreasuryID,
     decimal? AmountCash,
     decimal? AmountPostpaid,
     string Notepostpaid,
     DateTime ? NextPaymentDateForPostPaid,
     short? FromBankAccountID,
     short? ToBankAccountID,
     decimal? AmountBankTransfer,
     string NoteBankTransfer,
     string CheckNumber,
     short? FromBankAccountIDForCheck,
     decimal? AmountCheck,
     bool? CheckStatus,
     string NoteCheck,
      DateTime? CheckCashingDate , bool ?ItWasReceived, decimal TotalPriceAll
 )
        {
            this.OrderID = OrderID;
            this.ProcessName = ProcessName;
            this.SupplierName = SupplierName;
            this.TotalPrice = TotalPrice;
            this.Delivery = Delivery ?? false; 
            this.TransportationExpensesPrice = TransportationExpensesPrice;
            this.CarID = CarID;
            this.ExpectedDeliveryDate = ExpectedDeliveryDate;
            this.ActualReceiptDate = ActualReceiptDate; 
            this.ReceivingStatus = ReceivingStatus ?? false; 
            this.PaymentMethod = PaymentMethod;
            this.Note = Note;
            this.WareHouse = WareHouse;
            this.Discount = Discount;
            this.TreasuryID = TreasuryID;
            this.AmountCash = AmountCash;
            this.AmountPostpaid = AmountPostpaid;
            this.Notepostpaid = Notepostpaid;
            this.NextPaymentDateForPostPaid = NextPaymentDateForPostPaid;
            this.FromBankAccountID = FromBankAccountID;
            this.ToBankAccountID = ToBankAccountID;
            this.AmountBankTransfer = AmountBankTransfer;
            this.NoteBankTransfer = NoteBankTransfer;
            this.CheckNumber = CheckNumber;
            this.FromBankAccountIDForCheck = FromBankAccountIDForCheck;
            this.AmountCheck = AmountCheck;
            this.CheckStatus = CheckStatus; 
            this.NoteCheck = NoteCheck;
            this.CheckCashingDate = CheckCashingDate;
            this.ItWasReceived = ItWasReceived;
            this.TotalPriceAll = TotalPriceAll;
            if (ItWasReceived == true)
            {
                this. CarID = null;
                this.Delivery = null;
                this.TransportationExpensesPrice = null;
            }


            if (this.CarID != null)
            this.CarInfo = clsCar.Find((short)CarID);

            if (TreasuryID != null)
                this.TreasuryInfo = clsTreasury.Find((short)TreasuryID);


            this.Mode = enMode.UpDate;
        }


        private bool _AddNewOrder()
        {

            this.OrderID = clsOrderDataLayer.AddNewOrder(this.InvoiceString,this.CountOfInvoiceRows ,this.ProcessName, this.SupplierName, this.TotalPrice, this.Delivery,this.TransportationExpensesPrice,this.CarID, this.ExpectedDeliveryDate, this.ActualReceiptDate, this.ReceivingStatus, this.PaymentMethod,this.Note,this.WareHouse,this.Discount,this.UserID
                , this.AmountCash, this.TreasuryID,this.AmountPostpaid,this.Notepostpaid,this.NextPaymentDateForPostPaid, this.FromBankAccountID, this.ToBankAccountID, this.AmountBankTransfer, this.NoteBankTransfer,
                this.CheckNumber,this.FromBankAccountIDForCheck,this.AmountCheck,this.CheckStatus,this.NoteCheck,this.CheckCashingDate);
            return (this.OrderID != -1);
        }

        private bool _UpDateOrder()
        {
            return clsOrderDataLayer.UpdateOrder(this.OrderID, this.ReturnTheGoods ,this.InvoiceString, this.CountOfInvoiceRows, this.ProcessName, this.SupplierName, this.TotalPrice, this.Delivery, this.TransportationExpensesPrice, this.CarID, this.ExpectedDeliveryDate, this.ActualReceiptDate, this.ReceivingStatus, this.PaymentMethod, this.Note, this.WareHouse, this.Discount, this.UserID
                   , this.AmountCash, this.TreasuryID, this.AmountPostpaid, this.Notepostpaid,this.NextPaymentDateForPostPaid, this.FromBankAccountID, this.ToBankAccountID, this.AmountBankTransfer, this.NoteBankTransfer,
                   this.CheckNumber, this.FromBankAccountIDForCheck, this.AmountCheck, this.CheckStatus, this.NoteCheck, this.CheckCashingDate);
        }

        public static bool IsOrderExsis(int ID)
        {
            return clsOrderDataLayer.IsOrderExist(ID);
        }
        public static clsOrder Find(int ID)
        {
            string processName = "";
            string supplierName = "";
            decimal totalPrice = 0;
            bool? delivery = null;
            decimal? transportationExpensesPrice = null;
            bool? ItWasReceived = false;
            short? carID = null;
            DateTime expectedDeliveryDate = DateTime.MinValue;
            DateTime? actualReceiptDate = null;
            bool? receivingStatus = null;
            string paymentMethod = "";
            string note = "";
            string wareHouse = "";
            int discount = 0;
            short? treasuryID = null;
            decimal? amountCash = null;
            decimal? amountPostpaid = null;
            string notepostpaid = "";
            DateTime ? NextPaymentDateForPostPaid = null;
            short? fromBankAccountID = null;
            short? toBankAccountID = null;
            decimal? amountBankTransfer = null;
            string noteBankTransfer = "";
            string checkNumber = "";
            short? fromBankAccountIDForCheck = null;
            decimal? amountCheck = null;
            bool? checkStatus = null;
            string noteCheck = "";
            DateTime? CheckCashingDate = null;
            Decimal TotalPriceAll = 0;
            if (clsOrderDataLayer.FindByIDOrder(
    ID,
    ref processName,
    ref supplierName,
    ref delivery,
    ref transportationExpensesPrice,
    ref carID,
    ref expectedDeliveryDate,
    ref actualReceiptDate,
    ref receivingStatus,
    ref paymentMethod,
    ref note,
    ref wareHouse,
    ref discount,
    ref treasuryID,
    ref amountCash,
    ref amountPostpaid,
    ref notepostpaid,
    ref NextPaymentDateForPostPaid,
    ref fromBankAccountID,
    ref toBankAccountID,
    ref amountBankTransfer,
    ref noteBankTransfer,
    ref checkNumber,
    ref fromBankAccountIDForCheck,
    ref amountCheck,
    ref checkStatus,
    ref noteCheck,
    ref CheckCashingDate,
    ref ItWasReceived,
    ref TotalPriceAll
))
            {
                return new clsOrder(
                    ID, processName, supplierName, totalPrice, delivery, transportationExpensesPrice, carID,
                    expectedDeliveryDate, actualReceiptDate, receivingStatus, paymentMethod, note, wareHouse,
                    discount, treasuryID, amountCash, amountPostpaid, notepostpaid, NextPaymentDateForPostPaid, fromBankAccountID, toBankAccountID,
                    amountBankTransfer, noteBankTransfer, checkNumber, fromBankAccountIDForCheck, amountCheck, checkStatus, noteCheck , CheckCashingDate , ItWasReceived , TotalPriceAll
                );
            }
            else
            {
                return null;
            }
        }


        public static bool DeleteOrder(int ID)
        {
            return clsOrderDataLayer.DeleteOrder(ID);
        }
        public static DataTable GetAllOrderRequested()
        {
            return clsOrderDataLayer.GetAllOrderRequested();
        }
        public static DataTable GetAllOrderExecutedByPage(short PageNumber)
        {
            return clsOrderDataLayer.GetAllOrderExecuted(PageNumber);
        }
        public static DataTable GetAllOrderWithStockRemining()
        {
            return clsOrderDataLayer.GetAllOrderWithStockRemining();
        }
        public static DataTable GetAllOrderWithStockReminingForSupplier(short? SupplierID)
        {
            return clsOrderDataLayer.GetAllOrderWithStockReminingForSupplier( SupplierID);
        }

        public static DataTable GetAllOrderCancledByPage(short PageNumber)
        {
            return clsOrderDataLayer.GetAllOrderCancledByPage(PageNumber);
        }

        public static DataTable GetAllPurchaseInvoiceByOrderID(int OrderID, bool AllQuantityOrRemainingQuantity = true)
        {
            return clsOrderDataLayer.GetAllPurchaseInvoiceByOrderID(OrderID, AllQuantityOrRemainingQuantity);
        }
        public static bool CancleOrder(int OrderID,bool ReturnTheGoods)
        {
            return clsOrderDataLayer.CancleOrder(OrderID, ReturnTheGoods);
        }
        public static bool OrderReceivedDone(int OrderID,string InvoiceAsString,short UserID, short RowsCount)
        {
            return clsOrderDataLayer.OrderReceivedDone(OrderID, InvoiceAsString, UserID, RowsCount);
        }

        //
        public static DataTable GetAllValuesOfOrdersPerSuppliers()
        {
            return clsOrderDataLayer.GetAllValuesOfOrdersPerSuppliers();
        }
        public static DataTable GetAllValuesOfOrdersPerSuppliersInThisYear()
        {
            return clsOrderDataLayer.GetAllValuesOfOrdersPerSuppliersInThisYear();
        }
        //

        public static DataTable GetAllHistoryOrdersBySupplierID(short SupplierID)
        {
            return clsOrderDataLayer.GetAllHistoryOrdersBySupplierID(SupplierID);
        }
        public static DataTable GetAllHistoryOrdersBySupplierIDInThisYear(short SupplierID)
        {
            return clsOrderDataLayer.GetAllHistoryOrdersBySupplierIDInThisYear(SupplierID);
        }


        public static DataTable GetAllSupplierOrdersProducts(short SupplierID)
        {
            return clsOrderDataLayer.GetAllSupplierOrdersProducts(SupplierID);
        }
        public static DataTable GetAllSupplierOrdersProductsInThisYear(short SupplierID)
        {
            return clsOrderDataLayer.GetAllSupplierOrdersProductsInThisYear(SupplierID);
        }


        public static DataTable GetSAllOrdersByUserID(short UserID)
        {
            return clsOrderDataLayer.GetSAllOrdersByUserID(UserID);
        }
        public static DataTable GetSAllOrdersByUserIDInThisYear(short UserID)
        {
            return clsOrderDataLayer.GetSAllOrdersByUserIDInThisYear(UserID);
        }
        public static bool ReturnGoodsToTheSupplier(string GoodsDetailsAsString, short RowsCount, decimal ReturnPrice,short SupplierID ,  short UserID)
        {
            return clsOrderDataLayer.ReturnGoodsToTheSupplier( GoodsDetailsAsString,  RowsCount,  ReturnPrice,  SupplierID,  UserID);
        }
        public static DataTable GetAllRecordReturnsOfGoodsByPage(short PageNumber)
        {
            return clsOrderDataLayer.GetAllRecordReturnsOfGoodsByPage(PageNumber);
        }
        public static DataTable GetInvoiceForTheReturnOfGoods(int GoodsReturnedID)
        {
            return clsOrderDataLayer.GetInvoiceForTheReturnOfGoods(GoodsReturnedID);
        }


        public static decimal GetTransportationPriceForOrder(int OrderID)
        {
            return clsOrderDataLayer.GetTransportationPriceForOrder(OrderID);
        }


        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewOrder())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                  return _UpDateOrder();
            }


            return false;
        }

    }
}
