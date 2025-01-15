using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsCar
    {

        public Int16 CarID { get; set; }
        public Int16 EmployeeID { get; set; }
        public string Brand { get; set; }
        public string ReleaseDate { get; set; }
        public string Note { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsEmployee EmployeeInfo;



        public clsCar()
        {
            this.CarID = 0;
            this.EmployeeID = 0;
            this.Brand = "";
            this.ReleaseDate = "";
            this.Note = "";
            EmployeeInfo = new clsEmployee();
            Mode = enMode.AddNew;

        }


        private clsCar(Int16 CarID, Int16 EmployeeID, string Brand, string ReleaseDate, string Note)
        {
            this.CarID = CarID;
            this.EmployeeID = EmployeeID;
            this.Brand = Brand;
            this.ReleaseDate = ReleaseDate;
            this.Note = Note; 
            EmployeeInfo =  clsEmployee.Find(EmployeeID);
            Mode = enMode.UpDate;
        }

        private bool _AddNewCar()
        {
            this.CarID = clsCarDataLayer.AddNewCar(this.EmployeeID, this.Brand, this.ReleaseDate, this.Note);
            return (this.CarID != -1);
        }

        private bool _UpDateCar()
        {
            return clsCarDataLayer.UpdateCar(this.CarID, this.EmployeeID, this.Brand, this.ReleaseDate, this.Note);
        }

       
        public static clsCar Find(Int16 ID)
        {
            Int16 EmployeeID = 0;
            string Brand = "";
            string ReleaseDate = "";
            string Note = "";
            if (clsCarDataLayer.FindByIDCar(ID, ref EmployeeID, ref Brand, ref ReleaseDate, ref Note)
)
            {
                return new clsCar(ID, EmployeeID, Brand, ReleaseDate, Note)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteCar(Int16 ID)
        {
            return clsCarDataLayer.DeleteCar(ID);
        }
        public static DataTable GetAllCars()
        {
            return clsCarDataLayer.AllCars();
        }
        public static DataTable GetAllTransportAdjustments()
        {
            return clsCarDataLayer.AllTransportAdjustments();
        }
        
        public static DataTable GetAllPreviousTransportationsForOrder()
        {
            return clsCarDataLayer.GetAllPreviousTransportationsForOrder();
        }

        public static DataTable GetAllPreviousTransportationsForOrderByPage(short PageNumber)
        {
            return clsCarDataLayer.GetAllPreviousTransportationsForOrderByPage(PageNumber);
        }
        public static DataTable GetAllPreviousTransportationsForSales()
        {
            return clsCarDataLayer.GetAllPreviousTransportationsForSales();
        }

        public static DataTable GetAllPreviousTransportationsForSalesByPage(short PageNumber)
        {
            return clsCarDataLayer.GetAllPreviousTransportationsForSalesByPage(PageNumber);
        }



        public static decimal GetTotalTransportationsExpensesForOrders(short SupplierID)
        {
            return clsCarDataLayer.GetTotalTransportationsExpensesForOrders(SupplierID);
        }
        public static decimal GetTotalTransportationsExpensesForOrdersInThisYear(short SupplierID)
        {
            return clsCarDataLayer.GetTotalTransportationsExpensesForOrdersInThisYear(SupplierID);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewCar())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateCar();
            }


            return false;
        }

    }
}
