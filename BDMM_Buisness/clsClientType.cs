using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsClientType
    {

        public short ClientTypeID { get; set; }
        public string Name { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsClientType()
        {
            this.ClientTypeID = 0;
            this.Name = "";
            Mode = enMode.AddNew;
        }

        private clsClientType(short ClientTypeID, string Name)
        {
            this.ClientTypeID = ClientTypeID;
            this.Name = Name;
            Mode = enMode.UpDate;
        }

        private bool _AddNewClientType()
        {
            this.ClientTypeID =(short) clsClientTypeDataLayer.AddNewClientType(this.Name);
            return (this.ClientTypeID != -1);
        }

        private bool _UpDateClientType()
        {
            return clsClientTypeDataLayer.UpDateClientType(this.ClientTypeID, this.Name);
        }

        public static bool IsClientTypeExsis(short ID)
        {
            return clsClientTypeDataLayer.IsClientTypeExist(ID);
        }
        public static clsClientType Find(short ID)
        {
            string Name = "";
            if (clsClientTypeDataLayer.FindByIDClientType(ID, ref Name))
            {
                return new clsClientType(ID, Name);
            }
            else
            {
                return null;
            }
        }

        public static short GetClientTypeIDByName(string ClientTypeName)
        {
            return clsClientTypeDataLayer.GetClientTypeIDByName(ClientTypeName);
        }
        public static bool DeleteClientType(short ID)
        {
            return clsClientTypeDataLayer.DeleteClientType(ID);
        }
        public static DataTable GetAllClientType()
        {
            return clsClientTypeDataLayer.AllClientType();
        }
        public static DataTable GetAllClientTypeByName(string StartWith)
        {
            return clsClientTypeDataLayer.AllClientTypeByName(StartWith);
        }

        public static bool ISClientTypeExistsByName(string Name)
        {
            return clsClientTypeDataLayer.ISExistsClientTypeByName(Name);
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewClientType())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.UpDate:
                    return _UpDateClientType();
            }
            return false;
        }

    }
}
