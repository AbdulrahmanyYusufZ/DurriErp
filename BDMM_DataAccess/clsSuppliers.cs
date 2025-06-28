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
    public class clsSupplierDataLayer
    {
        public static int AddNewSupplier(string Name, string Phone, string Address, short SupplierTypeID, string Note, decimal PayableAddNew)
        {
            int ID = -1;
            
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewSupplier", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@PhoneNumber", Phone);
                    Command.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(Address) ? DBNull.Value : (object)Address);

                    Command.Parameters.AddWithValue("@SupplierTypeID", SupplierTypeID);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);
                    Command.Parameters.AddWithValue("@Payable", PayableAddNew);
                    
                    SqlParameter newSupplierIDParam = Command.Parameters.Add("@NewSupplierID", SqlDbType.Int);
                    newSupplierIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newSupplierIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }

        public static bool UpDateSupplier(Int16 SupplierID, int PersonID, string Name, string Phone, string Address, short SupplierTypeID, string Note)
        {
           

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateSupplier", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SupplierID", SupplierID);

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@PhoneNumber", Phone);

                    if (string.IsNullOrEmpty(Address))
                        Command.Parameters.AddWithValue("@Address", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Address", Address);



                    Command.Parameters.AddWithValue("@SupplierTypeID", SupplierTypeID);

                    if (string.IsNullOrEmpty(Note))
                        Command.Parameters.AddWithValue("@Note", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Note", Note);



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

        public static bool DeleteSupplier(Int16 SupplierID)
        { 
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteSupplier", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SupplierID", Convert.ToInt32( SupplierID));
                    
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


        public static bool FindByIDSupplier(short SupplierID, ref int PersonID, ref decimal TotalDebt, ref short SupplierTypeID, ref bool IsActive, ref string Note)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_FindBySupplierID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SupplierID", SupplierID);

                    try
                    {
                        connection.Open();

                        SqlParameter personIDParam = command.Parameters.Add("@PersonID", SqlDbType.Int);
                        personIDParam.Direction = ParameterDirection.Output;

                        SqlParameter totalDebtParam = command.Parameters.Add("@TotalDebt", SqlDbType.Decimal);
                        totalDebtParam.Direction = ParameterDirection.Output;

                        SqlParameter supplierTypeIDParam = command.Parameters.Add("@SupplierTypeID", SqlDbType.SmallInt);
                        supplierTypeIDParam.Direction = ParameterDirection.Output;
                      
                        SqlParameter NoteParam = command.Parameters.Add("@Note", SqlDbType.NVarChar, 300);
                        NoteParam.Direction = ParameterDirection.Output;
                       
                        SqlParameter isActiveParam = command.Parameters.Add("@IsActive", SqlDbType.Bit);
                        isActiveParam.Direction = ParameterDirection.Output;
                        
                       

                        command.ExecuteNonQuery();


                        PersonID = personIDParam.Value != DBNull.Value ? Convert.ToInt32(personIDParam.Value) : 0;
                        TotalDebt = totalDebtParam.Value != DBNull.Value ? Convert.ToDecimal(totalDebtParam.Value) : 0m;
                        SupplierTypeID = supplierTypeIDParam.Value != DBNull.Value ? Convert.ToByte(supplierTypeIDParam.Value) : (byte)0;
                        Note = NoteParam.Value != DBNull.Value ? NoteParam.Value.ToString() : null;
                        IsActive = isActiveParam.Value != DBNull.Value ? Convert.ToBoolean(isActiveParam.Value) : false;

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

        public static bool IsSupplierExist(Int16 SupplierID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsSupplierExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; 
                    Command.Parameters.AddWithValue("@SupplierID",SupplierID);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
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

                    }
                }
            }

            return isFound;
        }

        public static DataTable AllSupplier()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSuppliers", Connection))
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
        public static DataTable AllSupplierByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSuppliersByPage", Connection))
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

        public static bool IsSupplierExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsSupplierExistsByName", Connection))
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

        public static DataTable AllDeletedSupplierByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedSupplierByPage", Connection))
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


        public static DataTable AllDeletedSupplier()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedSuppliers", Connection))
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


        public static bool RecoverSupplierByID(short ClientID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_RecoverSupplierByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SupplierID", ClientID);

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
        public static DataTable GetAllSupplierBNameAndIDOnly()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllNameSuppliers", Connection))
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
        public static bool IsSupplierHasBankAccount(short SupplierID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsSupplierHasBankAccount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SupplierID", SupplierID);


                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.ReturnValue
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

        public static short GetSupplierIDByName(string SupplierName)
        {
            short SupplierID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSupplierIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierName", SupplierName);


                    SqlParameter SupplierIDParam = new SqlParameter("@SupplierID", SqlDbType.SmallInt);
                    SupplierIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(SupplierIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        SupplierID = (short)SupplierIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return SupplierID;
        }

        public static decimal GetDeptAmountForSupllierByID(short SupplierID)
        {
            decimal Amount = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDeptAmountForSupllierByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);


                    SqlParameter ClientIDParam = new SqlParameter("@DeptAmount", SqlDbType.Decimal);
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

        public static DataTable GetAllSupplierAccountStatementByDate(short SupplierID, DateTime StartDate, DateTime EndDate)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierAccountStatementByDate", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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
        public static DataTable GetAllSupplierAccountStatement(short SupplierID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierAccountStatement", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
 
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
