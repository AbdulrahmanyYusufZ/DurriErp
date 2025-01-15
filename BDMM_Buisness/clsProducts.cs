using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_Buisness
{
    public class clsProduct
    {
    
        public int ProductID { get; set; }
        public string Name { get; set; }
        public string ItemName { get; set; }
        public string WareHouse { get; set; }
        public string Barcode { get; set; }

        public Decimal PurchasingPrice { get; set; }
        public string MeasuringUnit1 { get; set; }
        public string MeasuringUnit2 { get; set; }
        public string MeasuringUnit3 { get; set; }
        public string MeasuringUnit4 { get; set; }
        public string DefaultUnit { get; set; }

        public int? @Size2 { get; set; }
        public int? @Size3 { get; set; }
        public int? @Size4 { get; set; }

        public Decimal MeasuringUnitPrice1 { get; set; }
        public Decimal? MeasuringUnitPrice2 { get; set; }
        public Decimal? MeasuringUnitPrice3 { get; set; }
        public Decimal? MeasuringUnitPrice4 { get; set; }


        public Decimal LowestPrice1 { get; set; }
        public Decimal? LowestPrice2 { get; set; }
        public Decimal? LowestPrice3 { get; set; }
        public Decimal? LowestPrice4 { get; set; }

        public int MinimumAmount { get; set; }

        public string Note { get; set; }
        public short UserID { get; set; }
      
        public Boolean IsActive { get; set; }


        public short ExipryDate { get; set; }
        public Byte ShelfLifeUnit { get; set; }



        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsItem ItemInfo;


        public clsProduct()
        {
            this.ProductID = -1;
            this.Name = "";
            this.ItemName = "";
            this.WareHouse = "";
            this.Barcode = "";
            this.PurchasingPrice = -1;
            this.MeasuringUnit1 = "";
            this.MeasuringUnit2 = "";
            this.MeasuringUnit3 = "";
            this.MeasuringUnit4 = "";
            this.DefaultUnit = "";
            this.@Size2 = -1;
            this.@Size3 = -1;
            this.@Size4 = -1;
            this.MeasuringUnitPrice1 = -1;
            this.MeasuringUnitPrice2 = -1;
            this.MeasuringUnitPrice3 = -1;
            this.MeasuringUnitPrice4 = -1;
            this.LowestPrice1 = -1;
            this.LowestPrice2 = -1;
            this.LowestPrice3 = -1;
            this.LowestPrice4 = -1;
            this.MinimumAmount = -1;
            this.Note = "";
            this.UserID = -1;
            this.ExipryDate = -1;
            this.ShelfLifeUnit = 0;

            this.ItemInfo = new clsItem();
            Mode = enMode.AddNew; 
        }


        private clsProduct(int ProductID,
            string Name, string ItemName, string WareHouse, string Barcode, decimal PurchasingPrice, string MeasuringUnit1,
            string MeasuringUnit2, string MeasuringUnit3, string MeasuringUnit4, string DefaultUnit, int? Size2,
            int? Size3, int? Size4, decimal MeasuringUnitPrice1, decimal? MeasuringUnitPrice2, decimal? MeasuringUnitPrice3,
            decimal? MeasuringUnitPrice4, decimal LowestPrice1, decimal? LowestPrice2, decimal? LowestPrice3,
            decimal? LowestPrice4, int MinimumAmount, string Note, short UserID, short ExipryDate, Byte ShelfLifeUnit)
        {
            this.ProductID = ProductID;
            this.Name = Name; 
            this.ItemName = ItemName;
            this.WareHouse = WareHouse;
            this.Barcode = Barcode;
            this.PurchasingPrice = PurchasingPrice;
            this.MeasuringUnit1 = MeasuringUnit1;
            this.MeasuringUnit2 = MeasuringUnit2;
            this.MeasuringUnit3 = MeasuringUnit3;
            this.MeasuringUnit4 = MeasuringUnit4;
            this.DefaultUnit = DefaultUnit;
            this.@Size2 = @Size2;
            this.@Size3 = @Size3;
            this.@Size4 = @Size4;
            this.MeasuringUnitPrice1 = MeasuringUnitPrice1;
            this.MeasuringUnitPrice2 = MeasuringUnitPrice2;
            this.MeasuringUnitPrice3 = MeasuringUnitPrice3;
            this.MeasuringUnitPrice4 = MeasuringUnitPrice4;
            this.LowestPrice1 = LowestPrice1;
            this.LowestPrice2 = LowestPrice2;
            this.LowestPrice3 = LowestPrice3;
            this.LowestPrice4 = LowestPrice4;
            this.MinimumAmount = MinimumAmount;
            this.Note = Note;
            this.UserID = UserID;
            this.ItemInfo = clsItem.Find(ItemName);
            this.ExipryDate = ExipryDate;
            this.ShelfLifeUnit = ShelfLifeUnit;


            Mode = enMode.UpDate;
        }

        private bool _AddNewProduct()
        {
            this.ProductID = clsProductDataLayer.AddNewProduct(
            this.Name ,
            this.ItemName ,
            this.WareHouse ,
            this.Barcode ,
            this.PurchasingPrice,
            this.MeasuringUnit1 ,
            this.MeasuringUnit2 ,
            this.MeasuringUnit3 ,
            this.MeasuringUnit4 ,
            this.DefaultUnit,
            this.@Size2 ,
            this.@Size3 ,
            this.@Size4 ,
            this.MeasuringUnitPrice1,
            this.MeasuringUnitPrice2,
            this.MeasuringUnitPrice3,
            this.MeasuringUnitPrice4,
            this.LowestPrice1,
            this.LowestPrice2,
            this.LowestPrice3,
            this.LowestPrice4,
            this.MinimumAmount,
            this.Note ,
            this.UserID,
            this.ExipryDate ,
            this.ShelfLifeUnit
            
            );
            return (this.ProductID != -1);
        }

        private bool _UpDateProduct()
        {
            return   clsProductDataLayer.UpdateProduct(this.ProductID,
            this.Name ,
            this.ItemName ,
            this.WareHouse ,
            this.Barcode ,
            this.PurchasingPrice,
            this.MeasuringUnit1 ,
            this.MeasuringUnit2 ,
            this.MeasuringUnit3 ,
            this.MeasuringUnit4 ,
            this.DefaultUnit,
            this.@Size2 ,
            this.@Size3 ,
            this.@Size4 ,
            this.MeasuringUnitPrice1,
            this.MeasuringUnitPrice2,
            this.MeasuringUnitPrice3,
            this.MeasuringUnitPrice4,
            this.LowestPrice1,
            this.LowestPrice2,
            this.LowestPrice3,
            this.LowestPrice4,
            this.MinimumAmount,
            this.Note ,
            this.UserID,
            this.ExipryDate,
            this.ShelfLifeUnit
            );
        }

        public static bool IsProductExsis(int ID)
        {
            return clsProductDataLayer.IsProductExist(ID);
        }

        public static bool IsProductDeleted(string ProductName, string WareHouse)
        {
            return clsProductDataLayer.IsProductDeleted(ProductName,WareHouse);
        }

        public static bool IsProductNotExistsInWareHouse(string ProductName, string WareHouse)
        {
            return clsProductDataLayer.IsProductNotExistsInWareHouse(ProductName, WareHouse);
        }

        public static clsProduct Find(int ProductID)
        {
             string Name = "";
             string ItemName = "";
             string WareHouse = "";
             string Barcode = "";
             decimal PurchasingPrice = -1;
             string MeasuringUnit1 = "";
             string MeasuringUnit2 = "";
             string MeasuringUnit3 = "";
             string MeasuringUnit4 = "";
             string DefaultUnit = "";
             int? Size2 = -1;
             int? Size3 = -1;
             int? Size4 = -1;
             decimal MeasuringUnitPrice1 = -1;
             decimal? MeasuringUnitPrice2 = -1;
             decimal? MeasuringUnitPrice3 = -1;
             decimal? MeasuringUnitPrice4 = -1; 
             decimal LowestPrice1 = -1; 
             decimal? LowestPrice2 = -1;
             decimal? LowestPrice3 = -1;
             decimal? LowestPrice4 = -1;
             int MinimumAmount = -1;
             string Note = "";
             short UserID = -1;
            short ExipryDate = -1;
             byte ShelfLifeUnit = 0;
            Boolean IsActive = false;

            if (clsProductDataLayer.FindByIDProduct(ProductID,
           ref Name, ref ItemName, ref WareHouse, ref Barcode, ref PurchasingPrice, ref MeasuringUnit1,
           ref MeasuringUnit2, ref MeasuringUnit3, ref MeasuringUnit4, ref DefaultUnit, ref Size2,
        ref Size3, ref Size4, ref MeasuringUnitPrice1, ref MeasuringUnitPrice2, ref MeasuringUnitPrice3,
          ref  MeasuringUnitPrice4, ref  LowestPrice1, ref  LowestPrice2, ref  LowestPrice3,
          ref  LowestPrice4, ref MinimumAmount, ref Note, ref UserID,ref ExipryDate,ref ShelfLifeUnit))
            {
                return new clsProduct(ProductID,
            Name,  ItemName,  WareHouse,  Barcode,  PurchasingPrice,  MeasuringUnit1,
            MeasuringUnit2,  MeasuringUnit3,  MeasuringUnit4,  DefaultUnit,  Size2,
         Size3,  Size4,  MeasuringUnitPrice1,  MeasuringUnitPrice2,  MeasuringUnitPrice3,
           MeasuringUnitPrice4,  LowestPrice1,  LowestPrice2,  LowestPrice3,
           LowestPrice4,  MinimumAmount,  Note,  UserID, ExipryDate, ShelfLifeUnit);
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteProduct(int ID)
        {
            return clsProductDataLayer.DeleteProduct(ID);
        }
        public static bool DeleteMeasuringUnit(string MeasuringUnit)
        {
            return clsProductDataLayer.DeleteMeasuringUnit(MeasuringUnit);
        }
        public static DataTable GetAllProduct()
        {
            return clsProductDataLayer.AllProducts();
        }
        public static DataTable GetAllProductByPage(short PageNumber)
        {
            return clsProductDataLayer.AllProductsByPage(PageNumber);
        }
        public static DataTable GetAllListOfProductDetailsExpiryDate(string ProductName ,  string WareHouse)
        {
            return clsProductDataLayer.GetAllListOfProductDetailsExpiryDate(ProductName, WareHouse);
        }

        public static DataTable GetAllHistoryPricesByProductID(int ProductID)
        {
            return clsProductDataLayer.AllHistoryPricesByProductID(ProductID);
        }
        public static DataTable GetAllHistoryPricesByProductIDByPage(int ProductID,short PageNumber)
        {
            return clsProductDataLayer.AllHistoryPricesByProductIDByPage(ProductID,PageNumber);
        }

        public static DataTable GetAllProductPrices(int ProductID)
        {
            return clsProductDataLayer.AllProductPrices(ProductID);
        }

        public string GetMainUnit(int ProductID)
        {
            return clsProductDataLayer.GetMainMeasuringUnit(ProductID);
        }
        public static DataTable GetAllMeasuringUnits()
        {
            return clsProductDataLayer.AllMeasuringUnits();
        }
        public static bool AddNewMeasuringUnit(string Unit)
        {
            return clsProductDataLayer.AddNewMeasuringUnit(Unit);
        }
        public static bool UpdateMeasuringUnit(short MeasuringUnitID , string Unit)
        {
            return clsProductDataLayer.UpdateMeasuringUnit(MeasuringUnitID,Unit);
        }
        public static bool IsMeasuringUnitExists(string Unit)
        {
            return clsProductDataLayer.IsMeasuringUnitExists(Unit);
        }


        public static short GetMeasuringUnitIDByUnitName(string SupplierTypeName)
        {
            return clsProductDataLayer.GetMeasuringUnitIDByUnitName(SupplierTypeName);
        }

        public static decimal GetAmountOfProduct(string ProductName , string MeasuringUnit ,string WareHouseName)
        {
            return clsProductDataLayer.GetAmountOfProduct(ProductName, MeasuringUnit, WareHouseName);
        }

        public static bool IsProductExistsByName(string Name)
        {
            return clsProductDataLayer.IsProductExistsByName(Name);
        }
        public static bool IsBarcodeExists(string Barcode)
        {
            return clsProductDataLayer.IsBarcodeExists(Barcode);
        }


        public bool AddAnExistingProductInSpecifiedWareHouse()
        {
            this.ProductID = clsProductDataLayer.AddAnExistingProductInSpecifiedWareHouse(
            this.Name,
            this.ItemName,
            this.WareHouse,
            this.Barcode,
            this.PurchasingPrice,
            this.MeasuringUnit1,
            this.MeasuringUnit2,
            this.MeasuringUnit3,
            this.MeasuringUnit4,
            this.DefaultUnit,
            this.@Size2,
            this.@Size3,
            this.@Size4,
            this.MeasuringUnitPrice1,
            this.MeasuringUnitPrice2,
            this.MeasuringUnitPrice3,
            this.MeasuringUnitPrice4,
            this.LowestPrice1,
            this.LowestPrice2,
            this.LowestPrice3,
            this.LowestPrice4,
            this.MinimumAmount,
            this.Note,
            this.UserID,
            this.ExipryDate,
            this.ShelfLifeUnit
            );
            return (this.ProductID != -1);
        }
        public static DataTable GetAllDeletedProduct()
        {
            return clsProductDataLayer.AllDeletedProducts();
        }
        public static DataTable GetAllDeletedProductByPage(short PageNumber)
        {
            return clsProductDataLayer.AllDeletedProductsByPage(PageNumber);
        }
        public static bool RecoverProductByID(int ProductID)
        {
            return clsProductDataLayer.RecoverProductByID(ProductID);
        }
        public static DataTable GetAllProductsName()
        {
            return clsProductDataLayer.AllProductsName();
        }
        public static DataTable GetAllProductsInWareHouse(string WareHouse)
        {
            return clsProductDataLayer.GetAllProductsInWareHouse(WareHouse);
        }
        public static string GetMeasuringUnitByProductName(string ProductName)
        {
            string MeasuringUnit = "";

            if (clsProductDataLayer.GetMeasuringUnitByProductName(ProductName, ref MeasuringUnit))
                return MeasuringUnit;
            else
                return null;

        }
        public static string GetExpiryDateByProductName(string ProductName, bool IsdateNow ,DateTime dt)
        {
            short ExipryDate = -1;
            byte ShelfLifeUnit = 0;

            if (IsdateNow)
            {
                dt = DateTime.Now;
            }

            if (clsProductDataLayer.GetExpiryDateByProductName(ProductName, ref ExipryDate, ref ShelfLifeUnit))
            {
                if (ShelfLifeUnit == 1)
                {
                    dt = dt.AddDays(ExipryDate);
                    return (dt.Year + " - " + dt.Month + " - " + dt.Day).ToString();
                }
                else if (ShelfLifeUnit == 2)
                {
                    dt = dt.AddMonths(ExipryDate);
                    return (dt.Year + " - " + dt.Month + " - " + dt.Day).ToString();
                }
                else
                {
                    dt = dt.AddYears(ExipryDate);
                    return (dt.Year  + " - " + dt.Month + " - " + dt.Day).ToString();
                }
            }
            else
                return null;

        }
        public static decimal GetLastPurchasePrice(string ProductName, string MeasuringUnit, string WareHouse)
        {
            return clsProductDataLayer.GetLastPurchasePrice(ProductName, MeasuringUnit, WareHouse);
        }

        public static decimal GetPriceOfProductByProductNameAndMeasuringUnitForSale(string ProductName,string MeasuringUnit,string WareHouse)
        {
            return clsProductDataLayer.GetPriceOfProductByProductNameAndMeasuringUnitForSale(ProductName, MeasuringUnit, WareHouse);
        }
        public static decimal GetMinimumPriceForProductForSale(string ProductName, string MeasuringUnit,string WareHouse)
        {
            return clsProductDataLayer.GetMinimumPriceForProductForSale(ProductName, MeasuringUnit,WareHouse);
        }

        public static decimal GetRemainingQuantity(string ProductName, string ToMeasuringUnit , string WareHouse , string MeasuringUnit1, decimal? AmountForMeasuringUnit1 ,string MeasuringUnit2, decimal? AmountForMeasuringUnit2, string MeasuringUnit3, decimal? AmountForMeasuringUnit3, string MeasuringUnit4, decimal? AmountForMeasuringUnit4)
        {
             return clsProductDataLayer.GetRemainingQuantity( ProductName,  ToMeasuringUnit,  WareHouse,  MeasuringUnit1,  AmountForMeasuringUnit1,  MeasuringUnit2,  AmountForMeasuringUnit2,  MeasuringUnit3,  AmountForMeasuringUnit3,  MeasuringUnit4,  AmountForMeasuringUnit4);
        }
        public static decimal GetDiffrenceBetwwenMeasuringUnit(string ProductName, string Warehouse, string FromMeasuringUnit, string ToMeasuringUnit, decimal Amount)
        {
            return clsProductDataLayer.GetDiffrenceBetwwenMeasuringUnit(GetProductIDByName(ProductName, Warehouse), FromMeasuringUnit, ToMeasuringUnit, Amount);
       }

        ////////////////////////   Handle   ////////////////////////////////
        public static decimal GetPriceOfProductByProductNameAndMeasuringUnitForPurchase(string ProductName, string MeasuringUnit)
        {
            return clsProductDataLayer.GetPriceOfProductByProductNameAndMeasuringUnitForPurchase(ProductName, MeasuringUnit);
        }


        public static DataTable GetAllMeasuringUnitForProductByProductNameAndWareHouse(string ProductName , string WareHouse)
        {
            return clsProductDataLayer.GetAllMeasuringUnitForProductByProductNameANDWareHouse( ProductName, WareHouse);
        }
        public static DataTable GetAllMeasuringUnitForProductByProductName(string ProductName)
        {
            return clsProductDataLayer.GetAllMeasuringUnitForProductByProductName(ProductName);
        }


        public static int GetProductIDByName(string ProductName, string WareHouse)
        {
            return clsProductDataLayer.GetProductIDByName(ProductName, WareHouse);
        }
        public static int GetAnyProductIDByProductNameOnly(string ProductName)
        {
            return clsProductDataLayer.GetAnyProductIDByProductNameOnly(ProductName);
        }
        public static decimal GetTaxValue()
        {
            return clsProductDataLayer.GetTaxValue();
        }
        public static DataTable GetAllInsufficientProducts()
        {
            return clsProductDataLayer.GetAllInsufficientProducts();
        }


        //
        public static DataTable GetAllProductStatistics()
        {
            return clsProductDataLayer.GetAllProductStatistics();
        }
        public static DataTable GetAllProductStatisticsInThisYear()
        {
            return clsProductDataLayer.GetAllProductStatisticsInThisYear();
        }
        //

        public static bool IsTheTwoProductsHaveTheSameUnitOfMeasurement(string ProductName , string ToWareHouse, string MeasuringUnit)
        {                                                                        
            return clsProductDataLayer.IsTheTwoProductsHaveTheSameUnitOfMeasurement(ProductName, ToWareHouse, MeasuringUnit);            
        }
        public static DataTable GetAllExpiredGoods()
        {
            return clsProductDataLayer.GetAllExpiredGoods();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewProduct())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateProduct();
            }
            return false;
        }

    }
}
