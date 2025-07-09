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
    public partial class frmListInsufficientProducts : Form
    {
        public frmListInsufficientProducts()
        {
            InitializeComponent();
        }
        private DataTable _dtAllProducts;



     

        private async Task _RefreshProducts()
        {
            _dtAllProducts = clsProduct.GetAllInsufficientProducts();
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
           
        }


        private void _ReseteDefultValue()
        {
            cbFilterBy.SelectedIndex = 0;
        }
        private void frmListInsufficientProducts_Load(object sender, EventArgs e)
        {


            Task task1 = _RefreshProducts();
           
            _ReseteDefultValue();

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 70;

            dgvProducts.Columns[1].HeaderText = "المنتح";
            dgvProducts.Columns[1].Width = 180;

            dgvProducts.Columns[2].HeaderText = "الكمية";
            dgvProducts.Columns[2].Width = 150;

            dgvProducts.Columns[3].HeaderText = "الحد الامن";
            dgvProducts.Columns[3].Width = 150;

            dgvProducts.Columns[4].HeaderText = "العجز";
            dgvProducts.Columns[4].Width = 150;


            dgvProducts.Columns[5].HeaderText = "وحدة القياس";
            dgvProducts.Columns[5].Width = 160;

            dgvProducts.Columns[6].HeaderText = "الصنف";
            dgvProducts.Columns[6].Width = 155;

            dgvProducts.Columns[7].HeaderText = "المخزن";
            dgvProducts.Columns[7].Width = 170;



            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            cbFilterBy.Visible = true;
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

        private void ToolcmEditItem_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;



            if (clsProduct.IsProductExsis((int)dgvProducts.CurrentRow.Cells[0].Value))
            {
                frmAddEditProduct addEditProduct = new frmAddEditProduct((int)dgvProducts.CurrentRow.Cells[0].Value);
                addEditProduct.ShowDialog();
               Task task1 = _RefreshProducts();
            }

        }
    }
}
