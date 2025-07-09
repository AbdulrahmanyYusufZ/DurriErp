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
    public partial class frmListExpenses : Form
    {
        public frmListExpenses(bool GetExpense = false,bool ShowMultySelected = false)
        {
            InitializeComponent();
            _GetExpense = GetExpense;

            if (_GetExpense)
            {
                btnSelect.Visible = true;
 
            }

            _ShowMultySelected = ShowMultySelected;
        }
        bool _GetExpense = false;
        bool _ShowMultySelected = false;
        private DataTable _dtAllExpenses;

        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string ExpensesName,short ExpensesID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;




        private async Task _RefreshExpensesList()
        {
            _dtAllExpenses = clsExpense.GetAllExpense();
            dgvExpenses.DataSource = _dtAllExpenses;
            lblRecordsCount.Text = dgvExpenses.Rows.Count.ToString();

        //    dgvExpenses.Columns[0].ReadOnly = true; dgvExpenses.Columns[1].ReadOnly = true; dgvExpenses.Columns[2].ReadOnly = true; dgvExpenses.Columns[3].ReadOnly = true;
        }
        private async Task _RefreshExpensesListInThisYear()
        {
            _dtAllExpenses = clsExpense.GetAllExpenseInThisYear();
            dgvExpenses.DataSource = _dtAllExpenses;
            lblRecordsCount.Text = dgvExpenses.Rows.Count.ToString();

            dgvExpenses.Columns[0].ReadOnly = true; dgvExpenses.Columns[1].ReadOnly = true; dgvExpenses.Columns[2].ReadOnly = true; dgvExpenses.Columns[3].ReadOnly = true;
        }

        private void frmListExpenses_Load(object sender, EventArgs e)
        {

            Task task1 = _RefreshExpensesListInThisYear();

        
                dgvExpenses.Columns[0].HeaderText = "ID";
                dgvExpenses.Columns[0].Width = 80;

                dgvExpenses.Columns[1].HeaderText = "المصروف";
                dgvExpenses.Columns[1].Width = 266;

                dgvExpenses.Columns[2].HeaderText = "اجمالي المصروف";
                dgvExpenses.Columns[2].Width = 266;

                dgvExpenses.Columns[3].HeaderText = "القسم";
                dgvExpenses.Columns[3].Width = 185;

                dgvExpenses.Columns[4].HeaderText = "اختيار";
                dgvExpenses.Columns[4].Width = 65;

            txtFilterValue.Visible = true;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            dgvExpenses.Columns[0].ReadOnly = true; dgvExpenses.Columns[1].ReadOnly = true; dgvExpenses.Columns[2].ReadOnly = true; dgvExpenses.Columns[3].ReadOnly = true;
            if (!_ShowMultySelected)
                dgvExpenses.Columns[4].Visible = false;
            else
                dgvExpenses.Columns[4].Visible = true;

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllExpenses.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
        }

        private void ToolcmAddExpense_Click(object sender, EventArgs e)
        {
            frmAddEditExpense frm = new frmAddEditExpense();
            frm.ShowDialog();
             chInThisYear_CheckedChanged(null, null);

        }

        private void ToolEditCar_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.Rows.Count == 0)
                return;

            frmAddEditExpense frm = new frmAddEditExpense(Convert.ToInt16( dgvExpenses.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            Task task1 = _RefreshExpensesList();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (!_GetExpense)
                return;

            if (dgvExpenses.Rows.Count > 0)
            {
                if (!_ShowMultySelected)
                {
                    DataBack?.Invoke(this, (string)dgvExpenses.CurrentRow.Cells[1].Value, Convert.ToInt16(dgvExpenses.CurrentRow.Cells[0].Value));
                    this.Close();
                }
                else
                {
                    _dtAllExpenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", "Select", true);


                    for (short i = 0; i < dgvExpenses.RowCount; i++)
                    {
                        DataBack?.Invoke(this, (string)dgvExpenses.Rows[i].Cells[1].Value, Convert.ToInt16(dgvExpenses.Rows[i].Cells[0].Value));
                    }
                    this.Close();
                }
            }
        }

        private void dgvCars_DoubleClick(object sender, EventArgs e)
        {
            if (!_GetExpense)
                return;

            if (dgvExpenses.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvExpenses.CurrentRow.Cells[1].Value, Convert.ToInt16(dgvExpenses.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }

        private void chInThisYear_CheckedChanged(object sender, EventArgs e)
        {

            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshExpensesListInThisYear();

            }
            else
            {
                Task task1 = _RefreshExpensesList();
            }
        }

        private void ToolPreviousPayments_Click(object sender, EventArgs e)
        {
            if (dgvExpenses.Rows.Count == 0)
                return;

            frmHistoryExpenseByExpenseID frm = new frmHistoryExpenseByExpenseID(Convert.ToInt16(dgvExpenses.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void dgvExpenses_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
 
                e.Handled = true;
                if (!_GetExpense)
                    return;

                if (dgvExpenses.Rows.Count > 0)
                {
                    DataBack?.Invoke(this, (string)dgvExpenses.CurrentRow.Cells[1].Value, Convert.ToInt16(dgvExpenses.CurrentRow.Cells[0].Value));
                    this.Close();
                }
            }
        }
    }
}
