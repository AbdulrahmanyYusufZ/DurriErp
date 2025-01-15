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
    public class clsSectionDataLayer
    {
        public static int AddNewSection(string Name)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewSection", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewSectionID", SqlDbType.Int);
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
    

        public static bool UpDateSection(byte SectionID, string Name)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_UpdateSection", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@SectionID", SectionID);

                    command.Parameters.AddWithValue("@Name", Name);
                  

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

        public static bool DeleteSection(byte SectionID)
        {
            bool isDeleted = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_DeleteSection", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SectionID", SectionID);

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

        public static bool FindByIDSection(byte SectionID, ref string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_FindBySectionID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SectionID", SectionID);
                    try
                    {
                        Connection.Open();

                        SqlParameter NoteParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 50);
                        NoteParam.Direction = ParameterDirection.Output;

                      

                        Command.ExecuteNonQuery();


                        Name = NoteParam.Value != DBNull.Value ? NoteParam.Value.ToString() : null;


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

        public static bool IsSectionExist(byte SectionID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsSectionExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@SectionID", (object)SectionID ?? DBNull.Value);

                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.TinyInt)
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

        public static DataTable AllSection()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSections", Connection))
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


        public static DataTable GetAllSectionWithStatistics()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSectionWithStatistics", Connection))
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



        public static DataTable GetAllSectionWithStatisticsInThisYear()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSectionsWithStatisticsInThisYear", Connection))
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


        public static bool IsSectionExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsSectionExistsByName", Connection))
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

        public static short GetSectionIDByName(string name)
        {
            short ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSectionIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@Name", name);


                    command.Parameters.Add("@SectionID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();

                        command.ExecuteNonQuery();


                        ID = (short)command.Parameters["@SectionID"].Value;
                    }
                    catch (SqlException ex)
                    {
                    }
                }
            }


            return ID;
        }
        public static decimal GetAmountExpensesForAllDepartments(bool InThisyear)
        {
                decimal Quantity = 0;

                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetAmountExpensesForAllDepartments", Connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@InThisyear", InThisyear);



                        SqlParameter amountParam = new SqlParameter("@Amount", SqlDbType.Decimal)
                        {
                            Precision = 8,
                            Scale = 2,
                            Direction = ParameterDirection.Output
                        };

                        command.Parameters.Add(amountParam);

                        try
                        {
                            Connection.Open();
                            command.ExecuteNonQuery();

                            // Retrieve the output parameter value after execution
                            Quantity = (decimal)command.Parameters["@Amount"].Value;

                        }
                        catch (Exception ex)
                        {
                            // Handle exception (optional)
                        }
                    }
                }

                return Quantity;
            }

        public static DataTable GetAllSectionSales(byte SectionID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSections", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SectionID", SectionID);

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

        public static DataTable GetAllSectionSalesInthisYear(byte SectionID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSectionSalesInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SectionID", SectionID);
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


        public static DataTable GetAllSectionOrders(byte SectionID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSectionOrders", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SectionID", SectionID);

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

        public static DataTable GetAllSectionOrdersInThisYear(byte SectionID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSectionOrdersInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SectionID", SectionID);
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

        public static bool FindComprehensiveFinancialStatistics(
     int? month,
     int year,
     ref string totalRevenues,
     ref string totalExpenses,
     ref string netProfit,
     ref string profitRatio,
     ref string purchasingCosts,
     ref string totalDiscounts,
     ref string totalDamagedCost,
     ref string inventoryCost,
     ref string totalTaxes,
     ref string salariesOfEmployees,
     ref string TransportationRevenuesForSales,
     ref string TransportationRevenuesForOrders,
     ref string CostOfSales)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_FindComprehensiveFinancialStatistics", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Input parameters
                    command.Parameters.AddWithValue("@Mounth", (object)month ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Year", year);

                    // Output parameters
                    SqlParameter totalRevenuesParam = command.Parameters.Add("@TotalRevenues", SqlDbType.NVarChar, 14);
                    totalRevenuesParam.Direction = ParameterDirection.Output;

                    SqlParameter totalExpensesParam = command.Parameters.Add("@TotalExpenses", SqlDbType.NVarChar, 14);
                    totalExpensesParam.Direction = ParameterDirection.Output;

                    SqlParameter netProfitParam = command.Parameters.Add("@NetProfit", SqlDbType.NVarChar, 14);
                    netProfitParam.Direction = ParameterDirection.Output;

                    SqlParameter profitRatioParam = command.Parameters.Add("@ProfitRatio", SqlDbType.NVarChar, 8);
                    profitRatioParam.Direction = ParameterDirection.Output;

                    SqlParameter purchasingCostsParam = command.Parameters.Add("@PurchasingCosts", SqlDbType.NVarChar, 14);
                    purchasingCostsParam.Direction = ParameterDirection.Output;

                    SqlParameter totalDiscountsParam = command.Parameters.Add("@TotalDiscounts", SqlDbType.NVarChar, 14);
                    totalDiscountsParam.Direction = ParameterDirection.Output;

                    SqlParameter totalDamagedCostParam = command.Parameters.Add("@TotalDamagedCost", SqlDbType.NVarChar, 14);
                    totalDamagedCostParam.Direction = ParameterDirection.Output;

                    SqlParameter inventoryCostParam = command.Parameters.Add("@InventoryCost", SqlDbType.NVarChar, 14);
                    inventoryCostParam.Direction = ParameterDirection.Output;

                    SqlParameter totalTaxesParam = command.Parameters.Add("@TotalTaxes", SqlDbType.NVarChar, 14);
                    totalTaxesParam.Direction = ParameterDirection.Output;

                    SqlParameter salariesOfEmployeesParam = command.Parameters.Add("@SalariesOfEmployees", SqlDbType.NVarChar, 14);
                    salariesOfEmployeesParam.Direction = ParameterDirection.Output;

                    SqlParameter transportationRevenuesParam = command.Parameters.Add("@TransportationRevenuesForSales", SqlDbType.NVarChar, 14);
                    transportationRevenuesParam.Direction = ParameterDirection.Output;

                    SqlParameter TransportationRevenuesForOrdersParam = command.Parameters.Add("@TransportationRevenuesForOrders", SqlDbType.NVarChar, 14);
                    TransportationRevenuesForOrdersParam.Direction = ParameterDirection.Output;

                    SqlParameter CostOfSalesParam = command.Parameters.Add("@CostOfSales", SqlDbType.NVarChar, 14);
                    CostOfSalesParam.Direction = ParameterDirection.Output;
                    
                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve values from output parameters
                        totalRevenues = totalRevenuesParam.Value != DBNull.Value ? totalRevenuesParam.Value.ToString() : null;
                        totalExpenses = totalExpensesParam.Value != DBNull.Value ? totalExpensesParam.Value.ToString() : null;
                        netProfit = netProfitParam.Value != DBNull.Value ? netProfitParam.Value.ToString() : null;
                        profitRatio = profitRatioParam.Value != DBNull.Value ? profitRatioParam.Value.ToString() : null;
                        purchasingCosts = purchasingCostsParam.Value != DBNull.Value ? purchasingCostsParam.Value.ToString() : null;
                        totalDiscounts = totalDiscountsParam.Value != DBNull.Value ? totalDiscountsParam.Value.ToString() : null;
                        totalDamagedCost = totalDamagedCostParam.Value != DBNull.Value ? totalDamagedCostParam.Value.ToString() : null;
                        inventoryCost = inventoryCostParam.Value != DBNull.Value ? inventoryCostParam.Value.ToString() : null;
                        totalTaxes = totalTaxesParam.Value != DBNull.Value ? totalTaxesParam.Value.ToString() : null;
                        salariesOfEmployees = salariesOfEmployeesParam.Value != DBNull.Value ? salariesOfEmployeesParam.Value.ToString() : null;
                        TransportationRevenuesForSales = transportationRevenuesParam.Value != DBNull.Value ? transportationRevenuesParam.Value.ToString() : null;
                        TransportationRevenuesForOrders = TransportationRevenuesForOrdersParam.Value != DBNull.Value ? TransportationRevenuesForOrdersParam.Value.ToString() : null;
                        CostOfSales = CostOfSalesParam.Value != DBNull.Value ? CostOfSalesParam.Value.ToString() : null;

                        isFound = true;
                    }
                    catch (Exception ex)
                    {
                        // Log or handle exceptions
                        isFound = false;
                    }
                }
            }

            return isFound;
        }





    }
}
