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
    public partial class frmrecoveryProducts : Form
    {
        public frmrecoveryProducts()
        {
            InitializeComponent();
        }
        private DataTable _dtAllProducts;

        private void _FillItemInComboBox()
        {
            DataTable dtItem = clsItem.GetAllItem();
            cbItemName.Items.Clear();
            cbItemName.Items.Add("الكل");
            foreach (DataRow row in dtItem.Rows)
            {
                cbItemName.Items.Add(row["Name"]);
            }
            if (cbItemName.Items.Count > 0)
                cbItemName.SelectedIndex = 0;
        }

        private async Task _RefreshProudctsByPage()
        {
            _dtAllProducts = clsProduct.GetAllDeletedProductByPage(_PageNumber);
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshProducts()
        {
            _dtAllProducts = clsProduct.GetAllDeletedProduct();
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();

        }


        private void _ReseteDefultValue()
        {
            _FillItemInComboBox();
            cbFilterBy.SelectedIndex = 0;
        }
        private void frmrecoveryProducts_Load(object sender, EventArgs e)
        {
            _RefreshProudctsByPage();
            _ReseteDefultValue();

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 70;

            dgvProducts.Columns[1].HeaderText = "المنتح";
            dgvProducts.Columns[1].Width = 220;

            dgvProducts.Columns[2].HeaderText = "الصنف";
            dgvProducts.Columns[2].Width = 150;

            dgvProducts.Columns[3].HeaderText = "المخزن";
            dgvProducts.Columns[3].Width = 150;
            
            dgvProducts.Columns[4].HeaderText = "اختيار";
            dgvProducts.Columns[4].Width = 145;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvProducts.Columns[0].ReadOnly = true;
            dgvProducts.Columns[1].ReadOnly = true;
            dgvProducts.Columns[2].ReadOnly = true;
            cbPageOrAll.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "الصنف")
            {
                txtFilterValue.Visible = false;
                cbItemName.Visible = true;
                return;
            }
            cbItemName.Visible = false;
            cbItemName.SelectedIndex = 0;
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

        private void cbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbItemName.Text == "الكل")
            {
                _dtAllProducts.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            }
            else
            {
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Item", cbItemName.Text.Trim());
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            }
        }

        short _PageNumber = 1;
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshProudctsByPage();
            }
            else
            {
                Task Task1 = _RefreshProducts();
                _Disable_EnablePage(false);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (dgvProducts.Rows.Count >= 10)
            {
                _PageNumber++;

                _RefreshProudctsByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshProudctsByPage();

            }
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvProducts.Rows.Count; i++)
            {
                if ((bool)dgvProducts.Rows[i].Cells[4].Value == true)
                {       
                    result = clsProduct.RecoverProductByID((int)dgvProducts.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            _RefreshProudctsByPage();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            for (short i = 0; i < dgvProducts.Rows.Count; i++)
            {
                dgvProducts.Rows[i].Cells[4].Value = true;
            }
        }
    }
}
