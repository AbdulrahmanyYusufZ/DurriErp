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
    public class clsCarDataLayer
    {
        public static Int16 AddNewCar(Int16 EmployeeID, string Brand, string ReleaseDate, string Note)
        {
            short ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewCar", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);

                    Command.Parameters.AddWithValue("@Brand", Brand);

                    Command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);


                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);


                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewCarID", SqlDbType.SmallInt);
                    newClientIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();
                        ID = (short)newClientIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return ID;
        }


        public static bool UpdateCar(Int16 CarID, Int16 EmployeeID, string Brand, string ReleaseDate, string Note)
        {

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateCar", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CarID", CarID);
                    Command.Parameters.AddWithValue("@EmployeeID", EmployeeID);
                    Command.Parameters.AddWithValue("@Brand", Brand);
                    Command.Parameters.AddWithValue("@ReleaseDate", ReleaseDate);

                    if (string.IsNullOrEmpty(Note))
                        Command.Parameters.AddWithValue("@Note", DBNull.Value);
                    else
                       Command.Parameters.AddWithValue("@Note", Note);

                  
                    try
                    {
                        Connection.Open();
                        int rowsAffected = Command.ExecuteNonQuery();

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
        public static bool DeleteCar(Int16 CarID)
        {

            
                bool isDeleted = false;

                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_DeleteCar", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@CarID", CarID);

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

        public static bool FindByIDCar(Int16 CarID, ref Int16 EmployeeID, ref string Brand, ref string ReleaseDate, ref string Note)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByCarID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@CarID", CarID);

                    SqlParameter EmployeeIDParam = Command.Parameters.Add("@EmployeeID", SqlDbType.SmallInt);
                    EmployeeIDParam.Direction = ParameterDirection.Output;

                    SqlParameter BrandParam = Command.Parameters.Add("@Brand", SqlDbType.NVarChar, 100);
                    BrandParam.Direction = ParameterDirection.Output;

                    SqlParameter ReleaseDateParam = Command.Parameters.Add("@ReleaseDate", SqlDbType.NVarChar, 4);
                    ReleaseDateParam.Direction = ParameterDirection.Output;

                    SqlParameter NoteParam = Command.Parameters.Add("@Note", SqlDbType.NVarChar, 200);
                    NoteParam.Direction = ParameterDirection.Output;


                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        EmployeeID = EmployeeIDParam.Value != DBNull.Value ? Convert.ToInt16(EmployeeIDParam.Value) : (short)0;
                        Brand = BrandParam.Value != DBNull.Value ? BrandParam.Value.ToString() : null;
                        ReleaseDate = ReleaseDateParam.Value != DBNull.Value ? ReleaseDateParam.Value.ToString() : null;
                        Note = NoteParam.Value != DBNull.Value ? NoteParam.Value.ToString() : null;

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


   
        public static DataTable AllCars()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllCars", Connection))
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
        public static DataTable AllTransportAdjustments()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllTransportationExpensesDueFromSuppliers", Connection))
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
        
        public static DataTable GetAllPreviousTransportationsForOrder()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousTransportationsForOrder", Connection))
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

        public static DataTable GetAllPreviousTransportationsForOrderByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousTransportationsForOrderByPage", Connection))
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

        public static DataTable GetAllPreviousTransportationsForSales()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousTransportationsForSales", Connection))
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

        public static DataTable GetAllPreviousTransportationsForSalesByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPreviousTransportationsForSalesByPage", Connection))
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




        public static decimal GetTotalTransportationsExpensesForOrders(short SupplierID)
        {
            decimal Amount = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTotalTransportationsExpensesForOrders", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);


                    // Define the output parameter
                    SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                    {
                        Precision = 11,
                        Scale = 2,
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(amountParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve the output parameter value after execution
                        Amount = (decimal)command.Parameters["@Amount"].Value;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception (optional)
                    }
                }
            }

            return Amount;
        }
        public static decimal GetTotalTransportationsExpensesForOrdersInThisYear(short SupplierID)
        {
            decimal Amount = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTotalTransportationsExpensesForOrdersInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);


                    // Define the output parameter
                    SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                    {
                        Precision = 11,
                        Scale = 2,
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(amountParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve the output parameter value after execution
                        Amount = (decimal)command.Parameters["@Amount"].Value;
                    }
                    catch (Exception ex)
                    {
                        // Handle exception (optional)
                    }
                }
            }

            return Amount;
        }


    }
}
