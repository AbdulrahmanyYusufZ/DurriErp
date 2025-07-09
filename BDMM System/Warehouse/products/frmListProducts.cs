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
    public partial class frmListProducts : Form
    {
        public frmListProducts()
        {
            InitializeComponent();
        }
        public frmListProducts(string Item)
        {
            InitializeComponent();
            _Item = Item;
        }
        string _Item = null;

        private DataTable _dtAllProducts;

       

        private async Task _RefreshProudctsByPage()
        {
            _dtAllProducts = clsProduct.GetAllProductByPage(_PageNumber);
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshProducts()
        {
            _dtAllProducts = clsProduct.GetAllProduct();
            dgvProducts.DataSource = _dtAllProducts;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            if (!string.IsNullOrEmpty(_Item))
            {
                cbFilterBy.SelectedIndex = 3;
                txtFilterValue.Text = _Item;
            }
        }


        private void _ReseteDefultValue()
        {
            cbFilterBy.SelectedIndex = 0;
        }
        private void frmListProducts_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_Item))
            {
                Task task1 = _RefreshProducts();
            }
            else
            {
                Task task1 = _RefreshProudctsByPage();
            }
            _ReseteDefultValue();

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 70;

            dgvProducts.Columns[1].HeaderText = "المنتج";
            dgvProducts.Columns[1].Width = 340;

            dgvProducts.Columns[2].HeaderText = "الكمية";
            dgvProducts.Columns[2].Width = 170;
            
            dgvProducts.Columns[3].HeaderText = "وحدة القياس";
            dgvProducts.Columns[3].Width = 140;

            dgvProducts.Columns[4].HeaderText = "الصنف";
            dgvProducts.Columns[4].Width = 145;

            dgvProducts.Columns[5].HeaderText = "المخزن";
            dgvProducts.Columns[5].Width = 220;




            cbFilterBy.Visible = true;

            if (string.IsNullOrEmpty(_Item))
            {
                btnNext.Visible = true;
                btnPrevious.Visible = true;
                txtPageNumber.Visible = true;
                cbPageOrAll.SelectedIndex = 0;
            }
            else
            {
                cbPageOrAll.SelectedIndex = 1;
                txtFilterValue_TextChanged(null, null);
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.Visible = true;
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
            if (dgvProducts.Rows.Count >= 15)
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

        //private void ToolAddClient_Click(object sender, EventArgs e)
        //{
        //    frmAddEditItem AddEditItem = new frmAddEditItem();
        //    AddEditItem.ShowDialog();
        //}

        //private void ToolcmEditItem_Click(object sender, EventArgs e)
        //{
        //    if (dgvProducts.Rows.Count <= 0)
        //        return;

        //    if (clsItem.ISExistsItemByName((string)dgvProducts.CurrentRow.Cells[1].Value))
        //    {
        //        frmAddEditItem AddEditItem = new frmAddEditItem(((Int16)dgvProducts.CurrentRow.Cells[0].Value));
        //        AddEditItem.ShowDialog();

        //        //refresh
        //        frmListProducts_Load(null, null);
        //    }

        //}

        private void ToolAddInWareHouses_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolAddInWareHouses.Tag)))
            {
                return;
            }
            if (dgvProducts.Rows.Count == 0)
                return;
            if (clsProduct.IsProductExsis((int)dgvProducts.CurrentRow.Cells[0].Value))
            {
                frmAddProductsInAnotherWareHouses addProductsInAnotherWareHouses = new frmAddProductsInAnotherWareHouses((int)dgvProducts.CurrentRow.Cells[0].Value,(string)dgvProducts.CurrentRow.Cells[1].Value);
                addProductsInAnotherWareHouses.ShowDialog();
            }
            else
                MessageBox.Show("Somthing is wrong ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);

            if (cbPageOrAll.SelectedIndex == 0)
            {
                Task task1 = _RefreshProudctsByPage();
            }
            else
            {
                Task task1 = _RefreshProducts();
            }

        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            } 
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

        private void ToolAddItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolAddItem.Tag)))
            {
                return;
            }
            frmAddEditProduct addEditProduct = new frmAddEditProduct();
            addEditProduct.ShowDialog();
            if (cbPageOrAll.SelectedIndex == 0)
            {
                Task task1 = _RefreshProudctsByPage();
            }
            else
            {
                Task task1 = _RefreshProducts();
            }
        }

        private void ToolcmEditItem_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmEditItem.Tag)))
            {
                return;
            }
            if (dgvProducts.Rows.Count == 0)
                return;

            

            if (clsProduct.IsProductExsis((int)dgvProducts.CurrentRow.Cells[0].Value))
            {
                frmAddEditProduct addEditProduct = new frmAddEditProduct((int)dgvProducts.CurrentRow.Cells[0].Value);
                addEditProduct.ShowDialog();
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    Task task1 = _RefreshProudctsByPage();
                }
                else
                {
                    Task task1 = _RefreshProducts();
                }
            }
        }

        private void ToolDeleteProduct_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolDeleteProduct.Tag)))
            {
                return;
            }
            if (dgvProducts.Rows.Count <= 0)
                return; 
            if ((Convert.ToDecimal( dgvProducts.CurrentRow.Cells[2].Value.ToString())) > 0)
            {
                MessageBox.Show("لا يزال هناك كمية من هذا المنتج !", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المنتج [" + dgvProducts.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المنتج [" + dgvProducts.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsProduct.DeleteProduct((int)dgvProducts.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف المنتج بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task Task1 = _RefreshProducts();
                    }
                    else
                        MessageBox.Show("لم يتم حذف المنتج ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolRecoverDeletedProducts_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolRecoverDeletedProducts.Tag)))
            {
                return;
            }
            frmrecoveryProducts recoveryProducts = new frmrecoveryProducts();
            recoveryProducts.ShowDialog();
            if (cbPageOrAll.SelectedIndex == 0)
            {
                Task task1 = _RefreshProudctsByPage();
            }
            else
            {
                Task task1 = _RefreshProducts();
            }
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
            if (dgvProducts.Rows.Count == 0)
                return;

            
            frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(dgvProducts.CurrentRow.Cells[1].Value.ToString(),
               dgvProducts.CurrentRow.Cells[5].Value.ToString(), dgvProducts.CurrentRow.Cells[3].Value.ToString());
            frm.ShowDialog();
        }

        //private void ToolTransferringGoodsBetweenWarehouses_Click(object sender, EventArgs e)
        //{
        //    decimal Quantity = Convert.ToDecimal(dgvProducts.CurrentRow.Cells[2].Value.ToString());
        //    if (Quantity <= 0)
        //    {
        //        MessageBox.Show("الكمية فارغة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    frmTransferringGoodsBetweenWarehouses frm = new frmTransferringGoodsBetweenWarehouses(
        //      // Convert.ToInt32( dgvProducts.CurrentRow.Cells[0].Value.ToString()), 
        //      // dgvProducts.CurrentRow.Cells[1].Value.ToString() , dgvProducts.CurrentRow.Cells[3].Value.ToString(),dgvProducts.CurrentRow.Cells[5].Value.ToString()
        //      // ,Quantity
        //        );
        //    frm.ShowDialog();
        //    if (cbPageOrAll.SelectedIndex == 0)
        //    {
        //        Task task1 = _RefreshProudctsByPage();
        //    }
        //    else
        //    {
        //        Task task1 = _RefreshProducts();
        //    }
        //}
    }
}