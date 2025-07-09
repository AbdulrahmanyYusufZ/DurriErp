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
    public partial class frmFinancialCustody : Form
    {
        public frmFinancialCustody()
        {
            InitializeComponent();
        }
        private DataTable _dtAllEmployees;

        private async Task _RefreshEmployeeList()
        {
            _dtAllEmployees = clsFinancialCustody.GetAllFinancialCustod();
            dgvEmployee.DataSource = _dtAllEmployees;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }

        private void frmFinancialCustody_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshEmployeeList();



                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 106;

                dgvEmployee.Columns[1].HeaderText = "المبلغ";
                dgvEmployee.Columns[1].Width = 186;

                dgvEmployee.Columns[2].HeaderText = "المبلغ المتبقي";
                dgvEmployee.Columns[2].Width = 186;

                dgvEmployee.Columns[3].HeaderText = "الموظف المستلم";
                dgvEmployee.Columns[3].Width = 160;

                dgvEmployee.Columns[4].HeaderText = "الوظيفة";
                dgvEmployee.Columns[4].Width = 160;

                dgvEmployee.Columns[5].HeaderText = "التاريخ";
                dgvEmployee.Columns[5].Width = 186;

                dgvEmployee.Columns[6].HeaderText = "موظف الدفع";
                dgvEmployee.Columns[6].Width = 160;


                dgvEmployee.Columns[7].HeaderText = "ملاحظات";
                dgvEmployee.Columns[7].Width = 270;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            cbFilterBy.Visible = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            

            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
            txtFilterValue.Focus();

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":

                    FilterColumn.Clear();
                    FilterColumn.Append("CustodyID");
                    break;


                case "الوظيفة":

                    FilterColumn.Clear();
                    FilterColumn.Append("Position");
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


            if (FilterColumn.ToString() == "CustodyID")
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
                clsValidatoin.IsTextBoxNumberOnly(e);
        }

        private void ToolEmployeeInfo_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;


            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvEmployee.CurrentRow.Cells[3].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolAddNewBankTransferCustody_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolAddNewBankTransferCustody.Tag)))
            {
                return;
            }
            frmBankTransferTo frm = new frmBankTransferTo(frmBankTransferTo.enMode.Custody);
            frm.ShowDialog(); 
            _RefreshEmployeeList();
        }

        private void ToolAddNewCashCustody_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolAddNewCashCustody.Tag)))
            {
                return;
            }
            frmAddCashPayment frm = new frmAddCashPayment(frmAddCashPayment.enMode.Custody);
            frm.ShowDialog();
            _RefreshEmployeeList();
        }

        private void ToolCustodySettlement_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;


            frmCustodySettlement frm = new frmCustodySettlement(Convert.ToInt32(dgvEmployee.CurrentRow.Cells[0].Value), Convert.ToDecimal(dgvEmployee.CurrentRow.Cells[2].Value));
            frm.ShowDialog();
            _RefreshEmployeeList();
        }

        private void ToolMergeCustody_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;

            frmListMergeCustody frm = new frmListMergeCustody(dgvEmployee.CurrentRow.Cells[3].Value.ToString(), Convert.ToInt32(
                dgvEmployee.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            _RefreshEmployeeList();
        }

        private void استردادالمبلغToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;


            frmCustodySettlement frm = new frmCustodySettlement(Convert.ToInt32(dgvEmployee.CurrentRow.Cells[0].Value), Convert.ToDecimal(dgvEmployee.CurrentRow.Cells[2].Value));
            frm.ShowDialog();
            _RefreshEmployeeList();
        }
    }
}
