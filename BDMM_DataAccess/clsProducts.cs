using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace BDMM_DataAccess
{

    public class clsProductDataLayer
    {
        public static int AddNewProduct(
            string Name, string ItemName, string WareHouse, string Barcode, decimal PurchasingPrice, string MeasuringUnit1,
            string MeasuringUnit2, string MeasuringUnit3, string MeasuringUnit4, string DefaultUnit, int? Size2,
            int? Size3, int? Size4, decimal MeasuringUnitPrice1, decimal? MeasuringUnitPrice2, decimal? MeasuringUnitPrice3,
            decimal? MeasuringUnitPrice4, decimal LowestPrice1, decimal? LowestPrice2, decimal? LowestPrice3,
            decimal? LowestPrice4, int MinimumAmount, string Note, short UserID, short ExipryDate, Byte ShelfLifeUnit)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewProduct", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@ItemName", ItemName);
                    Command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    Command.Parameters.AddWithValue("@Barcode", string.IsNullOrEmpty(Barcode) ? (object)DBNull.Value : Barcode);
                    Command.Parameters.AddWithValue("@PurchasingPrice", PurchasingPrice);
                    Command.Parameters.AddWithValue("@MeasuringUnit1", MeasuringUnit1);
                    Command.Parameters.AddWithValue("@MeasuringUnit2", string.IsNullOrEmpty(MeasuringUnit2) ? (object)DBNull.Value : MeasuringUnit2);
                    Command.Parameters.AddWithValue("@MeasuringUnit3", string.IsNullOrEmpty(MeasuringUnit3) ? (object)DBNull.Value : MeasuringUnit3);
                    Command.Parameters.AddWithValue("@MeasuringUnit4", string.IsNullOrEmpty(MeasuringUnit4) ? (object)DBNull.Value : MeasuringUnit4);
                    Command.Parameters.AddWithValue("@DefaultUnit", DefaultUnit);

                    Command.Parameters.AddWithValue("@Size2", Size2.HasValue ? (object)Size2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Size3", Size3.HasValue ? (object)Size3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Size4", Size4.HasValue ? (object)Size4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MeasuringUnitPrice1", MeasuringUnitPrice1);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice2", MeasuringUnitPrice2.HasValue ? (object)MeasuringUnitPrice2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice3", MeasuringUnitPrice3.HasValue ? (object)MeasuringUnitPrice3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice4", MeasuringUnitPrice4.HasValue ? (object)MeasuringUnitPrice4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MinimumSale1", LowestPrice1);
                    Command.Parameters.AddWithValue("@MinimumSale2", LowestPrice2.HasValue ? (object)LowestPrice2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MinimumSale3", LowestPrice3.HasValue ? (object)LowestPrice3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MinimumSale4", LowestPrice4.HasValue ? (object)LowestPrice4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MinimumAmount", MinimumAmount);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? (object)DBNull.Value : Note);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@ExipryDate", ExipryDate);
                    Command.Parameters.AddWithValue("@ShelfLifeUnit", ShelfLifeUnit);


                    SqlParameter newProductIDParam = Command.Parameters.Add("@NewProductID", SqlDbType.Int);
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
            return ID;
        }

        public static bool UpdateProduct(
     int ProductID,
     string Name,
     string ItemName,
     string WareHouse,
     string Barcode,
     decimal PurchasingPrice,
     string MeasuringUnit1,
     string MeasuringUnit2,
     string MeasuringUnit3,
     string MeasuringUnit4,
     string DefaultUnit,
     int? Size2,
     int? Size3,
     int? Size4,
     decimal MeasuringUnitPrice1,
     decimal? MeasuringUnitPrice2,
     decimal? MeasuringUnitPrice3,
     decimal? MeasuringUnitPrice4,
     decimal LowestPrice1,
     decimal? LowestPrice2,
     decimal? LowestPrice3,
     decimal? LowestPrice4,
     int MinimumAmount,
     string Note,
     short UserID, short ExipryDate, Byte ShelfLifeUnit)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateProductByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", ProductID);
                    command.Parameters.AddWithValue("@Name", Name);
                    command.Parameters.AddWithValue("@ItemName", ItemName);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);
                    command.Parameters.AddWithValue("@Barcode", string.IsNullOrEmpty(Barcode) ? (object)DBNull.Value : Barcode);
                    command.Parameters.AddWithValue("@PurchasingPrice", PurchasingPrice);
                    command.Parameters.AddWithValue("@MeasuringUnit1", MeasuringUnit1);
                    command.Parameters.AddWithValue("@MeasuringUnit2", string.IsNullOrEmpty(MeasuringUnit2) ? (object)DBNull.Value : MeasuringUnit2);
                    command.Parameters.AddWithValue("@MeasuringUnit3", string.IsNullOrEmpty(MeasuringUnit3) ? (object)DBNull.Value : MeasuringUnit3);
                    command.Parameters.AddWithValue("@MeasuringUnit4", string.IsNullOrEmpty(MeasuringUnit4) ? (object)DBNull.Value : MeasuringUnit4);


                    command.Parameters.AddWithValue("@DefaultUnit", DefaultUnit);

                    command.Parameters.AddWithValue("@Size2", Size2.HasValue ? (object)Size2.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@Size3", Size3.HasValue ? (object)Size3.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@Size4", Size4.HasValue ? (object)Size4.Value : DBNull.Value);

                    command.Parameters.AddWithValue("@MeasuringUnitPrice1", MeasuringUnitPrice1);
                    command.Parameters.AddWithValue("@MeasuringUnitPrice2", MeasuringUnitPrice2.HasValue ? (object)MeasuringUnitPrice2.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@MeasuringUnitPrice3", MeasuringUnitPrice3.HasValue ? (object)MeasuringUnitPrice3.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@MeasuringUnitPrice4", MeasuringUnitPrice4.HasValue ? (object)MeasuringUnitPrice4.Value : DBNull.Value);

                    command.Parameters.AddWithValue("@MinimumSale1", LowestPrice1);



                    command.Parameters.AddWithValue("@MinimumSale2", LowestPrice2.HasValue ? (object)LowestPrice2.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@MinimumSale3", LowestPrice3.HasValue ? (object)LowestPrice3.Value : DBNull.Value);
                    command.Parameters.AddWithValue("@MinimumSale4", LowestPrice4.HasValue ? (object)LowestPrice4.Value : DBNull.Value);

                    command.Parameters.AddWithValue("@MinimumAmount", MinimumAmount);
                    command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? (object)DBNull.Value : Note);
                    command.Parameters.AddWithValue("@UserID", UserID);

                    command.Parameters.AddWithValue("@ExipryDate", ExipryDate);
                    command.Parameters.AddWithValue("@ShelfLifeUnit", ShelfLifeUnit);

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



        public static bool DeleteProduct(int ProductID)
        {

            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteProductID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", ProductID);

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


        public static bool DeleteMeasuringUnit(string MeasuringUnit)
        {
            bool isDeleted = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_DeleteMeasuringUnit", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.Int)
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    Command.Parameters.Add(returnParameter);

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isDeleted = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"An error occurred: {ex.Message}");
                        return false;
                    }
                }
            }

            return isDeleted;
        }


        public static bool FindByIDProduct(int ProductID,
           ref string Name, ref string ItemName, ref string WareHouse, ref string Barcode, ref decimal PurchasingPrice, ref string MeasuringUnit1,
           ref string MeasuringUnit2, ref string MeasuringUnit3, ref string MeasuringUnit4, ref string DefaultUnit, ref int? Size2,
        ref int? Size3, ref int? Size4, ref decimal MeasuringUnitPrice1, ref decimal? MeasuringUnitPrice2, ref decimal? MeasuringUnitPrice3,
          ref decimal? MeasuringUnitPrice4, ref decimal LowestPrice1, ref decimal? LowestPrice2, ref decimal? LowestPrice3,
          ref decimal? LowestPrice4, ref int MinimumAmount, ref string Note, ref short UserID, ref short ExipryDate, ref Byte ShelfLifeUnit)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindByProductID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@ProductID", ProductID);


                    SqlParameter nameParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 150);
                    nameParam.Direction = ParameterDirection.Output;

                    SqlParameter itemNameParam = Command.Parameters.Add("@ItemName", SqlDbType.NVarChar, 20);
                    itemNameParam.Direction = ParameterDirection.Output;

                    SqlParameter wareHouseParam = Command.Parameters.Add("@WareHouse", SqlDbType.NVarChar, 150);
                    wareHouseParam.Direction = ParameterDirection.Output;

                    SqlParameter barcodeParam = Command.Parameters.Add("@Barcode", SqlDbType.NVarChar, 25);
                    barcodeParam.Direction = ParameterDirection.Output;

                    SqlParameter purchasingPriceParam = Command.Parameters.Add("@PurchasingPrice", SqlDbType.Money);
                    purchasingPriceParam.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnit1Param = Command.Parameters.Add("@MeasuringUnit1", SqlDbType.NVarChar, 70);
                    measuringUnit1Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnit2Param = Command.Parameters.Add("@MeasuringUnit2", SqlDbType.NVarChar, 70);
                    measuringUnit2Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnit3Param = Command.Parameters.Add("@MeasuringUnit3", SqlDbType.NVarChar, 70);
                    measuringUnit3Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnit4Param = Command.Parameters.Add("@MeasuringUnit4", SqlDbType.NVarChar, 70);
                    measuringUnit4Param.Direction = ParameterDirection.Output;

                    SqlParameter defaultUnitParam = Command.Parameters.Add("@DefaultUnit", SqlDbType.NVarChar, 70);
                    defaultUnitParam.Direction = ParameterDirection.Output;

                    SqlParameter size2Param = Command.Parameters.Add("@Size2", SqlDbType.Int);
                    size2Param.Direction = ParameterDirection.Output;

                    SqlParameter size3Param = Command.Parameters.Add("@Size3", SqlDbType.Int);
                    size3Param.Direction = ParameterDirection.Output;

                    SqlParameter size4Param = Command.Parameters.Add("@Size4", SqlDbType.Int);
                    size4Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnitPrice1Param = Command.Parameters.Add("@MeasuringUnitPrice1", SqlDbType.Money);
                    measuringUnitPrice1Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnitPrice2Param = Command.Parameters.Add("@MeasuringUnitPrice2", SqlDbType.Money);
                    measuringUnitPrice2Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnitPrice3Param = Command.Parameters.Add("@MeasuringUnitPrice3", SqlDbType.Money);
                    measuringUnitPrice3Param.Direction = ParameterDirection.Output;

                    SqlParameter measuringUnitPrice4Param = Command.Parameters.Add("@MeasuringUnitPrice4", SqlDbType.Money);
                    measuringUnitPrice4Param.Direction = ParameterDirection.Output;

                    SqlParameter lowestPrice1Param = Command.Parameters.Add("@MinimumSale1", SqlDbType.Money);
                    lowestPrice1Param.Direction = ParameterDirection.Output;

                    SqlParameter lowestPrice2Param = Command.Parameters.Add("@MinimumSale2", SqlDbType.Money);
                    lowestPrice2Param.Direction = ParameterDirection.Output;

                    SqlParameter lowestPrice3Param = Command.Parameters.Add("@MinimumSale3", SqlDbType.Money);
                    lowestPrice3Param.Direction = ParameterDirection.Output;

                    SqlParameter lowestPrice4Param = Command.Parameters.Add("@MinimumSale4", SqlDbType.Money);
                    lowestPrice4Param.Direction = ParameterDirection.Output;

                    SqlParameter minimumAmountParam = Command.Parameters.Add("@MinimumAmount", SqlDbType.Int);
                    minimumAmountParam.Direction = ParameterDirection.Output;

                    SqlParameter noteParam = Command.Parameters.Add("@Note", SqlDbType.NVarChar, 200);
                    noteParam.Direction = ParameterDirection.Output;

                    SqlParameter userIDParam = Command.Parameters.Add("@UserID", SqlDbType.SmallInt);
                    userIDParam.Direction = ParameterDirection.Output;
                 
                    SqlParameter ExipryDateParam = Command.Parameters.Add("@ExipryDate", SqlDbType.SmallInt);
                    ExipryDateParam.Direction = ParameterDirection.Output;

                    SqlParameter ShelfLifeUnitIDParam = Command.Parameters.Add("@ShelfLifeUnit", SqlDbType.TinyInt);
                    ShelfLifeUnitIDParam.Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();
                        Command.ExecuteNonQuery();


                        Name = nameParam.Value != DBNull.Value ? nameParam.Value.ToString() : null;
                        ItemName = itemNameParam.Value != DBNull.Value ? itemNameParam.Value.ToString() : null;
                        WareHouse = wareHouseParam.Value != DBNull.Value ? wareHouseParam.Value.ToString() : null;
                        Barcode = barcodeParam.Value != DBNull.Value ? barcodeParam.Value.ToString() : null;
                        PurchasingPrice = purchasingPriceParam.Value != DBNull.Value ? (decimal)purchasingPriceParam.Value : 0;
                        MeasuringUnit1 = measuringUnit1Param.Value != DBNull.Value ? measuringUnit1Param.Value.ToString() : null;
                        MeasuringUnit2 = measuringUnit2Param.Value != DBNull.Value ? measuringUnit2Param.Value.ToString() : null;
                        MeasuringUnit3 = measuringUnit3Param.Value != DBNull.Value ? measuringUnit3Param.Value.ToString() : null;
                        MeasuringUnit4 = measuringUnit4Param.Value != DBNull.Value ? measuringUnit4Param.Value.ToString() : null;
                        DefaultUnit = defaultUnitParam.Value != DBNull.Value ? defaultUnitParam.Value.ToString() : null;
                        Size2 = size2Param.Value != DBNull.Value ? (int)size2Param.Value : (int?)null;
                        Size3 = size3Param.Value != DBNull.Value ? (int)size3Param.Value : (int?)null;
                        Size4 = size4Param.Value != DBNull.Value ? (int)size4Param.Value : (int?)null;
                        MeasuringUnitPrice1 = measuringUnitPrice1Param.Value != DBNull.Value ? (decimal)measuringUnitPrice1Param.Value : 0;
                        MeasuringUnitPrice2 = measuringUnitPrice2Param.Value != DBNull.Value ? (decimal?)measuringUnitPrice2Param.Value : null;
                        MeasuringUnitPrice3 = measuringUnitPrice3Param.Value != DBNull.Value ? (decimal?)measuringUnitPrice3Param.Value : null;
                        MeasuringUnitPrice4 = measuringUnitPrice4Param.Value != DBNull.Value ? (decimal?)measuringUnitPrice4Param.Value : null;
                        LowestPrice1 = lowestPrice1Param.Value != DBNull.Value ? (decimal)lowestPrice1Param.Value : 0;
                        LowestPrice2 = lowestPrice2Param.Value != DBNull.Value ? (decimal?)lowestPrice2Param.Value : null;
                        LowestPrice3 = lowestPrice3Param.Value != DBNull.Value ? (decimal?)lowestPrice3Param.Value : null;
                        LowestPrice4 = lowestPrice4Param.Value != DBNull.Value ? (decimal?)lowestPrice4Param.Value : null;
                        MinimumAmount = minimumAmountParam.Value != DBNull.Value ? (int)minimumAmountParam.Value : 0;
                        Note = noteParam.Value != DBNull.Value ? noteParam.Value.ToString() : null;
                        UserID = userIDParam.Value != DBNull.Value ? (short)userIDParam.Value : (short)0;
                        ExipryDate = ExipryDateParam.Value != DBNull.Value ? (short)ExipryDateParam.Value : (short)0;
                        ShelfLifeUnit = ShelfLifeUnitIDParam.Value != DBNull.Value ? (byte)ShelfLifeUnitIDParam.Value : (byte)0;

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



        public static bool IsProductExist(int ProductID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsProductExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@ProductID", (object)ProductID ?? DBNull.Value);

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

        public static DataTable AllProductsByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductsByPage", Connection))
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
        
        public static DataTable AllProducts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProducts", Connection))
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

        public static DataTable GetAllListOfProductDetailsExpiryDate(string ProductName, string WareHouse)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllListOfProductDetailsExpiryDate", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);
                    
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

        public static DataTable AllHistoryPricesByProductID(int ProductID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetHistoryPricesByProductID", Connection))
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
        public static DataTable AllHistoryPricesByProductIDByPage(int ProductID, short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetHistoryPricesByProductIDByPage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);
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




        public static DataTable AllMeasuringUnits()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMeasuringUnit", Connection))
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



        public static DataTable AllProductPrices(int ProductID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductPrices", Connection))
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


        public static string GetMainMeasuringUnit(int productID)
        {
            string measuringUnit = string.Empty;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetMainMeasuringUnit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", productID);

                    SqlParameter measuringUnitParam = new SqlParameter("@MeasuringUnit", SqlDbType.NVarChar, 100)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(measuringUnitParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        measuringUnit = measuringUnitParam.Value != DBNull.Value ? measuringUnitParam.Value.ToString() : string.Empty;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return measuringUnit;
        }

        public static bool IsMeasuringUnitExists(string MeasuringUnit)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsMeasuringUnitExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);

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


        public static bool AddNewMeasuringUnit(string MeasuringUnit)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewMeasuringUnit", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);
                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewMeasuringUnitID", SqlDbType.Int);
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
            return ID != -1;
        }

        public static bool UpdateMeasuringUnit(short MeasuringUnitID, string MeasuringUnit)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateMeasuringUnit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@MeasuringUnitID", MeasuringUnitID);

                    command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);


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



        public static short GetMeasuringUnitIDByUnitName(string MeasuringUnit)
        {

            short positionID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetMeasuringUnitIDByUnitName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);

                    SqlParameter positionIDParam = new SqlParameter("@MeasuringUnitID", SqlDbType.SmallInt);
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
        public static decimal GetAmountOfProduct(string ProductName, string MeasuringUnit, string WareHouseName)
        {
            decimal Amount = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAmountOfProductByProduuctNameAndWareHouuseAndMeasuringUnitName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnitName", MeasuringUnit);
                    command.Parameters.AddWithValue("@WareHouseName", WareHouseName);

                    // Define the output parameter
                    SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                    {
                        Precision = 11,
                        Scale = 3,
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

        public static bool IsProductExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsProductsExistsByName", Connection))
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



        public static bool IsBarcodeExists(string Barcode)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsBarcodeExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Barcode", Barcode);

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


        public static int AddAnExistingProductInSpecifiedWareHouse(
           string Name, string ItemName, string WareHouse, string Barcode, decimal PurchasingPrice, string MeasuringUnit1,
           string MeasuringUnit2, string MeasuringUnit3, string MeasuringUnit4, string DefaultUnit, int? Size2,
           int? Size3, int? Size4, decimal MeasuringUnitPrice1, decimal? MeasuringUnitPrice2, decimal? MeasuringUnitPrice3,
           decimal? MeasuringUnitPrice4, decimal LowestPrice1, decimal? LowestPrice2, decimal? LowestPrice3,
           decimal? LowestPrice4, int MinimumAmount, string Note, short UserID, short ExipryDate, Byte ShelfLifeUnit)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddAnExistingProductInSpecifiedWareHouse", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Name", Name);
                    Command.Parameters.AddWithValue("@ItemName", ItemName);
                    Command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    Command.Parameters.AddWithValue("@Barcode", string.IsNullOrEmpty(Barcode) ? (object)DBNull.Value : Barcode);
                    Command.Parameters.AddWithValue("@PurchasingPrice", PurchasingPrice);
                    Command.Parameters.AddWithValue("@MeasuringUnit1", MeasuringUnit1);
                    Command.Parameters.AddWithValue("@MeasuringUnit2", string.IsNullOrEmpty(MeasuringUnit2) ? (object)DBNull.Value : MeasuringUnit2);
                    Command.Parameters.AddWithValue("@MeasuringUnit3", string.IsNullOrEmpty(MeasuringUnit3) ? (object)DBNull.Value : MeasuringUnit3);
                    Command.Parameters.AddWithValue("@MeasuringUnit4", string.IsNullOrEmpty(MeasuringUnit4) ? (object)DBNull.Value : MeasuringUnit4);
                    Command.Parameters.AddWithValue("@DefaultUnit", DefaultUnit);

                    Command.Parameters.AddWithValue("@Size2", Size2.HasValue ? (object)Size2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Size3", Size3.HasValue ? (object)Size3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Size4", Size4.HasValue ? (object)Size4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MeasuringUnitPrice1", MeasuringUnitPrice1);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice2", MeasuringUnitPrice2.HasValue ? (object)MeasuringUnitPrice2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice3", MeasuringUnitPrice3.HasValue ? (object)MeasuringUnitPrice3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MeasuringUnitPrice4", MeasuringUnitPrice4.HasValue ? (object)MeasuringUnitPrice4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MinimumSale1", LowestPrice1);
                    Command.Parameters.AddWithValue("@MinimumSale2", LowestPrice2.HasValue ? (object)LowestPrice2.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MinimumSale3", LowestPrice3.HasValue ? (object)LowestPrice3.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@MinimumSale4", LowestPrice4.HasValue ? (object)LowestPrice4.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@MinimumAmount", MinimumAmount);
                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? (object)DBNull.Value : Note);
                    Command.Parameters.AddWithValue("@UserID", UserID);
                    Command.Parameters.AddWithValue("@ExipryDate", ExipryDate);
                    Command.Parameters.AddWithValue("@ShelfLifeUnit", ShelfLifeUnit);


                    SqlParameter newProductIDParam = Command.Parameters.Add("@NewProductID", SqlDbType.Int);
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
            return ID;
        }





        public static DataTable AllDeletedProductsByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedProductsByPage", Connection))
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


        public static DataTable AllDeletedProducts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDeletedProducts", Connection))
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


        public static bool RecoverProductByID(int ProductID)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_RecoverProductByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@ProductID", ProductID);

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
        public static DataTable AllProductsName()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductsName", Connection))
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
        public static DataTable GetAllProductsInWareHouse(string WareHouse)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductsNameInWareHouse", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);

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

        public static bool GetMeasuringUnitByProductName(string ProductName, ref string MeasuringUnit)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_GetMeasuringUnitByProductName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ProductName", @ProductName);
                    try
                    {
                        Connection.Open();



                        SqlParameter MeasuringUnitParam = Command.Parameters.Add("@MeasuringUnit", SqlDbType.NVarChar, 70);
                        MeasuringUnitParam.Direction = ParameterDirection.Output;


                        Command.ExecuteNonQuery();


                        MeasuringUnit = MeasuringUnitParam.Value != DBNull.Value ? MeasuringUnitParam.Value.ToString() : null;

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
        public static bool GetExpiryDateByProductName(string ProductName, ref short ExipryDate , ref byte ShelfLifeUnit)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_GetExpiryDateByProductName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ProductName", @ProductName);
                    try
                    {
                        Connection.Open();

                        SqlParameter ExipryDateParam = Command.Parameters.Add("@ExipryDate", SqlDbType.SmallInt);
                        ExipryDateParam.Direction = ParameterDirection.Output;


                        SqlParameter ShelfLifeUnitParam = Command.Parameters.Add("@ShelfLifeUnit", SqlDbType.TinyInt);
                        ShelfLifeUnitParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();


                        ExipryDate = ExipryDateParam.Value != DBNull.Value ? (short)ExipryDateParam.Value : (short)0;
                        ShelfLifeUnit = ShelfLifeUnitParam.Value != DBNull.Value ? (byte)ShelfLifeUnitParam.Value : (byte)0;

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

        public static decimal GetLastPurchasePrice(string ProductName, string MeasuringUnit, string WareHouse)
        {
            decimal price = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetLastPurchasePriceForProductByProductName", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnitName", MeasuringUnit);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    SqlParameter priceParam = new SqlParameter("@NewPrice", SqlDbType.Decimal);
                    priceParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(priceParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        price = (decimal)priceParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
        public static decimal GetPriceOfProductByProductNameAndMeasuringUnitForSale(string ProductName, string MeasuringUnit, string WareHouse)
        {
            decimal price = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPriceOfProductByProductNameAndMeasuringUnit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    SqlParameter priceParam = new SqlParameter("@Price", SqlDbType.Decimal);
                    priceParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(priceParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        price = (decimal)priceParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
        public static decimal GetMinimumPriceForProductForSale(string ProductName, string MeasuringUnit,string WareHouse)
        {
            decimal price = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetMinimumPriceForProductForSale", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    SqlParameter priceParam = new SqlParameter("@Price", SqlDbType.Decimal);
                    priceParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(priceParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        price = (decimal)priceParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
        public static decimal GetRemainingQuantity(string ProductName, string ToMeasuringUnit, string WareHouse, string MeasuringUnit1, decimal? AmountForMeasuringUnit1,
            string MeasuringUnit2, decimal? AmountForMeasuringUnit2, string MeasuringUnit3, decimal? AmountForMeasuringUnit3, string MeasuringUnit4, decimal? AmountForMeasuringUnit4)
        {
            decimal Amount = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetRemainingQuantity", connection))
                {
                    
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@ToMeasuringUnit", ToMeasuringUnit);
                    command.Parameters.AddWithValue("@WareHouseName", WareHouse);

                    
                    command.Parameters.AddWithValue("@MeasuringUnit1", string.IsNullOrEmpty(MeasuringUnit1) ? (object)DBNull.Value  : MeasuringUnit1);
                    command.Parameters.AddWithValue("@AmountForMeasuringUnit1", string.IsNullOrEmpty(MeasuringUnit1) ? DBNull.Value : (object)AmountForMeasuringUnit1.Value );

                    command.Parameters.AddWithValue("@MeasuringUnit2", string.IsNullOrEmpty(MeasuringUnit2) ? (object)DBNull.Value  : MeasuringUnit2);
                    command.Parameters.AddWithValue("@AmountForMeasuringUnit2", string.IsNullOrEmpty(MeasuringUnit2) ? DBNull.Value : (object)AmountForMeasuringUnit2.Value );

                    command.Parameters.AddWithValue("@MeasuringUnit3", string.IsNullOrEmpty(MeasuringUnit3) ? (object)DBNull.Value  : MeasuringUnit3);
                    command.Parameters.AddWithValue("@AmountForMeasuringUnit3", string.IsNullOrEmpty(MeasuringUnit3) ? DBNull.Value : (object)AmountForMeasuringUnit3.Value );

                    command.Parameters.AddWithValue("@MeasuringUnit4", string.IsNullOrEmpty(MeasuringUnit4) ? (object)DBNull.Value  : MeasuringUnit4);
                    command.Parameters.AddWithValue("@AmountForMeasuringUnit4", string.IsNullOrEmpty(MeasuringUnit4) ? DBNull.Value : (object)AmountForMeasuringUnit4.Value );


                    SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                    {
                        Precision = 11,
                        Scale = 3,
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(amountParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        Amount = (decimal)amountParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }
            return Amount;
        }


        public static decimal GetDiffrenceBetwwenMeasuringUnit(int ProductID,string FromMeasuringUnit, string ToMeasuringUnit, decimal Quantity)
        { 
            decimal Amount = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAmountOfProductForChangeTwoMeasuringUnitWithQuantity", connection))
                {

                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductID", ProductID);
                    command.Parameters.AddWithValue("@FromMeasuringUnitName", FromMeasuringUnit);
                    command.Parameters.AddWithValue("@ToMeasuringUnitName", ToMeasuringUnit);
                  
                    command.Parameters.AddWithValue("@Quantity", Quantity);


                    SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                    {
                        Precision = 11,
                        Scale = 2,
                        Direction = ParameterDirection.Output
                    };

                    command.Parameters.Add(amountParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        Amount = (decimal)amountParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return Amount;
        }


        public static decimal GetPriceOfProductByProductNameAndMeasuringUnitForPurchase(string ProductName, string MeasuringUnit)
        {
            decimal price = 0m;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetPriceOfProductByProductNameAndMeasuringUnit", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);

                    SqlParameter priceParam = new SqlParameter("@Price", SqlDbType.Decimal);
                    priceParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(priceParam);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        price = (decimal)priceParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
        
        public static DataTable GetAllMeasuringUnitForProductByProductNameANDWareHouse(string ProductName,string WareHouse)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMeasuringUnitForProductByProductNameANDWareHouse", Connection))
                {
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);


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
        public static DataTable GetAllMeasuringUnitForProductByProductName(string ProductName)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMeasuringUnitForProductbyProductName", Connection))
                {
                    command.Parameters.AddWithValue("@ProductName", ProductName);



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

        public static bool IsProductNotExistsInWareHouse(string ProductName, string WareHouse)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsProductNotExistsInWareHouseByNameAndWareHouse", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@ProductName", ProductName);
                    Command.Parameters.AddWithValue("@WareHouse", WareHouse);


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
        public static bool IsProductDeleted(string ProductName, string WareHouse)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {

                using (SqlCommand Command = new SqlCommand("SP_IsProductDeletedByNameAndWareHouse", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@Name", ProductName);
                    Command.Parameters.AddWithValue("@WareHouse", WareHouse);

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
        public static int GetProductIDByName(string ProductName, string WareHouse)
        {
            int productID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetProductIDByProductNameAndWareHouuseName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", ProductName);
                    command.Parameters.AddWithValue("@WareHouse", WareHouse);

                    SqlParameter productIDParam = new SqlParameter("@ProductID", SqlDbType.Int);
                    productIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(productIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        productID = (int)productIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return productID;
        }

        public static int GetAnyProductIDByProductNameOnly(string ProductName)
        {
            int productID = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAnyProductIDByProductNameOnly", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Name", ProductName);

                    SqlParameter productIDParam = new SqlParameter("@ProductID", SqlDbType.Int);
                    productIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(productIDParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        productID = (int)productIDParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return productID;
        }
        public static decimal GetTaxValue()
        {
            decimal Tax = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTaxValue", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter TaxParam = new SqlParameter("@Tax", SqlDbType.Decimal);
                    TaxParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(TaxParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        Tax = (decimal)TaxParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return Tax;
        }

        public static DataTable GetAllInsufficientProducts()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllInsufficientProducts", Connection))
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


        public static DataTable GetAllProductStatistics()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductStatistics", Connection))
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
        public static DataTable GetAllProductStatisticsInThisYear()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllProductStatisticsInThisYear", Connection))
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
        public static bool IsTheTwoProductsHaveTheSameUnitOfMeasurement(string ProductName, string ToWareHouse, string MeasuringUnit)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsTheTwoProductsHaveTheSameUnitOfMeasurement", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@ProductName", ProductName);
                    Command.Parameters.AddWithValue("@ToWareHouse", ToWareHouse);
                    Command.Parameters.AddWithValue("@MeasuringUnit", MeasuringUnit);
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

        public static DataTable GetAllExpiredGoods()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllExpiredGoods", Connection))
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