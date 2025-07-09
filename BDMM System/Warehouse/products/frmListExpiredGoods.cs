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
    public partial class frmListExpiredGoods : Form
    {
        public frmListExpiredGoods()
        {
            InitializeComponent();
        }
        private DataTable _dtAllProducts;


        private async Task _RefreshProducts()
        {
            _dtAllProducts = clsProduct.GetAllExpiredGoods();
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();

        }



        private void _ReseteDefultValue()
        {
            cbFilterBy.SelectedIndex = 0;
        }
        private void frmListExpiredGoods_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshProducts();

             _ReseteDefultValue();

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 70;

            dgvProducts.Columns[1].HeaderText = "المنتح";
            dgvProducts.Columns[1].Width = 170;

            dgvProducts.Columns[2].HeaderText = "وحدة القياس";
            dgvProducts.Columns[2].Width = 150;

            dgvProducts.Columns[3].HeaderText = "الكمية";
            dgvProducts.Columns[3].Width = 140;

            dgvProducts.Columns[4].HeaderText = "قيمة المنتهي";
            dgvProducts.Columns[4].Width = 160;

            dgvProducts.Columns[5].HeaderText = "تاريخ انتهاءه";
            dgvProducts.Columns[5].Width = 160;

            dgvProducts.Columns[6].HeaderText = "الصنف";
            dgvProducts.Columns[6].Width = 140;

            dgvProducts.Columns[7].HeaderText = "القسم";
            dgvProducts.Columns[7].Width = 130;

            dgvProducts.Columns[8].HeaderText = "المخزن";
            dgvProducts.Columns[8].Width = 160;

            dgvProducts.Columns[9].HeaderText = "OrderID";
            dgvProducts.Columns[9].Width = 0;

            dgvProducts.Columns[10].HeaderText = "purchasesInvoiceID";
            dgvProducts.Columns[10].Width = 0;

            cbFilterBy.Visible = true;




            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbMessageRecord.Visible = true;
            lblRecordsCount.Visible = true;

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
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
                    FilterColumn.Append("Name");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;


                case "الصنف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Item"); 
                    break;

                case "القسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Section");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllProducts.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "ProductID")
            {
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolTransferringGoodsBetweenWarehouses_Click(object sender, EventArgs e)
        {
            decimal Quantity = Convert.ToDecimal(dgvProducts.CurrentRow.Cells[2].Value.ToString());
            if (Quantity <= 0)
            {
                MessageBox.Show("الكمية فارغة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTransferringGoodsBetweenWarehouses frm = new frmTransferringGoodsBetweenWarehouses(
                //Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString()),
                //dgvProducts.CurrentRow.Cells[1].Value.ToString(), dgvProducts.CurrentRow.Cells[3].Value.ToString(), dgvProducts.CurrentRow.Cells[5].Value.ToString()
                //, Quantity
                );
            frm.ShowDialog();

                Task task1 = _RefreshProducts();
            
        }

        private void ToolHostoryOfDamage_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmHistoryDamagedGoodsForProducts frm = new frmHistoryDamagedGoodsForProducts(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value)
                , true);
            frm.ShowDialog();

        }

        private void ToolDetailsOfGoods_Click(object sender, EventArgs e)
        {

        }
    }
}
