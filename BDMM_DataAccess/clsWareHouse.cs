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
    public class clsWareHousDataLayer
    {
        public static int AddNewWareHous(string Name, Int16 EmployeeID, string PhoneNumber, string Address)
        {
              int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewWareHouse", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                    Command.Parameters.AddWithValue("@Address", Address);
                  

                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewWareHouseID", SqlDbType.Int);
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

        public static bool UpDateWareHous(Int16 WareHouseID, string Name, Int16 EmployeeID, string PhoneNumber, string Address)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateWareHouse", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@WareHouseID", WareHouseID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                    command.Parameters.AddWithValue("@Address", Address);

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

        public static bool DeleteWareHous(Int16 WareHouseID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteWareHouse", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@WareHouseID", WareHouseID);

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

        public static bool FindByIDWareHous(Int16 WareHouseID, ref string Name, ref Int16 EmployeeID, ref string PhoneNumber, ref string Address)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByWareHouseID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@WareHouseID", WareHouseID);
                    try
                    {
                        Connection.Open();

                        SqlParameter NameParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 150);
                        NameParam.Direction = ParameterDirection.Output;

                        SqlParameter EmployeeIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt);
                        EmployeeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter PhoneNumberParam = Command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20);
                        PhoneNumberParam.Direction = ParameterDirection.Output;


                        SqlParameter AddressParam = Command.Parameters.Add("@Address", SqlDbType.NVarChar, 200);
                        AddressParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        Name = NameParam.Value != DBNull.Value ? NameParam.Value.ToString() : null;
                        EmployeeID = EmployeeIDParam.Value != DBNull.Value ? Convert.ToInt16(EmployeeIDParam.Value) : (short)0;

                        PhoneNumber = PhoneNumberParam.Value != DBNull.Value ? PhoneNumberParam.Value.ToString() : null;

                        Address = AddressParam.Value != DBNull.Value ? AddressParam.Value.ToString() : null;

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

        public static bool IsWareHousExist(short WareHouseID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsWareHouseExists", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@WareHouseID", WareHouseID);

                        SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                        {
                            Direction = ParameterDirection.ReturnValue
                        };
                        Command.Parameters.Add(returnParameter);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isFound = (short)returnParameter.Value == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                isFound = false;
            }

            return isFound;
        }

        public static DataTable GetAllWareHouses()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllWareHouse", Connection))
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



        public static DataTable GetAllWareHousesWithinventoryCost()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllWareHouseWithinventoryCost", Connection))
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

        public static bool ISExistsWareHousByName(string Name)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsWareHouseExistsByName", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@Name", Name ?? (object)DBNull.Value);

                        SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.ReturnValue
                        };
                        Command.Parameters.Add(returnParameter);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isFound = (int)returnParameter.Value == 1;
                    }
                }
            }
            catch (Exception ex)
            {
                isFound = false;
            }

            return isFound;
        }



        public static DataTable GetAllWareHousesNonExistentInProductByProductID(string ProductName)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllWareHousesNonExistentInProductByProductID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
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
