using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BDMM_DataAccess
{

    public class clsClientTypeDataLayer
    {
        public static int AddNewClientType(string Name)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                using (SqlCommand Command = new SqlCommand("SP_AddNewClientType", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewClientTypeID", SqlDbType.Int);
                    newClientIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newClientIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }

        public static bool UpDateClientType(short ClientTypeID, string Name)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateClientType", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@ClientTypeID", ClientTypeID);

                    command.Parameters.AddWithValue("@Name", Name);


                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();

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

        public static bool DeleteClientType(short ClientTypeID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteClientType", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClientTypeID", ClientTypeID);

                    SqlParameter returnParameter = command.Parameters.Add("@ReturnVal", SqlDbType.Int);
                    returnParameter.Direction = ParameterDirection.ReturnValue;

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        isDeleted = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return isDeleted;
        }

        public static bool FindByIDClientType(short ClientTypeID, ref string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByClientTypeID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientTypeID", ClientTypeID);
                    try
                    {
                        Connection.Open();

                        SqlParameter NoteParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 100);
                        NoteParam.Direction = ParameterDirection.Output;



                        Command.ExecuteNonQuery();


                        Name = NoteParam.Value != DBNull.Value ? NoteParam.Value.ToString() : null;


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

        public static bool IsClientTypeExist(short ClientTypeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsClientTypeExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@ClientTypeID", ClientTypeID);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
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

        public static DataTable AllClientType()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientTypes", Connection))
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

        public static DataTable AllClientTypeByName(string StartsWith)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientTypesByName", Connection))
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

        public static bool ISExistsClientTypeByName(string Name)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsClientTypeExistsByName", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@Name", Name);

                    // Output parameter
                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(returnParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();


                        int returnVal = Convert.ToInt32(returnParameter.Value);

                        return returnVal == 1;
                    }
                    catch (Exception ex)
                    { 
                        return false;
                    }
                }
            }
        }




        public static short GetClientTypeIDByName(string ClientType)
        {

            short positionID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetClientTypeIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientTypeName", ClientType);

                    SqlParameter positionIDParam = new SqlParameter("@ClientTypeID", SqlDbType.SmallInt);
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