using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsSupplierType
    {

        public short SuppliersTypeID { get; set; }
        public string Name { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsSupplierType()
        {
            this.SuppliersTypeID = 0;
            this.Name = "";
            Mode = enMode.AddNew;
        }


        private clsSupplierType(short SuppliersTypeID, string Name)
        {
            this.SuppliersTypeID = SuppliersTypeID;
            this.Name = Name;
            Mode = enMode.UpDate;
        }

        private bool _AddNewSupplierTyp()
        {
            this.SuppliersTypeID = (short)clsSupplierTypDataLayer.AddNewSupplierTyp(this.Name);
            return (this.SuppliersTypeID != -1);
        }

        private bool _UpDateSupplierTyp()
        {
            return clsSupplierTypDataLayer.UpDateSupplierTyp(this.SuppliersTypeID, this.Name);
        }

        public static bool IsSupplierTypExsis(short ID)
        {
            return clsSupplierTypDataLayer.IsSupplierTypExist(ID);
        }
        public static clsSupplierType Find(short ID)
        {
            string Name = "";
            if (clsSupplierTypDataLayer.FindByIDSupplierTyp(ID, ref Name)
)
            {
                return new clsSupplierType(ID, Name)
;
            }
            else
            {
                return null;
            }

        }

        public static bool DeleteSupplierType(short ID)
        {
            return clsSupplierTypDataLayer.DeleteSupplierTyp(ID);
        }
        public static DataTable GetAllSupplierType()
        {
            return clsSupplierTypDataLayer.AllSupplierType();
        }
        public static byte GetSupplierTypeIDByName(string SupplierTypeName)
        {
            return clsSupplierTypDataLayer.GetSupplierTypeIDByName(SupplierTypeName);
        }


        public static bool ISExistsSupplierTypByName(string Name)
        {
            return clsSupplierTypDataLayer.ISExistsSupplierTypByName(Name);
        }


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewSupplierTyp())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateSupplierTyp();
            }


            return false;
        }

    }
}
