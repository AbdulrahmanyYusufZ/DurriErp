using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class TransportationExpenses
    {

        public int TransportationExpensesID { get; set; }
        public int OrderID { get; set; }
        public Int16 CarID { get; set; }
        public Decimal Price { get; set; }
        public DateTime DeliveryDate { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public TransportationExpenses()
        {
            this.TransportationExpensesID = 0;
            this.OrderID = 0;
            this.CarID = 0;
            this.Price = 0;
            this.DeliveryDate = DateTime.MinValue; ;
            Mode = enMode.AddNew;
        }


        private TransportationExpenses(int TransportationExpensesID, int OrderID, Int16 CarID, Decimal Price, DateTime DeliveryDate)
        {
            this.TransportationExpensesID = TransportationExpensesID;
            this.OrderID = OrderID;
            this.CarID = CarID;
            this.Price = Price;
            this.DeliveryDate = DeliveryDate;
            Mode = enMode.UpDate;
        }





        private bool _AddNewTransportationsExpense()
        {
            this.TransportationExpensesID = clsTransportationExpenseDataLayer.AddNewTransportationsExpense(this.OrderID, this.CarID, this.Price, this.DeliveryDate);
            return (this.TransportationExpensesID != -1);
        }

        private bool _UpDateTransportationsExpense()
        {
            return clsTransportationExpenseDataLayer.UpDateTransportationsExpense(this.TransportationExpensesID, this.OrderID, this.CarID, this.Price, this.DeliveryDate);
        }

        public static bool IsTransportationsExpenseExsis(int ID)
        {
            return clsTransportationExpenseDataLayer.IsTransportationsExpenseExist(ID);
        }
        public static TransportationExpenses Find(int ID)
        {
            int OrderID = 0;
            Int16 CarID = 0;
            Decimal Price = 0;
            DateTime DeliveryDate = DateTime.MinValue; ;
            if (clsTransportationExpenseDataLayer.FindByIDTransportationsExpense(ID, ref OrderID, ref CarID, ref Price, ref DeliveryDate))
            {
                return new TransportationExpenses(ID, OrderID, CarID, Price, DeliveryDate)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteTransportationsExpense(int ID)
        {
            return clsTransportationExpenseDataLayer.DeleteTransportationsExpense(ID);
        }
        public static DataTable GetAllTransportationsExpense()
        {
            return clsTransportationExpenseDataLayer.AllTransportationsExpense();
        }
       


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTransportationsExpense())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateTransportationsExpense();
            }


            return false;
        }

    }
}
