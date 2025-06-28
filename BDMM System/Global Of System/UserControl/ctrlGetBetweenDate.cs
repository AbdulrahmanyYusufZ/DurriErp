using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class ctrlGetBetweenDate : UserControl
    {
        public ctrlGetBetweenDate()
        {
            InitializeComponent();
        }  
        
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, DateTime StartDate, DateTime EndDate);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private void ctrlGetBetweenDate_Load(object sender, EventArgs e)
        {
            nupYearEndDate.Minimum = 2024; nupYearEndDate.Maximum = DateTime.Now.Year;
            nupYearEndDate.Value = DateTime.Now.Year;
            nupMounthEndDate.Value = DateTime.Now.Month;
            nupDayEndDate.Value = DateTime.Now.Day;


            nupYearStartDate.Minimum = 2024; nupYearStartDate.Maximum = DateTime.Now.Year;
            nupYearStartDate.Value = DateTime.Now.Year;
            nupMounthStartDate.Value = 1;
            nupDayStartDate.Value = 1;
        }

        private void btnDone_Click(object sender, EventArgs e)
        {
            DateTime StartDate = clsFormat.ConvertToDate(Convert.ToInt16(nupYearStartDate.Value), Convert.ToByte(nupMounthStartDate.Value), Convert.ToByte(nupDayStartDate.Value));
            DateTime EndDate = clsFormat.ConvertToDate(Convert.ToInt16(nupYearEndDate.Value), Convert.ToByte(nupMounthEndDate.Value), Convert.ToByte(nupDayEndDate.Value));

            DataBack?.Invoke(this, StartDate, EndDate);
        }

        private void nupMounthStartDate_ValueChanged(object sender, EventArgs e)
        {
            nupDayStartDate.Maximum = clsValidatoin.GetMaximumDayOfMonth((Convert.ToInt16(nupYearStartDate.Value)), Convert.ToByte(nupMounthStartDate.Value));

        }

        private void nupMounthEndDate_ValueChanged(object sender, EventArgs e)
        {
            nupDayEndDate.Maximum = clsValidatoin.GetMaximumDayOfMonth((Convert.ToInt16(nupYearEndDate.Value)), Convert.ToByte(nupMounthEndDate.Value));
        }
    }
}
