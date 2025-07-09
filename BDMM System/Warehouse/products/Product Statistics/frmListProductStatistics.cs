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
    public partial class frmListProductStatistics : Form
    {
        public frmListProductStatistics()
        {
            InitializeComponent();
        }
        private DataTable _dtAllHistorySales;

        private async Task _RefreshOrdersForRetuenGoods()
        {
            _dtAllHistorySales = clsProduct.GetAllProductStatistics();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshOrdersForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsProduct.GetAllProductStatisticsInThisYear();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmListProductStatistics_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();

            
                dgvProducts.Columns[0].HeaderText = "ID";
                dgvProducts.Columns[0].Width = 70;

                dgvProducts.Columns[1].HeaderText = "المنتج";
                dgvProducts.Columns[1].Width = 150;

                dgvProducts.Columns[2].HeaderText = "وحدة القياس";
            dgvProducts.Columns[2].Width = 120;

                dgvProducts.Columns[3].HeaderText = "كمية الواردات";
                dgvProducts.Columns[3].Width = 130;

                dgvProducts.Columns[4].HeaderText = "كمية المبيعات";
                dgvProducts.Columns[4].Width = 130;

                dgvProducts.Columns[5].HeaderText = "المتاح";
                dgvProducts.Columns[5].Width = 130;

                dgvProducts.Columns[6].HeaderText = "تكاليف الشراء";
                dgvProducts.Columns[6].Width = 150;

                dgvProducts.Columns[7].HeaderText = "تكاليف المباع";
                dgvProducts.Columns[7].Width = 150;

                dgvProducts.Columns[8].HeaderText = "المبيعات";
                dgvProducts.Columns[8].Width = 150;

                dgvProducts.Columns[9].HeaderText = "كمية الهالك";
                dgvProducts.Columns[9].Width = 130;

                dgvProducts.Columns[10].HeaderText = "تكلفة الهالك";
                dgvProducts.Columns[10].Width = 150;

                dgvProducts.Columns[11].HeaderText = "قيمة المخزن";
                dgvProducts.Columns[11].Width = 150;

                dgvProducts.Columns[12].HeaderText = "المخزن";
                dgvProducts.Columns[12].Width = 150;
 

                dgvProducts.Columns[13].HeaderText = "الربح";
                dgvProducts.Columns[13].Width = 150;

                dgvProducts.Columns[14].HeaderText = "النسبة";
                dgvProducts.Columns[14].Width = 85;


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
                    FilterColumn.Append("ProductID");
                    break;



                case "المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("ProductName");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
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

            if (FilterColumn.ToString() == "ProductID")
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

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            if (clsProduct.IsProductExsis((int)dgvProducts.CurrentRow.Cells[0].Value))
            {
                frmListProductPrices listProductPrices = new frmListProductPrices((int)dgvProducts.CurrentRow.Cells[0].Value);
                listProductPrices.ShowDialog();
            }
            else
                MessageBox.Show("Somthing is wrong ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void ToolHostoryOfDamage_Click(object sender, EventArgs e)
        {

            frmHistoryDamagedGoodsForProducts frm = new frmHistoryDamagedGoodsForProducts(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value)
                , chInThisYear.Checked == true ? true : false);
            frm.ShowDialog();



        }
    } 
}
