using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace BDMM_DataAccess
{
    public class clsUserDataLayer
    {
        public static int AddNewUser(Int16 EmployeeID, string UserName, string Password, Boolean IsActive, long Permission)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@UserName", UserName);

                    Command.Parameters.AddWithValue("@Password", Password);

                    Command.Parameters.AddWithValue("@IsActive", IsActive);

                    Command.Parameters.AddWithValue("@Permission", Permission);

                    SqlParameter outputIdParam = Command.Parameters.Add("@NewUserID", SqlDbType.Int);
                    outputIdParam.Direction = ParameterDirection.Output;
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)outputIdParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return ID;
        }
    

        public static bool UpDateUser(Int16 UserID, Int16 EmployeeID, string UserName, string Password, Boolean IsActive, long Permission)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@UserName", UserName);

                    Command.Parameters.AddWithValue("@Password", Password);

                    Command.Parameters.AddWithValue("@IsActive", IsActive);

                    Command.Parameters.AddWithValue("@Permission", Permission);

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

        public static bool DeleteUser(Int16 UserID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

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

        public static bool FindByIDUser(string UserName, ref Int16 EmployeeID, ref Int16 UserID, ref string Password, ref Boolean IsActive, ref long Permission)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByUserName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@UserName", UserName);
                    try
                    {
                        Connection.Open();

                        SqlParameter EmployeeIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt);
                        EmployeeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDParam = Command.Parameters.Add("@UserID", SqlDbType.SmallInt);
                        UserIDParam.Direction = ParameterDirection.Output;

                        SqlParameter PasswordParam = Command.Parameters.Add("@Password", SqlDbType.NVarChar, 40);
                        PasswordParam.Direction = ParameterDirection.Output;

                        SqlParameter IsActiveParam = Command.Parameters.Add("@IsActive", SqlDbType.Bit);
                        IsActiveParam.Direction = ParameterDirection.Output;

                        SqlParameter PermissionParam = Command.Parameters.Add("@Permission", SqlDbType.BigInt);
                        PermissionParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        EmployeeID = EmployeeIDParam.Value != DBNull.Value ? Convert.ToInt16(EmployeeIDParam.Value) : (Int16)0;
                        UserID = UserIDParam.Value != DBNull.Value ? Convert.ToInt16(UserIDParam.Value) : (Int16)0;
                        Password = PasswordParam.Value != DBNull.Value ? PasswordParam.Value.ToString() : null;
                        IsActive = IsActiveParam.Value != DBNull.Value ? Convert.ToBoolean(IsActiveParam.Value) : false;
                        Permission = PermissionParam.Value != DBNull.Value ? Convert.ToInt64(PermissionParam.Value) : 0L;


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


        public static bool IsUserExist(Int16 UserID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsUserExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@UserID", (object)UserID ?? DBNull.Value);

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

        public static DataTable AllUser()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllUsers", Connection))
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

        public static DataTable AllUserByUserName(string StartsWith)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllUsersByUserName", Connection))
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

        

        public static bool IsEmployeeIsUser(short EmployeeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmployeeIsUser", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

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

        public static bool IsUserNameExsit(string UserName)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsUserNameIsExsit", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@UserName",  UserName);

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

        public static short GetUserIDByUserName(string UserName)
        {
            short ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserIDByUserName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@UserName", UserName);

                    // Output parameter
                    command.Parameters.Add("@UserID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();

                        command.ExecuteNonQuery();

                        // Check if the value is null
                        if (command.Parameters["@UserID"].Value != DBNull.Value)
                        {
                            ID = (short)command.Parameters["@UserID"].Value;
                        }
                        else
                        {
                            ID = -1; // Assign a default value if NULL
                        }
                    }
                    catch (SqlException ex)
                    {
                        ID = -1;
                    }
                }
            }

            return ID;
        }
 

        public static string GetUserNameByUserID(short UserID)
        {
            string UserName = "";

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetUserNameByUserID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);

                    SqlParameter bankNameParam = new SqlParameter("@UserName", SqlDbType.NVarChar, 40);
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

        public static int AddNewPaymentReminders(
      decimal amount,
      byte paymentDeadlineType,
      int paymentDeadlineID,
      DateTime paymentDeadline,
      bool paymentOrReceipt,
      short userID,
      string note)
        {
            int newReminderID = -1;
             
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewPaymentReminders", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters to match the stored procedure
                    command.Parameters.AddWithValue("@Amount", amount);
                    command.Parameters.AddWithValue("@PaymentDeadlineType", paymentDeadlineType);
                    command.Parameters.AddWithValue("@PaymentDeadlineID", paymentDeadlineID);
                    command.Parameters.AddWithValue("@PaymentDeadline", paymentDeadline);
                    command.Parameters.AddWithValue("@PaymentOrReceipt", paymentOrReceipt);
                    command.Parameters.AddWithValue("@UserID", userID);
                    command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note) ? (object)DBNull.Value : note);
                     
                    SqlParameter newReminderIDParam = new SqlParameter("@NewReminderID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(newReminderIDParam);

                    try
                    { 
                        connection.Open();
                        command.ExecuteNonQuery(); 
                        newReminderID = (int)newReminderIDParam.Value;
                    }
                    catch (Exception ex)
                    { 
                    }
                }
            }

            return newReminderID;
        }


        public static DataTable  GetAllPaymentReminders(bool PaymentsOrRevenues)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPaymentReminders", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PaymentsOrRevenues", PaymentsOrRevenues);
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

        public static bool DeletePaymentReminders(int PaymentReminderID)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeletePaymentReminder", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@PaymentReminderID", PaymentReminderID); 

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


        public static bool FindHomeScreenData(
      ref string TotalEmployee,
      ref string TotalSupplier,
      ref string TotalClient,
      ref string PaymentReminders,
      ref string RevenueReminder,
      ref string TotalSales,
      ref string TotalOrders,
      ref string TotalIncomingActiveCheck,
      ref string TotalIncomingActiveCheckNow,
      ref string TotalActiveChecksSent,
      ref string TotalActivechecksSentNow)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_FindHomeScreenData", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Output parameters
                    command.Parameters.Add(new SqlParameter("@TotalEmployee", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalSupplier", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalClient", SqlDbType.NVarChar, 6) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@PaymentReminders", SqlDbType.NVarChar, 6) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@RevenueReminder", SqlDbType.NVarChar, 6) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalSales", SqlDbType.NVarChar, 12) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalOrders", SqlDbType.NVarChar, 12) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalIncomingActiveCheck", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalIncomingActiveCheckNow", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalActiveChecksSent", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });
                    command.Parameters.Add(new SqlParameter("@TotalActivechecksSentNow", SqlDbType.NVarChar, 5) { Direction = ParameterDirection.Output });

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();
                         
                        TotalEmployee = command.Parameters["@TotalEmployee"].Value.ToString();
                        TotalSupplier = command.Parameters["@TotalSupplier"].Value.ToString();
                        TotalClient = command.Parameters["@TotalClient"].Value.ToString();
                        PaymentReminders = command.Parameters["@PaymentReminders"].Value.ToString();
                        RevenueReminder = command.Parameters["@RevenueReminder"].Value.ToString();
                        TotalSales = command.Parameters["@TotalSales"].Value.ToString();
                        TotalOrders = command.Parameters["@TotalOrders"].Value.ToString();
                        TotalIncomingActiveCheck = command.Parameters["@TotalIncomingActiveCheck"].Value.ToString();
                        TotalIncomingActiveCheckNow = command.Parameters["@TotalIncomingActiveCheckNow"].Value.ToString();
                        TotalActiveChecksSent = command.Parameters["@TotalActiveChecksSent"].Value.ToString();
                        TotalActivechecksSentNow = command.Parameters["@TotalActivechecksSentNow"].Value.ToString();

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

        public static bool BackupDatabase(string backupPath)
        { 
            string connectionString = clsDataAccessSettings.ConnectionString;

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_BackupDatabase", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                     
                    command.Parameters.AddWithValue("@BackupPath", backupPath);

                    try
                    {
                        connection.Open(); 
                        command.ExecuteNonQuery();
                         
                        return true;
                    }
                    catch (SqlException sqlEx)
                    {
 
                    }
                    catch (Exception ex)
                    {
 
                    }
                    finally
                    {
 
                        if (connection.State == ConnectionState.Open)
                        {
                            connection.Close();
                        }
                    }
                     
                    return false;
                }
            }
        }
        public static bool RestoreDatabase(string databaseName, string backupFilePath)
        {
            string connStringDev = $"Server=.;Database=master;User Id=sa;Password=sa123456;";
            string connStringExpress = $"Server=.\\SQLEXPRESS;Database=master;User Id=sa;Password=sa123456;";

            string[] connectionStrings = new string[] { connStringDev, connStringExpress };

            foreach (var connStr in connectionStrings)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();

                        // التحقق من وجود قاعدة البيانات مسبقًا
                        string checkDbQuery = $"SELECT COUNT(*) FROM sys.databases WHERE name = '{databaseName}'";
                        using (SqlCommand checkDbCmd = new SqlCommand(checkDbQuery, conn))
                        {
                            int dbExists = (int)checkDbCmd.ExecuteScalar();

                            if (dbExists > 0)
                            {
                      //          Console.WriteLine($"ℹ️ قاعدة البيانات '{databaseName}' موجودة بالفعل.");
                                return true; // لا حاجة للاستعادة
                            }
                        }

                        // تنفيذ الاستعادة
                        string restoreSql = $@"
                        USE master;
                        RESTORE DATABASE [{databaseName}]
                        FROM DISK = N'{backupFilePath}'
                        WITH REPLACE, RECOVERY;
                    ";

                        using (SqlCommand restoreCmd = new SqlCommand(restoreSql, conn))
                        {
                            restoreCmd.ExecuteNonQuery();
                        }

                        Console.WriteLine($"✅ تم استعادة قاعدة البيانات '{databaseName}' بنجاح.");
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    //     Console.WriteLine($"⚠️ فشل الاتصال أو الاستعادة باستخدام: {connStr}");
                    //       Console.WriteLine($"الخطأ: {ex.Message}");
                    // ننتقل للتجربة التالية
                }
            }

            //  Console.WriteLine("❌ فشل في الاتصال بأي مثيل لـ SQL Server أو تنفيذ الاستعادة.");
            return false;
        }
        public static string GetDefaultPathForBackup()
        {
            string UserName = "";

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDefaultPathForBackup", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    SqlParameter bankNameParam = new SqlParameter("@backupPath", SqlDbType.NVarChar, 150);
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
