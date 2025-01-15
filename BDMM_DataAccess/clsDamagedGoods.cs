using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BDMM_DataAccess
{
    public class clsDamagedGoodDataLayer
    {
    

        public static int AddNewDamagedGood(string invoiceString, string SourceOfTheGoodsString, short CountOfInvoiceRows, short? RowsCountOfSourceOfTheGoods, string WareHouse, Int16 UserID)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_AddNewDamagedGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@InvoiceString", invoiceString);
                    command.Parameters.AddWithValue("@SourceOfTheGoodsString", string.IsNullOrEmpty(SourceOfTheGoodsString) ? (object)DBNull.Value : SourceOfTheGoodsString);
                    command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    command.Parameters.AddWithValue("@RowsCountOfSourceOfTheGoods", RowsCountOfSourceOfTheGoods.HasValue ? (object)RowsCountOfSourceOfTheGoods.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);
                    command.Parameters.AddWithValue("@UserID", UserID);


                    SqlParameter newProductIDParam = command.Parameters.Add("@NewDamagedID", SqlDbType.Int);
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



        public static bool UpDateDamagedGood(int DamagedID, int PurchaseInvoiceID, Decimal Quantity, Int16 MeasuringUnitID, byte DamagedTypeID, DateTime DateOfDamage, Int16 UserID, string Note)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdateDamagedGood", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DamagedID", DamagedID);

                    Command.Parameters.AddWithValue("@PurchaseInvoiceID", PurchaseInvoiceID);

                    Command.Parameters.AddWithValue("@Quantity", Quantity);

                    Command.Parameters.AddWithValue("@MeasuringUnitID", MeasuringUnitID);

                    Command.Parameters.AddWithValue("@DamagedTypeID", DamagedTypeID);

                    Command.Parameters.AddWithValue("@DateOfDamage", DateOfDamage);

                    Command.Parameters.AddWithValue("@UserID", UserID);


                    if (Note != null)
                    {
                        Command.Parameters.AddWithValue("@Note", Note);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@Note", System.DBNull.Value);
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

        public static bool DeleteDamagedGood(int DamagedID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteDamagedGood", Connection))
                {
               //     Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@DamagedGoodID", (object)DamagedGoodID ?? DBNull.Value);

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

        public static bool FindByIDDamagedGood(int DamagedID, ref int PurchaseInvoiceID, ref Decimal Quantity, ref Int16 MeasuringUnitID, ref byte DamagedTypeID, ref DateTime DateOfDamage, ref Int16 UserID, ref string Note)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByDamagedGoodID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DamagedID", DamagedID);
                    try
                    {
                        Connection.Open();

                        SqlParameter PurchaseInvoiceIDParam = Command.Parameters.Add("@PurchaseInvoiceID", SqlDbType.Int);
                        PurchaseInvoiceIDParam.Direction = ParameterDirection.Output;

                        SqlParameter QuantityParam = Command.Parameters.Add("@Quantity", SqlDbType.Decimal);
                        QuantityParam.Direction = ParameterDirection.Output;

                        SqlParameter MeasuringUnitIDParam = Command.Parameters.Add("@MeasuringUnitID", SqlDbType.SmallInt);
                        MeasuringUnitIDParam.Direction = ParameterDirection.Output;

                        SqlParameter DamagedTypeIDParam = Command.Parameters.Add("@DamagedTypeID", SqlDbType.TinyInt);
                        DamagedTypeIDParam.Direction = ParameterDirection.Output;

                        SqlParameter DateOfDamageParam = Command.Parameters.Add("@DateOfDamage", SqlDbType.Date);
                        DateOfDamageParam.Direction = ParameterDirection.Output;

                        SqlParameter UserIDParam = Command.Parameters.Add("@UserID", SqlDbType.SmallInt);
                        UserIDParam.Direction = ParameterDirection.Output;

                        SqlParameter NoteParam = Command.Parameters.Add("@Note", SqlDbType.NVarChar, 150);
                        NoteParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        PurchaseInvoiceID = PurchaseInvoiceIDParam.Value != DBNull.Value ? Convert.ToInt32(PurchaseInvoiceIDParam.Value) : 0;
                   //    Quantity = QuantityParam.Value != DBNull.Value ? decimal
                   //     MeasuringUnitID = MeasuringUnitIDParam.Value != DBNull.Value ? Convert.ToInt16(MeasuringUnitIDParam.Value) : 0;
                        DamagedTypeID = DamagedTypeIDParam.Value != DBNull.Value ? Convert.ToByte(DamagedTypeIDParam.Value) : (byte)0;
                        DateOfDamage = DateOfDamageParam.Value != DBNull.Value ? Convert.ToDateTime(DateOfDamageParam.Value) : DateTime.MinValue;

                  //      UserID = UserIDParam.Value != DBNull.Value ? Convert.ToInt16(UserIDParam.Value) : 0;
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

        public static bool IsDamagedGoodExist(int DamagedID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsDamagedGoodExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@DamagedGoodID", (object)DamagedID ?? DBNull.Value);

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

        public static DataTable AllDamagedGood()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDamagedGoods", Connection))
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



        public static byte AddNewDamagedType(string DamagedType)
        {
            byte ID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewDamagedType", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@DamagedTypeName", DamagedType);


                    SqlParameter outputIdParam = new SqlParameter("@NewDamagedTypeID", SqlDbType.TinyInt)
                    {
                        Direction = ParameterDirection.Output
                    };
                    Command.Parameters.Add(outputIdParam);

                    try
                    {
                        Connection.Open();
                        object result = Command.ExecuteNonQuery();


                        ID = (byte)Command.Parameters["@NewDamagedTypeID"].Value;



                    }
                    catch (Exception ex)
                    {

                    }

                }
            }
            return ID;
        }

        public static bool ISExistsDamagedTypeByName(string Name)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_ISExistsDamagedTypeByName", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@Name", Name);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(returnParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();


                        short returnVal = Convert.ToInt16(returnParameter.Value);

                        return returnVal == 1;
                    }
                    catch (Exception ex)
                    {
                        return false;
                    }
                }
            }

        }

        public static DataTable GetGetAllDamagedType()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDamagedType", Connection))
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


        public static bool UpDateDamagedType(byte DamagedTypeID, string DamagedTypeName)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateDamagedType", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@DamagedTypeID", DamagedTypeID);
                        Command.Parameters.AddWithValue("@DamagedTypeName", DamagedTypeName);
                       

                        Connection.Open();
                        rowsAffected = Command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {

                return false;
            }

            return rowsAffected > 0;
        }


        public static DataTable GetAllStatisticsPerDamagedGoods()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllStatisticsPerDamagedGoods", Connection))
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

        public static DataTable GetAllStatisticsPerDamagedGoodsInThisYear()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllStatisticsPerDamagedGoodsInThisYear", Connection))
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



        public static DataTable GetAllHistoryDamagedGoodsForProducts(int ProductID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryDamagedGoodsForProducts", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);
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

        public static DataTable GetAllHistoryDamagedGoodsForProductsInThisYear(int ProductID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryDamagedGoodsForProductsInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);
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
