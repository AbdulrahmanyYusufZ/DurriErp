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
    public partial class frmShowAllProductsName : Form
    {
        public frmShowAllProductsName()
        {
            InitializeComponent();
        }
        public frmShowAllProductsName(string WareName)
        {
            InitializeComponent(); 
            _WareName = WareName;
        }
        private DataTable _dtAllProducts;

        string _WareName = "";
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string ProductName , string MeasuringUnit);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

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

         private async Task _RefreshProducts()
        {
            _dtAllProducts = clsProduct.GetAllProductsName();
            dgvProducts.DataSource = _dtAllProducts;
        }
        private async Task _RefreshProductsInWareHouse(string WareName)
        {
            _dtAllProducts = clsProduct.GetAllProductsInWareHouse(WareName);
            dgvProducts.DataSource = _dtAllProducts;
        }
        private void _ReseteDefultValue()
        {
            _FillItemInComboBox();
            cbFilterBy.SelectedIndex = 0;
        }
      

        private void frmShowAllProductsName_Load(object sender, EventArgs e)
        {
            if (_WareName != "")
                _RefreshProductsInWareHouse(_WareName);
            else
                _RefreshProducts();


            _ReseteDefultValue();

            dgvProducts.Columns[0].HeaderText = "المنتج";
            dgvProducts.Columns[0].Width = 270;

            dgvProducts.Columns[1].HeaderText = "الصنف";
            dgvProducts.Columns[1].Width = 200;

            dgvProducts.Columns[2].HeaderText = "اختيار";
            dgvProducts.Columns[2].Width = 90;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvProducts.Columns[0].ReadOnly = true;
            dgvProducts.Columns[1].ReadOnly = true;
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

                case "المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllProducts.DefaultView.RowFilter = "";
                return;
            }


            _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            
        }

        private void dgvProducts_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] = {1}", "Select", true);

         
            for (short i = 0; i < dgvProducts.RowCount; i++)
            {
              DataBack?.Invoke(this, dgvProducts.Rows[i].Cells[0].Value.ToString(), clsProduct.GetMeasuringUnitByProductName(dgvProducts.Rows[i].Cells[0].Value.ToString()));
            }
            this.Close();
        }

        private void cbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbItemName.Text == "الكل")
            {
                _dtAllProducts.DefaultView.RowFilter = "";
            }
            else
            {
                _dtAllProducts.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "item", cbItemName.Text.Trim());
            }
        }

        private void dgvProducts_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;

                if((bool)dgvProducts.CurrentRow.Cells[2].Value == false)
                    dgvProducts.CurrentRow.Cells[2].Value = true;
                else
                    dgvProducts.CurrentRow.Cells[2].Value = false;

            }
        }
    }
}