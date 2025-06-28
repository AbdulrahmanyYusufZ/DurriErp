using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;
using System.Runtime.InteropServices.ComTypes;

namespace BDMM_DataAccess
{

    public class clsClientDataLayer
    {
        public static int AddNewClient(string Name, string Phone, string Address, decimal Limit, short ClientTypeID, string Note,string ClientClassification,Decimal OutstandingDebtsAddNew)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewClient", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@PhoneNumber", Phone);
                    Command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(Address) ? DBNull.Value : (object)Address);
                    Command.Parameters.AddWithValue("@ClientTypeID", ClientTypeID);
                    Command.Parameters.AddWithValue("@Limit", Limit);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);
                    Command.Parameters.AddWithValue("@ClientClassification", ClientClassification);
                    Command.Parameters.AddWithValue("@OutstandingDebtsAddNew", OutstandingDebtsAddNew);


                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewClientID", SqlDbType.Int);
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


        public static bool UpdateClient(int clientID, int personID, string name, string phoneNumber, string address, short clientTypeID, decimal limit, string note, string ClientClassification)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateClient", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@ClientID", clientID);
                    command.Parameters.AddWithValue("@PersonID", personID);
                    command.Parameters.AddWithValue("@Name", name);
                    command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);


                    if (string.IsNullOrEmpty(address))
                        command.Parameters.AddWithValue("@Address", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Address", address);

                    command.Parameters.AddWithValue("@ClientTypeID", clientTypeID);
                    command.Parameters.AddWithValue("@Limit", limit);

                    if (string.IsNullOrEmpty(note))
                        command.Parameters.AddWithValue("@Note", DBNull.Value);
                    else
                        command.Parameters.AddWithValue("@Note", note);


                    command.Parameters.AddWithValue("@ClientClassification", ClientClassification);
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


        public static bool DeleteClient(int clientID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteClient", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClientID", clientID);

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

        public static bool FindByIDClient(int ClientID, ref int PersonID, ref decimal Limit, ref decimal DeservedAmount, ref short ClientTypeID, ref string Note, ref bool IsActive, ref string ClientClassification)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByClientID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    try
                    {
                        Connection.Open();

                        SqlParameter PersonIDParam = Command.Parameters.Add("@PersonID", SqlDbType.Int);
                        PersonIDParam.Direction = ParameterDirection.Output;

                        SqlParameter LimitParam = Command.Parameters.Add("@Limit", SqlDbType.Decimal);
                        LimitParam.Direction = ParameterDirection.Output;

                        SqlParameter DeservedAmountParam = Command.Parameters.Add("@DeservedAmount", SqlDbType.Decimal);
                        DeservedAmountParam.Direction = ParameterDirection.Output;

                        SqlParameter ClientTypeIDParam = Command.Parameters.Add("@ClientTypeID", SqlDbType.SmallInt);
                        ClientTypeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter NoteParam = Command.Parameters.Add("@Note", SqlDbType.NVarChar, 200);
                        NoteParam.Direction = ParameterDirection.Output;

                        SqlParameter IsActiveParam = Command.Parameters.Add("@IsActive", SqlDbType.Bit);
                        IsActiveParam.Direction = ParameterDirection.Output;


                        SqlParameter ClientClassificationParam = Command.Parameters.Add("@ClientClassification", SqlDbType.NVarChar, 100);
                        ClientClassificationParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        PersonID = PersonIDParam.Value != DBNull.Value ? Convert.ToInt32(PersonIDParam.Value) : 0;
                        Limit = LimitParam.Value != DBNull.Value ? Convert.ToDecimal(LimitParam.Value) : 0m;
                        DeservedAmount = DeservedAmountParam.Value != DBNull.Value ? Convert.ToDecimal(DeservedAmountParam.Value) : 0m;
                        ClientTypeID = ClientTypeIDParam.Value != DBNull.Value ? Convert.ToInt16(ClientTypeIDParam.Value) : (short)0;
                        Note = NoteParam.Value != DBNull.Value ? NoteParam.Value.ToString() : null;
                        IsActive = IsActiveParam.Value != DBNull.Value ? Convert.ToBoolean(IsActiveParam.Value) : false;
                     
                        
                        ClientClassification = ClientClassificationParam.Value != DBNull.Value ? ClientClassificationParam.Value.ToString() : null;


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

        public static bool IsClientExist(int ClientID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsClientExists", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);


                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(returnParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        isFound = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {
                      
                    }
                }
            }

            return isFound;
        }

        public static bool IsClientExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsClientExistsByName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Name", Name);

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



        public static DataTable AllClient()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClients", Connection))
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

        public static DataTable AllClientByPage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientsByPage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PageNumber", PageNumber);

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


        public static DataTable GetAllDeletedClientByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedClientByPage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PageNumber", PageNumber);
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


        public static DataTable AllDeletedClients()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedClients", Connection))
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


        public static bool RecoverClientByID(int ProductID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_RecoverClientByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ClientID", ProductID);

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }
        }
        public static DataTable GetAllClientBNameAndIDOnly()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllNameClients", Connection))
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


        public static bool IsClientaTax(string ClientName)
        { 
            
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString)) 
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsClientaTax", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ClientName", ClientName);

                        SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                        {
                            Direction = ParameterDirection.ReturnValue
                        };

                        Command.Parameters.Add(returnParameter);
                        try
                        {
                            Connection.Open();
                            Command.ExecuteNonQuery();

                            isFound = (int)returnParameter.Value == 1
                            ;
                        }
                        catch (Exception ex)
                        {
                            return false;
                        }
                    }
                }
                return isFound;
            }

        public static int GetClientIDByName(string ClientName)
        {
            int ClientID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetClientIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientName", ClientName);


                    SqlParameter ClientIDParam = new SqlParameter("@ClientID", SqlDbType.Int);
                    ClientIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(ClientIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        ClientID = (int)ClientIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return ClientID;
        }
        public static decimal GetDeservedAmountForClientByID(int ClientID)
        {
            decimal Amount = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDeservedAmountForClientByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);


                    SqlParameter ClientIDParam = new SqlParameter("@DeservedAmount", SqlDbType.Decimal);
                    ClientIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(ClientIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        Amount = (decimal)ClientIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return Amount;
        }


        public static DataTable SP_GetAllClientAccountStatement(int ClientID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientAccountStatement", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);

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

        public static DataTable GetAllClientAccountStatementByDate(int ClientID, DateTime StartDate, DateTime EndDate)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientAccountStatementByDate", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);
                    command.Parameters.AddWithValue("@StartDate", StartDate);
                    command.Parameters.AddWithValue("@EndDate", EndDate);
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
    }
}
