using System;
using System.Configuration;
using System.Diagnostics;


namespace BDMM_DataAccess
{
    static class clsDataAccessSettings
    {

        public static string ConnectionString = ConfigurationManager.ConnectionStrings["ConnectionString"].ConnectionString;


        public static void WritenEventSourse(Exception exception)
        {
            // Specify the source name for the event log
            string sourceName = "BDMM";


            // Create the event source if it does not exist
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
            }
            // Log an information event

            EventLog.WriteEntry(sourceName, exception.Message, EventLogEntryType.Error);
        }
    }
}