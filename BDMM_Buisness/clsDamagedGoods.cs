using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsDamagedGood
    {

        public int DamagedID { get; set; }
        public int PurchaseInvoiceID { get; set; }
        public Decimal Quantity { get; set; }
        public Int16 MeasuringUnitID { get; set; }
        public byte DamagedTypeID { get; set; }
        public DateTime DateOfDamage { get; set; }
        public Int16 UserID { get; set; }
        public string Note { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public short CountOfInvoiceRows { get; set; }

        public string InvoiceString { get; set; }

        public string SourceOfTheGoodsString { get; set; }

        public short? RowsCountOfSourceOfTheGoods { get; set; }

        public string WareHouse { get; set; }

        public clsDamagedGood()
        {
            this.DamagedID = 0;
            this.PurchaseInvoiceID = 0;
            this.Quantity = 0;
            this.MeasuringUnitID = 0;
            this.DamagedTypeID = 0;
            this.DateOfDamage = DateTime.MinValue; ;
            this.UserID = 0;
            this.Note = "";
            Mode = enMode.AddNew;
        }


        private clsDamagedGood(int DamagedID, int PurchaseInvoiceID, Decimal Quantity, Int16 MeasuringUnitID, byte DamagedTypeID, DateTime DateOfDamage, Int16 UserID, string Note)
        {
            this.DamagedID = DamagedID;
            this.PurchaseInvoiceID = PurchaseInvoiceID;
            this.Quantity = Quantity;
            this.MeasuringUnitID = MeasuringUnitID;
            this.DamagedTypeID = DamagedTypeID;
            this.DateOfDamage = DateOfDamage;
            this.UserID = UserID;
            this.Note = Note;
            Mode = enMode.UpDate;
        }


        private bool _AddNewDamagedGood()
        {
            this.DamagedID = clsDamagedGoodDataLayer.AddNewDamagedGood(this.InvoiceString, this.SourceOfTheGoodsString, this.CountOfInvoiceRows, this.RowsCountOfSourceOfTheGoods,
            this.WareHouse,this.UserID);
            return (this.DamagedID != -1);
        }

        private bool _UpDateDamagedGood()
        {
            return clsDamagedGoodDataLayer.UpDateDamagedGood(this.DamagedID, this.PurchaseInvoiceID, this.Quantity, this.MeasuringUnitID, this.DamagedTypeID, this.DateOfDamage, this.UserID, this.Note);
        }

        public static bool IsDamagedGoodExsis(int ID)
        {
            return clsDamagedGoodDataLayer.IsDamagedGoodExist(ID);
        }
        public static clsDamagedGood Find(int ID)
        {
            int PurchaseInvoiceID = 0;
            Decimal Quantity = 0;
            Int16 MeasuringUnitID = 0;
            byte DamagedTypeID = 0;
            DateTime DateOfDamage = DateTime.MinValue; ;
            Int16 UserID = 0;
            string Note = "";
            if (clsDamagedGoodDataLayer.FindByIDDamagedGood(ID, ref PurchaseInvoiceID, ref Quantity, ref MeasuringUnitID, ref DamagedTypeID, ref DateOfDamage, ref UserID, ref Note)
)
            {
                return new clsDamagedGood(ID, PurchaseInvoiceID, Quantity, MeasuringUnitID, DamagedTypeID, DateOfDamage, UserID, Note)
;
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteDamagedGood(int ID)
        {
            return clsDamagedGoodDataLayer.DeleteDamagedGood(ID);
        }
        public static DataTable GetAllDamagedGood()
        {
            return clsDamagedGoodDataLayer.AllDamagedGood();
        }

        public static bool AddNewDamagedType(string DamagedType)
        {
            return clsDamagedGoodDataLayer.AddNewDamagedType(DamagedType) != 0;
            
        }
        public static bool ISExistsDamagedTypeByName(string Name)
        {
            return clsDamagedGoodDataLayer.ISExistsDamagedTypeByName(Name);
        }
        public static DataTable GetGetAllDamagedType()
        {
            return clsDamagedGoodDataLayer.GetGetAllDamagedType();
        }
        public static bool UpdateDamagedType(byte DamagedTypeID, string DamagedType)
        {
            return clsDamagedGoodDataLayer.UpDateDamagedType(DamagedTypeID, DamagedType);

        }

        public static DataTable GetAllStatisticsPerDamagedGoods()
        {
            return clsDamagedGoodDataLayer.GetAllStatisticsPerDamagedGoods();
        }
        public static DataTable GetAllStatisticsPerDamagedGoodsInThisYear()
        {
            return clsDamagedGoodDataLayer.GetAllStatisticsPerDamagedGoodsInThisYear();
        }


        public static DataTable GetAllHistoryDamagedGoodsForProducts(int ProductID)
        {
            return clsDamagedGoodDataLayer.GetAllHistoryDamagedGoodsForProducts(ProductID);
        }
        public static DataTable GetAllHistoryDamagedGoodsForProductsInThisYear(int ProductID)
        {
            return clsDamagedGoodDataLayer.GetAllHistoryDamagedGoodsForProductsInThisYear(ProductID);
        }



        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewDamagedGood())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateDamagedGood();
            }


            return false;
        }

    }
}
