using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsItem
    {

        public Int16 ItemID { get; set; }
        public string Name { get; set; }
        public byte SectionID { get; set; }
        public string Note { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsSection SectionInfo;


        public clsItem()
        {
            this.ItemID = 0;
            this.Name = "";
            this.SectionID = 0;
            this.Note = "";
            Mode = enMode.AddNew;
            SectionInfo = new clsSection();
        }


        private clsItem(Int16 ItemID, string Name, byte SectionID, string Note)
        {
            this.ItemID = ItemID;
            this.Name = Name;
            this.SectionID = SectionID;
            this.Note = Note;
            Mode = enMode.UpDate;
            SectionInfo =  clsSection.Find(SectionID);
        }

        private bool _AddNewItem()
        {
            this.ItemID = (short)clsItemDataLayer.AddNewItem(this.Name, this.SectionID, this.Note);
            return (this.ItemID != -1);
        }

        private bool _UpDateItem()
        {
            return clsItemDataLayer.UpDateItem(this.ItemID, this.Name, this.SectionID, this.Note);
        }

        public static bool IsItemExsis(Int16 ID)
        {
            return clsItemDataLayer.IsItemExist(ID);
        }
        public static clsItem Find(Int16 ID)
        {
            string Name = "";
            byte SectionID = 0;
            string Note = "";
            if (clsItemDataLayer.FindByIDItem(ID, ref Name, ref SectionID, ref Note))
            {
                return new clsItem(ID, Name, SectionID, Note);
            }
            else
            {
                return null;
            }
        }
        public static clsItem Find(string ItemName)
        {
            short ID = -1;
            byte SectionID = 0;
            string Note = "";
            if (clsItemDataLayer.FindByIDItem(ItemName, ref ID, ref SectionID, ref Note))
            {
                return new clsItem(ID, ItemName, SectionID, Note);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteItem(Int16 ID)
        {
            return clsItemDataLayer.DeleteItem(ID);
        }
        public static DataTable GetAllItem()
        {
            return clsItemDataLayer.AllItem();
        }
        public static DataTable GetAllItemNameBySections(string SectionName)
        {
            return clsItemDataLayer.GetAllItemNameBySections(SectionName);
        }

        public static bool ISExistsItemByName(string Name)
        {
            return clsItemDataLayer.ISExistsItemByName(Name);
        }
        public static DataTable GetAllItemsByPage(short PageNumber)
        {
            return clsItemDataLayer.AllItemByPage(PageNumber);
        }
        public static short GetItemIDByName(string Name)
        {
            return clsItemDataLayer.GetItemIDByName(Name);
        }

        public static DataTable GetAllItemsStatistics()
        {
            return clsItemDataLayer.GetAllItemsStatistics();
        }
        public static DataTable GetAllItemsStatisticsInThisYear()
        {
            return clsItemDataLayer.GetAllItemsStatisticsInThisYear();
        }



        public static DataTable GetAllItemSales(short ItemID)
        {
            return clsItemDataLayer.GetAllItemSales(ItemID);
        }
        public static DataTable GetAllItemSalesInThisYear(short ItemID)
        {
            return clsItemDataLayer.GetAllItemSalesInThisYear(ItemID);
        }

        public static DataTable GetAllItemOrders(short ItemID)
        {
            return clsItemDataLayer.GetAllItemOrders(ItemID);
        }
        public static DataTable GetAllItemOrdersInThisYear(short ItemID)
        {
            return clsItemDataLayer.GetAllItemOrdersInThisYear(ItemID);
        }
        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewItem())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateItem();
            }
            return false;
        }

    }
}
