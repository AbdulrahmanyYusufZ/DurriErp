using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;

namespace BDMM_DataAccess
{
    public class clsTreasuryDataLayer
    {
        public static int AddNewTreasury(string Name, decimal Balance)
        {
            int ID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewTreasury", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@Balance", Balance);

                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewTreasuryID", SqlDbType.Int);
                    newClientIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newClientIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                        ID = 0;
                    }
                }
            }

            return ID;
        }


        public static bool UpDateTreasury(short TreasuryID, string Name)
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateTreasurys", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID);
                    Command.Parameters.AddWithValue("@Name", Name);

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

        public static bool DeleteTreasury(short TreasuryID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteTreasury", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@TreasuryID", (object)TreasuryID ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.TinyInt)
                    {
                        Direction = ParameterDirection.ReturnValue
                    };

                    Command.Parameters.Add(returnParameter);
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isFound = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }
            }



            return isFound;
        }

        public static bool FindByIDTreasury(short TreasuryID, ref string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByTreasuryID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID);

                    SqlParameter NameParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 150);
                    NameParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        Name = NameParam.Value != DBNull.Value ? NameParam.Value.ToString() : null;


                        isFound = true;
                    }
                    catch (Exception ex)
                    {
                        isFound = false;
                    }
                }
            }
            return isFound;
        }

        public static bool IsTreasuryExist(short TreasuryID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsTreasuryExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@TreasuryID", (object)TreasuryID ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.TinyInt)
                    {
                        Direction = ParameterDirection.ReturnValue
                    };

                    Command.Parameters.Add(returnParameter);
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isFound = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }
            }



            return isFound;
        }

        public static DataTable AllTreasury()
        {


            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllTreasurys", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    try
                    {
                        Connection.Open();

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            adapter.Fill(dataTable);
                        }
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return dataTable;
        }
        public static decimal GetBalanceInTreasuryByID(short TreasuryID)
        {

            decimal Balance = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBalanceInTreasuryByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@TreasuryID", TreasuryID);

                    SqlParameter positionIDParam = new SqlParameter("@Balance", SqlDbType.Decimal);
                    positionIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(positionIDParam);
                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        Balance = (decimal)positionIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return Balance;
        }
       
        public static short GetTreasuryIDByName(string Name)
        {
            short positionID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTreasuryIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", Name);

                    SqlParameter positionIDParam = new SqlParameter("@TreasuryID", SqlDbType.SmallInt);
                    positionIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(positionIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        positionID = (short)positionIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return positionID;
        }

    }
}
