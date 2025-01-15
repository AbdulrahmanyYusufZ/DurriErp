using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsVacationsRecordDataLayer
    {
        public static int AddNewVacationsRecord(Int16 EmployeeID, DateTime StartDate, DateTime EndDate)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewVacationRecord", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    Command.Parameters.AddWithValue("@StartDate", StartDate);
                    Command.Parameters.AddWithValue("@EndDate", EndDate);

                    SqlParameter newClientIDParam = Command.Parameters.Add("@VacationsRecordID", SqlDbType.Int);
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





        public static bool UpDateVacationsRecord(int VacationsRecordID, short EmployeeID, DateTime StartDate, DateTime EndDate, DateTime ActualReturnDate)
        {


            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateVacationRecord", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@VacationsRecordID", VacationsRecordID);

                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@StartDate", StartDate);

                    Command.Parameters.AddWithValue("@EndDate", EndDate);

                    if (ActualReturnDate != DateTime.MinValue)
                    {
                        Command.Parameters.AddWithValue("@ActualReturnDate", ActualReturnDate);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@ActualReturnDate", System.DBNull.Value);
                    }
                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }

        }

        public static bool CancleVacation(int VacationRecordID)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_CancleVacationByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@VacationRecordID", VacationRecordID);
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



        public static bool FindByIDVacationsRecord(int VacationsRecordID, ref short EmployeeID, ref DateTime StartDate, ref DateTime EndDate, ref DateTime ActualReturnDate)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByVacationRecordID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@VacationsRecordID", VacationsRecordID);
                    try
                    {
                        Connection.Open();

                        SqlParameter EmployeeIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt);
                        EmployeeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter StartDateParam = Command.Parameters.Add("@StartDate", SqlDbType.Date);
                        StartDateParam.Direction = ParameterDirection.Output;

                        SqlParameter EndDateParam = Command.Parameters.Add("@EndDate", SqlDbType.Date);
                        EndDateParam.Direction = ParameterDirection.Output;

                        SqlParameter ActualReturnDateParam = Command.Parameters.Add("@ActualReturnDate", SqlDbType.Date);
                        ActualReturnDateParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();
                        EmployeeID = Convert.ToInt16(Command.Parameters["@EmployeeID"].Value);

                        StartDate = Convert.ToDateTime(Command.Parameters["@StartDate"].Value);
                        EndDate = Convert.ToDateTime(Command.Parameters["@EndDate"].Value);

                        ActualReturnDate = ActualReturnDateParam.Value != DBNull.Value ? Convert.ToDateTime(ActualReturnDateParam.Value) : DateTime.MinValue;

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

        public static bool IsVacationsRecordExist(int VacationsRecordID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsVacationsRecordExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@VacationsRecordID", (object)VacationsRecordID ?? DBNull.Value);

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

        public static DataTable AllVacationsRecordByBage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCurrentEmployeesInVacationsByPage", Connection))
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

        public static DataTable AllVacationsRecord()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCurrentEmployeesInVacations", Connection))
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




        public static DataTable AllVacationsPreviousRecordHistoryByPage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousEmployeesInVacationsByPage", Connection))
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

        public static DataTable AllVacationsPreviousRecordHistory()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousEmployeesInVacations", Connection))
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





    }
}
