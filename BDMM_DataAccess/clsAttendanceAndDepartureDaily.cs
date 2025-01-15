using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;
namespace BDMM_DataAccess
{
    public class clsAttendanceAndDepartureDailDataLayer
    {
        public static int AddNewAttendanceAndDepartureDail(int MainAttendanceID, Int16 EmployeeID, DateTime AttendanceDate, DateTime TimeIn, DateTime TimeOut, Int16 UserIDForEntry, DateTime EntryDate, DateTime ExitDate, Int16 UserIDForExit)
        {
            int ID = -1;
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewAttendanceAndDepartureDail", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MainAttendanceID", MainAttendanceID);
                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@AttendanceDate", AttendanceDate);

                    Command.Parameters.AddWithValue("@TimeIn", TimeIn);


                    if (TimeOut != null)
                    {
                        Command.Parameters.AddWithValue("@TimeOut", TimeOut);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@TimeOut", System.DBNull.Value);
                    }

                    Command.Parameters.AddWithValue("@UserIDForEntry", UserIDForEntry);

                    Command.Parameters.AddWithValue("@EntryDate", EntryDate);

                    Command.Parameters.AddWithValue("@ExitDate", ExitDate);


                    if (UserIDForExit != null)
                    {
                        Command.Parameters.AddWithValue("@UserIDForExit", UserIDForExit);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@UserIDForExit", System.DBNull.Value);
                    }
                    SqlParameter outputIdParam = new SqlParameter("@NewAttendanceAndDepartureDailID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    Command.Parameters.Add(outputIdParam);

                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteNonQuery();


                        ID = (int)Command.Parameters["@NewPersonID"].Value;



                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return ID;
        }
        public static bool UpDateAttendanceAndDepartureDail(int AttendanceAndDepartureDailyID, int MainAttendanceID, Int16 EmployeeID, DateTime AttendanceDate, DateTime TimeIn, DateTime TimeOut, Int16 UserIDForEntry, DateTime EntryDate, DateTime ExitDate, Int16 UserIDForExit)
        {
            int rowsAffected = 0;
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateAttendanceAndDepartureDail", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@AttendanceAndDepartureDailyID", AttendanceAndDepartureDailyID);
                    Command.Parameters.AddWithValue("@MainAttendanceID", MainAttendanceID);

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@AttendanceDate", AttendanceDate);

                    Command.Parameters.AddWithValue("@TimeIn", TimeIn);


                    if (TimeOut != null)
                    {
                        Command.Parameters.AddWithValue("@TimeOut", TimeOut);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@TimeOut", System.DBNull.Value);
                    }

                    Command.Parameters.AddWithValue("@UserIDForEntry", UserIDForEntry);

                    Command.Parameters.AddWithValue("@EntryDate", EntryDate);

                    Command.Parameters.AddWithValue("@ExitDate", ExitDate);


                    if (UserIDForExit != null)
                    {
                        Command.Parameters.AddWithValue("@UserIDForExit", UserIDForExit);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@UserIDForExit", System.DBNull.Value);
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

        public static bool FindByIDAttendanceAndDepartureDail(int AttendanceAndDepartureDailyID, ref int MainAttendanceID, ref Int16 EmployeeID, ref DateTime AttendanceDate, ref DateTime TimeIn, ref DateTime TimeOut, ref Int16 UserIDForEntry, ref DateTime EntryDate, ref DateTime ExitDate, ref Int16 UserIDForExit)
        {
            bool isFound = false;
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByAttendanceAndDepartureDailID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@AttendanceAndDepartureDailyID", AttendanceAndDepartureDailyID);
                    try
                    {
                        Connection.Open();

                        SqlParameter MainAttendanceIDParam = Command.Parameters.Add("@MainAttendanceID", SqlDbType.Int);
                        MainAttendanceIDParam.Direction = ParameterDirection.Output;

                        SqlParameter EmployeeIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt);
                        EmployeeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter AttendanceDateParam = Command.Parameters.Add("@AttendanceDate", SqlDbType.Date);
                        AttendanceDateParam.Direction = ParameterDirection.Output;

                        SqlParameter TimeInParam = Command.Parameters.Add("@TimeIn", SqlDbType.Time);
                        TimeInParam.Direction = ParameterDirection.Output;

                        SqlParameter TimeOutParam = Command.Parameters.Add("@TimeOut", SqlDbType.Time);
                        TimeOutParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDForEntryParam = Command.Parameters.Add("@UserIDForEntry", SqlDbType.SmallInt);
                        UserIDForEntryParam.Direction = ParameterDirection.Output;

                        SqlParameter EntryDateParam = Command.Parameters.Add("@EntryDate", SqlDbType.Time);
                        EntryDateParam.Direction = ParameterDirection.Output;

                        SqlParameter ExitDateParam = Command.Parameters.Add("@ExitDate", SqlDbType.Time);
                        ExitDateParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDForExitParam = Command.Parameters.Add("@UserIDForExit", SqlDbType.SmallInt);
                        UserIDForExitParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        MainAttendanceID = MainAttendanceIDParam.Value != DBNull.Value ? Convert.ToInt32(MainAttendanceIDParam.Value) : 0;
                     //   EmployeeID = EmployeeIDParam.Value != DBNull.Value ? Convert.ToInt16(EmployeeIDParam.Value) : 0;
                        AttendanceDate = AttendanceDateParam.Value != DBNull.Value ? Convert.ToDateTime(AttendanceDateParam.Value) : DateTime.MinValue;

                        TimeIn = TimeInParam.Value != DBNull.Value ? Convert.ToDateTime(TimeInParam.Value) : DateTime.MinValue;

                        TimeOut = TimeOutParam.Value != DBNull.Value ? Convert.ToDateTime(TimeOutParam.Value) : DateTime.MinValue;

                //        UserIDForEntry = UserIDForEntryParam.Value != DBNull.Value ? Convert.ToInt16(UserIDForEntryParam.Value) : 0;
                        EntryDate = EntryDateParam.Value != DBNull.Value ? Convert.ToDateTime(EntryDateParam.Value) : DateTime.MinValue;

                        ExitDate = ExitDateParam.Value != DBNull.Value ? Convert.ToDateTime(ExitDateParam.Value) : DateTime.MinValue;

                   //     UserIDForExit = UserIDForExitParam.Value != DBNull.Value ? Convert.ToInt16(UserIDForExitParam.Value) : 0;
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

     
        public static DataTable GetAllEmployeeForAttendanceAndDeparture()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDailyAttendanceScheduleForEmployees", Connection))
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




        public static DataTable GetAllEmployeeAttendanceScheduleNow()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeeAttendanceScheduleNow", Connection))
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
        
  public static DataTable GetAllYourFurloughedEmployeesToday()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllYourFurloughedEmployeesToday", Connection))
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
        public static DataTable GetAllDailyAttendanceScheduleOfAbsentEmployees()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDailyAttendanceScheduleOfAbsentEmployees", Connection))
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



        public static bool InsertToDaysDate(bool IsItAWorkingDay)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_InsertWithTodaysDate", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@IsItAWorkingDay", IsItAWorkingDay);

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
        public static bool GetTodaysStatusIfItIsAWorkingDay()
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_GetTodaysStatusIfItIsAWorkingDay", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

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


        public static bool RecordingEmployeeAttendance(string EmployeesIDString, short RowsCount,short UserID)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ExecuteRecordingEmployeeAttendance", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@InvoiceString", EmployeesIDString);
                    Command.Parameters.AddWithValue("@RowsCount", RowsCount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    SqlParameter newProductIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.Int);
                    newProductIDParam.Direction = ParameterDirection.Output;
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newProductIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return  ID != -1;
        }
        
         public static bool RegisteringEmployeesDeparture(string EmployeesIDString, short RowsCount, short UserID)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_ExecuteRegisteringEmployeesDeparture", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@InvoiceString", EmployeesIDString);
                    Command.Parameters.AddWithValue("@RowsCount", RowsCount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    SqlParameter newProductIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.Int);
                    newProductIDParam.Direction = ParameterDirection.Output;
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newProductIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return ID != -1;
        }

        public static bool IsEmployeePresentAtWorkNow(short EmployeeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmployeePresentAtWorkNow", Connection))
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



    }
}
