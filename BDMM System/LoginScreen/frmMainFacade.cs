using BDMM_Buisness; 
using BDMMSystem;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using static BDMMSystem.clsGlobal;

namespace BDMM_System
{
    public partial class frmMainFacade :  Form
    {
        public frmMainFacade()
        {
            InitializeComponent();
        }

        private void   _LoadData()
        {
            clsFormat.FormStyler.ApplyStandardStyle(this);

            string  TotalEmployee = "";
            string  TotalSupplier = "";
            string  TotalClient = "";
            string  PaymentReminders = "";
            string  RevenueReminder = "";
            string  TotalSales = "";
            string  TotalOrders = "";
            string  TotalIncomingActiveCheck = "";
            string  TotalIncomingActiveCheckNow = "";
            string  TotalActiveChecksSent = "";
            string  TotalActivechecksSentNow = "";

            if (clsUser.FindHomeScreenData(
     ref TotalEmployee,
     ref TotalSupplier,
     ref TotalClient,
     ref PaymentReminders,
     ref RevenueReminder,
     ref TotalSales,
     ref TotalOrders,
     ref TotalIncomingActiveCheck,
     ref TotalIncomingActiveCheckNow,
     ref TotalActiveChecksSent,
     ref TotalActivechecksSentNow))
            {
                lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;
                lbTotalEmployee.Text = TotalEmployee;
                lbTotalSupplier.Text = TotalSupplier;
                lbTotalClient.Text = TotalClient;
                lbPaymentReminders.Text = PaymentReminders;
                lbRevenueReminder.Text = RevenueReminder;
                lbTotalSales.Text = TotalSales;
                lbTotalOrders.Text = TotalOrders;
                lbTotalIncomingActiveCheck.Text = TotalIncomingActiveCheck;
                lbTotalIncomingActiveCheckNow.Text = TotalIncomingActiveCheckNow;
                lbTotalActiveChecksSent.Text = TotalActiveChecksSent;
                lbTotalActivechecksSentNow.Text = TotalActivechecksSentNow;
                 
            }
            else
            {
                MessageBox.Show("Somthing is weong !", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void frmMainFacade_Load(object sender, EventArgs e)
        {
             _LoadData(); clsFormat.FormStyler.ApplyStandardStyle(this);

        }

   
 
    }
}
