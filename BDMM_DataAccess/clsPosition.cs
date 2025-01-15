using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;

namespace BDMM_DataAccess
{

    public class clsPositionDataLayer
    {
        public static int AddNewPosition(string Name, byte SectionsID, decimal? Salary, byte? NumberOfWorkingDays, byte? NumberOfVacationsDays, byte NumberOfWorkingHours)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewPosition", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@SectionID", SectionsID);

                    if (Salary.HasValue)
                        Command.Parameters.AddWithValue("@Salary", Salary);
                    else
                        Command.Parameters.AddWithValue("@Salary", DBNull.Value);

                    if (NumberOfWorkingDays.HasValue)
                        Command.Parameters.AddWithValue("@NumberOfWorkingDays", NumberOfWorkingDays);
                    else
                        Command.Parameters.AddWithValue("@NumberOfWorkingDays", DBNull.Value);

                    if (NumberOfVacationsDays.HasValue)
                        Command.Parameters.AddWithValue("@NumberOfVacationsDays", NumberOfVacationsDays);
                    else
                        Command.Parameters.AddWithValue("@NumberOfVacationsDays", DBNull.Value);


                    Command.Parameters.AddWithValue("@NumberOfWorkingHours", NumberOfWorkingHours);
                    

                    SqlParameter newPositionIDParam = Command.Parameters.Add("@NewPositionID", SqlDbType.Int);
                    newPositionIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (int)newPositionIDParam.Value;
                    }
                    catch (Exception ex)
                    {
      
                    }
                }
            }
            return ID;
        }


        public static bool UpdatePosition(short PositionID, string Name, byte SectionsID, decimal? Salary, byte? NumberOfWorkingDays, byte? NumberOfVacationsDays , byte NumberOfWorkingHours)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdatePosition", connection)) 
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PositionID", PositionID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@SectionsID", SectionsID);

                    if (Salary != null)
                        command.Parameters.AddWithValue("@Salary", Salary);
                    else
                        command.Parameters.AddWithValue("@Salary", DBNull.Value);

                    if (NumberOfWorkingDays != null)
                        command.Parameters.AddWithValue("@NumberOfWorkingDays", NumberOfWorkingDays);
                    else
                        command.Parameters.AddWithValue("@NumberOfWorkingDays", DBNull.Value);

                    if (NumberOfVacationsDays != null)
                        command.Parameters.AddWithValue("@NumberOfVacationsDays", NumberOfVacationsDays);
                    else
                        command.Parameters.AddWithValue("@NumberOfVacationsDays", DBNull.Value);


                    command.Parameters.AddWithValue("@NumberOfWorkingHours", NumberOfWorkingHours);
                    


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


        public static bool DeletePosition(short PositionID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeletePosition", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PositionID", PositionID);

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

      public static bool FindByIDPosition(short PositionID, ref string Name, ref byte SectionsID, ref Decimal? Salary, ref byte? NumberOfWorkingDays, ref byte? NumberOfVacationsDays, ref byte NumberOfWorkingHours)
{
    bool isFound = false;

    using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
    {
        using (SqlCommand Command = new SqlCommand("SP_FindByPositionID", Connection))
        {
            Command.CommandType = CommandType.StoredProcedure;

            Command.Parameters.AddWithValue("@PositionID", PositionID);
            try
            {
                Connection.Open();

                SqlParameter NameParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 100);
                NameParam.Direction = ParameterDirection.Output;

                SqlParameter SectionsIDParam = Command.Parameters.Add("@SectionsID", SqlDbType.TinyInt);
                SectionsIDParam.Direction = ParameterDirection.Output;

                SqlParameter SalaryParam = Command.Parameters.Add("@Salary", SqlDbType.Decimal);
                SalaryParam.Direction = ParameterDirection.Output;

                SqlParameter NumberOfWorkingDaysParam = Command.Parameters.Add("@NumberOfWorkingDays", SqlDbType.TinyInt);
                NumberOfWorkingDaysParam.Direction = ParameterDirection.Output;

                SqlParameter NumberOfVacationsDaysParam = Command.Parameters.Add("@NumberOfVacationsDays", SqlDbType.TinyInt);
                NumberOfVacationsDaysParam.Direction = ParameterDirection.Output;
                        
                SqlParameter NumberOfWorkingHoursParam = Command.Parameters.Add("@NumberOfWorkingHours", SqlDbType.TinyInt);
                        NumberOfWorkingHoursParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                Name = NameParam.Value != DBNull.Value ? NameParam.Value.ToString() : null;

                SectionsID = SectionsIDParam.Value != DBNull.Value ? Convert.ToByte(SectionsIDParam.Value) : (byte)0;
                Salary = SalaryParam.Value != DBNull.Value ? (decimal?)SalaryParam.Value : null;
                NumberOfWorkingDays = NumberOfWorkingDaysParam.Value != DBNull.Value ? Convert.ToByte(NumberOfWorkingDaysParam.Value) : (byte?)null;
                NumberOfVacationsDays = NumberOfVacationsDaysParam.Value != DBNull.Value ? Convert.ToByte(NumberOfVacationsDaysParam.Value) : (byte?)null;
                NumberOfWorkingHours = NumberOfWorkingHoursParam.Value != DBNull.Value ? Convert.ToByte(NumberOfWorkingHoursParam.Value) : (byte)0;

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


        public static bool IsPositionExist(short PositionID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsPositionExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@PositionID", (object)PositionID ?? DBNull.Value);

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

        public static bool IsPositionExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsPositionExistsByName", Connection))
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


        public static DataTable AllPosition()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPositions", Connection))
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

        public static DataTable AllPositionBySectionName(string SectionName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPositionBySectionName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SectionName", SectionName);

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


        public static short   GetPositionIDByName(string Position)
        {

            short positionID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPositionIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@PositionName", Position);

                    SqlParameter positionIDParam = new SqlParameter("@PositionID", SqlDbType.SmallInt);
                    positionIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(positionIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        positionID = (short)positionIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                       
                    }
                }
            }

            return positionID;
        }


        public static bool ISExistsPositionByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsPositionExistsByName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Name", (object)Name ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.NVarChar)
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