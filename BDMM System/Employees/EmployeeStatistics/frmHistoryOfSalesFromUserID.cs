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
    public partial class frmHistoryOfSalesFromUserID : Form
    {
        public frmHistoryOfSalesFromUserID(short UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }
        short _UserID = -1;


        private DataTable _dtAllHistorySales;

        public decimal CalculateColumnSum(DataGridView dgv, int columnIndex)
        {

            decimal sum = 0;
            object lockObj = new object(); // For safely updating sum in parallel

            Parallel.ForEach(dgv.Rows.Cast<DataGridViewRow>(), row =>
            {
                if (row.Cells[columnIndex].Value != null && row.Cells[columnIndex].Value != DBNull.Value)
                {
                    if (decimal.TryParse(row.Cells[columnIndex].Value.ToString(), out decimal value))
                    {
                        lock (lockObj)
                        {
                            sum += value;
                        }
                    }
                }
            });


            return sum;
        }

        private async Task RefreshAllSalesByUserID()
        {
            _dtAllHistorySales = clsSale.GetSAllSalesByUserID(_UserID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProducts, 3));
        }
        private async Task _RefreshAllSalesByUserIDInThisYear()
        {
            _dtAllHistorySales = clsSale.GetSAllSalesByUserIDInThisYear(_UserID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProducts,3));
        }

        private void frmHistoryOfSalesFromUserID_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshAllSalesByUserIDInThisYear();


            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 80;

            dgvProducts.Columns[1].HeaderText = "اسم العملية";
            dgvProducts.Columns[1].Width = 300;

            dgvProducts.Columns[2].HeaderText = "العميل";
            dgvProducts.Columns[2].Width = 200;

            dgvProducts.Columns[3].HeaderText = "المبلغ";
            dgvProducts.Columns[3].Width = 200;

            dgvProducts.Columns[4].HeaderText = "التاريخ";
            dgvProducts.Columns[4].Width = 160;

            dgvProducts.Columns[5].HeaderText = "المخزن";
            dgvProducts.Columns[5].Width = 135;

            dgvProducts.Columns[6].HeaderText = "الخصم";
            dgvProducts.Columns[6].Width = 130;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("SaleID");
                    break;



                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;

                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientName");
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

            if (FilterColumn.ToString() == "SaleID")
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
                Task task1 = _RefreshAllSalesByUserIDInThisYear();
            }
            else
            {
                Task task1 = RefreshAllSalesByUserID();
            }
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

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvProducts.CurrentRow.Cells[0].Value, 0);
            frm.ShowDialog();
        }


        private void ToolClientInfo_Click(object sender, EventArgs e)
        {
            frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvProducts.CurrentRow.Cells[2].Value.ToString()));
            frm.ShowDialog();
        }
    }
}
