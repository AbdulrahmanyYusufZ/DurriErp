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
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditBanks : Form
    {
        public frmAddEditBanks()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditBanks(string BankName)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _BankName = BankName;
        }

        public void ShowBanksBranchesOnly()
        {
            btnSave.Visible = false;
            txtName.Visible = false;
            label2.Visible = false;
        }

        string _BankName = "";

        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;

        private DataTable _dtAllBanks;

        private async Task _RefreshBanks()
        {
            if (Mode == enMode.Update)
            {
                dgvBanks.Columns.Clear();
                _dtAllBanks = clsBankAccount.GetAllBankBranches(_BankName);
                dgvBanks.DataSource = _dtAllBanks;


                dgvBanks.Columns[0].HeaderText = "ID";
                dgvBanks.Columns[0].Width = 60;

                dgvBanks.Columns[1].HeaderText = "اسم الفرع";
                dgvBanks.Columns[1].Width = 160;

                dgvBanks.Columns[2].HeaderText = "الموقع";
                dgvBanks.Columns[2].Width = 340;

                dgvBanks.Columns[3].HeaderText = " البنك";
                dgvBanks.Columns[3].Width = 140;
            }

        }

        private void frmAddEditBanks_Load(object sender, EventArgs e)
        {
            Task Task1 = _ResetDefualtValues();

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }
        private async Task _ResetDefualtValues()
        {
            txtFilterValue.Enabled = Mode == enMode.Update ? true : false;
            cmBanks.Enabled = Mode == enMode.Update ? true : false;


            if (Mode == enMode.Update)
            {
                txtName.Text = _BankName; 
                Task Task2 = _RefreshBanks();
            }
        }

        private bool _Valadition()
        {

            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show(" ! الاسم فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (!clsBankAccount.IsBankExists(txtName.Text))
                return true;


            if (Mode == enMode.AddNew)
            {
                if (clsBankAccount.IsBankExists(txtName.Text))
                {
                    MessageBox.Show(" ! الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (clsBankAccount.IsBankExists(txtName.Text) && _BankName != txtName.Text)
                {
                    MessageBox.Show(" ! الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_Valadition())
                return;


            if (Mode == enMode.AddNew)
            {
                if (clsBankAccount.AddNewBank(txtName.Text.Trim()))
                {
                    Mode = enMode.Update; _BankName = txtName.Text.Trim();
                    Task task1 = _ResetDefualtValues();
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                if (clsBankAccount.UpDateBank(_BankName, txtName.Text.Trim()))
                {
                    Mode = enMode.Update; _BankName = txtName.Text.Trim();
                    Task task2 = _RefreshBanks();
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }


        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", "BranchName", txtFilterValue.Text.Trim());

        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            frmAddEditBankLocation Add = new frmAddEditBankLocation(_BankName);
            Add.ShowDialog();
            _RefreshBanks();
        }

        private void تعديلاسمالبنكToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            frmAddEditBankLocation editBankLocation = new frmAddEditBankLocation(_BankName, (short)dgvBanks.CurrentRow.Cells[0].Value,
                dgvBanks.CurrentRow.Cells[1].Value.ToString(), dgvBanks.CurrentRow.Cells[2].Value.ToString());
            editBankLocation.ShowDialog();
            _RefreshBanks();
        }

        private void ToolDelete_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف  [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف  [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsBankAccount.DeleteBankBranchByID((short)dgvBanks.CurrentRow.Cells[0].Value))
                    {
                        Task Task1 = _RefreshBanks();
                        MessageBox.Show("تم حذف الفرع بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف الفرع, هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }
    }
}