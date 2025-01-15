using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsTransportationExpenseDataLayer
    {
        public static int AddNewTransportationsExpense(int OrderID, Int16 CarID, Decimal Price, DateTime DeliveryDate)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewTransportationsExpense", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@OrderID", OrderID);

                    Command.Parameters.AddWithValue("@CarID", CarID);

                    Command.Parameters.AddWithValue("@Price", Price);

                    Command.Parameters.AddWithValue("@DeliveryDate", DeliveryDate);
                    SqlParameter outputIdParam = new SqlParameter("@NewTransportationsExpenseID", SqlDbType.Int)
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

        public static bool UpDateTransportationsExpense(int TransportationExpensesID, int OrderID, Int16 CarID, Decimal Price, DateTime DeliveryDate)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateTransportationsExpense", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@TransportationExpensesID", TransportationExpensesID);

                    Command.Parameters.AddWithValue("@OrderID", OrderID);

                    Command.Parameters.AddWithValue("@CarID", CarID);

                    Command.Parameters.AddWithValue("@Price", Price);

                    Command.Parameters.AddWithValue("@DeliveryDate", DeliveryDate);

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

        public static bool DeleteTransportationsExpense(int TransportationExpensesID)
        {

            return false;

        }

        public static bool FindByIDTransportationsExpense(int TransportationExpensesID, ref int OrderID, ref Int16 CarID, ref Decimal Price, ref DateTime DeliveryDate)
        {
            bool isFound = false;

           
            return isFound;
        }

        public static bool IsTransportationsExpenseExist(int TransportationExpensesID)
        {
            bool isFound = false;

            return isFound;
        }

        public static DataTable AllTransportationsExpense()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllTransportationsExpenses", Connection))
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
