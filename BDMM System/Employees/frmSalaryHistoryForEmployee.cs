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
    public partial class frmSalaryHistoryForEmployee : Form
    {
        public frmSalaryHistoryForEmployee(short EmployeeID)
        {
            InitializeComponent();
            _EmployeeID = EmployeeID;
        }

        short _EmployeeID = 0;

        private DataTable _dtAllHistorySales;
        private async Task _GetAllSalaryHistoryCashingForEmployeeByIDByPage()
        {
            _dtAllHistorySales = clsCashing.GetAllHistorySalesForClientsByPage(_PageNumber, _EmployeeID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();

            dgvProducts.Columns[0].HeaderText = "المبلغ";
            dgvProducts.Columns[0].Width = 200;

            dgvProducts.Columns[1].HeaderText = "تاريخ الدفع";
            dgvProducts.Columns[1].Width = 240;

            dgvProducts.Columns[2].HeaderText = "الخزينة";
            dgvProducts.Columns[2].Width = 200;

            dgvProducts.Columns[3].HeaderText = "موظف الدفع";
            dgvProducts.Columns[3].Width = 130;
        }
        private async Task _GetAllSalaryHistoryBankTransferForEmployeeByIDByPage()
        {
            _dtAllHistorySales = clsBankAccount.GetAllSalaryHistoryBankTransferForEmployeeByIDByPage(_PageNumber, _EmployeeID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
         


            dgvProducts.Columns[0].HeaderText = "المبلغ";
            dgvProducts.Columns[0].Width = 250;

            dgvProducts.Columns[1].HeaderText = "تاريخ الدفع";
            dgvProducts.Columns[1].Width = 290;

            dgvProducts.Columns[2].HeaderText = "رقم الحساب";
            dgvProducts.Columns[2].Width = 250;

            dgvProducts.Columns[3].HeaderText = "موظف الدفع";
            dgvProducts.Columns[3].Width = 190;

        }
        private void frmSalaryHistoryForEmployee_Load(object sender, EventArgs e)
        {
            cbFilterByForMainProcces.SelectedIndex = 0;
 

        }
        short _PageNumber = 1;

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                cbFilterByForMainProcces_SelectedIndexChanged(null, null);

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count >= 15)
            {
                _PageNumber++;

                cbFilterByForMainProcces_SelectedIndexChanged(null, null);
            }
        }

        private void cbFilterByForMainProcces_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterByForMainProcces.SelectedIndex == 0)
            {
                Task task1 = _GetAllSalaryHistoryCashingForEmployeeByIDByPage();
            }
            else
            {
                Task task1 = _GetAllSalaryHistoryBankTransferForEmployeeByIDByPage();
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }
    }
}
