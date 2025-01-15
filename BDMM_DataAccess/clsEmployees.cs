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
    public class clsEmployeeDataLayer
    {
        public static Int16 AddNewEmployee(short PositionID, string Name, string Phone, string Address, TimeSpan WorkStartTime, TimeSpan WorkEndTime, decimal NumberOfWorkingHours)
        {
            Int16 ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewEmployee", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@PhoneNumber", Phone);

                    if (string.IsNullOrEmpty(Address))
                        Command.Parameters.AddWithValue("@Address", DBNull.Value);
                    else
                        Command.Parameters.AddWithValue("@Address", Address);
                    

                    Command.Parameters.AddWithValue("@PositionID", PositionID);

                    Command.Parameters.AddWithValue("@WorkStartTime", WorkStartTime);
                    Command.Parameters.AddWithValue("@WorkEndTime", WorkEndTime); 
                    Command.Parameters.AddWithValue("@NumberOfWorkingHours", NumberOfWorkingHours);


                    SqlParameter outputIdParam = new SqlParameter("@NewEmployeeID", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.Output
                    };
                    Command.Parameters.Add(outputIdParam);

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        ID = Convert.ToInt16(outputIdParam.Value);
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }

        public static bool UpDateEmployee(Int16 EmployeeID,int PersonID,string Name , string Phone, string Address, short PositionID,Boolean isDelete, TimeSpan WorkStartTime, TimeSpan WorkEndTime, decimal NumberOfWorkingHours)
        {
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateEmployee", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Add parameters
                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    command.Parameters.AddWithValue("@PersonID", PersonID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@Phone", Phone);

                    if (!string.IsNullOrEmpty(Address))
                        command.Parameters.AddWithValue("@Address", Address);
                    else
                        command.Parameters.AddWithValue("@Address", DBNull.Value);
                    


                    command.Parameters.AddWithValue("@PositionID", PositionID);
                    command.Parameters.AddWithValue("@IsDelete", isDelete);

                    command.Parameters.AddWithValue("@WorkStartTime", WorkStartTime);
                    command.Parameters.AddWithValue("@WorkEndTime", WorkEndTime);
                    command.Parameters.AddWithValue("@NumberOfWorkingHours", NumberOfWorkingHours);


                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false; 
                    }

                }
            }
       
        }

        public static bool DeleteEmployee(Int16 EmployeeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteEmployee", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@EmployeeID", (object)EmployeeID ?? DBNull.Value);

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

        public static bool FindByIDEmployee(Int16 EmployeeID, ref int PersonID, ref short PositionID, ref Boolean IsActive, ref TimeSpan WorkStartTime, ref TimeSpan WorkEndTime, ref decimal NumberOfWorkingHours)
        {

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByEmployeeID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    try
                    {
                        Connection.Open();

                        // Output parameters
                        SqlParameter PersonIDParam = Command.Parameters.Add("@PersonID", SqlDbType.Int);
                        PersonIDParam.Direction = ParameterDirection.Output;

                        SqlParameter PositionIDParam = Command.Parameters.Add("@PositionID", SqlDbType.SmallInt);
                        PositionIDParam.Direction = ParameterDirection.Output;

                        SqlParameter IsActiveParam = Command.Parameters.Add("@IsActive", SqlDbType.Bit);
                        IsActiveParam.Direction = ParameterDirection.Output;

                        SqlParameter WorkStartTimeParam = Command.Parameters.Add("@WorkStartTime", SqlDbType.Time);
                        WorkStartTimeParam.Direction = ParameterDirection.Output;

                        SqlParameter WorkEndTimeParam = Command.Parameters.Add("@WorkEndTime", SqlDbType.Time);
                        WorkEndTimeParam.Direction = ParameterDirection.Output;

                        SqlParameter NumberOfWorkingHoursParam = Command.Parameters.Add("@NumberOfWorkingHours", SqlDbType.Decimal);
                        NumberOfWorkingHoursParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        // Handling output parameters
                        PersonID = PersonIDParam.Value != DBNull.Value ? Convert.ToInt32(PersonIDParam.Value) : -1;
                        PositionID = PositionIDParam.Value != DBNull.Value ? Convert.ToInt16(PositionIDParam.Value) : (short)0;
                        IsActive = IsActiveParam.Value != DBNull.Value ? Convert.ToBoolean(IsActiveParam.Value) : false;

                        // Convert SQL Time to C# TimeSpan
                        WorkStartTime = WorkStartTimeParam.Value != DBNull.Value ? (TimeSpan)WorkStartTimeParam.Value : TimeSpan.Zero;
                        WorkEndTime = WorkEndTimeParam.Value != DBNull.Value ? (TimeSpan)WorkEndTimeParam.Value : TimeSpan.Zero;

                        // Handle decimal for working hours
                        NumberOfWorkingHours = NumberOfWorkingHoursParam.Value != DBNull.Value ? Convert.ToDecimal(NumberOfWorkingHoursParam.Value) : 0;
                    }
                    catch (Exception ex)
                    {
                        return  false;
                    }
                }
            }
            return PersonID != -1;
        }



        public static bool IsEmployeeExist(Int16 EmployeeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsEmployeeExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@EmployeeID", (object)EmployeeID ?? DBNull.Value);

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
        public static bool IsEmployeeExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmployeeExistsByName", Connection))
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
 
        public static bool IsEmployeeExistsByPhone(string Phone)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmployeeExistsByPhone", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Phone", Phone);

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
        

      



        public static DataTable AllEmployee()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployees", Connection))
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

        public static DataTable AllEmployeeByPage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeesByPage", Connection))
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


        public static DataTable AllEmployeeByByPositionName(string PositionName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeesByPosition", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PositionName", PositionName);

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



        public static DataTable AllEmployeeInWorkByByPositionName(string PositionName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeesInWorkByPosition", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PositionName", PositionName);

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
        public static DataTable GetAllEmployeeInPosition(string PositionName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeesInPosition", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PositionName", PositionName);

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




        public static short GetEmployeeIDByName(string name)
        {
            short ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetEmployeeIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameter
                    command.Parameters.AddWithValue("@Name", name);

                    // Output parameter
                    command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();

                        command.ExecuteNonQuery();

                        // Check if the value is null
                        if (command.Parameters["@EmployeeID"].Value != DBNull.Value)
                        {
                            ID = (short)command.Parameters["@EmployeeID"].Value;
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


        public static DataTable GetAllEmployeeNameAndIDOnly()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllNameEmpployees", Connection))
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


        public static DataTable GetStatisticsForEmployeeAttendance(short Year, byte Mounth)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStatisticsForEmployeeAttendance", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Mounth", Mounth);
                    command.Parameters.AddWithValue("@Year", Year);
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
        public static DataTable GetEmployeeAttendanceRecord(short EmployeeID, short Year, byte Mounth)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllEmployeeAttendanceRecord", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    command.Parameters.AddWithValue("@Mounth", Mounth);
                    command.Parameters.AddWithValue("@Year", Year);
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

        public static DataTable GetAllDeletedEmployees()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedEmployees", Connection))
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
      
        public static bool RecoverEmployeeByID(short EmployeeID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_RecoverEmployeeByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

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


        public static bool IsEmployeeIsActive(short EmployeeID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsEmployeeIsActive", Connection))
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