using BDMM_DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_Buisness
{
    public class clsMainSettings
    {
        public static bool FindAllSettings(ref short DefaultSaleReturnDuration,
            ref short Tax,
            ref string CompanyName,
            ref string CompanyPhoneNumber,
            ref string Email,
            ref string MainTitle,
            ref string Fax,
            ref string CommercialRegistrationNumber,
            ref string TaxNumber,
            ref string LogoImagePath,
            ref string LogoTextPath,
            ref string backupPath,
            ref string language)        
        {
            return clsclsMainSettingsDataLayer.FindAllSettings(
            ref DefaultSaleReturnDuration,
            ref Tax,
            ref  CompanyName,
            ref  CompanyPhoneNumber,
            ref  Email,
            ref  MainTitle,
            ref  Fax,
            ref  CommercialRegistrationNumber,
            ref  TaxNumber,
            ref LogoImagePath,
            ref backupPath,
            ref LogoTextPath,
            ref language);
        }
        public static bool UpdateMainSettings(short DefaultSaleReturnDuration,
            short Tax,
            string CompanyName,
            string CompanyPhoneNumber,
            string Email,
            string MainTitle,
            string Fax,
            string CommercialRegistrationNumber,
            string TaxNumber,
            string LogoImagePath,
            string backupPath,
            string LogoTextPath,
            string language)
        {
            return clsclsMainSettingsDataLayer.UpdateMainSettings(
            DefaultSaleReturnDuration,
            Tax,
            CompanyName,
            CompanyPhoneNumber,
            Email,
            MainTitle,
            Fax,
            CommercialRegistrationNumber,
            TaxNumber,
            LogoImagePath,
            backupPath,
            LogoTextPath,
            language);
        }
         
        public static string GetValueInSetingByName(string ProcessDefinition)
        {
            return clsclsMainSettingsDataLayer.GetValueInSetingByName(ProcessDefinition);
        }
        public static string GetDefaultLanguage()
        {
            return clsclsMainSettingsDataLayer.GetDefaultLanguage();
        }


    }
}