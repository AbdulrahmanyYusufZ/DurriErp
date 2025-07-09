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
    public partial class frmListRecordReturnsOfGoods : Form
    {
        public frmListRecordReturnsOfGoods()
        {
            InitializeComponent();
        }
        private DataTable _dtAllClients;

        private async Task _RefreshClientListByPage()
        {
            _dtAllClients = clsOrder.GetAllRecordReturnsOfGoodsByPage(_PageNumber);
            dgvClients.DataSource = _dtAllClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
            cbFilterBy.SelectedIndex = 0;
        }

        private void frmListRecordReturnsOfGoods_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientListByPage();
            cbFilterBy.Visible = true;

            {
                dgvClients.Columns[0].HeaderText = "ID";
                dgvClients.Columns[0].Width = 100;

                dgvClients.Columns[1].HeaderText = "للمورد";
                dgvClients.Columns[1].Width = 320;

                dgvClients.Columns[2].HeaderText = "المبلغ";
                dgvClients.Columns[2].Width = 250;

                dgvClients.Columns[3].HeaderText = "تاريخ الارجاع";
                dgvClients.Columns[3].Width = 180;

                dgvClients.Columns[4].HeaderText = "الموظف المسؤول";
                dgvClients.Columns[4].Width = 230;

            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            txtPageNumber.Visible = true;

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
                    FilterColumn.Append("GoodsReturnedID");
                    break;

                case "المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;



                case "الموظف المسؤول":
                    FilterColumn.Clear();
                    FilterColumn.Append("UserName");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "GoodsReturnedID")
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }
        short _PageNumber = 1;
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshClientListByPage();

            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count >= 15)
            {
                _PageNumber++;

                _RefreshClientListByPage();
            }
        }

        private void ToolShowSuppliernfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvClients.CurrentRow.Cells[1].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolEmployeeInfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[4].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolInvoiceForTheReturnOfGoods_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count <= 0)
                return;

            frmViewInvoiceForTheReturnOfGoods frm = new frmViewInvoiceForTheReturnOfGoods((int)dgvClients.CurrentRow.Cells[0].Value , 
                dgvClients.CurrentRow.Cells[2].Value.ToString());
            frm.ShowDialog();
        }
    }
}
