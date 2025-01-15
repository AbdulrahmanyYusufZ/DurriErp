using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsFinancialCustodyDataAccess
    {
        public static byte AddNewExpensesCustody(
    string invoiceString,
    short rowsCount,
    int custodyID,
    short userID,
    decimal remainingAmount,
    decimal? amountCash,
    byte? treasuryID,
    decimal? amountBank,
    short? toBankAccountID,
    byte? fromBankID)
        {
            byte newID = 0;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewExpensesCustody", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@InvoiceString", invoiceString);
                    command.Parameters.AddWithValue("@RowsCount", rowsCount);
                    command.Parameters.AddWithValue("@CustodyID", custodyID);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@ReminingAmount", remainingAmount);


                    command.Parameters.AddWithValue("@AmountCash", (object)amountCash ?? DBNull.Value);
                    command.Parameters.AddWithValue("@TreasuryID", (object)treasuryID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@AmountBank", (object)amountBank ?? DBNull.Value);
                    command.Parameters.AddWithValue("@ToBankAccountID", (object)toBankAccountID ?? DBNull.Value);
                    command.Parameters.AddWithValue("@FromBankID", (object)fromBankID ?? DBNull.Value);

                    SqlParameter newIDParam = command.Parameters.Add("@NewID", SqlDbType.TinyInt);
                    newIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        newID = (byte)newIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return newID;
        }


        public static bool UpDateExpensesCustod(int ExpensesCustodyID, int CustodyID, Decimal Amount, Int16 ExpenseID, Int16 UserID, string Notes)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateExpensesCustod", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ExpensesCustodyID", ExpensesCustodyID);

                    Command.Parameters.AddWithValue("@CustodyID", CustodyID);

                    Command.Parameters.AddWithValue("@Amount", Amount);

                    Command.Parameters.AddWithValue("@ExpenseID", ExpenseID);

                    Command.Parameters.AddWithValue("@UserID", UserID);


                    if (Notes != null)
                    {
                        Command.Parameters.AddWithValue("@Notes", Notes);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@Notes", System.DBNull.Value);
                    }

                    try
                    {
                        Connection.Open();

                        rowsAffected = Command.ExecuteNonQuery();


                    }
                    catch (Exception ex)
                    {
                        return false;
                    }

                }
            }
            return (rowsAffected > 0); ;
        }

        public static bool DeleteExpensesCustod(int ExpensesCustodyID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteExpensesCustod", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@ExpensesCustodID", (object)ExpensesCustodyID ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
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

        public static bool FindByIDExpensesCustod(int ExpensesCustodyID, ref int CustodyID, ref Decimal Amount, ref Int16 ExpenseID, ref Int16 UserID, ref string Notes)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByExpensesCustodID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ExpensesCustodyID", ExpensesCustodyID);
                    try
                    {
                        Connection.Open();

                        SqlParameter CustodyIDParam = Command.Parameters.Add("@CustodyID", SqlDbType.Int);
                        CustodyIDParam.Direction = ParameterDirection.Output;

                        SqlParameter AmountParam = Command.Parameters.Add("@Amount", SqlDbType.Decimal);
                        AmountParam.Direction = ParameterDirection.Output;

                        SqlParameter ExpenseIDParam = Command.Parameters.Add("@ExpenseID", SqlDbType.SmallInt);
                        ExpenseIDParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDParam = Command.Parameters.Add("@UserID", SqlDbType.SmallInt);
                        UserIDParam.Direction = ParameterDirection.Output;

                        SqlParameter NotesParam = Command.Parameters.Add("@Notes", SqlDbType.NVarChar, 200);
                        NotesParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        CustodyID = CustodyIDParam.Value != DBNull.Value ? Convert.ToInt32(CustodyIDParam.Value) : 0;
                    //   Amount = AmountParam.Value != DBNull.Value ? decimal
                    //   ExpenseID = ExpenseIDParam.Value != DBNull.Value ? Convert.ToInt16(ExpenseIDParam.Value) : 0;
                    //   UserID = UserIDParam.Value != DBNull.Value ? Convert.ToInt16(UserIDParam.Value) : 0;
                    //   Notes = NotesParam.Value != DBNull.Value ? NotesParam.Value.ToString() : null;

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

        public static bool IsExpensesCustodExist(int ExpensesCustodyID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsExpensesCustodExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@ExpensesCustodID", (object)ExpensesCustodyID ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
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

        public static DataTable AllExpensesCustod()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllExpensesCustody", Connection))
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


        public static DataTable AllFinancialCustod()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllFinancialCustody", Connection))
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
        public static DataTable GetAllCustodyByEmployeeID(short EmployeeID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCustodyFromEmployyee", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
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
        public static short AddNewMergeCustody(string invoiceString, byte rowsCount, int mainCustodyID, short userID)
        {
            short newID = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                using (SqlCommand command = new SqlCommand("SP_AddNewMergeCustody", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@InvoiceString", invoiceString);
                    command.Parameters.AddWithValue("@RowsCount", rowsCount);
                    command.Parameters.AddWithValue("@MainCustodyID", mainCustodyID);
                    command.Parameters.AddWithValue("@UserID", userID);


                    SqlParameter outputNewIDParam = new SqlParameter("@NewID", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(outputNewIDParam);

                    try
                    {

                        connection.Open();
                        command.ExecuteNonQuery();

                        newID = (short)outputNewIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return newID;
        }
    }


}
