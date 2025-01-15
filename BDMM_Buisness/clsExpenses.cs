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
    public class clsExpense
    {

        public Int16 ExpenseID { get; set; }
        public string Name { get; set; }
        public string Section { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsExpense()
        {
            this.ExpenseID = 0;
            this.Name = "";
            this.Section = "";
            Mode = enMode.AddNew;
        }


        private clsExpense(Int16 ExpenseID, string Name,string Section)
        {
            this.ExpenseID = ExpenseID;
            this.Name = Name;
            this.Section = Section;
            Mode = enMode.UpDate;
        }

        private bool _AddNewExpense()
        {
            this.ExpenseID = clsExpenseDataLayer.AddNewExpense(this.Name,this.Section);
            return (this.ExpenseID != -1);
        }

        private bool _UpDateExpense()
        {
            return clsExpenseDataLayer.UpDateExpense(this.ExpenseID, this.Name, this.Section);
        }

        public static bool IsExpenseExsis(Int16 ID)
        {
            return clsExpenseDataLayer.IsExpenseExist(ID);
        }
        public static clsExpense Find(short ID)
        {
            string Name = "";
            string Section = "";
            if (clsExpenseDataLayer.FindByIDExpense(ID, ref Name, ref Section)
)
            {
                return new clsExpense(ID, Name, Section);
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteExpense(Int16 ID)
        {
            return clsExpenseDataLayer.DeleteExpense(ID);
        }
        public static DataTable GetAllExpense()
        {
            return clsExpenseDataLayer.AllExpense();
        }
        public static DataTable GetAllExpenseInThisYear()
        {
            return clsExpenseDataLayer.GetAllExpenseInThisYear();
        }
        public static DataTable GetAllHistoryExpenseByExpenseID(short ExpenseID)
        {
            return clsExpenseDataLayer.GetAllHistoryExpenseByExpenseID(ExpenseID);
        }

        public static DataTable GetAllHistoryExpenseByExpenseIDInThisYear(short ExpenseID)
        {
            return clsExpenseDataLayer.GetAllHistoryExpenseByExpenseIDInThisYear(ExpenseID);
        }

        public static bool IsExpenseExists(string ExpenseName , string SectionName)
        {
            return clsExpenseDataLayer.IsExpenseExists(ExpenseName, SectionName);
        }


        public static DataTable GetAllExpensesCustodyBySection(byte SectionID)
        {
            return clsExpenseDataLayer.GetAllExpensesCustodyBySection(SectionID);
        }
        public static DataTable GetAllExpensesCustodyBySectionInThisYear(byte SectionID)
        {
            return clsExpenseDataLayer.GetAllExpensesCustodyBySectionInThisYear(SectionID);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewExpense())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateExpense();
            }


            return false;
        }

    }
}
