using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsGoodsTransferBetweenWareHouse
    {

        public int GoodsTransferID { get; set; }
        public DateTime TransferDate { get; set; }
        public Int16 SourceWarehouseID { get; set; }

        public string SourceWarehouseName { get; set; }

        public string ToWarehouseName { get; set; }
        public Int16 ToWarehouseID { get; set; }
        public Int16 UserID { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public short CountOfInvoiceRows { get; set; }

        public string InvoiceString { get; set; }

        public string SourceOfTheGoodsString { get; set; }

        public short? RowsCountOfSourceOfTheGoods { get; set; }



        public clsGoodsTransferBetweenWareHouse()
        {
            this.GoodsTransferID = 0;
            this.TransferDate = DateTime.MinValue; ;
            this.SourceWarehouseID = 0;
            this.ToWarehouseID = 0;
            this.UserID = 0;
            Mode = enMode.AddNew;
        }


        private clsGoodsTransferBetweenWareHouse(int GoodsTransferID, DateTime TransferDate, Int16 SourceWarehouseID, Int16 ToWarehouseID, Int16 UserID)
        {
            this.GoodsTransferID = GoodsTransferID;
            this.TransferDate = TransferDate;
            this.SourceWarehouseID = SourceWarehouseID;
            this.ToWarehouseID = ToWarehouseID;
            this.UserID = UserID;
            Mode = enMode.UpDate;
        }

        private bool _AddNewGoodsTransferBetweenWareHouse()
        {
            this.GoodsTransferID = clsGoodsTransferBetweenWareHouseDataLayer.AddNewGoodsTransferBetweenWareHouse
                (this.InvoiceString, this.SourceOfTheGoodsString, this.CountOfInvoiceRows, this.RowsCountOfSourceOfTheGoods, this.SourceWarehouseName, this.ToWarehouseName, this.UserID);
            return (this.GoodsTransferID != -1);
        }

        private bool _UpDateGoodsTransferBetweenWareHouse()
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.UpDateGoodsTransferBetweenWareHouse(this.GoodsTransferID, this.TransferDate, this.SourceWarehouseID, this.ToWarehouseID, this.UserID);
        }

        public static bool IsGoodsTransferBetweenWareHouseExsis(int ID)
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.IsGoodsTransferBetweenWareHouseExist(ID);
        }
        public static clsGoodsTransferBetweenWareHouse Find(int ID)
        {
            DateTime TransferDate = DateTime.MinValue; ;
            Int16 SourceWarehouseID = 0;
            Int16 ToWarehouseID = 0;
            Int16 UserID = 0;
            if (clsGoodsTransferBetweenWareHouseDataLayer.FindByIDGoodsTransferBetweenWareHouse(ID, ref TransferDate, ref SourceWarehouseID, ref ToWarehouseID, ref UserID)
)
            {
                return new clsGoodsTransferBetweenWareHouse(ID, TransferDate, SourceWarehouseID, ToWarehouseID, UserID)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteGoodsTransferBetweenWareHouse(int ID)
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.DeleteGoodsTransferBetweenWareHouse(ID);
        }
        public static DataTable GetAllGoodsTransferBetweenWareHouse()
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.AllGoodsTransferBetweenWareHouse();
        }

        public static DataTable GetAllHistoryGoodsTransferBetweenWareHousesByPage(short PageNumber)
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.GetAllHistoryGoodsTransferBetweenWareHousesByPage(PageNumber);
        }
        public static DataTable GetAllHistoryGoodsTransferBetweenWareHouses()
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.GetAllHistoryGoodsTransferBetweenWareHouses();
        }
        public static DataTable GetAllInvoiceTransferBetweenWareHousesByTransferID(int TransferID)
        {
            return clsGoodsTransferBetweenWareHouseDataLayer.GetAllInvoiceTransferBetweenWareHousesByTransferID(TransferID);
        }



        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewGoodsTransferBetweenWareHouse())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateGoodsTransferBetweenWareHouse();
            }


            return false;
        }

    }
}
