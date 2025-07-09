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
    public partial class frmHistoryGoodsTransferBetweenWareHouses : Form
    {
        public frmHistoryGoodsTransferBetweenWareHouses()
        {
            InitializeComponent();
        }
        private DataTable _dtAllEmployees;

        private async Task _RefreshEmployeeListByPage()
        {
            _dtAllEmployees = clsGoodsTransferBetweenWareHouse.GetAllHistoryGoodsTransferBetweenWareHousesByPage(_PageNumber);
            dgvEmployee.DataSource = _dtAllEmployees;

            txtPageNumber.Text = _PageNumber.ToString();

           
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }


        private async Task _RefreshEmployeeList()
        {
            _dtAllEmployees = clsGoodsTransferBetweenWareHouse.GetAllHistoryGoodsTransferBetweenWareHouses();
            dgvEmployee.DataSource = _dtAllEmployees;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }

        private void frmHistoryGoodsTransferBetweenWareHouses_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshEmployeeListByPage();


            
                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 80;

                dgvEmployee.Columns[1].HeaderText = "من المخزن";
                dgvEmployee.Columns[1].Width = 180;

                dgvEmployee.Columns[2].HeaderText = "الى المخزن";
                dgvEmployee.Columns[2].Width = 180;

                dgvEmployee.Columns[3].HeaderText = "تاريخ النقل";
                dgvEmployee.Columns[3].Width = 180;

                dgvEmployee.Columns[4].HeaderText = "الموظف";
                dgvEmployee.Columns[4].Width = 170;
            
            cbPageOrAll.SelectedIndex = 0;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            btnPrevious.Visible = true;
            txtPageNumber.Visible = true;
            btnNext.Visible = true;
            lblRecordsCount.Visible = true;
            label2.Visible = true;
        }
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {

                case "ID":

                    FilterColumn.Clear();
                    FilterColumn.Append("GoodsTransferID");
                    break;

                case "من المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("SourceWarehouse");

                    break;

                case "الى المخزن":

                    FilterColumn.Clear();
                    FilterColumn.Append("ToWarehouse");
                    break;


                case "الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("EmployeeName");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllEmployees.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllEmployees.Rows.Count.ToString();
                return;
            }


            if (FilterColumn.ToString() == "GoodsTransferID")
            {
                _dtAllEmployees.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllEmployees.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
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

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 15)
            {
                _PageNumber++;

                _RefreshEmployeeListByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshEmployeeListByPage();

            }
        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshEmployeeListByPage();
            }
            else
            {
                Task Task1 = _RefreshEmployeeList();
                _Disable_EnablePage(false);


            }
        }

        private void ToolShowEmployeeInfo_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;

            

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvEmployee.CurrentRow.Cells[4].Value.ToString()));
            frm.ShowDialog();
        }

        private void cbFilterBy_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void toolfrmViewInvoiceTransferBetweenWareHouses_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;
            frmViewInvoiceTransferBetweenWareHouses frm = new frmViewInvoiceTransferBetweenWareHouses(Convert.ToInt32(dgvEmployee.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void ToolTransferringGoodsBetweenWarehouses_Click(object sender, EventArgs e)
        {
            frmTransferringGoodsBetweenWarehouses frm = new frmTransferringGoodsBetweenWarehouses();
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged(null, null);
        }
    }
}
