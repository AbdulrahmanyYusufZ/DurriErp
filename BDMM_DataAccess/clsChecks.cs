using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Xml.Linq;

namespace BDMM_DataAccess
{
    public class clsCheckDataLayer
    {
        public static int AddNewCheck(string CheckNumber, int SupplierID, decimal Amount, bool? CheckStatus, short UserID, DateTime CheckCashingDate, short ? FromBankAccountIDForCheck,string NoteCheck)
        {

            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBankCheckSpecified", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CheckNumber", CheckNumber);
                    Command.Parameters.AddWithValue("@SupplierID", SupplierID);
                    Command.Parameters.AddWithValue("@AmountCheck", Amount);
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate);
                    Command.Parameters.AddWithValue("@FromBankAccountIDForCheck", FromBankAccountIDForCheck);
                    Command.Parameters.AddWithValue("@NoteCheck", NoteCheck);


                    SqlParameter newCheckIDParam = Command.Parameters.Add("@NewCheckID", SqlDbType.Int);
                    newCheckIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newCheckIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }


        public static int AddNewCheckIncoming(string CheckNumber, int? ClientID, decimal AmountCheck, bool? CheckStatus, short UserID, DateTime CheckCashingDate,
            short? FromBankForCheck, string NoteCheck, short? ToBankAccountID , decimal? AmountTransferBank , short? TreasuryID , decimal? AmountTransferCash)
        {

            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBankCheckSpecifiedIncoming", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    Command.Parameters.AddWithValue("@CheckNumber", CheckNumber);
                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@AmountCheck", AmountCheck);
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate);
                    Command.Parameters.AddWithValue("@FromBankIDForCheck", FromBankForCheck);
                    Command.Parameters.AddWithValue("@NoteCheck", NoteCheck);

                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID.HasValue ? (object)ToBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountTransferBank", AmountTransferBank.HasValue ? (object)AmountTransferBank.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID.HasValue ? (object)TreasuryID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountTransferCash", AmountTransferCash.HasValue ? (object)AmountTransferCash.Value : DBNull.Value);




                    SqlParameter newCheckIDParam = Command.Parameters.Add("@NewCheckID", SqlDbType.Int);
                    newCheckIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newCheckIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }









        public static bool UpDateCheck(
            int CheckID,
            string CheckNumber,
            int SupplierID,
            decimal AmountCheck,
            bool? CheckStatus,
            short UserID,
            DateTime CheckCashingDate,
            short? FromBankAccountIDForCheck,
            string NoteCheck,
            int? OrderID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateCheckSpecified", connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    Command.Parameters.AddWithValue("@CheckID", CheckID);
                    Command.Parameters.AddWithValue("@CheckNumber", CheckNumber);
                    Command.Parameters.AddWithValue("@SupplierID", SupplierID);
                    Command.Parameters.AddWithValue("@AmountCheck", AmountCheck);
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate);
                    Command.Parameters.AddWithValue("@FromBankAccountIDForCheck", FromBankAccountIDForCheck.HasValue ? (object)FromBankAccountIDForCheck.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteCheck", NoteCheck);
                    Command.Parameters.AddWithValue("@OrderID", OrderID.HasValue ? (object)OrderID.Value : DBNull.Value);

                    try
                    {
                        connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
        
                        return false;
                    }
                }
            }
        }
        public static bool UpDateCheckIncoming(
            int CheckID, string CheckNumber, int? ClientID, decimal AmountCheck, bool? CheckStatus, short UserID, DateTime CheckCashingDate,
            short? FromBankForCheck, string NoteCheck, short? ToBankAccountID, decimal? AmountTransferBank, short? TreasuryID, decimal? AmountTransferCash,int? SaleID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateCheckIncomingSpecified", connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CheckID", CheckID);
                    Command.Parameters.AddWithValue("@CheckNumber", CheckNumber);
                    Command.Parameters.AddWithValue("@ClientID", ClientID);
                    Command.Parameters.AddWithValue("@AmountCheck", AmountCheck);
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate);
                    Command.Parameters.AddWithValue("@FromBankIDForCheck", FromBankForCheck);
                    Command.Parameters.AddWithValue("@NoteCheck", NoteCheck);

                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID.HasValue ? (object)ToBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountTransferBank", AmountTransferBank.HasValue ? (object)AmountTransferBank.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID.HasValue ? (object)TreasuryID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountTransferCash", AmountTransferCash.HasValue ? (object)AmountTransferCash.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@SaleID", SaleID.HasValue ? (object)SaleID.Value : DBNull.Value);
                    try
                    {
                        connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {

                        return false;
                    }
                }
            }
        }


        public static bool DeleteCheck(int CheckID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteCheck", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@CheckID", (object)CheckID ?? DBNull.Value);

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

        public static bool FindCheckByID(
    int CheckID,
    ref string CheckNumber,
    ref decimal Amount,
    ref DateTime CheckDate,
    ref DateTime DateOfCashingTheCheck,
    ref bool Status,
    ref bool? CheckStatus,
    ref short UserID,
    ref DateTime CheckCashingDate,
    ref short? FromBankAccountIDForCheck,
    ref string NoteCheck,
    ref string NameUser,
    ref short SupplierID,
    ref string SupplierName,
    ref int? OrderID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindCheckByID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    Command.Parameters.AddWithValue("@CheckID", CheckID);

                    // Output parameters
                    Command.Parameters.Add(new SqlParameter("@CheckNumber", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@SupplierID", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@AmountCheck", SqlDbType.Decimal) { Precision = 12, Scale = 2, Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@CheckStatus", SqlDbType.Bit) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@CheckCashingDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@DateOfCashingTheCheck", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@CheckDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@FromBankAccountIDForCheck", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@NoteCheck", SqlDbType.NVarChar, 150) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@NameUser", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@SupplierName", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                    Command.Parameters.Add(new SqlParameter("@OrderID", SqlDbType.Int) { Direction = ParameterDirection.Output });

                    // Open connection and execute the stored procedure
                    Connection.Open();
                    Command.ExecuteNonQuery();

                    // Retrieve output parameters
                    CheckNumber = Command.Parameters["@CheckNumber"].Value != DBNull.Value ? (string)Command.Parameters["@CheckNumber"].Value : null;
                    Amount = Command.Parameters["@AmountCheck"].Value != DBNull.Value ? (decimal)Command.Parameters["@AmountCheck"].Value : 0;
                    CheckDate = Command.Parameters["@CheckDate"].Value != DBNull.Value ? (DateTime)Command.Parameters["@CheckDate"].Value : DateTime.MinValue;
                    DateOfCashingTheCheck = Command.Parameters["@DateOfCashingTheCheck"].Value != DBNull.Value ? (DateTime)Command.Parameters["@DateOfCashingTheCheck"].Value : DateTime.MinValue;
                    CheckStatus = Command.Parameters["@CheckStatus"].Value != DBNull.Value ? (bool?)Command.Parameters["@CheckStatus"].Value : null;
                    Status = Command.Parameters["@CheckStatus"].Value != DBNull.Value && (bool)Command.Parameters["@CheckStatus"].Value;
                    UserID = Command.Parameters["@UserID"].Value != DBNull.Value ? (short)Command.Parameters["@UserID"].Value : (short)0;
                    CheckCashingDate = Command.Parameters["@CheckCashingDate"].Value != DBNull.Value ? (DateTime)Command.Parameters["@CheckCashingDate"].Value : DateTime.MinValue;
                    FromBankAccountIDForCheck = Command.Parameters["@FromBankAccountIDForCheck"].Value != DBNull.Value ? (short?)Command.Parameters["@FromBankAccountIDForCheck"].Value : null;
                    NoteCheck = Command.Parameters["@NoteCheck"].Value != DBNull.Value ? (string)Command.Parameters["@NoteCheck"].Value : null;
                    NameUser = Command.Parameters["@NameUser"].Value != DBNull.Value ? (string)Command.Parameters["@NameUser"].Value : null;
                    SupplierName = Command.Parameters["@SupplierName"].Value != DBNull.Value ? (string)Command.Parameters["@SupplierName"].Value : null;
                    SupplierID = Command.Parameters["@SupplierID"].Value != DBNull.Value ? (short)Command.Parameters["@SupplierID"].Value : (short)0;
                    OrderID = Command.Parameters["@OrderID"].Value != DBNull.Value ? (int?)Command.Parameters["@OrderID"].Value : null;

                    isFound = true;
                }
            }

            return isFound;
        }
        public static bool FindCheckIncomingByID(
     int CheckID,
     ref string CheckNumber,
     ref int ClientID,
     ref decimal AmountCheck,
     ref bool? CheckStatus,
     ref short UserID,
     ref DateTime CheckCashingDate,
     ref DateTime DateOfCashingTheCheck,
     ref DateTime CheckDate,
     ref short? FromBankIDForCheck,
     ref string NoteCheck,
     ref string NameUser,
     ref string ClientName,
     ref short? ToBankAccountID,
     ref decimal? AmountTransferBank,
     ref short? TreasuryID,
     ref decimal? AmountTransferCash,
     ref int? SaleID)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_FindCheckIncomingByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@CheckID", CheckID);

                    // Output parameters
                    command.Parameters.Add(new SqlParameter("@CheckNumber", SqlDbType.NVarChar, 20) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@ClientID", SqlDbType.Int) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@AmountCheck", SqlDbType.Decimal) { Precision = 12, Scale = 2, Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@CheckStatus", SqlDbType.Bit) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@UserID", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@CheckCashingDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@DateOfCashingTheCheck", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@CheckDate", SqlDbType.DateTime) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@FromBankIDForCheck", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@NoteCheck", SqlDbType.NVarChar, 150) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@NameUser", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@ClientName", SqlDbType.NVarChar, 200) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@ToBankAccountID", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@AmountTransferBank", SqlDbType.Decimal) { Precision = 12, Scale = 2, Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TreasuryID", SqlDbType.SmallInt) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@AmountTransferCash", SqlDbType.Decimal) { Precision = 12, Scale = 2, Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@SaleID", SqlDbType.Int) { Direction = ParameterDirection.Output });

                    // Open connection and execute the stored procedure
                    connection.Open();
                    command.ExecuteNonQuery();

                    // Retrieve output parameters
                    CheckNumber = command.Parameters["@CheckNumber"].Value != DBNull.Value ? (string)command.Parameters["@CheckNumber"].Value : null;
                    ClientID = command.Parameters["@ClientID"].Value != DBNull.Value ? (int)command.Parameters["@ClientID"].Value : 0;
                    AmountCheck = command.Parameters["@AmountCheck"].Value != DBNull.Value ? (decimal)command.Parameters["@AmountCheck"].Value : 0;
                    CheckStatus = command.Parameters["@CheckStatus"].Value != DBNull.Value ? (bool?)command.Parameters["@CheckStatus"].Value : null;
                    UserID = command.Parameters["@UserID"].Value != DBNull.Value ? (short)command.Parameters["@UserID"].Value : (short)0;
                    CheckCashingDate = command.Parameters["@CheckCashingDate"].Value != DBNull.Value ? (DateTime)command.Parameters["@CheckCashingDate"].Value : DateTime.MinValue;
                    DateOfCashingTheCheck = command.Parameters["@DateOfCashingTheCheck"].Value != DBNull.Value ? (DateTime)command.Parameters["@DateOfCashingTheCheck"].Value : DateTime.MinValue;
                    CheckDate = command.Parameters["@CheckDate"].Value != DBNull.Value ? (DateTime)command.Parameters["@CheckDate"].Value : DateTime.MinValue;
                    FromBankIDForCheck = command.Parameters["@FromBankIDForCheck"].Value != DBNull.Value ? (short?)command.Parameters["@FromBankIDForCheck"].Value : null;
                    NoteCheck = command.Parameters["@NoteCheck"].Value != DBNull.Value ? (string)command.Parameters["@NoteCheck"].Value : null;
                    NameUser = command.Parameters["@NameUser"].Value != DBNull.Value ? (string)command.Parameters["@NameUser"].Value : null;
                    ClientName = command.Parameters["@ClientName"].Value != DBNull.Value ? (string)command.Parameters["@ClientName"].Value : null;
                    ToBankAccountID = command.Parameters["@ToBankAccountID"].Value != DBNull.Value ? (short?)command.Parameters["@ToBankAccountID"].Value : null;
                    AmountTransferBank = command.Parameters["@AmountTransferBank"].Value != DBNull.Value ? (decimal?)command.Parameters["@AmountTransferBank"].Value : null;
                    TreasuryID = command.Parameters["@TreasuryID"].Value != DBNull.Value ? (short?)command.Parameters["@TreasuryID"].Value : null;
                    AmountTransferCash = command.Parameters["@AmountTransferCash"].Value != DBNull.Value ? (decimal?)command.Parameters["@AmountTransferCash"].Value : null;
                    SaleID = command.Parameters["@SaleID"].Value != DBNull.Value ? (int?)command.Parameters["@SaleID"].Value : null;

                    isFound = true;
                }
            }

            return isFound;
        }


        public static bool IsCheckExist(int CheckID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsCheckExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@CheckID", (object)CheckID ?? DBNull.Value);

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

        public static DataTable GetAllActiveChecksForSupplier()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllActiveChecksForSuppliers", Connection))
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
        public static DataTable GetAllActiveChecksForSupplierByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllActiveChecksForSuppliersByPage", Connection))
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



        public static DataTable GetAllActiveChecksFromClient()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllActiveChecksFromClient", Connection))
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

        public static DataTable GetAllActiveChecksFromClientByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllActiveChecksFromClientByPage", Connection))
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




        public static DataTable GetAllCancledChecksForSupplier()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCancledChecksForSuppliers", Connection))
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

        public static DataTable GetAllCancledChecksForSupplierByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCancledChecksForSuppliersByPage", Connection))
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



        public static DataTable GetAllCancledChecksFromClient()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCancledChecksFromClient", Connection))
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

        public static DataTable GetAllCancledChecksFromClientByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCancledChecksFromClientByPage", Connection))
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




        public static DataTable GetAllCompletedChecksForSupplier()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllComoletedChecksForSuppliers", Connection))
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


        public static DataTable GetAllCompletedChecksForSupplierByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllComoletedChecksForSuppliersByPage", Connection))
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

        public static DataTable GetAllCompletedChecksFromClient()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllComoletedChecksFromClients", Connection))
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

        public static DataTable GetAllCompletedChecksFromClientByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllComoletedChecksFromClientssByPage", Connection))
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





    }
}
