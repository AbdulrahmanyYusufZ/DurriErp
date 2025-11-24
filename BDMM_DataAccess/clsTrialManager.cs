using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.NetworkInformation;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DeviceId;
namespace BDMM_DataAccess
{
    public class clsTrialManagerDataAccess
    {
        private const string SecretKey = "oHyugLO5nCS9AqXi891i8";

        private static string ConnectionString => clsDataAccessSettings.ConnectionString;

        public static bool IsTrialStarted()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SP_IsTrialStarted", conn))
            {
                conn.Open();
                return (int)cmd.ExecuteScalar() == 1;
            }
        }

        public static bool InitializeTrial()
        {
            try
            {
                string mac = GetMacAddress();
                DateTime startDate = DateTime.Today;

                using (SqlConnection conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();

                    for (int i = 0; i < 7; i++)
                    {
                        DateTime runDate = startDate.AddDays(i);
                        DateTime previousDate = runDate.AddDays(-1);

                        string sig = GenerateSignature(mac, runDate, previousDate);

                        using (SqlCommand cmd = new SqlCommand("SP_AddTrialDay", conn))
                        {
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@RunDate", runDate);
                            cmd.Parameters.AddWithValue("@Signature", sig);
                            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return false;
            }

            return true;
        }

        public static bool IsTodaySignatureValid(ref string message)
        {
            try
            {
                string mac = GetMacAddress();
                DateTime today = DateTime.Today;
                DateTime yesterday = today.AddDays(-1);


                string expectedSignature = GenerateSignature(mac, today, yesterday);
                string dbSignature = GetSignatureForDate(today);
                if (dbSignature == null)
                {
                    message = "❌ انتهت فترة التجربة. الرجاء التفعيل.";
                    return false;
                }

                if (expectedSignature != dbSignature)
                {
                    message = "⚠️ تم اكتشاف محاولة تحايل على نظام الحماية.\n" +
            "نذكّرك بأن استخدام البرنامج بعد انتهاء النسخة التجريبية بدون ترخيص رسمي يُعد انتهاكًا للحقوق وسرقة لمجهود الغير.\n" +
            "يرجى العلم بأنه سيتم اتخاذ الإجراءات القانونية اللازمة في حال الاستمرار في الاستخدام غير الشرعي.\n" +
            "الرجاء التواصل معنا لتفعيل النسخة الكاملة.";

                    return false;
                }

                // message = "✅ التوقيع صحيح";
                message = "";
                return true;
            }
            catch
            {
                message = "⚠️ حدث خطأ أثناء التحقق من التوقيع.";
                return false;
            }
        }


        public static bool IsTodayValid(ref string Message)
        {
            byte TrialDayCount = (byte)GetTrialDayCount();


            if (TrialDayCount > 0 && TrialDayCount != 7)
            {
                // Message = "النسخة التجريبية غير صالحة, تم اكتشاف تلاعب في عدد الأيام اذ انها لا تساوي سبعة.";
                Message = "⚠️ تم اكتشاف محاولة تحايل على نظام الحماية.\n" +
          "نذكّرك بأن استخدام البرنامج بعد انتهاء النسخة التجريبية بدون ترخيص رسمي يُعد انتهاكًا للحقوق وسرقة لمجهود الغير.\n" +
          "يرجى العلم بأنه سيتم اتخاذ الإجراءات القانونية اللازمة في حال الاستمرار في الاستخدام غير الشرعي.\n" +
          "الرجاء التواصل معنا لتفعيل النسخة الكاملة.";

                return false;
            }
            if (TrialDayCount == 0)
            {
                if (HasRealDataForClient() > 0 || HasRealDataForSales() > 0 || HasRealDataForProducts() > 0)
                {
                    //  Message = " النسخة التجريبية غير صالحة, تم اكتشاف بيانات حقيقية في قاعدة البيانات مع عدد وجود اي توقيعات.";
                    Message = "⚠️ تم اكتشاف محاولة تحايل على نظام الحماية.\n" +
             "نذكّرك بأن استخدام البرنامج بعد انتهاء النسخة التجريبية بدون ترخيص رسمي يُعد انتهاكًا للحقوق وسرقة لمجهود الغير.\n" +
             "يرجى العلم بأنه سيتم اتخاذ الإجراءات القانونية اللازمة في حال الاستمرار في الاستخدام غير الشرعي.\n" +
             "الرجاء التواصل معنا لتفعيل النسخة الكاملة.";

                    return false;
                }
                // Add new trial days
                if (InitializeTrial())
                {
                    Message = "✅ تم بدء النسخة التجريبية. لديك 7 أيام.";
                    return true;
                }
                else
                {
                    Message = "❌ فشل في بدء النسخة التجريبية. يرجى المحاولة لاحقاً.";
                    return false;
                }
            }
            if (HasRealDataForClient() > 20 || HasRealDataForSales() > 50 || HasRealDataForProducts() > 25 || HasRealDataForOrders() > 50)
            {
                Message = "❌ تم تجاوز الحد المسموح به في النسخة التجريبية.\nيرجى ترقية البرنامج للاستمرار في الاستخدام.";
                return false;
            }

            else if (TrialDayCount == 7)
            {
                return IsTodaySignatureValid(ref Message);
            }
            Message = "النسخة التجريبية غير صالحة, هناك خطأ ما.";
            return false;
        }

        public static int GetTrialDayCount()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM TrialChain", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return 0;
            }
        }


        public static bool HasTrialExpired()
        {
            return GetTrialDayCount() >= 7;
        }

        private static string GetSignatureForDate(DateTime date)
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SP_GetTrialSignatureByDate", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure; // ✅ مهم جداً
                cmd.Parameters.AddWithValue("@RunDate", date);

                conn.Open();
                object result = cmd.ExecuteScalar();

                return result != null ? result.ToString() : null;
            }
        }

        private static int HasRealDataForClient()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Clients", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return -1;
            }
        }

        private static int HasRealDataForSales()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Sales", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return -1;
            }
        }

        private static int HasRealDataForProducts()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Products", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return -1;
            }
        }

        private static int HasRealDataForOrders()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(ConnectionString))
                using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Orders", conn))
                {
                    conn.Open();
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return -1;
            }
        }

        public static string GenerateSignature(string macAddress, DateTime today, DateTime yesterday)
        { 
            string fixedToday = today.ToString("yyyyMMdd");
            string fixedYesterday = yesterday.ToString("yyyyMMdd");

            string input = macAddress + fixedToday + fixedYesterday + SecretKey;

            using (SHA256 sha = SHA256.Create())
            {
                byte[] hash = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "");
            }
        }

        public static string GetMacAddress()
        {
            // ابحث فقط عن Wi-Fi أو Ethernet الحقيقي
            var nic = NetworkInterface
                .GetAllNetworkInterfaces()
                .Where(n =>
                    (n.NetworkInterfaceType == NetworkInterfaceType.Wireless80211 ||
                     n.NetworkInterfaceType == NetworkInterfaceType.Ethernet) &&
                    n.GetPhysicalAddress().ToString().Length == 12
                )
                .FirstOrDefault();

            return nic != null
                ? nic.GetPhysicalAddress().ToString()
                : "UNKNOWN";
        }




        public static int AddNewActivation(string MacAddress, string ActivationCode)
        {
            int ID = -1;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand Command = new SqlCommand("SP_AddNewActivation", Connection))
                {
                    Command.CommandType = CommandType.StoredProcedure;

                    Command.Parameters.AddWithValue("@MacAddress", MacAddress);
                    Command.Parameters.AddWithValue("@ActivationCode", ActivationCode);

                    SqlParameter newClientIDParam = Command.Parameters.Add("@NewActivationID", SqlDbType.Int);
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

        public static string GetActivationCode()
        {
            string ActivationCode = null;

            using (SqlConnection Connection = new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (SqlCommand command = new SqlCommand("SP_GetActivationCode", Connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    SqlParameter ActivationCodParam = new SqlParameter("@ActivationCode", SqlDbType.NVarChar, -1);
                    ActivationCodParam.Direction = ParameterDirection.Output;
                    command.Parameters.Add(ActivationCodParam);

                    try
                    {
                        Connection.Open();
                        command.ExecuteNonQuery();

                        ActivationCode = ActivationCodParam.Value != DBNull.Value
                            ? ActivationCodParam.Value.ToString()
                            : null;
                    }
                    catch (Exception ex)
                    {
                        ActivationCode = null;
                    }
                }
            }

            return ActivationCode;
        }  
    }
}
