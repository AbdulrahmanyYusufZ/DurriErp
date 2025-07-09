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
    public partial class frmListProductPrices : Form
    {
        public frmListProductPrices(int _ProductID)
        {
            InitializeComponent();
            ProductID = _ProductID;
        }
        int ProductID = -1;

        private DataTable _dtAllProductPrices;

        private async Task  _RefreshProductPrices()
        {
            _dtAllProductPrices = clsProduct.GetAllProductPrices(ProductID);
            dgvProductPricrs.DataSource = _dtAllProductPrices;
        }

        private void frmListProductPrices_Load(object sender, EventArgs e)
        {

          Task task1 =  _RefreshProductPrices();

            dgvProductPricrs.Columns[0].HeaderText = "المنتج";
            dgvProductPricrs.Columns[0].Width = 200;

            dgvProductPricrs.Columns[1].HeaderText = "وحدة القياس";
            dgvProductPricrs.Columns[1].Width = 160;

            dgvProductPricrs.Columns[2].HeaderText = "السعر";
            dgvProductPricrs.Columns[2].Width = 160; 
            
            
            dgvProductPricrs.Columns[3].HeaderText = "تم بواسطة";
            dgvProductPricrs.Columns[3].Width = 105;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close  ();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmHistoryPricesForProducts historyPricesForProducts = new frmHistoryPricesForProducts(ProductID, (string)dgvProductPricrs.CurrentRow.Cells[0].Value); 
            historyPricesForProducts.ShowDialog();
        }

        private void ToolEditPrice_Click(object sender, EventArgs e)
        {
            frmAddEditProduct addEditProduct = new frmAddEditProduct(ProductID, "Suuuuuuu");
            addEditProduct.ShowDialog();
            Task task1 = _RefreshProductPrices();
        }
    }
}