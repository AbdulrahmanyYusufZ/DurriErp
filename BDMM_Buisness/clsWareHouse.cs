using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsWareHouse
    {
        public Int16 WareHouseID { get; set; }
        public string Name { get; set; }
        public Int16 EmployeeID { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsEmployee EmployeeInfo;

        public clsWareHouse()
        {
            this.WareHouseID = 0;
            this.Name = "";
            this.EmployeeID = 0;
            this.PhoneNumber = "";
            this.Address = "";
            Mode = enMode.AddNew;
            EmployeeInfo = new clsEmployee();
        }


        private clsWareHouse(Int16 WareHouseID, string Name, Int16 EmployeeID, string PhoneNumber, string Address)
        {
            this.WareHouseID = WareHouseID;
            this.Name = Name;
            this.EmployeeID = EmployeeID;
            this.PhoneNumber = PhoneNumber;
            this.Address = Address;
            Mode = enMode.UpDate;
            EmployeeInfo =  clsEmployee.Find(EmployeeID);
        }

        private bool _AddNewWareHous()
        {
            this.WareHouseID = (Int16)clsWareHousDataLayer.AddNewWareHous(this.Name, this.EmployeeID, this.PhoneNumber, this.Address);
            return (this.WareHouseID != -1);
        }

        private bool _UpDateWareHous()
        {
            return clsWareHousDataLayer.UpDateWareHous(this.WareHouseID, this.Name, this.EmployeeID, this.PhoneNumber, this.Address);
        }

        public static bool IsWareHousExsis(Int16 ID)
        {
            return clsWareHousDataLayer.IsWareHousExist(ID);
        }
        public static clsWareHouse Find(Int16 ID)
        {
            string Name = "";
            Int16 EmployeeID = 0;
            string PhoneNumber = "";
            string Address = "";
            if (clsWareHousDataLayer.FindByIDWareHous(ID, ref Name, ref EmployeeID, ref PhoneNumber, ref Address)
)
            {
                return new clsWareHouse(ID, Name, EmployeeID, PhoneNumber, Address)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteWareHous(Int16 ID)
        {
            return clsWareHousDataLayer.DeleteWareHous(ID);
        }
        public static DataTable GetAllWareHouses()
        {
            return clsWareHousDataLayer.GetAllWareHouses();
        }
        public static DataTable GetAllWareHousesWithinventoryCost()
        {
            return clsWareHousDataLayer.GetAllWareHousesWithinventoryCost();
        }


        public static bool ISExistsWareHousByName(string Name)
        {
            return clsWareHousDataLayer.ISExistsWareHousByName(Name);
        }
        public static DataTable GetAllWareHousesNonExistentInProductByProductID(string ProductName)
        {
            return clsWareHousDataLayer.GetAllWareHousesNonExistentInProductByProductID(ProductName);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewWareHous())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateWareHous();
            }


            return false;
        }

    }
}
