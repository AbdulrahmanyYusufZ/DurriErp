using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsTreasury
    {

        public short TreasuryID { get; set; }
        public string Name { get; set; }
        public Decimal Balance { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;




        public clsTreasury()
        {
            this.TreasuryID = 0;
            this.Name = "";
            this.Balance = 0;
            Mode = enMode.AddNew;
        }


        private clsTreasury(short TreasuryID, string Name, Decimal Balance)
        {
            this.TreasuryID = TreasuryID;
            this.Name = Name;
            this.Balance = Balance;
            Mode = enMode.UpDate;
        }

        private bool _AddNewTreasury()
        {
            this.TreasuryID = (byte)clsTreasuryDataLayer.AddNewTreasury(this.Name, this.Balance);
            return (this.TreasuryID != 0);
        }

        private bool _UpDateTreasury()
        {
            return clsTreasuryDataLayer.UpDateTreasury(this.TreasuryID, this.Name);
        }

        public static bool IsTreasuryExsis(short ID)
        {
            return clsTreasuryDataLayer.IsTreasuryExist(ID);
        }
        public static clsTreasury Find(short ID)
        {
            string Name = "";
            if (clsTreasuryDataLayer.FindByIDTreasury(ID, ref Name))
            {
                return new clsTreasury(ID, Name, 0);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteTreasury(short ID)
        {
            return clsTreasuryDataLayer.DeleteTreasury(ID);
        }
        public static DataTable GetAllTreasury()
        {
            return clsTreasuryDataLayer.AllTreasury();
        }
        public static decimal GetBalanceInTreasuryByID(short TreasuryID)
        {
            return clsTreasuryDataLayer.GetBalanceInTreasuryByID(TreasuryID);
        }
        public static short GetTreasuryIDByName(string Name)
        {
            return clsTreasuryDataLayer.GetTreasuryIDByName(Name);
        }

        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewTreasury())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateTreasury();
            }
            return false;
        }

    }
}
