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
    public partial class frmViewInvoiceForTheReturnOfGoods : Form
    {
        public frmViewInvoiceForTheReturnOfGoods(int GoodsReturnedID , string Amount)
        {
            InitializeComponent();
            _GoodsReturnedID = GoodsReturnedID; _Amount = Amount;
        }
        int _GoodsReturnedID = 0;
        string _Amount = "";

        private DataTable _dtAllClients;

        private async Task _RefreshClientListByPage()
        {
            _dtAllClients = clsOrder.GetInvoiceForTheReturnOfGoods(_GoodsReturnedID);
            dgvClients.DataSource = _dtAllClients;

        }

        private void frmViewInvoiceForTheReturnOfGoods_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientListByPage();
            {
                dgvClients.Columns[0].HeaderText = "ID";
                dgvClients.Columns[0].Width = 80;

                dgvClients.Columns[1].HeaderText = "المنتج";
                dgvClients.Columns[1].Width = 200;

                dgvClients.Columns[2].HeaderText = "صنف المنتج";
                dgvClients.Columns[2].Width = 700;

                dgvClients.Columns[3].HeaderText = "الكمية";
                dgvClients.Columns[3].Width = 160;

                dgvClients.Columns[4].HeaderText = "وحدة القياس";
                dgvClients.Columns[4].Width = 160;
                
                dgvClients.Columns[5].HeaderText = "المخزن";
                dgvClients.Columns[5].Width = 150;

            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbTotalPrice.Text = _Amount;
        }
    }
}
