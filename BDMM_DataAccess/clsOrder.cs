using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Windows.Forms;

namespace BDMM_DataAccess
{
    public class clsOrderDataLayer
    {
        public static int AddNewOrder(string invoiceString, short CountOfInvoiceRows ,string processName, string supplierName, decimal totalPrice, bool? delivery,
            decimal? TransportationExpensesPrice,
            short? CarID,
                           DateTime expectedDeliveryDate, DateTime? actualReceiptDate, bool? receivingStatus,
                           string paymentMethod, string note, string wareHouse, int discount,short  UserID , decimal? AmountCash,short? TreasuryID, decimal? AmountPostpaid, string Notepostpaid , DateTime ? NextPaymentDateForPostPaid
            , short? FromBankAccountID, short? ToBankAccountID, Decimal? AmountBankTransfer, string NoteBankTransfer,
                           string CheckNumber, short? FromBankAccountIDForCheck, Decimal? AmountCheck, bool? CheckStatus, string NoteCheck, DateTime? CheckCashingDate)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewOrder", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;


                    Command.Parameters.AddWithValue("@AllInvoiceString", invoiceString);
                    Command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    Command.Parameters.AddWithValue("@ProccesName", string.IsNullOrEmpty(processName) ? DBNull.Value : (object)processName);
                    Command.Parameters.AddWithValue("@SupplierName", supplierName);
                    Command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                 
                    Command.Parameters.AddWithValue("@Delivery", delivery.HasValue ? (object)delivery.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TransportationExpensesPrice", TransportationExpensesPrice.HasValue ? (object)TransportationExpensesPrice.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@CarID",CarID.HasValue ? (object)CarID.Value : DBNull.Value);
                  
                    Command.Parameters.AddWithValue("@ExpectedDeliveryDate", expectedDeliveryDate);
                    Command.Parameters.AddWithValue("@ActualReceiptDate", actualReceiptDate.HasValue ? (object)actualReceiptDate.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ReceivingStatus", receivingStatus.HasValue ? (object)receivingStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrEmpty(paymentMethod) ? DBNull.Value : (object)paymentMethod);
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
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@NoteCheck", string.IsNullOrEmpty(NoteCheck) ? DBNull.Value : (object)NoteCheck);
                    Command.Parameters.AddWithValue("@CheckCashingDate", CheckCashingDate.HasValue ? (object)CheckCashingDate.Value : DBNull.Value);



                    SqlParameter newProductIDParam = Command.Parameters.Add("@NewOrderID", SqlDbType.Int);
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
            return IsOrderExist(ID) == true ? ID : -1;
        }
        public static bool IsOrderExist(int OrderID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsOrderExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@OrderID", OrderID);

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
        public static bool UpdateOrder(
int orderID,bool ReturnTheGoods ,
string invoiceString, short CountOfInvoiceRows, string processName, string supplierName, decimal totalPrice, bool? delivery,
            decimal? TransportationExpensesPrice,
            short? CarID,
                           DateTime expectedDeliveryDate, DateTime? actualReceiptDate, bool? receivingStatus,
                           string paymentMethod, string note, string wareHouse, int discount, short UserID, decimal? AmountCash, short? TreasuryID, decimal? AmountPostpaid, string Notepostpaid, DateTime ? NextPaymentDateForPostPaid
            , short? FromBankAccountID, short? ToBankAccountID, Decimal? AmountBankTransfer, string NoteBankTransfer,
                           string CheckNumber, short? FromBankAccountIDForCheck, Decimal? AmountCheck, bool? CheckStatus, string NoteCheck, DateTime? CheckCashingDate)
        {
            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_UpdateOrder", connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@OrderID", orderID);
                    Command.Parameters.AddWithValue("@ReturnTheGoods", ReturnTheGoods);
                    Command.Parameters.AddWithValue("@AllInvoiceString", invoiceString);
                    Command.Parameters.AddWithValue("@RowsCount", CountOfInvoiceRows);
                    Command.Parameters.AddWithValue("@ProccesName", string.IsNullOrEmpty(processName) ? DBNull.Value : (object)processName);
                    Command.Parameters.AddWithValue("@SupplierName", supplierName);
                    Command.Parameters.AddWithValue("@TotalPrice", totalPrice);
                    Command.Parameters.AddWithValue("@Delivery", delivery.HasValue ? (object)delivery.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@TransportationExpensesPrice", TransportationExpensesPrice.HasValue ? (object)TransportationExpensesPrice.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@CarID", CarID.HasValue ? (object)CarID.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ExpectedDeliveryDate", expectedDeliveryDate);
                    Command.Parameters.AddWithValue("@ActualReceiptDate", actualReceiptDate.HasValue ? (object)actualReceiptDate.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@ReceivingStatus", receivingStatus.HasValue ? (object)receivingStatus.Value : DBNull.Value);
                    Command.Parameters.AddWithValue("@PaymentMethod", string.IsNullOrEmpty(paymentMethod) ? DBNull.Value : (object)paymentMethod);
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
                    Command.Parameters.AddWithValue("@CheckStatus", CheckStatus.HasValue ? (object)CheckStatus.Value : DBNull.Value);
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


        public static bool DeleteOrder(int OrderID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeleteOrder", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@OrderID", (object)OrderID ?? DBNull.Value);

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

        public static bool FindByIDOrder(int orderID, ref string processName, ref string supplierName, ref bool? delivery,
                                  ref decimal? transportationExpensesPrice, ref short? carID, ref DateTime expectedDeliveryDate, ref DateTime? actualReceiptDate,
                                  ref bool? receivingStatus, ref string paymentMethod, ref string note, ref string wareHouse,
                                  ref int discount, ref short? treasuryID, ref decimal? amountCash, ref decimal? amountPostpaid, ref string notepostpaid, ref DateTime? NextPaymentDateForPostPaid,
                                  ref short? fromBankAccountID, ref short? toBankAccountID, ref decimal? amountBankTransfer, ref string noteBankTransfer,
                                  ref string checkNumber, ref short? fromBankAccountIDForCheck, ref decimal? amountCheck, ref bool? checkStatus, ref string noteCheck, ref DateTime? CheckCashingDate
        , ref  bool? ItWasReceived, ref decimal TotalPriceAll)
    

        {
            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_FindByOrderID", Connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@OrderID", orderID);

                        // Add output parameters
                        command.Parameters.Add("@ProccesName", SqlDbType.NVarChar, 200).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@SupplierName", SqlDbType.NVarChar, 200).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TotalPriceAll", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ExpectedDeliveryDate", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ActualReceiptDate", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@DateOfOrder", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@WareHouse", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ReceivingStatus", SqlDbType.Bit).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Delivery", SqlDbType.Bit).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CarID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TransportationExpensesPrice", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@PaymentMethod", SqlDbType.NVarChar, 100).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Note", SqlDbType.NVarChar, 300).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountCash", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@TreasuryID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountPostpaid", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@Notepostpaid", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NextPaymentDateForPostPaid", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@FromBankAccountID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ToBankAccountID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountBankTransfer", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NoteBankTransfer", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CheckNumber", SqlDbType.NVarChar, 20).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@AmountCheck", SqlDbType.Decimal).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@FromBankAccountIDForCheck", SqlDbType.SmallInt).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CheckStatus", SqlDbType.Bit).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@NoteCheck", SqlDbType.NVarChar, 150).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@CheckCashingDate", SqlDbType.DateTime).Direction = ParameterDirection.Output;
                        command.Parameters.Add("@ItWasReceived", SqlDbType.Bit).Direction = ParameterDirection.Output;

                        Connection.Open();
                        command.ExecuteNonQuery();

                        // Retrieve output parameters
                        processName = command.Parameters["@ProccesName"].Value.ToString();
                        supplierName = command.Parameters["@SupplierName"].Value.ToString();
                        TotalPriceAll = Convert.ToDecimal(command.Parameters["@TotalPriceAll"].Value);
                        expectedDeliveryDate = (DateTime)command.Parameters["@ExpectedDeliveryDate"].Value;
                        actualReceiptDate = command.Parameters["@ActualReceiptDate"].Value as DateTime?;
                        receivingStatus = command.Parameters["@ReceivingStatus"].Value as bool?;
                        delivery = command.Parameters["@Delivery"].Value as bool?;
                        carID = command.Parameters["@CarID"].Value as short?;
                        transportationExpensesPrice = command.Parameters["@TransportationExpensesPrice"].Value as decimal?;
                        paymentMethod = command.Parameters["@PaymentMethod"].Value.ToString();
                        note = command.Parameters["@Note"].Value.ToString();
                        wareHouse = command.Parameters["@WareHouse"].Value.ToString();
                        amountCash = command.Parameters["@AmountCash"].Value as decimal?;
                        treasuryID = command.Parameters["@TreasuryID"].Value as short?;
                        amountPostpaid = command.Parameters["@AmountPostpaid"].Value as decimal?;
                        notepostpaid = command.Parameters["@Notepostpaid"].Value.ToString();
                        NextPaymentDateForPostPaid = command.Parameters["@NextPaymentDateForPostPaid"].Value as DateTime?;
                        fromBankAccountID = command.Parameters["@FromBankAccountID"].Value as short?;
                        toBankAccountID = command.Parameters["@ToBankAccountID"].Value as short?;
                        amountBankTransfer = command.Parameters["@AmountBankTransfer"].Value as decimal?;
                        noteBankTransfer = command.Parameters["@NoteBankTransfer"].Value.ToString();
                        checkStatus = command.Parameters["@CheckStatus"].Value as bool?;
                        checkNumber = command.Parameters["@CheckNumber"].Value.ToString();
                        fromBankAccountIDForCheck = command.Parameters["@FromBankAccountIDForCheck"].Value as short?;
                        amountCheck = command.Parameters["@AmountCheck"].Value as decimal?;
                        noteCheck = command.Parameters["@NoteCheck"].Value.ToString();
                        CheckCashingDate = command.Parameters["@CheckCashingDate"].Value as DateTime?;
                        ItWasReceived = command.Parameters["@ItWasReceived"].Value as bool?;
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public static DataTable GetAllOrderRequested()
        {


            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllOrderRequested", Connection))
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
        
        public static DataTable GetAllOrderExecuted(short PageNumber)
        {


            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllOrderExecutedByPage", Connection))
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


        public static DataTable GetAllOrderWithStockRemining()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllGoodsAreAvailableForReturn", Connection))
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
            public static DataTable GetAllOrderWithStockReminingForSupplier(short? SupplierID)
        {

                DataTable dataTable = new DataTable();

                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand command = new SqlCommand("SP_GetAllGoodsAreAvailableForReturnForSuupplier", Connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID.HasValue ? (object)SupplierID.Value : DBNull.Value);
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



        public static DataTable GetAllOrderCancledByPage(short PageNumber)
        { 

            DataTable dataTable = new DataTable();
             
            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllOrderCancledByPage", Connection))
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
     
        public static DataTable GetAllPurchaseInvoiceByOrderID(int OrderID, bool AllQuantityOrRemainingQuantity)
        {


            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPurchaseInvoiceByOrderID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    command.Parameters.AddWithValue("@AllQuantityOrRemainingQuantity", AllQuantityOrRemainingQuantity);
                    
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


        public static bool CancleOrder(int OrderID, bool ReturnTheGoods)
        {

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString)) 
            {
                using (SqlCommand command = new SqlCommand("SP_CancelOrderByID", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    command.Parameters.AddWithValue("@ReturnTheGoods", ReturnTheGoods);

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

        public static bool OrderReceivedDone(int OrderID, string InvoiceAsString, short UserID, short RowsCount)
        {



            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_OrderReceivedDone", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@OrderID", OrderID);
                    command.Parameters.AddWithValue("@InvoiceString", InvoiceAsString);
                    command.Parameters.AddWithValue("@UserID", UserID);
                    command.Parameters.AddWithValue("@RowsCount", RowsCount);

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

        public static bool ReturnGoodsToTheSupplier(string GoodsDetailsAsString, short RowsCount, decimal ReturnPrice, short SupplierID, short UserID)
        {



            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_ReturnGoodsToTheSupplier", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@InvoiceString", GoodsDetailsAsString);
                    command.Parameters.AddWithValue("@RowsCount", RowsCount);
                    command.Parameters.AddWithValue("@ReturnPrice", ReturnPrice);
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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

        public static DataTable GetAllValuesOfOrdersPerSuppliers()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllValuesOfOrdersPerSuppliers", Connection))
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
        public static DataTable GetAllValuesOfOrdersPerSuppliersInThisYear()
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllValuesOfOrdersPerSuppliersInThisYear", Connection))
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

        public static DataTable GetAllHistoryOrdersBySupplierID(short SupplierID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryOrdersBySupplierID", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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
        public static DataTable GetAllHistoryOrdersBySupplierIDInThisYear(short SupplierID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllHistoryOrdersBySupplierIDInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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


        public static DataTable GetAllSupplierOrdersProducts(short SupplierID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierOrdersProducts", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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
        public static DataTable GetAllSupplierOrdersProductsInThisYear(short SupplierID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllSupplierOrdersProductsInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@SupplierID", SupplierID);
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


        public static DataTable GetSAllOrdersByUserID(short UserID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetSAllOrdersByUserID", Connection))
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
        public static DataTable GetSAllOrdersByUserIDInThisYear(short UserID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllOrdersByUserIDInThisYear", Connection))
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


        public static DataTable GetAllRecordReturnsOfGoodsByPage(short PageNumber)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllRecordReturnsOfGoodsByPage", Connection))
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


        public static DataTable GetInvoiceForTheReturnOfGoods(int GoodsReturnedID)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetInvoiceForTheReturnOfGoods", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@GoodsReturnedID", GoodsReturnedID);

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

        public static decimal GetTransportationPriceForOrder(int OrderID)
        {

            decimal Balance =0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetTransportationPriceForOrder", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@OrderID", OrderID);

                    SqlParameter positionIDParam = new SqlParameter("@Price", SqlDbType.Decimal);
                    positionIDParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(positionIDParam);
                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();
                        Balance = (decimal)positionIDParam.Value;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return Balance;
        }

    }
}
