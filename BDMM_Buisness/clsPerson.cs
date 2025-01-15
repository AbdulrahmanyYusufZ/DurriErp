using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsPerson
    {

        public int PersonID { get; set; }
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime DateAdded { get; set; }
        public string Address { get; set; }
        enum enMode { AddNew = 0, UpDate = 1 };
        enMode Mode = enMode.AddNew;



        public clsPerson()
        {
            this.PersonID = 0;
            this.Name = "";
            this.PhoneNumber = "";
            this.DateAdded = DateTime.MinValue; ;
            this.Address = "";
            Mode = enMode.AddNew;
        }


        private clsPerson(int PersonID, string Name, string PhoneNumber, DateTime DateAdded, string Address)
        {
            this.PersonID = PersonID;
            this.Name = Name;
            this.PhoneNumber = PhoneNumber;
            this.DateAdded = DateAdded;
            this.Address = Address;
            Mode = enMode.UpDate;
        }

        private bool _AddNewPerson()
        {


            this.PersonID = clsPersonDataLayer.AddNewPerson(this.Name, this.PhoneNumber, this.DateAdded, this.Address);
            return (this.PersonID != -1);
        }

        private bool _UpDatePerson()
        {
            return clsPersonDataLayer.UpDatePerson(this.PersonID, this.Name, this.PhoneNumber, this.DateAdded, this.Address);
        }

        public static bool IsPersonExsis(int ID)
        {
            return clsPersonDataLayer.IsPersonExist(ID);
        }
        public static bool IsPhoneNumberExists(string PhoneNumber)
        {
            return clsPersonDataLayer.IsPhoneNumberExists(PhoneNumber);
        }
        
        public static bool IsPersonExistsByName(string Name)
        {
            return clsPersonDataLayer.IsPersonExistsByName(Name);
        }
        public static bool IsPersonExistsByPhone(string Phone)
        {
            return clsPersonDataLayer.IsPersonExistsByPhone(Phone);
        }

        public static clsPerson Find(int ID)
        {
            string Name = "";
            string PhoneNumber = "";
            DateTime DateAdded = DateTime.MinValue; 
            string Address = "";
            if (clsPersonDataLayer.FindByIDPerson(ID, ref Name, ref PhoneNumber, ref DateAdded, ref Address))
            {
                return new clsPerson(ID, Name, PhoneNumber, DateAdded, Address);
            }
            else
            {
                return null;
            }

        }
        public static string GetNumberByName(string Name)
        {
            string PhoneNumber = "";
         
            if (clsPersonDataLayer.GetNumberByName( Name, ref PhoneNumber))
            {
                return PhoneNumber;
            }
            else
            {
                return null;
            }

        }
        public static string GetAddressByName(string Name)
        {
            string Address = "";

            if (clsPersonDataLayer.GetAddressByName(Name, ref Address))
            {
                return Address;
            }
            else
            {
                return null;
            }

        }

        public static bool DeletePerson(int ID)
        {
            return clsPersonDataLayer.DeletePerson(ID);
        }
        public static DataTable GetAllPerson()
        {
            return clsPersonDataLayer.AllPerson();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPerson())
                    {
                        Mode = enMode.UpDate;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.UpDate:
                    return _UpDatePerson();
            }
            return false;
        }
    
    }
}