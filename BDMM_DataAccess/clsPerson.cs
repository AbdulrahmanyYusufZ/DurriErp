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
    public class clsPersonDataLayer
    {
        public static int AddNewPerson(string Name, string PhoneNumber, DateTime DateAdded, string Address)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_AddNewPerson", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);


                    if (PhoneNumber != null)
                    {
                        Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@PhoneNumber", System.DBNull.Value);
                    }

                    Command.Parameters.AddWithValue("@DateAdded", DateAdded);


                    if (Address != null)
                    {
                        Command.Parameters.AddWithValue("@Address", Address);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@Address", System.DBNull.Value);
                    }
                    SqlParameter outputIdParam = new SqlParameter("@NewPersonID", SqlDbType.Int)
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

        public static bool UpDatePerson(int PersonID, string Name, string PhoneNumber, DateTime DateAdded, string Address)
        {
            int rowsAffected = 0;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_UpdatePerson", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);

                    Command.Parameters.AddWithValue("@Name", Name);


                    if (PhoneNumber != null)
                    {
                        Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@PhoneNumber", System.DBNull.Value);
                    }

                    Command.Parameters.AddWithValue("@DateAdded", DateAdded);


                    if (Address != null)
                    {
                        Command.Parameters.AddWithValue("@Address", Address);
                    }
                    else
                    {
                        Command.Parameters.AddWithValue("@Address", System.DBNull.Value);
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

        public static bool DeletePerson(int PersonID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_DeletePerson", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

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

        public static bool FindByIDPerson(int PersonID, ref string Name, ref string PhoneNumber, ref DateTime DateAdded, ref string Address)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_FindByPersonID", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@PersonID", PersonID);
                    try
                    {
                        Connection.Open();

                        SqlParameter NameParam = Command.Parameters.Add("@Name", SqlDbType.NVarChar, 200);
                        NameParam.Direction = ParameterDirection.Output;

                        SqlParameter PhoneNumberParam = Command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20);
                        PhoneNumberParam.Direction = ParameterDirection.Output;

                        SqlParameter DateAddedParam = Command.Parameters.Add("@DateAdded", SqlDbType.Date);
                        DateAddedParam.Direction = ParameterDirection.Output;

                        SqlParameter AddressParam = Command.Parameters.Add("@Address", SqlDbType.NVarChar, 200);
                        AddressParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

                        Name = NameParam.Value != DBNull.Value ? NameParam.Value.ToString() : null;

                        PhoneNumber = PhoneNumberParam.Value != DBNull.Value ? PhoneNumberParam.Value.ToString() : null;

                        DateAdded = DateAddedParam.Value != DBNull.Value ? Convert.ToDateTime(DateAddedParam.Value) : DateTime.MinValue;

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

        public static bool IsPersonExist(int PersonID)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_IsPersonExists", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure; Command.Parameters.AddWithValue("@PersonID", (object)PersonID ?? DBNull.Value);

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

        public static bool IsPersonExistsByName(string Name)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsPesonExistsByName", Connection))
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

        public static bool IsPersonExistsByPhone(string PhoneNumber)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_IsPesonExistsByPhoneNumber", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;
                    Command.Parameters.AddWithValue("@PhoneNumber", PhoneNumber);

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


        public static bool IsPhoneNumberExists(string phoneNumber)
        {
            bool isFound = false;

            using (SqlConnection connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_IsPhoneNumberExists", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.AddWithValue("@PhoneNumber", phoneNumber);


                    SqlParameter returnParameter = new SqlParameter("@ReturnVal", SqlDbType.SmallInt)
                    {
                        Direction = ParameterDirection.ReturnValue
                    };
                    command.Parameters.Add(returnParameter);

                    try
                    {
                        connection.Open();
                        command.ExecuteNonQuery();

           
                        isFound = (int)returnParameter.Value == 1;
                    }
                    catch (Exception ex)
                    {
                    }
                }
            }

            return isFound;
        }



        public static DataTable AllPerson()
        {

            DataTable dataTable = new DataTable();

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetAllPersons", Connection))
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
     
        public static bool GetNumberByName(string Name, ref string PhoneNumber)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {


                using (SqlCommand Command = new SqlCommand("SP_GetPhoneNumberByName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    try
                    {
                        Connection.Open();

                      

                        SqlParameter PhoneNumberParam = Command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20);
                        PhoneNumberParam.Direction = ParameterDirection.Output;


                        Command.ExecuteNonQuery();

                       

                        PhoneNumber = PhoneNumberParam.Value != DBNull.Value ? PhoneNumberParam.Value.ToString() : null;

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
        public static bool GetAddressByName(string Name, ref string Address)
        {
            bool isFound = false;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_GetAddressByName", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@Name", Name);
                    try
                    {
                        Connection.Open();

                        SqlParameter AddressParam = Command.Parameters.Add("@Address", SqlDbType.NVarChar, 200);
                        AddressParam.Direction = ParameterDirection.Output;

                        Command.ExecuteNonQuery();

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
    }
}
