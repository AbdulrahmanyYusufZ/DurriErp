using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsCashinDataLayer
    {
        public static int AddNewCashingToSpecified(short TreasuryID, string Note, decimal Amount, short UserID, short? SupplierID, short? ToBankAccID, short? ToTreasuryID, 
            short? ToEmployeeID, short? ExpensesID,short? EmployeeIDForCustodyID)
        {
            int NewCashingID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewCashingToSpecified", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);
                    Command.Parameters.AddWithValue("@Amount", Amount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@SupplierID", SupplierID.HasValue ? (object)SupplierID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToBankAccID", ToBankAccID.HasValue ? (object)ToBankAccID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToTreasuryID", ToTreasuryID.HasValue ? (object)ToTreasuryID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToEmployeeID", ToEmployeeID.HasValue ? (object)ToEmployeeID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ExpensesID", ExpensesID.HasValue ? (object)ExpensesID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@EmployeeIDForCustodyID", EmployeeIDForCustodyID.HasValue ? (object)EmployeeIDForCustodyID.Value : DBNull.Value);  

                    SqlParameter newCashingIDParam = Command.Parameters.Add("@NewCashingID", SqlDbType.Int);
                    newCashingIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        NewCashingID = (int)newCashingIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return NewCashingID;
        }


        public static int AddNewReceivingCashingSpecified(short TreasuryID, string Note, decimal Amount, short UserID, int? ClientID, short? SupplierID)
        {
            int NewCashingID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewReceivingCashingSpecified", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    // Add input parameters
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);
                    Command.Parameters.AddWithValue("@Amount", Amount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@ClientID", ClientID.HasValue ? (object)ClientID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@SupplierID", SupplierID.HasValue ? (object)SupplierID.Value : DBNull.Value);

                    SqlParameter newCashingIDParam = new SqlParameter("@NewCashingID", SqlDbType.Int);
                    newCashingIDParam.Direction = ParameterDirection.Output;
                    Command.Parameters.Add(newCashingIDParam);

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        NewCashingID = (int)newCashingIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }
            }

            return NewCashingID;
        }


        public static bool UpDateCashin(int CashingID, Decimal Amount, DateTime PaymentDate, Int16 TreasuryID, Boolean Status)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateCashin", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CashingID", CashingID);

                    Command.Parameters.AddWithValue("@Amount", Amount);

                    Command.Parameters.AddWithValue("@PaymentDate", PaymentDate);

                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID);

                    Command.Parameters.AddWithValue("@Status", Status);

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

  
        public static bool FindByIDCashin(int CashingID, ref Decimal Amount, ref DateTime PaymentDate, ref Int16 TreasuryID, ref Boolean Status)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByCashinID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CashingID", CashingID);
                    try
                    {
                        Connection.Open();

                        SqlParameter AmountParam = Command.Parameters.Add("@Amount", SqlDbType.Decimal);
                        AmountParam.Direction = ParameterDirection.Output;

                        SqlParameter PaymentDateParam = Command.Parameters.Add("@PaymentDate", SqlDbType.DateTime);
                        PaymentDateParam.Direction = ParameterDirection.Output;

                        SqlParameter TreasuryIDParam = Command.Parameters.Add("@TreasuryID", SqlDbType.SmallInt);
                        TreasuryIDParam.Direction = ParameterDirection.Output;

                        SqlParameter StatusParam = Command.Parameters.Add("@Status", SqlDbType.Bit);
                        StatusParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                 //       Amount = AmountParam.Value != DBNull.Value ? decimal
       //     PaymentDate = PaymentDateParam.Value != DBNull.Value ? Convert.ToDateTime(PaymentDateParam.Value) : DateTime.MinValue;
                        ;
              //          TreasuryID = TreasuryIDParam.Value != DBNull.Value ? Convert.ToInt16(TreasuryIDParam.Value) : 0;
               //         Status = StatusParam.Value != DBNull.Value ? Convert.ToBoolean(StatusParam.Value) : false;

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

      public static DataTable GetAllPreviousCashingFromMe()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousCashingFromMe", Connection))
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

        public static DataTable GetAllPreviousCashingFromMeByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousCashingFromMeByPage", Connection))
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


        public static DataTable GetAllPreviousCashingIncoming()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousCashingIncoming", Connection))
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

        public static DataTable GetAllPreviousCashingIncomingByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousCashingIncomingByPage", Connection))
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
        

        public static DataTable GetAllHistorySalesForClientsByPage(short PageNumber,short EmployeeID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSalaryHistoryCashingForEmployeeByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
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

    }
}
