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

namespace BDMM_System
{
    public partial class frmListSuppliersOrdersProducts : Form
    {
        public frmListSuppliersOrdersProducts(short SupplierID)
        {
            InitializeComponent();
            _SupplierID = SupplierID;
        }
        short _SupplierID = 0;

        private DataTable _dtAllHistorySales;
        private async Task _RefreshSalesForRetuenGoods()
        {
            _dtAllHistorySales = clsOrder.GetAllSupplierOrdersProducts(_SupplierID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshSalesForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsOrder.GetAllSupplierOrdersProductsInThisYear(_SupplierID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmListSuppliersOrdersProducts_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSalesForRetuenGoodsInThisYear();


            dgvProducts.Columns[0].HeaderText = "العميل";
            dgvProducts.Columns[0].Width = 180;

            dgvProducts.Columns[1].HeaderText = "المنتج";
            dgvProducts.Columns[1].Width = 180;

            dgvProducts.Columns[2].HeaderText = "وحدة القياس";
            dgvProducts.Columns[2].Width = 160;

            dgvProducts.Columns[3].HeaderText = "الكمية";
            dgvProducts.Columns[3].Width = 160;

            dgvProducts.Columns[4].HeaderText = "صنف المنتج";
            dgvProducts.Columns[4].Width = 160;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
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


                case "المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("ProductName");
                    break;


                case "صنف المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("Item");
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



            _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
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
            frmShowSupplierInfo frm = new frmShowSupplierInfo(_SupplierID);
            frm.ShowDialog();
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            frmHistoryOfOrdersFromSupplier frm = new frmHistoryOfOrdersFromSupplier(_SupplierID);
            frm.ShowDialog();
        }

        private void ToolSupplierSupplies_Click(object sender, EventArgs e)
        {
            frmListSuppliersOrdersProducts frm = new frmListSuppliersOrdersProducts(_SupplierID);
            frm.ShowDialog();
        }
    }
}