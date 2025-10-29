using System;
using System.ComponentModel;          // LicenseManager
using System.Configuration;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Windows.Forms;

namespace BDMM_DataAccess
{
    static class clsDataAccessSettings
    {
        // ✅ حارس وقت التصميم: يمنع أي كود من الاشتغال داخل المصمم
        private static readonly bool IsDesignMode =
            LicenseManager.UsageMode == LicenseUsageMode.Designtime ||
            (Process.GetCurrentProcess().ProcessName?.IndexOf("devenv", StringComparison.OrdinalIgnoreCase) >= 0);

        // ✅ لا نقرأ ConnectionStrings في مُهيئات الحقول (كان سبب المشكلة)
        private static readonly Lazy<string> _masterConnectionString =
            new Lazy<string>(() => GetConnection("MasterConnectionString"));

        private static readonly Lazy<string> _connectionString =
            new Lazy<string>(() => GetConnection("ConnectionString"));

        public static string MasterConnectionString => _masterConnectionString.Value;
        public static string ConnectionString => _connectionString.Value;

        private static string GetConnection(string name)
        {
            if (IsDesignMode) return string.Empty; // المصمم فقط

            var cs = ConfigurationManager.ConnectionStrings[name]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException($"Connection string '{name}' غير موجود في App.config.");
            return cs;
        }

        // إن أردت اختيار أول اتصال شغال
        public static string GetWorkingConnectionString()
        {
            if (IsDesignMode) return string.Empty; // المصمم

            string[] names = { "Connection_Dev", "Connection_Express" };
            foreach (var name in names)
            {
                var cs = ConfigurationManager.ConnectionStrings[name]?.ConnectionString;
                if (!string.IsNullOrEmpty(cs) && TestConnection(cs))
                    return cs;
            }

            MessageBox.Show("تعذر الاتصال بأي من خوادم قواعد البيانات المحددة.", "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return string.Empty;
        }

        private static bool TestConnection(string connectionString)
        {
            if (IsDesignMode || string.IsNullOrWhiteSpace(connectionString)) return false;

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch { return false; }
        }

        public static void WritenEventSourse(Exception exception)
        {
            try
            {
                const string sourceName = "BDMM";

                if (IsDesignMode) return; // لا نلمس الـ EventLog في المصمم

                if (!EventLog.SourceExists(sourceName))
                    EventLog.CreateEventSource(sourceName, "Application");

                EventLog.WriteEntry(sourceName, exception.ToString(), EventLogEntryType.Error);
            }
            catch
            {
                // تجاهل مشاكل الصلاحيات على EventLog
            }
        }
    }
}
