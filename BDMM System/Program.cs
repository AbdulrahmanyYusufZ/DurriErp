using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using BDMM_Buisness;
using BDMMSystem;
using static BDMMSystem.clsGlobal;

namespace BDMM_System
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
 
        static void Main()
        {
            clsGlobal.DefaultLanguage = clsMainSettings.GetDefaultLanguage();
            clsGlobal.CurrentLanguage = DefaultLanguage == "en-US" ? enDefaultLanguage.English : enDefaultLanguage.Arabic;
            Thread.CurrentThread.CurrentUICulture = new CultureInfo(clsGlobal.DefaultLanguage);
            Thread.CurrentThread.CurrentCulture = new CultureInfo(clsGlobal.DefaultLanguage);
             
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
             
            Application.Run(new frmLogin());
        }
    }
}
