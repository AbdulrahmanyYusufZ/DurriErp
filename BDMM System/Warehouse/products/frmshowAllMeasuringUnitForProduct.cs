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
    public partial class frmshowAllMeasuringUnitForProduct : Form
    {
        public frmshowAllMeasuringUnitForProduct()
        {
            InitializeComponent();
        }
        private DataTable _dtAllClients;
        public frmshowAllMeasuringUnitForProduct(string ProductName,string WareHouse)
        {
            InitializeComponent();

            _dtAllClients  = clsProduct.GetAllMeasuringUnitForProductByProductNameAndWareHouse(ProductName, WareHouse);

            dgvProductList.DataSource = _dtAllClients;
            dgvProductList.Columns[0].HeaderText = "وحدة القياس";
            dgvProductList.Columns[0].Width = 200;
        }
        public frmshowAllMeasuringUnitForProduct(string ProductName)
        {
            InitializeComponent();

            _dtAllClients = clsProduct.GetAllMeasuringUnitForProductByProductName(ProductName);

            dgvProductList.DataSource = _dtAllClients;
            dgvProductList.Columns[0].HeaderText = "وحدة القياس";
            dgvProductList.Columns[0].Width = 200;
        }


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string MeasuringUnit);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;


        private void dgvProductList_Enter(object sender, EventArgs e)
        {
          //  DataBack?.Invoke(this, dgvProductList.CurrentRow.Cells[0].Value.ToString());
        //    this.Close();
        }

        private void frmshowAllMeasuringUnitForProduct_Load(object sender, EventArgs e)
        {

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }

        private void dgvProductList_KeyDown(object sender, KeyEventArgs e)
        {

            
                if (e.KeyCode == Keys.Enter)
                {
                    // Prevent the DataGridView from processing the Enter key normally (like moving to the next cell)
                    e.Handled = true;
                    e.SuppressKeyPress = true;

                    // Execute your custom code
                    DataBack?.Invoke(this, dgvProductList.CurrentRow.Cells[0].Value.ToString());
                    this.Close();
                }
            

        }
    }
}
