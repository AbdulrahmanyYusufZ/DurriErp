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
    public partial class frmHistoryPricesForProducts : Form
    {
        public frmHistoryPricesForProducts(int ProductID , string ProductName)
        {
            InitializeComponent();
            _ProductID = ProductID;
            _ProductName = ProductName;
        }
        private DataTable _dtPriceOfProduct;
        int _ProductID;
        string _ProductName;

        private async Task _RefreshClientListByPage()
        {
            _dtPriceOfProduct = clsProduct.GetAllHistoryPricesByProductIDByPage(_ProductID , _PageNumber);
            dgvPriceOfProduuct.DataSource = _dtPriceOfProduct;
            lblRecordsCount.Text = dgvPriceOfProduuct.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();

        }

        private async Task _RefreshClientList()
        {
            _dtPriceOfProduct = clsProduct.GetAllHistoryPricesByProductID(_ProductID);
            dgvPriceOfProduuct.DataSource = _dtPriceOfProduct;
            lblRecordsCount.Text = dgvPriceOfProduuct.Rows.Count.ToString();
        }


        private void frmHistoryPricesForProducts_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientList();

            lbName.Text = _ProductName;

            dgvPriceOfProduuct.Columns[0].HeaderText = "وحدة القياس";
            dgvPriceOfProduuct.Columns[0].Width = 160;


            dgvPriceOfProduuct.Columns[1].HeaderText = "(السعر) من ";
            dgvPriceOfProduuct.Columns[1].Width = 180;

            dgvPriceOfProduuct.Columns[2].HeaderText = "(السعر) الى ";
            dgvPriceOfProduuct.Columns[2].Width = 180;
            
            dgvPriceOfProduuct.Columns[3].HeaderText = "(التاريخ) من ";
            dgvPriceOfProduuct.Columns[3].Width = 180;

            dgvPriceOfProduuct.Columns[4].HeaderText = "(التاريخ) الى ";
            dgvPriceOfProduuct.Columns[4].Width = 180;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.SelectedIndex = 0;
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
                _RefreshClientListByPage();
            }
            else
            {
                Task Task1 = _RefreshClientList();
                _Disable_EnablePage(false);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvPriceOfProduuct.Rows.Count >= 10)
            {
                _PageNumber++;

                _RefreshClientListByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshClientListByPage();

            }
        }
    }
}
