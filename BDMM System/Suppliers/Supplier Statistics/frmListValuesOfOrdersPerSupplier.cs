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
    public partial class frmListValuesOfOrdersPerSupplier : Form
    {
        public frmListValuesOfOrdersPerSupplier()
        {
            InitializeComponent();
        }
        private DataTable _dtAllHistorySales;

        private async Task _RefreshOrdersForRetuenGoods()
        {
            _dtAllHistorySales = clsOrder.GetAllValuesOfOrdersPerSuppliers();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshOrdersForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsOrder.GetAllValuesOfOrdersPerSuppliersInThisYear();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmListValuesOfOrdersPerSupplier_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();


            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 80;

            dgvProducts.Columns[1].HeaderText = "المورد";
            dgvProducts.Columns[1].Width = 180;

            dgvProducts.Columns[2].HeaderText = " المبلغ الاجمالي";
            dgvProducts.Columns[2].Width = 250;

            dgvProducts.Columns[3].HeaderText = "عدد مرات التوريد";
            dgvProducts.Columns[3].Width = 140;

            dgvProducts.Columns[4].HeaderText = "نسبته من التوريد";
            dgvProducts.Columns[4].Width = 150;

            dgvProducts.Columns[5].HeaderText = "تصنيف المورد";
            dgvProducts.Columns[5].Width = 150;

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
                    FilterColumn.Append("SupplierID");
                    break;



                case "المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "تصنيف المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("SupplierType");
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

            if (FilterColumn.ToString() == "SupplierID")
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
                Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
            }
            else
            {
                Task task1 = _RefreshOrdersForRetuenGoods();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void ToolSupplierInfo_Click(object sender, EventArgs e)
        {

            if (dgvProducts.Rows.Count <= 0)
                return;

            if (clsSupplier.IsSupplierExsis((Int16)dgvProducts.CurrentRow.Cells[0].Value))
            {
                frmShowSupplierInfo frm = new frmShowSupplierInfo((Int16)dgvProducts.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }
    }
}
