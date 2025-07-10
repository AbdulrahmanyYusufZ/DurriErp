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
using System.Windows.Controls;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmComprehensiveFinancialStatistics : Form
    {
        public frmComprehensiveFinancialStatistics()
        {
            InitializeComponent();
        }

        private async Task _LoadData()
        {

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            byte? month = null;
            short year = (short)nupYear.Value;

            if (!checkBox1.Checked)
            {
                month = (byte)nupMounth.Value;
            }


            string totalRevenues = "";
            string totalExpenses = "";
            string netProfit = "";
            string profitRatio = "";
            string purchasingCosts = "";
            string totalDiscount = "";
            string totalDamagedCost = "";
            string inventoryCost = "";
            string totalTaxes = "";
            string salariesOfEmployees = "";
            string TransportationRevenuesForSales = "";
            string TransportationRevenuesForOrders = "";
            string CostOfSales = "";
            if (clsSection.FindComprehensiveFinancialStatistics(year,

      month,
     ref totalRevenues,
     ref totalExpenses,
     ref netProfit,
     ref profitRatio,
     ref purchasingCosts,
     ref totalDiscount,
     ref totalDamagedCost,
     ref inventoryCost,
     ref totalTaxes,
     ref salariesOfEmployees,
     ref TransportationRevenuesForSales,
     ref TransportationRevenuesForOrders,
     ref CostOfSales))
            {
                
                if (Convert.ToDecimal(clsFormat.RemoveCommas(totalRevenues)) == 0)
                {
                    txtNetProfit.Text = "0.00";
                    txtProfitRatio.Text = "0.00";
                }
                else
                {
                    if (Convert.ToDecimal(clsFormat.RemoveCommas(netProfit)) < 0)
                    {
                        txtNetProfit.ForeColor = Color.Red;
                        txtProfitRatio.ForeColor = Color.Red;
                    }
                    else
                    {
                        txtNetProfit.ForeColor = Color.FromArgb(0, 192, 0);
                        txtProfitRatio.ForeColor = Color.FromArgb(0, 192, 0);
                    }
                    txtNetProfit.Text = netProfit;
                    txtProfitRatio.Text = profitRatio;
                }
                txtPurchasingCosts.Text = purchasingCosts;
                txtTotalDiscounts.Text = totalDiscount;
                txtTotalDamagedCost.Text = totalDamagedCost;

               
                txtTotalExpenses.Text = totalExpenses;
                txtTotalTaxes.Text = totalTaxes;
                txtSalariesOfEmployees.Text = salariesOfEmployees;
                txtTransportationRevenues.Text = TransportationRevenuesForSales;
                txtTransportationRevenuesForOrders.Text = TransportationRevenuesForOrders;
                txtCostOfSales.Text = CostOfSales;
                txtTotalRevenues.Text = totalRevenues;

                if (year == DateTime.Now.Year)
                    txtinventoryCost.Text = inventoryCost;
                else
                    txtinventoryCost.Text = "-";

                txtTotalRevenuesWithoutTaxes.Text = clsFormat.FormatNumberWithCommas( Convert.ToDecimal(clsFormat.RemoveCommas(totalRevenues)) - Convert.ToDecimal(clsFormat.RemoveCommas(totalTaxes)));
            }
            else
            {
                MessageBox.Show("Somthing is weong !", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
        private void frmComprehensiveFinancialStatistics_Load(object sender, EventArgs e)
        {
            nupYear.Minimum = 2024; nupYear.Maximum = DateTime.Now.Year;
            nupYear.Value = DateTime.Now.Year;
            nupMounth.Value = DateTime.Now.Month;

            Task Task1 = _LoadData();
        }

        private void nupYear_ValueChanged(object sender, EventArgs e)
        {
            Task Task1 = _LoadData();
        }
        private void nupMounth_ValueChanged(object sender, EventArgs e)
        {
            Task Task1 = _LoadData();
        }
        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                nupMounth.Enabled = false;
            else
                nupMounth.Enabled = true;


            Task Task1 = _LoadData();
        }
    }
}
