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
    public partial class frmHistoryExpenseByExpenseID : Form
    {
        public frmHistoryExpenseByExpenseID(short ExpenseID)
        {
            InitializeComponent();
            _ExpenseID = ExpenseID;
        }
        short _ExpenseID = -1;

        private DataTable _dtAllExpenses;

        private async Task _RefreshExpensesList()
        {
            _dtAllExpenses = clsExpense.GetAllHistoryExpenseByExpenseID(_ExpenseID);
            dgvExpenses.DataSource = _dtAllExpenses;
            lblRecordsCount.Text = dgvExpenses.Rows.Count.ToString();

        }
        private async Task _RefreshExpensesListInThisYear()
        {
            _dtAllExpenses = clsExpense.GetAllHistoryExpenseByExpenseIDInThisYear(_ExpenseID);
            dgvExpenses.DataSource = _dtAllExpenses;
            lblRecordsCount.Text = dgvExpenses.Rows.Count.ToString();

        }


        private void frmHistoryExpenseByExpenseID_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshExpensesListInThisYear();

            dgvExpenses.Columns[0].HeaderText = "ID";
            dgvExpenses.Columns[0].Width = 78;

            dgvExpenses.Columns[1].HeaderText = "المصروف";
            dgvExpenses.Columns[1].Width = 160;

            dgvExpenses.Columns[2].HeaderText = "المبلغ";
            dgvExpenses.Columns[2].Width = 200;

            dgvExpenses.Columns[3].HeaderText = "التاريخ";
            dgvExpenses.Columns[3].Width = 190;

            dgvExpenses.Columns[4].HeaderText = "الموظف";
            dgvExpenses.Columns[4].Width = 160;

            dgvExpenses.Columns[5].HeaderText = "ملاحظات";
            dgvExpenses.Columns[5].Width = 260;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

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
    }
}
