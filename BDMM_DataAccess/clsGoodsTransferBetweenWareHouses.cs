using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsGoodsTransferBetweenWareHouseDataLayer
    {
        public static int AddNewGoodsTransferBetweenWareHouse(string invoiceString, string SourceOfTheGoodsString, short CountOfInvoiceRows, short? RowsCountOfSourceOfTheGoods, string SourceWarehouseName, string ToWarehouseName, Int16 UserID)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewGoodsTransferBetweenWareHouse", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@InvoiceString", invoiceString);
                    command.Parameters.AddWithValue("@SourceOfTheGoodsString", string.IsNullOrEmpty(SourceOfTheGoodsString) ? (object)DBNull.Value : SourceOfTheGoodsString);
                    command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    command.Parameters.AddWithValue("@RowsCountOfSourceOfTheGoods", RowsCountOfSourceOfTheGoods.HasValue ? (object)RowsCountOfSourceOfTheGoods.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@SourceWarehouseName", SourceWarehouseName);
                    command.Parameters.AddWithValue("@ToWarehouseName", ToWarehouseName);
                    command.Parameters.AddWithValue("@UserID", UserID);


                    SqlParameter newProductIDParam = command.Parameters.Add("@NewpurchasesInvoiceID", SqlDbType.Int);
                    newProductIDParam.Direction = ParameterDirection.Output;
                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        ID = (int)newProductIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }
            return ID;
        }

        public static bool UpDateGoodsTransferBetweenWareHouse(int GoodsTransferID, DateTime TransferDate, Int16 SourceWarehouseID, Int16 ToWarehouseID, Int16 UserID)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateGoodsTransferBetweenWareHouse", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@GoodsTransferID", GoodsTransferID);

                    Command.Parameters.AddWithValue("@TransferDate", TransferDate);

                    Command.Parameters.AddWithValue("@SourceWarehouseID", SourceWarehouseID);

                    Command.Parameters.AddWithValue("@ToWarehouseID", ToWarehouseID);

                    Command.Parameters.AddWithValue("@UserID", UserID);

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

        public static bool DeleteGoodsTransferBetweenWareHouse(int GoodsTransferID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteGoodsTransferBetweenWareHouse", Connection))
                {
                //    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@GoodsTransferBetweenWareHouseID", (object)GoodsTransferBetweenWareHouseID ?? DBNull.Value);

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

        public static bool FindByIDGoodsTransferBetweenWareHouse(int GoodsTransferID, ref DateTime TransferDate, ref Int16 SourceWarehouseID, ref Int16 ToWarehouseID, ref Int16 UserID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByGoodsTransferBetweenWareHouseID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@GoodsTransferID", GoodsTransferID);
                    try
                    {
                        Connection.Open();

                   //     SqlParameter TransferDateParam = Command.Parameters.Add("@TransferDate", SqlDbType.DatTime);
                   //     TransferDateParam.Direction = ParameterDirection.Output;

                        SqlParameter SourceWarehouseIDParam = Command.Parameters.Add("@SourceWarehouseID", SqlDbType.SmallInt);
                        SourceWarehouseIDParam.Direction = ParameterDirection.Output;

                        SqlParameter ToWarehouseIDParam = Command.Parameters.Add("@ToWarehouseID", SqlDbType.SmallInt);
                        ToWarehouseIDParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDParam = Command.Parameters.Add("@UserID", SqlDbType.SmallInt);
                        UserIDParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                    //    TransferDate = TransferDateParam.Value != DBNull.Value ? Convert.ToDateTime(TransferDateParam.Value) : DateTime.MinValue;
                        ;
                   ////     SourceWarehouseID = SourceWarehouseIDParam.Value != DBNull.Value ? Convert.ToInt16(SourceWarehouseIDParam.Value) : 0;
                   //     ToWarehouseID = ToWarehouseIDParam.Value != DBNull.Value ? Convert.ToInt16(ToWarehouseIDParam.Value) : 0;
                    //    UserID = UserIDParam.Value != DBNull.Value ? Convert.ToInt16(UserIDParam.Value) : 0;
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

        public static bool IsGoodsTransferBetweenWareHouseExist(int GoodsTransferID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsGoodsTransferBetweenWareHouseExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                  //  Command.Parameters.AddWithValue("@GoodsTransferBetweenWareHouseID", (object)GoodsTransferBetweenWareHouseID ?? DBNull.Value);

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

        public static DataTable AllGoodsTransferBetweenWareHouse()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllGoodsTransferBetweenWareHouses", Connection))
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

        public static DataTable GetAllHistoryGoodsTransferBetweenWareHousesByPage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryGoodsTransferBetweenWareHousesByPage", Connection))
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

        public static DataTable GetAllHistoryGoodsTransferBetweenWareHouses()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryGoodsTransferBetweenWareHouses", Connection))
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
        
        public static DataTable GetAllInvoiceTransferBetweenWareHousesByTransferID(int GoodsTransferID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllInvoiceTransferBetweenWareHousesByTransferID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("GoodsTransferID", GoodsTransferID);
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
