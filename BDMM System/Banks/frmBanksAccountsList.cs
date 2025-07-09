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
    public partial class frmBanksAccountsList : Form
    {
        public frmBanksAccountsList()
        {
            InitializeComponent();
            ToolSelect.Visible = false;
            btnSelect.Visible = false;
        }
        public frmBanksAccountsList(byte Mode,string PersonName)
        {
            InitializeComponent();
            _Mode = (enMode)Mode;
            _ModeB = Mode;
            _PersonName = PersonName;

            cbAccountType.Enabled = false;

            switch (_Mode)
            {
                case enMode.Employee:
                    cbAccountType.SelectedIndex = 1;
                    break;
                case enMode.Client:
                    cbAccountType.SelectedIndex = 3;
                    break;
                case enMode.Supplier:
                    cbAccountType.SelectedIndex = 2;
                    break;
                case enMode.EstablishmentAccounts:
                    cbAccountType.SelectedIndex = 0;
                    break;
                default:
                    cbAccountType.SelectedIndex = 0;
                    break;
            }
            cbFilterBy.SelectedIndex = 0;
        }

        public enum enMode { Employee = 1, Client = 2 ,Supplier = 3 , EstablishmentAccounts = 4 }
        public enMode _Mode;
        byte? _ModeB = null;
        string _PersonName = "";
        private DataTable _dtAllBanks;

        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, short AccountID, string AccountNumber, string Balance,string BankName);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;


        private async Task _RefreshPersonalBankAccounts()
        {

            _dtAllBanks = clsBankAccount.GetAllMyPersonalBankAccounts();
            dgvBanks.DataSource = _dtAllBanks;
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();
        
            cbFilterBy.SelectedIndex = 0; 


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 80;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 260;

            dgvBanks.Columns[2].HeaderText = "الرصيد";
            dgvBanks.Columns[2].Width = 270;

            dgvBanks.Columns[3].HeaderText = "رقم الحساب";
            dgvBanks.Columns[3].Width = 340;

        
            dgvBanks.Columns[4].HeaderText = "اسم البنك";
            dgvBanks.Columns[4].Width = 150;

            if(_ModeB == null)
            cbAccountType.SelectedIndex = 0;

        }

        private async Task _RefreshClientBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllClientBankAccounts();
            dgvBanks.DataSource = _dtAllBanks;
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 70;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 230;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 343;

        
            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 225;



        }
        private async Task _RefreshEmployeeBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllEmployeeBankAccounts();
            dgvBanks.DataSource = _dtAllBanks;
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 70;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 230;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 343;

            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 225;

        }
        private async Task _RefreshSupplierBankAccounts()
        {


            _dtAllBanks = clsBankAccount.GetAllSupplierBankAccounts();
            dgvBanks.DataSource = _dtAllBanks;
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 70;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 230;


            dgvBanks.Columns[2].HeaderText = "رقم الحساب";
            dgvBanks.Columns[2].Width = 343;

            dgvBanks.Columns[3].HeaderText = "اسم البنك";
            dgvBanks.Columns[3].Width = 225;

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
                lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();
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
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();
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

        private void HandleIfPersonSelected()
        {
            cbFilterBy.SelectedIndex = 2;
            txtFilterValue.Text = _PersonName;
            txtFilterValue.Enabled = false;
            cbFilterBy.Enabled = false;
            if (dgvBanks.Rows.Count <= 0)
            {
                MessageBox.Show("لا يوجد حساب بنكي نشط لهذا الشخص , تأكد اولا من قائمة المحذوفات وان لم تجد فعليك عمل حساب جديد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBanksList_Load(object sender, EventArgs e)
        {
            if (_ModeB == null)
                _RefreshPersonalBankAccounts();

            if (_PersonName != "")            
                HandleIfPersonSelected();


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            cbAccountType.Visible = true;
            lblRecordsCount.Visible = true;
            label2.Visible = true;
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            MessageBox.Show(clsBankAccount.GetIBANByAccouuntID((short)dgvBanks.CurrentRow.Cells[0].Value));
        }

        private void ToolDeleteClient_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف حساب [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف حساب [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {

                    if (clsBankAccount.DeleteBankAccount(Convert.ToInt16( dgvBanks.CurrentRow.Cells[0].Value)))
                    {

                        MessageBox.Show("تم حذف الحساب بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        if (cbAccountType.SelectedIndex == 0)
                        {
                            Task Task1 = _RefreshPersonalBankAccounts();
                        }
                        
                        else if (cbAccountType.SelectedIndex == 1)
                        {
                            Task Task2 = _RefreshEmployeeBankAccounts();
                        }
                        else if (cbAccountType.SelectedIndex == 2)
                        {
                            Task Task3 = _RefreshSupplierBankAccounts();
                        }

                        else if (cbAccountType.SelectedIndex == 3)
                        {
                            Task Task4 = _RefreshClientBankAccounts();
                        }
                        if (_PersonName != "")
                        {
                            _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
                        }
                    }
                    else
                        MessageBox.Show("لم يتم حذف الحساب", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ToollistDeletedAccounts_Click(object sender, EventArgs e)
        {
            frmrecoveryBanksAccountant recoveryBanksAccountant = new frmrecoveryBanksAccountant();
            recoveryBanksAccountant.ShowDialog();

            cbAccountType_SelectedIndexChanged(null, null);
            if (_PersonName != "")
            {
                _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
            }
        }

        private void ToolAddClient_Click(object sender, EventArgs e)
        {
            frmAddEditBanksAccounts AddEditBanksAccounts = new frmAddEditBanksAccounts();
            AddEditBanksAccounts.ShowDialog();
            
                cbAccountType_SelectedIndexChanged(null, null);
            if (_PersonName != "")
            {
                _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
            }
        }

        private void ToolcmEditClient_Click(object sender, EventArgs e)
        {
                string AccountType = "";
            switch (cbAccountType.SelectedIndex)
            {
                case 0:
                    AccountType = "موظف";
                    break;
                case 1:
                    AccountType = "موظف";
                    break;
                case 2:
                    AccountType = "عميل";
                    break;
                case 3:
                    AccountType = "عميل";
                    break;
            }
            frmAddEditBanksAccounts AddEditBanksAccounts = new frmAddEditBanksAccounts(Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), AccountType);
            AddEditBanksAccounts.ShowDialog();

            cbAccountType_SelectedIndexChanged(null, null);
            if (_PersonName != "")
            {
                _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
            }
        }

        private void ToolSelect_Click(object sender, EventArgs e)
        {
            if (dgvBanks.SelectedRows.Count <= 0)
                return;
            if (_Mode != enMode.EstablishmentAccounts)
            {
                DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[2].Value.ToString(),null, dgvBanks.CurrentRow.Cells[3].Value.ToString());
                this.Close();
            }
            else
            {
                DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[3].Value.ToString(), dgvBanks.CurrentRow.Cells[2].Value.ToString(), dgvBanks.CurrentRow.Cells[4].Value.ToString());
                this.Close();
            }
        }
        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvBanks.SelectedRows.Count <= 0)
                return;

            if (_Mode != enMode.EstablishmentAccounts)
            {
                 DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[2].Value.ToString(),null, dgvBanks.CurrentRow.Cells[3].Value.ToString());
                this.Close();
            }
            else
            {
                DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[3].Value.ToString(), dgvBanks.CurrentRow.Cells[2].Value.ToString(), dgvBanks.CurrentRow.Cells[4].Value.ToString());
                this.Close();
            }
         
        }

        private void dgvBanks_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvBanks.SelectedRows.Count <= 0)
                    return;

                if (_Mode != enMode.EstablishmentAccounts)
                {
                      DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[2].Value.ToString(), null, dgvBanks.CurrentRow.Cells[3].Value.ToString());
                    this.Close();
                }
                else
                {
                    DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[3].Value.ToString(), dgvBanks.CurrentRow.Cells[2].Value.ToString(), dgvBanks.CurrentRow.Cells[4].Value.ToString());
                    this.Close();
                }
            }
        }

        private void dgvBanks_DoubleClick(object sender, EventArgs e)
        {
            if (dgvBanks.SelectedRows.Count <= 0)
                return;

            if (_Mode != enMode.EstablishmentAccounts)
            {
                 DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[2].Value.ToString(), null, dgvBanks.CurrentRow.Cells[3].Value.ToString());
                this.Close();
            }
            else
            {
                DataBack?.Invoke(this, Convert.ToInt16(dgvBanks.CurrentRow.Cells[0].Value), dgvBanks.CurrentRow.Cells[3].Value.ToString(), dgvBanks.CurrentRow.Cells[2].Value.ToString(), dgvBanks.CurrentRow.Cells[4].Value.ToString());
                this.Close();
            }
        }
    }
}
