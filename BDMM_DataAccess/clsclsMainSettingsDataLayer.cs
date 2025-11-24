using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace BDMM_DataAccess
{
    public class clsclsMainSettingsDataLayer
    {
        public static bool FindAllSettings(
            ref short DefaultSaleReturnDuration,
            ref short Tax,
            ref string CompanyName,
            ref string CompanyPhoneNumber,
            ref string Email,
            ref string MainTitle,
            ref string Fax,
            ref string CommercialRegistrationNumber,
            ref string TaxNumber,
            ref string LogoImagePath,
            ref string backupPath,
            ref string LogoTextPath,
            ref string language)
        {
            bool isFound = false;

 

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindMainSettings", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    // Define output parameters
                    Command.Parameters.Add(new SqlParameter("@DefaultSaleReturnDuration", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@Tax", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@CompanyName", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@CompanyPhoneNumber", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@Email", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@MainTitle", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@Fax", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@CommercialRegistrationNumber", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@TaxNumber", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@LogoImagePath", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@backupPath", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@LogoTextPath", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    Command.Parameters.Add(new SqlParameter("@language", SqlDbType.NVarChar, 150)
                    {
                        Direction = ParameterDirection.Output
                    });
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        // Retrieve output parameters
                        DefaultSaleReturnDuration = Convert.ToInt16(Command.Parameters["@DefaultSaleReturnDuration"].Value);
                        Tax = Convert.ToInt16(Command.Parameters["@Tax"].Value);
                        CompanyName = Command.Parameters["@CompanyName"].Value.ToString();
                        CompanyPhoneNumber = Command.Parameters["@CompanyPhoneNumber"].Value.ToString();
                        Email = Command.Parameters["@Email"].Value.ToString();
                        MainTitle = Command.Parameters["@MainTitle"].Value.ToString();
                        Fax = Command.Parameters["@Fax"].Value.ToString();
                        CommercialRegistrationNumber = Command.Parameters["@CommercialRegistrationNumber"].Value.ToString();
                        TaxNumber = Command.Parameters["@TaxNumber"].Value.ToString();
                        LogoImagePath = Command.Parameters["@LogoImagePath"].Value.ToString();
                        backupPath = Command.Parameters["@backupPath"].Value.ToString();
                        LogoTextPath = Command.Parameters["@LogoTextPath"].Value.ToString();
                        language = Command.Parameters["@language"].Value.ToString();
                        isFound = true;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return isFound;
        }

        public static bool UpdateMainSettings(
             short DefaultSaleReturnDuration,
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

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateMainSettings", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DefaultSaleReturnDuration", DefaultSaleReturnDuration);
                    Command.Parameters.AddWithValue("@Tax", Tax);

                    if (string.IsNullOrEmpty(CompanyName))
                        Command.Parameters.AddWithValue("@CompanyName", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@CompanyName", CompanyName);

                    if (string.IsNullOrEmpty(CompanyPhoneNumber))
                        Command.Parameters.AddWithValue("@CompanyPhoneNumber", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@CompanyPhoneNumber", CompanyPhoneNumber);

                    if (string.IsNullOrEmpty(Email))
                        Command.Parameters.AddWithValue("@Email", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Email", Email);

                    if (string.IsNullOrEmpty(MainTitle))
                        Command.Parameters.AddWithValue("@MainTitle", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@MainTitle", MainTitle);

                    if (string.IsNullOrEmpty(Fax))
                        Command.Parameters.AddWithValue("@Fax", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Fax", Fax);

                    if (string.IsNullOrEmpty(CommercialRegistrationNumber))
                        Command.Parameters.AddWithValue("@CommercialRegistrationNumber", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@CommercialRegistrationNumber", Fax);


                    if (string.IsNullOrEmpty(TaxNumber))
                        Command.Parameters.AddWithValue("@TaxNumber", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@TaxNumber", TaxNumber);


                    if (string.IsNullOrEmpty(LogoImagePath))
                        Command.Parameters.AddWithValue("@LogoImagePath", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@LogoImagePath", LogoImagePath);
                    


                    if (string.IsNullOrEmpty(backupPath))
                        Command.Parameters.AddWithValue("@backupPath", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@backupPath", backupPath);

                    if (string.IsNullOrEmpty(LogoTextPath))
                        Command.Parameters.AddWithValue("@LogoTextPath", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@LogoTextPath", LogoTextPath);

                    Command.Parameters.AddWithValue("@language", language);

                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                            return true;
                        else
                            return false;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
        }




        public static string GetValueInSetingByName(string ProcessDefinition)
        {
            string UserName = "";

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetValueInSetingByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProcessDefinition", ProcessDefinition);
 
                    SqlParameter bankNameParam = new SqlParameter("@Value", SqlDbType.NVarChar, 150);
                    bankNameParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(bankNameParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        UserName = bankNameParam.Value.ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return UserName;
        }
        public static string GetDefaultLanguage()
        {
            string UserName = "";

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDefaultLanguage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure; 

                    SqlParameter bankNameParam = new SqlParameter("@Value", SqlDbType.NVarChar, 150);
                    bankNameParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(bankNameParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        UserName = bankNameParam.Value.ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return UserName;
        }



    }

}
