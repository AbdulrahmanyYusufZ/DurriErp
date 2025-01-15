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
    public class clsItemDataLayer
    {
        public static int AddNewItem(string Name, byte SectionID, string Note)
        {
            int ID = -1;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_AddNewItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@Name", Name);
                        Command.Parameters.AddWithValue("@SectionID", SectionID);

                        if (!string.IsNullOrEmpty(Note))
                        {
                            Command.Parameters.AddWithValue("@Note", Note);
                        }
                        else
                        {
                            Command.Parameters.AddWithValue("@Note", DBNull.Value);
                        }

                        SqlParameter outputIdParam = new SqlParameter("@NewItemID", SqlDbType.Int)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(outputIdParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        ID = Convert.ToInt32(Command.Parameters["@NewItemID"].Value);
                    }
                }
            }
            catch (Exception ex)
            {
            }

            return ID;
        }


        public static bool UpDateItem(short ItemID, string Name, byte SectionID, string Note)
        {
            int rowsAffected = 0;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_UpdateItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemID", ItemID);
                        Command.Parameters.AddWithValue("@Name", Name);
                        Command.Parameters.AddWithValue("@SectionID", SectionID);

                        Command.Parameters.AddWithValue("@Note", string.IsNullOrEmpty(Note) ? DBNull.Value : (object)Note);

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


        public static bool DeleteItem(short ItemID)
        {
            bool isDeleted = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_DeleteItem", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                        SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                        {
                            Direction = ParameterDirection.ReturnValue
                        };
                        Command.Parameters.Add(returnParameter);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        isDeleted = (int)returnParameter.Value == 1;
                    }
                }
            }
            catch (Exception ex)
            {

                return false;
            }

            return isDeleted;
        }

        public static bool FindByIDItem(short ItemID, ref string Name, ref byte SectionID, ref string Note)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindByItemID", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@ItemID", ItemID);

                        SqlParameter NameParam = new SqlParameter("@Name", SqlDbType.NVarChar, 100)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(NameParam);

                        SqlParameter SectionIDParam = new SqlParameter("@SectionID", SqlDbType.TinyInt)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(SectionIDParam);

                        SqlParameter NoteParam = new SqlParameter("@Note", SqlDbType.NVarChar, 200)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(NoteParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        if (NameParam.Value != DBNull.Value)
                            Name = NameParam.Value.ToString();
                        else
                            Name = null;

                        if (SectionIDParam.Value != DBNull.Value)
                            SectionID = Convert.ToByte(SectionIDParam.Value);
                        else
                            SectionID = 0;

                        if (NoteParam.Value != DBNull.Value)
                            Note = NoteParam.Value.ToString();
                        else
                            Note = null;

                        isFound = true;
                    }
                }
            }
            catch (Exception ex)
            {
              
                isFound = false;
            }

            return isFound;
        }

        public static bool FindByIDItem(string Name, ref short ItemID, ref byte SectionID, ref string Note)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_FindByItemName", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;

                        Command.Parameters.AddWithValue("@Name", Name);

                        SqlParameter itemIDParam = new SqlParameter("@ItemID", SqlDbType.SmallInt)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(itemIDParam);

                        SqlParameter sectionIDParam = new SqlParameter("@SectionID", SqlDbType.TinyInt)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(sectionIDParam);

                        SqlParameter noteParam = new SqlParameter("@Note", SqlDbType.NVarChar, 200)
                        {
                            Direction = ParameterDirection.Output
                        };
                        Command.Parameters.Add(noteParam);

                        Connection.Open();
                        Command.ExecuteNonQuery();

                        if (itemIDParam.Value != DBNull.Value)
                            ItemID = (short)itemIDParam.Value;

                        if (sectionIDParam.Value != DBNull.Value)
                            SectionID = (byte)sectionIDParam.Value;

                        if (noteParam.Value != DBNull.Value)
                            Note = noteParam.Value.ToString();

                        isFound = true;
                    }
                }
            }
            catch (Exception ex)
            {
                isFound = false;
            }

            return isFound;
        }



        public static bool IsItemExist(short ItemID)
        {
            bool isFound = false;

            try
            {
                using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    using (SqlCommand Command = new SqlCommand("SP_IsItemExists", Connection))
                    {
                        Command.CommandType = CommandType.StoredProcedure;
                        Command.Parameters.AddWithValue("@ItemID", ItemID);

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


        public static DataTable AllItemByPage(short PageNumber)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemsByPage", Connection))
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

        public static DataTable AllItem()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItems", Connection))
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
        public static DataTable GetAllItemNameBySections(string SectionName)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemNameBySections", Connection))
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

        public static bool ISExistsItemByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsItemExistsByName", Connection))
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


        public static short GetItemIDByName(string name)
        {
            short ID = -1;


            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetItemIDByName", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;


                    command.Parameters.AddWithValue("@Name", name);


                    command.Parameters.Add("@ItemID", SqlDbType.SmallInt).Direction = ParameterDirection.Output;

                    try
                    {
                        Connection.Open();

                        command.ExecuteNonQuery();


                        ID = (short)command.Parameters["@ItemID"].Value;
                    }
                    catch (SqlException ex)
                    {
                    }
                }
            }


            return ID;
        }

        public static DataTable GetAllItemsStatistics()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemsStatistics", Connection))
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

        public static DataTable GetAllItemsStatisticsInThisYear()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemsStatisticsInThisYear", Connection))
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


        public static DataTable GetAllItemSales(short ItemID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemSales", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ItemID", ItemID);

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

        public static DataTable GetAllItemSalesInThisYear(short ItemID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemSalesInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ItemID", ItemID);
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

        public static DataTable GetAllItemOrders(short ItemID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemOrders", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ItemID", ItemID);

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

        public static DataTable GetAllItemOrdersInThisYear(short ItemID)
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllItemOrdersInThisYear", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ItemID", ItemID);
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
