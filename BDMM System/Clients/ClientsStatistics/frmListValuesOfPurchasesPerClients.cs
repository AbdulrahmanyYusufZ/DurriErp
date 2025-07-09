using BDMM_Buisness;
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
    public partial class frmListValuesOfPurchasesPerClients : Form
    {
        public frmListValuesOfPurchasesPerClients()
        {
            InitializeComponent();
        }

        private DataTable _dtAllHistorySales;

        private async Task _RefreshSalesForRetuenGoods()
        {
            _dtAllHistorySales = clsSale.GetAllValuesOfPurchasesPerClients();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshSalesForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsSale.GetAllValuesOfPurchasesPerClientsInThisYear();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private void frmListValuesOfPurchasesPerClients_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSalesForRetuenGoodsInThisYear();
             
            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 80;

            dgvProducts.Columns[1].HeaderText = "اسم العميل";
            dgvProducts.Columns[1].Width = 200;

            dgvProducts.Columns[2].HeaderText = " المبلغ الاجمالي";
            dgvProducts.Columns[2].Width = 300;

            dgvProducts.Columns[3].HeaderText = "عدد مرات الشراء";
            dgvProducts.Columns[3].Width = 150;

            dgvProducts.Columns[4].HeaderText = "نسبته من المبيعات";
            dgvProducts.Columns[4].Width = 150;

            dgvProducts.Columns[5].HeaderText = "تصنيف العميل";
            dgvProducts.Columns[5].Width = 160;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilterBy.Text != "الكل")
                txtFilterValue.Visible = true;
            
            else
                txtFilterValue.Visible = false;

            txtFilterValue.Text = "";
            txtFilterValue.Focus();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientID");
                    break;



                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "تصنيف العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientTypes");
                    break;



                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllHistorySales.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "ClientID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void chInThisYear_CheckedChanged(object sender, EventArgs e)
        {

            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshSalesForRetuenGoodsInThisYear();

            }
            else
            {
                Task task1 = _RefreshSalesForRetuenGoods();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void ToolClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmShowClientInfo frm = new frmShowClientInfo((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmHistoryOfSalesToTheClient frm = new frmHistoryOfSalesToTheClient((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolClientPurchases_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmListClientsPurchasesProducts frm = new frmListClientsPurchasesProducts((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
