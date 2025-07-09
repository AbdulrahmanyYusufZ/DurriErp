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
    public partial class frmrecoveryBanksAccountant : Form
    {
        public frmrecoveryBanksAccountant()
        {
            InitializeComponent();
        }
        private DataTable _dtAllBanks;



        private async Task _RefreshPersonalBankAccounts()
        {

            _dtAllBanks = clsBankAccount.GetAllMyPersonalBankAccountsDeleted();
            dgvBanks.DataSource = _dtAllBanks;


            cbFilterBy.SelectedIndex = 0;


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 90;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 300;

            dgvBanks.Columns[2].HeaderText = "الرصيد";
            dgvBanks.Columns[2].Width = 240;

            dgvBanks.Columns[3].HeaderText = "رقم الحساب";
            dgvBanks.Columns[3].Width = 318;


            dgvBanks.Columns[4].HeaderText = "اسم البنك";
            dgvBanks.Columns[4].Width = 180;

            cbAccountType.SelectedIndex = 0;

        }

        private async Task _RefreshClientBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllClientBankAccountsDeleted();
            dgvBanks.DataSource = _dtAllBanks;



            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 100;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 360;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 383;


            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 285;



        }
        private async Task _RefreshSupplierBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllSupplierBankAccountsDeleted();
            dgvBanks.DataSource = _dtAllBanks;



            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 100;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 370;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 383;

            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 275;

        }
        private async Task _RefreshEmployeeBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllEmployeesBankAccountsDeleted();
            dgvBanks.DataSource = _dtAllBanks;


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 100;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 370;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 383;

            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 275;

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
                    FilterColumn.Append("AccountID");
                    break;

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "رقم الحساب":
                    FilterColumn.Clear();
                    FilterColumn.Append("AccountNumber");
                    break;

                case "اسم البنك":
                    FilterColumn.Clear();
                    FilterColumn.Append("BankName");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllBanks.DefaultView.RowFilter = "";
                return;
            }

            if (FilterColumn.ToString() == "AccountID")
            {
                _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void cbAccountType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbAccountType.SelectedIndex == 0)
            {
                _RefreshPersonalBankAccounts();
                return;
            }
            else if (cbAccountType.SelectedIndex == 1)
            {
                _RefreshEmployeeBankAccounts();
            }
            else if (cbAccountType.SelectedIndex == 2)
            {
                _RefreshSupplierBankAccounts();
            }
            else
            {
                _RefreshClientBankAccounts();
            }
        }

        private void frmrecoveryBanksAccountant_Load(object sender, EventArgs e)
        {
            _RefreshPersonalBankAccounts();
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count == 0)
                return;

            MessageBox.Show(clsBankAccount.GetIBANByAccouuntID((short)dgvBanks.CurrentRow.Cells[0].Value));
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count == 0)
                return;

            if (clsBankAccount.RecovereBankAccountByAccountID(Convert.ToInt32( dgvBanks.CurrentRow.Cells[0].Value)))
            {
                cbAccountType_SelectedIndexChanged(null, null);
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void ToolRecovery_Click(object sender, EventArgs e)
        {
            btnRecovery_Click(null, null);
        }

        private void dgvBanks_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvBanks.Rows.Count == 0)
                    return;

                if (clsBankAccount.RecovereBankAccountByAccountID(Convert.ToInt32(dgvBanks.CurrentRow.Cells[0].Value)))
                {
                    cbAccountType_SelectedIndexChanged(null, null);
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dgvBanks_DoubleClick(object sender, EventArgs e)
        {

            if (dgvBanks.Rows.Count == 0)
                return;

            if (clsBankAccount.RecovereBankAccountByAccountID(Convert.ToInt32(dgvBanks.CurrentRow.Cells[0].Value)))
            {
                cbAccountType_SelectedIndexChanged(null, null);
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}