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
    public partial class frmViewInvoiceTransferBetweenWareHouses : Form
    {
        public frmViewInvoiceTransferBetweenWareHouses(int TransferID)
        {
            InitializeComponent();
            _TransferID = TransferID;
        }
        int _TransferID = 0;

        private DataTable _dtAllEmployees;
        private async Task _RefreshEmployeeList()
        {
            _dtAllEmployees = clsGoodsTransferBetweenWareHouse.GetAllInvoiceTransferBetweenWareHousesByTransferID(_TransferID);
            dgvEmployee.DataSource = _dtAllEmployees;

            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }
        private void frmViewInvoiceTransferBetweenWareHouses_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshEmployeeList();



            dgvEmployee.Columns[0].HeaderText = "المنتج";
            dgvEmployee.Columns[0].Width = 180;

            dgvEmployee.Columns[1].HeaderText = "الكمية";
            dgvEmployee.Columns[1].Width = 150;

            dgvEmployee.Columns[2].HeaderText = "وحدة القياس";
            dgvEmployee.Columns[2].Width = 150;

            dgvEmployee.Columns[3].HeaderText = "تاريخ الانتاج";
            dgvEmployee.Columns[3].Width = 170;

            dgvEmployee.Columns[4].HeaderText = "تاريخ الانتهاء";
            dgvEmployee.Columns[4].Width = 170;

            dgvEmployee.Columns[5].HeaderText = "ملاحظات";
                dgvEmployee.Columns[5].Width = 250;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lblRecordsCount.Visible = true;
            label2.Visible = true;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllEmployees.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
        lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }
    }
}
