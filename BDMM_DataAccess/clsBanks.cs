using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;
using System.Windows.Input;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;


namespace BDMM_DataAccess
{
    public class clsBankDataLayer
    {
        public static int AddNewBank(string BankName)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBank", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BankName", BankName);

                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewBankID", SqlDbType.Int);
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
        public static int AddNewAccountBank(string BankName, string PersonName, string AccountNumber, string IBAN, decimal Balance, bool IsAccountPersonal)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBankAccount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BankName", BankName);
                    Command.Parameters.AddWithValue("@PersonName", PersonName);
                    Command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
                    Command.Parameters.AddWithValue("@IBAN", IBAN);
                    Command.Parameters.AddWithValue("@IsAccountPersonal", IsAccountPersonal);

                    if (Balance == -1)
                        Command.Parameters.AddWithValue("@Balance", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Balance", Balance);


                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewAccountID", SqlDbType.Int);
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
        public static int AddNewBankBranchName(string BankName, string BranchName, string BankLocation)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBankBranches", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@BranchesName", BranchName);
                    Command.Parameters.AddWithValue("@BankName", BankName);

                    Command.Parameters.AddWithValue("@BankLocation", string.IsNullOrEmpty(BankLocation) ? DBNull.Value : (object)BankLocation);



                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewBankBranchesID ", SqlDbType.Int);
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
        public static bool UpdateBankAccount(int AccountID, string BankName, string PersonName, string AccountNumber, string IBAN, decimal Balance, bool IsAccountPersonal)
        {
            bool isUpdated = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateBankAccount", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    Command.Parameters.AddWithValue("@AccountID", AccountID);
                    Command.Parameters.AddWithValue("@BankName", BankName);
                    Command.Parameters.AddWithValue("@PersonName", PersonName);
                    Command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
                    Command.Parameters.AddWithValue("@IBAN", IBAN);
                    if (Balance == -1)

                        Command.Parameters.AddWithValue("@Balance", DBNull.Value);

                    else
                        Command.Parameters.AddWithValue("@Balance", Balance);
                    Command.Parameters.AddWithValue("@IsAccountPersonal", IsAccountPersonal);

                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        isUpdated = rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        isUpdated = false;
                    }
                }
            }

            return isUpdated;
        }
        public static bool UpDateBank(string OldBankName, string NewBankName)
        {
            bool isUpdated = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateBank", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@NewBankName", NewBankName);
                    Command.Parameters.AddWithValue("@OldBankName", OldBankName);
                   
                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        isUpdated = rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        isUpdated = false;
                    }
                }
            }

            return isUpdated;
        }
        public static bool UpdateBankBranchName(short BankLocationID, string BranchName, string Location)
        {
            bool isUpdated = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateBankBranches", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    Command.Parameters.AddWithValue("@BankBranchesID", BankLocationID);
                    Command.Parameters.AddWithValue("@BranchesName", BranchName);
                    Command.Parameters.AddWithValue("@BankLocation", string.IsNullOrEmpty(Location) ? DBNull.Value : (object)Location);
                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();
                        isUpdated = rowsAffected > 0;
                    }
                    catch (Exception ex)
                    {
                        isUpdated = false;
                    }
                }
            }

            return isUpdated;
        }

        public static bool DeleteBank(byte BankID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteBank", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BankID", BankID);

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

        public static bool FindByIDBank(short AccountID, ref string BankName, ref string PersonName, ref string AccountNumber, ref string IBAN, ref decimal Balance, ref bool IsAccountPersonal)
        {
            bool isFound = false;

            BankName = string.Empty;
            PersonName = string.Empty;
            AccountNumber = string.Empty;
            IBAN = string.Empty;
            Balance = 0m;
            IsAccountPersonal = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindBankAccountByAccountID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@AccountID", AccountID);

                    SqlParameter BankNameParam = Command.Parameters.Add("@BankName", SqlDbType.NVarChar, 150);
                    BankNameParam.Direction = ParameterDirection.Output;

                    SqlParameter PersonNameParam = Command.Parameters.Add("@PersonName", SqlDbType.NVarChar, 200);
                    PersonNameParam.Direction = ParameterDirection.Output;

                    SqlParameter AccountNumberParam = Command.Parameters.Add("@AccountNumber", SqlDbType.NVarChar, 34);
                    AccountNumberParam.Direction = ParameterDirection.Output;

                    SqlParameter IBANParam = Command.Parameters.Add("@IBAN", SqlDbType.NVarChar, 34);
                    IBANParam.Direction = ParameterDirection.Output;

                    SqlParameter BalanceParam = Command.Parameters.Add("@Balance", SqlDbType.Money);
                    BalanceParam.Direction = ParameterDirection.Output;

                    SqlParameter IsAccountPersonalParam = Command.Parameters.Add("@IsAccountPersonal", SqlDbType.Bit);
                    IsAccountPersonalParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        BankName = BankNameParam.Value != DBNull.Value ? BankNameParam.Value.ToString() : string.Empty;
                        PersonName = PersonNameParam.Value != DBNull.Value ? PersonNameParam.Value.ToString() : string.Empty;
                        AccountNumber = AccountNumberParam.Value != DBNull.Value ? AccountNumberParam.Value.ToString() : string.Empty;
                        IBAN = IBANParam.Value != DBNull.Value ? IBANParam.Value.ToString() : string.Empty;
                        Balance = BalanceParam.Value != DBNull.Value ? Convert.ToDecimal(BalanceParam.Value) : 0m;
                        IsAccountPersonal = IsAccountPersonalParam.Value != DBNull.Value ? Convert.ToBoolean(IsAccountPersonalParam.Value) : false;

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


    
        public static DataTable AllMyPersonalBankAccounts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMyPersonalBankAccounts", Connection))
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
        public static DataTable AllClientBankAccounts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientBankAccounts", Connection))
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
        public static DataTable AllSupplierBankAccounts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierBankAccounts", Connection))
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

        public static DataTable GetAllEmployeeBankAccounts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeeBankAccounts", Connection))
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





        public static bool GetIBANByAccountID(short AccountID, ref string PhoneNumber)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_GetIBANNumberByAccountID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@AccountID", AccountID);
                    try
                    {
                        Connection.Open();



                        SqlParameter PhoneNumberParam = Command.Parameters.Add("@IBAN", SqlDbType.NVarChar, 34);
                        PhoneNumberParam.Direction = ParameterDirection.Output;


                        Command.ExecuteNonQuery();



                        PhoneNumber = PhoneNumberParam.Value != DBNull.Value ? PhoneNumberParam.Value.ToString() : null;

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
        public static bool DeleteBankAccount(short AccountID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteBankAccount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AccountID", AccountID);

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








        public static DataTable AllMyPersonalBankAccountsDeleted()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMyPersonalBankAccountsDeleted", Connection))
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
        public static DataTable AllClientBankAccountsDeleted()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientBankAccountsDeleted", Connection))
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
        public static DataTable AllSupplierBankAccountsDeleted()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierBankAccountsDeleted", Connection))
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
        public static DataTable GetAllEmployeesBankAccountsDeleted()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeeBankAccountsDeleted", Connection))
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

        public static bool RecovereBankAccountByAccountID(int ProductID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_RecoverBankAccountByAccountID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AccountID", ProductID);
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
        public static DataTable GetAllNameBanks()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllNameBanks", Connection))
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
        public static DataTable GetAllNameBanksWithID()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllNameBanksWithID", Connection))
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
        public static bool IsIBANExists(string IBAN)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsIBANForBanksIsExsit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@IBAN", IBAN);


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
        public static bool IsAccountnNumberExists(string AccountNumber, string BankName)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsAccountNumberForBanksIsExsit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@AccountNumber", AccountNumber);
                    command.Parameters.AddWithValue("@BankName", BankName);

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
        public static DataTable AllBanks()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllBanks", Connection))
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

        public static DataTable GetAllBankBranches(string BankName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllBankBranches", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BankName", BankName);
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
        public static bool IsBankxists(string Name)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsBankExistsByName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@Name", Name);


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

        public static bool DeleteBankBranchByID(int BankBranchesID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteBankBranchesByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@BankBranchesID", BankBranchesID);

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

        public static decimal GetBalanceInAccount(short AccountID)
        {

            decimal Balance = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBalanceInAccountByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@AccountID", AccountID);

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



       

        public static string GetBankNamByID(byte BankID)
        {
            string BankName = "";

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBankNamByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@BankID", BankID);

                    SqlParameter bankNameParam = new SqlParameter("@BankName", SqlDbType.NVarChar, 150);
                    bankNameParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(bankNameParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        BankName = bankNameParam.Value.ToString();
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return BankName;
        }


        public static int AddNewReceivingBankTransfers(int? ClientID, byte BankID, decimal Amount, short ToBankAccountID, short UserID, string Note ,short? SupplierID)
        {
            int NewTransferID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewReceivingBankTransfers", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ClientID", ClientID.HasValue ? (object)ClientID.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@BankID", BankID);
                    Command.Parameters.AddWithValue("@Amount", Amount);
                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);

                    Command.Parameters.AddWithValue("@SupplierID", SupplierID.HasValue ? (object)SupplierID.Value : DBNull.Value);
                    SqlParameter newTransferIDParam = Command.Parameters.Add("@NewTransferID", SqlDbType.Int);
                    newTransferIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();


                        NewTransferID = (int)newTransferIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return NewTransferID; 
        }

        public static int AddNewBankTransferToSpecified(decimal Amount, short FromBankAccountID, short UserID,  short? TreasuryID, short? ExpensesID, short? SupplierID, short? EmployeeIDForCustodyID, short? EmployeeID , short? ToBankAccountID, string Note)
        {
            int NewTransferID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewBankTransferToSpecified", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    // Add parameters and handle potential null values
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID.HasValue ? (object)TreasuryID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ExpensesID", ExpensesID.HasValue ? (object)ExpensesID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@SupplierID", SupplierID.HasValue ? (object)SupplierID.Value : DBNull.Value); 
                    Command.Parameters.AddWithValue("@EmployeeIDForCustodyID", EmployeeIDForCustodyID.HasValue ? (object)EmployeeIDForCustodyID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID.HasValue ? (object)EmployeeID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID.HasValue ? (object)ToBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Amount", Amount);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@FromBankAccountID", FromBankAccountID);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);

                    // Output parameter for the new transfer ID
                    SqlParameter newTransferIDParam = Command.Parameters.Add("@NewTransferID", SqlDbType.Int);
                    newTransferIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        NewTransferID = (int)newTransferIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return NewTransferID;
        }
        public static byte GetBankIDByName(string bankName)
        {
            byte bankID = 0; 

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetBankIDByNam", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@BankName", bankName);


                    SqlParameter bankIDParam = command.Parameters.Add("@BankID", SqlDbType.TinyInt);
                    bankIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        bankID = (byte)bankIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return bankID;
        }


        public static DataTable GetAllPreviousBankTransferFromMe()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousBankTransferFromMe", Connection))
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

        public static DataTable GetAllPreviousBankTransferFromMeByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousBankTransferFromMeByPage", Connection))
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
        public static DataTable GetAllPreviousBankTransferIncoming()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousBankTransferIncoming", Connection))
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

        public static DataTable GetAllPreviousBankTransferIncomingByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousBankTransferIncomingByPage", Connection))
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

        public static DataTable GetAllSalaryHistoryBankTransferForEmployeeByIDByPage(short PageNumber, short EmployeeID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSalaryHistoryBankTransferForEmployeeByID", Connection))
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
