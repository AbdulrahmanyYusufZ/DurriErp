using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsClient
    {

        public int ClientID { get; set; }
        private int PersonID { get; set; }
        public Decimal Limit { get; set; }
        public Decimal DeservedAmount { get; set; }
        public short ClientTypeID { get; set; }
        public string Note { get; set; }
        public Boolean IsActive { get; set; }
        public string ClientClassification { get; set; }

        public Decimal OutstandingDebtsAddNew { get; set; }
        
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;

        public clsPerson PersonInfo;
        public clsClientType ClientTypeInfo;


        public clsClient()
        {
            this.ClientID = 0;
            this.PersonID = 0;
            this.Limit = -1; ;
            this.DeservedAmount = -1; ;
            this.ClientTypeID = 0;
            this.Note = "";
            this.IsActive = false;
            this.ClientClassification = "";
            this.PersonInfo = new clsPerson();
            this.ClientTypeInfo = new clsClientType(); this.OutstandingDebtsAddNew = 0;
            Mode = enMode.AddNew;
        }


        private clsClient(int ClientID, int PersonID, Decimal Limit, Decimal DeservedAmount, short ClientTypeID, string Note, Boolean IsActive, string ClientClassification )
        {
            this.ClientID = ClientID;
            this.PersonID = PersonID;
            this.Limit = Limit;
            this.DeservedAmount = DeservedAmount;
            this.ClientTypeID = ClientTypeID;
            this.Note = Note;
            this.IsActive = IsActive;
            this.ClientClassification = ClientClassification;
            this.PersonInfo =  clsPerson.Find(PersonID);
            this.ClientTypeInfo =  clsClientType.Find(ClientTypeID);
            Mode = enMode.UpDate;
        }

        private bool _AddNewClient()
        {
            this.ClientID = clsClientDataLayer.AddNewClient(this.PersonInfo.Name, this.PersonInfo.PhoneNumber, this.PersonInfo.Address , this.Limit,
                this.ClientTypeID, this.Note,this.ClientClassification , this.OutstandingDebtsAddNew);
            return (this.ClientID != -1);
        }

        private bool _UpDateClient()
        {
            return clsClientDataLayer.UpdateClient(this.ClientID, this.PersonInfo.PersonID, this.PersonInfo.Name, this.PersonInfo.PhoneNumber, 
                this.PersonInfo.Address,this.ClientTypeID, this.Limit, this.Note, this.ClientClassification);
        }

        public static bool IsClientExsis(int ID)
        {
            return clsClientDataLayer.IsClientExist(ID);
        }

        public static bool IsClientExistsByName(string Name)
        {
            return clsClientDataLayer.IsClientExistsByName(Name);
        }

        public static clsClient Find(int ClientID)
        {
            int PersonID = 0;
            Decimal Limit = -1; ;
            Decimal DeservedAmount = -1; ;
            short ClientTypeID = 0;
            string Note = ""; 
            string ClientClassification = "";
            Boolean IsActive = false;
            if (clsClientDataLayer.FindByIDClient(ClientID, ref PersonID, ref Limit, ref DeservedAmount, ref ClientTypeID, ref Note, ref IsActive,ref ClientClassification))
            {
                return new clsClient(ClientID, PersonID, Limit, DeservedAmount, ClientTypeID, Note, IsActive, ClientClassification);
            }
            else
            {
                return null;
            }
        }

        public static bool DeleteClient(int ID)
        {
            return clsClientDataLayer.DeleteClient(ID);
        }
        public static DataTable GetAllClient()
        {
            return clsClientDataLayer.AllClient();
        }
        public static DataTable GetAllClientByPage(short PageNumber)
        {
            return clsClientDataLayer.AllClientByPage(PageNumber);
        }

        public static DataTable GetAllDeletedClient()
        {
            return clsClientDataLayer.AllDeletedClients();
        }
        public static DataTable GetAllDeletedClientByPage(short PageNumber)
        {
            return clsClientDataLayer.GetAllDeletedClientByPage(PageNumber);
        }
        public static bool RecoverClientByID(int ProductID)
        {
            return clsClientDataLayer.RecoverClientByID(ProductID);
        }
        public static DataTable GetAllClientBNameAndIDOnly()
        {
            return clsClientDataLayer.GetAllClientBNameAndIDOnly();
        }
        public static bool IsClientaTax(string ClientName)
        {
            return clsClientDataLayer.IsClientaTax(ClientName);
        }
        public static int GetClientIDByName(string ClientName)
        {
            return clsClientDataLayer.GetClientIDByName(ClientName);
        }
        public static decimal GetDeservedAmountForClientByID(int ClientID)
        {
            return clsClientDataLayer.GetDeservedAmountForClientByID(ClientID);
        }
        
        public static DataTable SP_GetAllClientAccountStatement(int ClientID)
        {
           return  clsClientDataLayer.SP_GetAllClientAccountStatement(ClientID);


        }
        public static DataTable GetAllClientAccountStatementByDate(int ClientID,DateTime startDate, DateTime EndDate)
        {
            return clsClientDataLayer.GetAllClientAccountStatementByDate(ClientID, startDate, EndDate);
        }
        


        public bool Save()
        {

            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewClient())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDateClient();
            }


            return false;
        }

    }
}