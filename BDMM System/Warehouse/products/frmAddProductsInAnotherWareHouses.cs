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
    public partial class frmAddProductsInAnotherWareHouses : Form
    {
        public frmAddProductsInAnotherWareHouses(int ProductID, string ProductName)
        {
            InitializeComponent();
            _ProductName = ProductName;
            _ProductID = ProductID;
        }
        int _ProductID = -1;
        string _ProductName = "";
        DataTable _dtAllWareHouse;
        clsProduct _Product;


        private async Task _RefresWareHouse()
        {
            _dtAllWareHouse = clsWareHouse.GetAllWareHousesNonExistentInProductByProductID(_ProductName);
            dgvWareHouse.DataSource = _dtAllWareHouse;
        }
        private void frmAddProductsInAnotherWareHouses_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefresWareHouse();

            dgvWareHouse.Columns[0].HeaderText = "ID";
            dgvWareHouse.Columns[0].Width =80;


            dgvWareHouse.Columns[1].HeaderText = "اسم المخزن";
            dgvWareHouse.Columns[1].Width = 230;

            dgvWareHouse.Columns[2].HeaderText = "اختيار";
            dgvWareHouse.Columns[2].Width = 80;
            dgvWareHouse.Columns[0].ReadOnly = true;
            dgvWareHouse.Columns[1].ReadOnly = true;
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            for (short i = 0; i < dgvWareHouse.Rows.Count; i++)
            {
                dgvWareHouse.Rows[i].Cells[2].Value = true;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvWareHouse.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvWareHouse.Rows.Count; i++)
            {
                if((bool)dgvWareHouse.Rows[i].Cells[2].Value == true)
                {
                    _Product = clsProduct.Find(_ProductID);
                    if (_Product == null)
                    {
                        MessageBox.Show("Somthing is wrong!","error",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        result = false;
                    }
                    _Product.WareHouse = (string)dgvWareHouse.Rows[i].Cells[1].Value;
                    result = _Product.AddAnExistingProductInSpecifiedWareHouse();
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            _RefresWareHouse();
        }
    }
}
