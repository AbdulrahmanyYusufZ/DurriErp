using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsSection
    {

        public byte SectionID { get; set; }
        public string Name { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsSection()
        {
            this.SectionID = 0;
            this.Name = "";
            Mode = enMode.AddNew;
        }


        private clsSection(byte SectionID, string Name)
        {
            this.SectionID = SectionID;
            this.Name = Name;
            Mode = enMode.UpDate;
        }

        private bool _AddNewSection()
        {
            this.SectionID = (byte)clsSectionDataLayer.AddNewSection(this.Name);
            return (this.SectionID != 0);
        }

        private bool _UpDateSection()
        {
            return clsSectionDataLayer.UpDateSection(this.SectionID, this.Name);
        }

        public static bool IsSectionExsis(byte ID)
        {
            return clsSectionDataLayer.IsSectionExist(ID);
        }
        public static clsSection Find(byte ID)
        {
            string Name = "";
            if (clsSectionDataLayer.FindByIDSection(ID, ref Name)
)
            {
                return new clsSection(ID, Name)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteSection(byte ID)
        {
            return clsSectionDataLayer.DeleteSection(ID);
        }
        public static DataTable GetAllSection()
        {
            return clsSectionDataLayer.AllSection();
        }
        public static DataTable GetAllSectionWithStatistics()
        {
            return clsSectionDataLayer.GetAllSectionWithStatistics();
        }
        public static DataTable GetAllSectionWithStatisticsInThisYear()
        {
            return clsSectionDataLayer.GetAllSectionWithStatisticsInThisYear();
        }
        


        public static bool IsSectionExistsByName(string Name)
        {
            return clsSectionDataLayer.IsSectionExistsByName(Name);
        }
        public static byte GetSectionIDByName(string Name)
        {
            return (byte)clsSectionDataLayer.GetSectionIDByName(Name);
        }
        public static decimal GetAmountExpensesForAllDepartments(bool InThisyear)
        {
            return clsSectionDataLayer.GetAmountExpensesForAllDepartments(InThisyear);
        }


        public static DataTable GetAllSectionSales(byte SectionID)
        {
            return clsSectionDataLayer.GetAllSectionSales(SectionID);
        }
        public static DataTable GetAllSectionSalesInThisYear(byte SectionID)
        {
            return clsSectionDataLayer.GetAllSectionSalesInthisYear(SectionID);
        }

        public static DataTable GetAllSectionOrders(byte SectionID)
        {
            return clsSectionDataLayer.GetAllSectionOrders(SectionID);
        }
        public static DataTable GetAllSectionOrdersInThisYear(byte SectionID)
        {
            return clsSectionDataLayer.GetAllSectionOrdersInThisYear(SectionID);
        }
        // public static void FindComprehensiveFinancialStatistics(string )


        public static bool FindComprehensiveFinancialStatistics(short year,
     byte? month,
     ref string totalRevenues,
     ref string totalExpenses,
     ref string netProfit,
     ref string profitRatio,
     ref string purchasingCosts,
     ref string totalDiscounts,
     ref string totalDamagedCost,
     ref string inventoryCost,
     ref string totalTaxes,
     ref string salariesOfEmployees,
     ref string TransportationRevenuesForSales,
     ref string TransportationRevenuesForOrders,
     ref string CostOfSales)
        { 
            bool isSuccessful = clsSectionDataLayer.FindComprehensiveFinancialStatistics(
               month, year,
                ref totalRevenues,
                ref totalExpenses,
                ref netProfit,
                ref profitRatio,
                ref purchasingCosts,
                ref totalDiscounts,
                ref totalDamagedCost,
                ref inventoryCost,
                ref totalTaxes,
                ref salariesOfEmployees,
                ref TransportationRevenuesForSales,
                ref TransportationRevenuesForOrders,
                ref CostOfSales
            );
            return isSuccessful;

        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSection())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateSection();
            }


            return false;
        }

    }
}
