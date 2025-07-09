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
    public partial class frmHistoryOfOrdersFromSupplier : Form
    {
        public frmHistoryOfOrdersFromSupplier(short SupplierID)
        {
            InitializeComponent();
            _SupplierID = SupplierID;
        }
        short _SupplierID = -1;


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

        private async Task _RefreshSalesForRetuenGoods()
        {
            _dtAllHistorySales = clsOrder.GetAllHistoryOrdersBySupplierID(_SupplierID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProducts, 2));
            lbTotalTransportationsExpensesForOrders.Text = clsFormat.FormatNumberWithCommas(clsCar.GetTotalTransportationsExpensesForOrders(_SupplierID));
        }
        private async Task _RefreshSalesForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsOrder.GetAllHistoryOrdersBySupplierIDInThisYear(_SupplierID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = clsFormat.FormatNumberWithCommas( CalculateColumnSum(dgvProducts, 2));
            lbTotalTransportationsExpensesForOrders.Text = clsFormat.FormatNumberWithCommas(clsCar.GetTotalTransportationsExpensesForOrdersInThisYear(_SupplierID));
        }

        private void frmHistoryOfOrdersFromSupplier_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSalesForRetuenGoodsInThisYear();

            
                dgvProducts.Columns[0].HeaderText = "ID";
                dgvProducts.Columns[0].Width = 70;

                dgvProducts.Columns[1].HeaderText = "اسم العملية";
                dgvProducts.Columns[1].Width = 270;

                dgvProducts.Columns[2].HeaderText = "المبلغ";
                dgvProducts.Columns[2].Width = 160;

                dgvProducts.Columns[3].HeaderText = "التاريخ";
                dgvProducts.Columns[3].Width = 165;

                dgvProducts.Columns[4].HeaderText = "المخزن";
                dgvProducts.Columns[4].Width = 155;

                dgvProducts.Columns[5].HeaderText = "المورد";
                dgvProducts.Columns[5].Width = 150;

                dgvProducts.Columns[6].HeaderText = "الموظف";
                dgvProducts.Columns[6].Width = 160;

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
                    FilterColumn.Append("OrderID");
                    break;



                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;

                case "الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("UserName");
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

            if (FilterColumn.ToString() == "OrderID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();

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

        private void ToolEmployeeInfo_Click(object sender, EventArgs e)
        {
            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvProducts.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();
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

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolClientInfo_Click(object sender, EventArgs e)
        {
            frmShowSupplierInfo frm = new frmShowSupplierInfo(_SupplierID);
            frm.ShowDialog();
        }
    }
}
