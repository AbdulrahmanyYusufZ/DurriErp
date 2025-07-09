using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BDMM_DataAccess;
using static BDMM_DataAccess.clsTrialManagerDataAccess;

namespace BDMM_Buisness
{
   public class clsTrialManager
    { 
        public static bool IsTodayValid(ref string Message)
        {
            return clsTrialManagerDataAccess.IsTodayValid(ref Message);
        }
        public static string GetMacAddress()
        {
            return clsTrialManagerDataAccess.GetMacAddress();
        }
        public static bool AddNewActivation(string MacAddress, string ActivationCode)
        {
            sbyte BankID = (sbyte)clsTrialManagerDataAccess.AddNewActivation(MacAddress, ActivationCode);
            return (BankID != -1);
        }
        public static string GetActivationCode()
        {
          return clsTrialManagerDataAccess.GetActivationCode();
        }

      
    }
}
