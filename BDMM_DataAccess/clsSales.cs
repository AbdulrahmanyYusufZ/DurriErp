using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Xml.Linq;
using System.Windows.Input;
using System.Windows.Forms;

namespace BDMM_DataAccess
{
    public class clsSaleDataLayer
    {
       public static int AddNewSale(string invoiceString,string SourceOfTheGoodsString, short CountOfInvoiceRows, short? RowsCountOfSourceOfTheGoods, string processName, string ClientName, decimal totalPrice, decimal Tax, bool? delivery,
            decimal? TransportationExpensesPrice,
            short? CarID,
                           byte SaleType, string note, string wareHouse, decimal discount, short UserID, decimal? AmountCash, short? TreasuryID, decimal? AmountPostpaid, string Notepostpaid, DateTime? NextPaymentDateForPostPaid
            , short? FromBankAccountID, short? ToBankAccountID, Decimal? AmountBankTransfer, string NoteBankTransfer,
                           string CheckNumber, short? FromBankAccountIDForCheck, Decimal? AmountCheck, string NoteCheck, DateTime? CheckCashingDate)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewSale", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@AllInvoiceString", invoiceString);
                    Command.Parameters.AddWithValue("@SourceOfTheGoodsString", string.IsNullOrEmpty(SourceOfTheGoodsString) ? DBNull.Value : (object)SourceOfTheGoodsString);
                    Command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    Command.Parameters.AddWithValue("@RowsCountOfSourceOfTheGoods", RowsCountOfSourceOfTheGoods.HasValue ? (object)RowsCountOfSourceOfTheGoods.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ProccesName", string.IsNullOrEmpty(processName) ? DBNull.Value : (object)processName);
                    Command.Parameters.AddWithValue("@ClientName", string.IsNullOrEmpty(ClientName) ? DBNull.Value : (object)ClientName);
                    Command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    Command.Parameters.AddWithValue("@Tax", Tax);



                    Command.Parameters.AddWithValue("@Delivery", delivery.HasValue ? (object)delivery.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TransportationExpensesPrice", TransportationExpensesPrice.HasValue ? (object)TransportationExpensesPrice.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@CarID", CarID.HasValue ? (object)CarID.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@SaleType", SaleType);

                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note) ? DBNull.Value : (object)note);
                    Command.Parameters.AddWithValue("@WareHouse", wareHouse);
                    Command.Parameters.AddWithValue("@Discount", discount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@AmountCash", AmountCash.HasValue ? (object)AmountCash.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID.HasValue ? (object)TreasuryID.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@AmountPostpaid", AmountPostpaid.HasValue ? (object)AmountPostpaid.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Notepostpaid", string.IsNullOrEmpty(Notepostpaid) ? DBNull.Value : (object)Notepostpaid);
                    Command.Parameters.AddWithValue("@NextPaymentDateForPostPaid", NextPaymentDateForPostPaid.HasValue ? (object)NextPaymentDateForPostPaid.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@FromBankAccountID", FromBankAccountID.HasValue ? (object)FromBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID.HasValue ? (object)ToBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountBankTransfer", AmountBankTransfer.HasValue ? (object)AmountBankTransfer.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteBankTransfer", string.IsNullOrEmpty(NoteBankTransfer) ? DBNull.Value : (object)NoteBankTransfer);

                    Command.Parameters.AddWithValue("@CheckNumber", string.IsNullOrEmpty(CheckNumber) ? DBNull.Value : (object)CheckNumber);
                    Command.Parameters.AddWithValue("@AmountCheck", AmountCheck.HasValue ? (object)AmountCheck.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@FromBankAccountIDForCheck", FromBankAccountIDForCheck.HasValue ? (object)FromBankAccountIDForCheck.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteCheck", string.IsNullOrEmpty(NoteCheck) ? DBNull.Value : (object)NoteCheck);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate.HasValue ? (object)CheckCashingDate.Value : DBNull.Value);



                    SqlParameter newProductIDParam = Command.Parameters.Add("@NewSaleID", SqlDbType.Int);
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
            return IsSaleExists(ID) == true ? ID : -1;
        }

        public static bool IsSaleExists(int OrderID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsSaleExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@SaleID", OrderID);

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


        public static bool UpdateSale(int SaleID, string invoiceString, string SourceOfTheGoodsString, short CountOfInvoiceRows, short? RowsCountOfSourceOfTheGoods, string processName, string ClientName, decimal totalPrice, decimal Tax, bool? delivery,
            decimal? TransportationExpensesPrice,
            short? CarID,
                           byte SaleType, string note, string wareHouse, decimal discount, short UserID, decimal? AmountCash, short? TreasuryID, decimal? AmountPostpaid, string Notepostpaid, DateTime? NextPaymentDateForPostPaid
            , short? FromBankAccountID, short? ToBankAccountID, Decimal? AmountBankTransfer, string NoteBankTransfer,
                           string CheckNumber, short? FromBankAccountIDForCheck, Decimal? AmountCheck, string NoteCheck, DateTime? CheckCashingDate)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateSale", connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@SaleID", SaleID);
                    Command.Parameters.AddWithValue("@AllInvoiceString", invoiceString);
                    Command.Parameters.AddWithValue("@SourceOfTheGoodsString", string.IsNullOrEmpty(SourceOfTheGoodsString) ? DBNull.Value : (object)SourceOfTheGoodsString);
                    Command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    Command.Parameters.AddWithValue("@RowsCountOfSourceOfTheGoods", RowsCountOfSourceOfTheGoods.HasValue ? (object)RowsCountOfSourceOfTheGoods.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ProccesName", string.IsNullOrEmpty(processName) ? DBNull.Value : (object)processName);
                    Command.Parameters.AddWithValue("@ClientName", string.IsNullOrEmpty(ClientName) ? DBNull.Value : (object)ClientName);
                    Command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    Command.Parameters.AddWithValue("@Tax", Tax);



                    Command.Parameters.AddWithValue("@Delivery", delivery.HasValue ? (object)delivery.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TransportationExpensesPrice", TransportationExpensesPrice.HasValue ? (object)TransportationExpensesPrice.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@CarID", CarID.HasValue ? (object)CarID.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@SaleType", SaleType);

                    Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(note) ? DBNull.Value : (object)note);
                    Command.Parameters.AddWithValue("@WareHouse", wareHouse);
                    Command.Parameters.AddWithValue("@Discount", discount);
                    Command.Parameters.AddWithValue("@UserID", UserID);

                    Command.Parameters.AddWithValue("@AmountCash", AmountCash.HasValue ? (object)AmountCash.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TreasuryID", TreasuryID.HasValue ? (object)TreasuryID.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@AmountPostpaid", AmountPostpaid.HasValue ? (object)AmountPostpaid.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@Notepostpaid", string.IsNullOrEmpty(Notepostpaid) ? DBNull.Value : (object)Notepostpaid);
                    Command.Parameters.AddWithValue("@NextPaymentDateForPostPaid", NextPaymentDateForPostPaid.HasValue ? (object)NextPaymentDateForPostPaid.Value : DBNull.Value);

                    Command.Parameters.AddWithValue("@FromBankAccountID", FromBankAccountID.HasValue ? (object)FromBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ToBankAccountID", ToBankAccountID.HasValue ? (object)ToBankAccountID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@AmountBankTransfer", AmountBankTransfer.HasValue ? (object)AmountBankTransfer.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteBankTransfer", string.IsNullOrEmpty(NoteBankTransfer) ? DBNull.Value : (object)NoteBankTransfer);

                    Command.Parameters.AddWithValue("@CheckNumber", string.IsNullOrEmpty(CheckNumber) ? DBNull.Value : (object)CheckNumber);
                    Command.Parameters.AddWithValue("@AmountCheck", AmountCheck.HasValue ? (object)AmountCheck.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@FromBankAccountIDForCheck", FromBankAccountIDForCheck.HasValue ? (object)FromBankAccountIDForCheck.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteCheck", string.IsNullOrEmpty(NoteCheck) ? DBNull.Value : (object)NoteCheck);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate.HasValue ? (object)CheckCashingDate.Value : DBNull.Value);


                    try
                    {
                        connection.Open();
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

        public static bool DeleteSale(int SaleID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteSale", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@SaleID", (object)SaleID ?? DBNull.Value);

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

        public static bool FindByIDSale(int saleID, ref short saleType, ref string processName, ref string clientName,
           ref decimal totalPrice, ref decimal tax, ref DateTime saleDate, ref string note, ref bool delivery,
           ref decimal? transportationExpensesPrice, ref short? carID, ref decimal discount, ref string wareHouse,
           ref decimal? amountCash, ref short? treasuryID, ref decimal? amountPostpaid, ref string notepostpaid,
           ref DateTime? nextPaymentDateForPostPaid, ref short? fromBankAccountID, ref short? toBankAccountID,
           ref decimal? amountBankTransfer, ref string noteBankTransfer, ref string checkNumber,
           ref short? fromBankAccountIDForCheck, ref decimal? amountCheck, ref string noteCheck, ref DateTime? checkCashingDate,ref bool? CheckStatus)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_FindBySaleID", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@SaleID", saleID);

                        // Add output parameters
                        command.Parameters.Add("@SaleType", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ProcessName", SqlDbType.NVarChar, 200).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ClientName", SqlDbType.NVarChar, 200).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TotalPrice", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Tax", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@SaleDate", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Note", SqlDbType.NVarChar, 300).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Delivery", SqlDbType.Bit).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TransportationExpensesPrice", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CarID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Discount", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@WareHouse", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;

                        // Payments
                        command.Parameters.Add("@AmountCash", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TreasuryID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountPostpaid", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Notepostpaid", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NextPaymentDateForPostPaid", SqlDbType.DateTime).Direction = ParameterDirection.Output;

                        // Bank Transfer
                        command.Parameters.Add("@FromBankAccountID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ToBankAccountID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountBankTransfer", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NoteBankTransfer", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;

                        // Checks
                        command.Parameters.Add("@CheckNumber", SqlDbType.NVarChar, 20).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@FromBankAccountIDForCheck", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountCheck", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NoteCheck", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CheckCashingDate", SqlDbType.Date).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CheckStatus", SqlDbType.Bit).Direction = ParameterDirection.Output;


                        connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve output parameters
                        saleType = (short)command.Parameters["@SaleType"].Value;
                        processName = command.Parameters["@ProcessName"].Value.ToString();
                        clientName = command.Parameters["@ClientName"].Value.ToString();
                        totalPrice = (decimal)command.Parameters["@TotalPrice"].Value;
                        tax = (decimal)command.Parameters["@Tax"].Value;
                        saleDate = (DateTime)command.Parameters["@SaleDate"].Value;
                        note = command.Parameters["@Note"].Value.ToString();
                        delivery = (bool)command.Parameters["@Delivery"].Value;
                        transportationExpensesPrice = command.Parameters["@TransportationExpensesPrice"].Value as decimal?;
                        carID = command.Parameters["@CarID"].Value as short?;
                        discount = (decimal)command.Parameters["@Discount"].Value;
                        wareHouse = command.Parameters["@WareHouse"].Value.ToString();
                        amountCash = command.Parameters["@AmountCash"].Value as decimal?;
                        treasuryID = command.Parameters["@TreasuryID"].Value as short?;
                        amountPostpaid = command.Parameters["@AmountPostpaid"].Value as decimal?;
                        notepostpaid = command.Parameters["@Notepostpaid"].Value.ToString();
                        nextPaymentDateForPostPaid = command.Parameters["@NextPaymentDateForPostPaid"].Value as DateTime?;
                        fromBankAccountID = command.Parameters["@FromBankAccountID"].Value as short?;
                        toBankAccountID = command.Parameters["@ToBankAccountID"].Value as short?;
                        amountBankTransfer = command.Parameters["@AmountBankTransfer"].Value as decimal?;
                        noteBankTransfer = command.Parameters["@NoteBankTransfer"].Value.ToString();
                        checkNumber = command.Parameters["@CheckNumber"].Value.ToString();
                        fromBankAccountIDForCheck = command.Parameters["@FromBankAccountIDForCheck"].Value as short?;
                        amountCheck = command.Parameters["@AmountCheck"].Value as decimal?;
                        noteCheck = command.Parameters["@NoteCheck"].Value.ToString();
                        checkCashingDate = command.Parameters["@CheckCashingDate"].Value as DateTime?;
                        CheckStatus = command.Parameters["@CheckStatus"].Value as bool ?;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static bool IsSaleExist(int SaleID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsSaleExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@SaleID", (object)SaleID ?? DBNull.Value);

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

        public static DataTable AllSale()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSales", Connection))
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

        public static DataTable GetAllHistorySalesForClients()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForClients", Connection))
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

        public static DataTable GetAllHistorySalesForClientsByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForClientsByPage", Connection))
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


        public static DataTable GetAllHistorySalesForBookSale()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForBookSale", Connection))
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

        public static DataTable GetAllHistorySalesForBookSaleByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForBookSaleByPage", Connection))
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


        public static DataTable GetAllHistorySalesForQuickSale()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForQuickSale", Connection))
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

        public static DataTable GetAllHistorySalesForQuickSaleByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesForQuickSaleByPage", Connection))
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

    
        
        public static DataTable GetAllHistorySalesBetwwenDate(byte SaleType, DateTime FromDate, DateTime ToDate)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesBetwwenDate", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
                    command.Parameters.AddWithValue("@FromDate", FromDate);
                    command.Parameters.AddWithValue("@ToDate", ToDate);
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
        public static DataTable GetAllHistorySalesBetwwenDateForReturnGoods(byte SaleType, DateTime FromDate, DateTime ToDate)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesBetwwenDateForReturnGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
                    command.Parameters.AddWithValue("@FromDate", FromDate);
                    command.Parameters.AddWithValue("@ToDate", ToDate);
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

        public static DataTable GetAllInvoiceSaleByID(int SaleID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllInvoiceSaleByID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);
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
        public static DataTable GetAllHistorySalesByClientID(int ClientID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesByClientID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);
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
        public static DataTable GetAllHistorySalesByClientIDInThisYear(int ClientID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesByClientIDInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);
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
        
        public static DataTable GetAllValuesOfPurchasesPerClients()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllValuesOfPurchasesPerClients", Connection))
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
        public static DataTable GetAllValuesOfPurchasesPerClientsInThisYear()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllValuesOfPurchasesPerClientsOnThisYear", Connection))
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

        //
        public static DataTable GetAllClientsPurchasesProductsByClientID(int ClientID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientsPurchasesProducts", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ClientID", ClientID);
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
        public static DataTable GetAllClientsPurchasesProductsByClientIDInThisYear(int ClientID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllClientsPurchasesProductsinThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure; 
                    command.Parameters.AddWithValue("@ClientID", ClientID);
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


        public static DataTable GetAllHistorySalesWithForReturnGoods(byte SaleType)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesWithForReturnGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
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

        public static DataTable GetAllHistorySalesWithForReturnGoodsByPage(short PageNumber,byte SaleType)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesWithForReturnGoodsByPage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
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

        //




        public static DataTable GetAllHistorySalesWithForReturnSales(byte SaleType)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesWithForReturnSales", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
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

        public static DataTable GetAllHistorySalesWithForReturnSalesByPage(short PageNumber, byte SaleType)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesWithForReturnSalesByPage", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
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


        public static DataTable GetAllHistorySalesWithBetwwenDateForReturnSales(byte SaleType, DateTime FromDate, DateTime ToDate)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistorySalesBetwwenDateForReturnSales", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleType", SaleType);
                    command.Parameters.AddWithValue("@FromDate", FromDate);
                    command.Parameters.AddWithValue("@ToDate", ToDate);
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



        public static decimal GetTransportationExpensesPrice(int SaleID, ref short CarID)
        {
            decimal price = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTransportationExpensesPriceForSales", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SaleID", SaleID);

                    SqlParameter priceParam = new SqlParameter("@Price", SqlDbType.Decimal)
                    {
                        Direction = ParameterDirection.Output,
                        Precision = 9,
                        Scale = 2
                    };
                    command.Parameters.Add(priceParam);


                    SqlParameter carIdParam = new SqlParameter("@CarID", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(carIdParam);

                    try
                    {

                        connection.Open();
                        command.ExecuteNonQuery();


                        price = (decimal)priceParam.Value;
                        CarID = (short)carIdParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
        
        public static decimal GetTotalPriceInInvoiceWithTax(int SaleID, ref decimal Tax)
        {
            decimal price = -1;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTotalPriceInInvoiceWithTaxForSales", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@SaleID", SaleID);

                    SqlParameter TotalPriceParam = new SqlParameter("@TotalPrice", SqlDbType.Decimal)
                    {
                        Direction = ParameterDirection.Output,
                        Precision = 12,
                        Scale = 2
                    };
                    command.Parameters.Add(TotalPriceParam);


                    SqlParameter TaxParam = new SqlParameter("@Tax", SqlDbType.Decimal)
                    {
                        Direction = ParameterDirection.Output,
                        Precision = 9,
                        Scale = 2
                    };
                    command.Parameters.Add(TaxParam);

                    try
                    {

                        connection.Open();
                        command.ExecuteNonQuery();


                        price = (decimal)TotalPriceParam.Value;
                        Tax = (decimal)TaxParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return price;
        }
  
        public static short GetDurationOfDaysToReturnGoods()
        {
            short Tax = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetDurationOfDaysToReturnGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter TaxParam = new SqlParameter("@Days", SqlDbType.SmallInt);
                    TaxParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(TaxParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        Tax = (short)TaxParam.Value;
                    }
                    catch (Exception ex)
                    {

                    }
                }
            }

            return Tax;
        }

        public static DataTable GetAllSaleInvoiceBySaleID(int SaleID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSaleInvoiceBySaleID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);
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

        public static DataTable GetMovementsOfGoodsSoldBySaleID(int SaleID, string ProductName)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllMovementsOfGoodsSoldBySaleID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);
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

        public static bool IsProductsExistsInSaleInvoice(int SaleID, string ProductName)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsProductsExistsInSaleInvoice", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@SaleID", SaleID);
                    Command.Parameters.AddWithValue("@ProductName", ProductName);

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



        public static decimal GetQuantityPreviouslySold(int SaleID, string ProductName, string ToMeasuringUnit)
        {
            decimal Quantity = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetQuantityPreviouslySold", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);
                    command.Parameters.AddWithValue("@ProductName", ProductName);
                    command.Parameters.AddWithValue("@MeasuringUnit", ToMeasuringUnit);

 
                    SqlParameter amountParam = new SqlParameter("@Quantity", SqlDbType.Decimal)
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
                        Quantity = (decimal)command.Parameters["@Quantity"].Value;

                    }
                    catch (Exception ex)
                    {
                        // Handle exception (optional)
                    }
                }
            }

            return Quantity;
        }


        public static DataTable GetAllDetailsOldMovementsOfGoods(int SaleID, string ProductName)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllDetailsOldMovementsOfGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID); 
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
        public static DataTable GetAllStatisticsPerUsersForSales()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStatisticsPerUsersForSales", Connection))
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
        
       public static DataTable GetAllStatisticsPerUsersForSalesInSpecifiedTime(byte Date)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStatisticsPerUsersForSalesInSpecifiedTime", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Date", Date);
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


        public static DataTable GetSAllSalesByUserID(short UserID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSAllSalesByUserID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);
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
        public static DataTable GetSAllSalesByUserIDInThisYear(short UserID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSAllSalesByUserIDInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@UserID", UserID);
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


        public static DataTable GetAllStatisticsPerUsersForOrders()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStatisticsPerUsersForOrders", Connection))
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

        public static DataTable GetAllStatisticsPerUsersForOrdersInSpecifiedTime(byte Date)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetStatisticsPerUsersForOrdersInSpecifiedTime", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@Date", Date);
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


        public static bool CancleSales(int SaleID, short UserID)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_CancelSaleByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@SaleID", SaleID);
                    command.Parameters.AddWithValue("@UserID", UserID);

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


        public static byte GetTheNumberOfInvoiceModifications(int SaleID, ref DateTime DateOfLastModification)
        {
            byte Count = 1; // Default value

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTheNumberOfInvoiceModifications", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);

                    // Define output parameter for @Count
                    SqlParameter countParam = new SqlParameter("@Count", SqlDbType.TinyInt)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(countParam);

                    // Define output parameter for @DateOfLastModification
                    SqlParameter dateParam = new SqlParameter("@DateOfLastModification", SqlDbType.Date)
                    {
                        Direction = ParameterDirection.Output
                    };
                    command.Parameters.Add(dateParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve the output values
                        Count = (command.Parameters["@Count"].Value != DBNull.Value)
                                ? (byte)command.Parameters["@Count"].Value
                                : (byte)1; // Default to 1 if NULL

                        DateOfLastModification = (command.Parameters["@DateOfLastModification"].Value != DBNull.Value)
                                ? Convert.ToDateTime(command.Parameters["@DateOfLastModification"].Value)
                                : DateTime.Now; // Default to current date if NULL
                    }
                    catch (Exception ex)
                    {
                        // Handle exception (log it if needed)
                    }
                }
            }

            return Count;
        }

        public static DataTable GetAllInvoiceSaleByIDAndNumberInvoiceSales(int SaleID, byte NumberInvoiceSales)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllInvoiceSaleByIDAndNumberInvoiceSales", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SaleID", SaleID);
                    command.Parameters.AddWithValue("@NumberInvoiceSales", NumberInvoiceSales);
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
