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
    public partial class frmBanksList : Form
    {
        public frmBanksList()
        {
            InitializeComponent();
        }
        private DataTable _dtAllBanks;

        private async Task _RefreshBanks()
        {
            _dtAllBanks = clsBankAccount.GetAllBanks();
            dgvBanks.DataSource = _dtAllBanks;
            lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '%{1}%'", "Name", txtFilterValue.Text.Trim());
        
        lblRecordsCount.Text = dgvBanks.Rows.Count.ToString();
        }

        private void frmBanksList_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshBanks();

            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 100;

            dgvBanks.Columns[1].HeaderText = "اسم البنك";
            dgvBanks.Columns[1].Width = 350;

            dgvBanks.Columns[2].HeaderText = "عدد الحسابات المسجلة";
            dgvBanks.Columns[2].Width = 200;

            dgvBanks.Columns[3].HeaderText = "عدد الفروع";
            dgvBanks.Columns[3].Width = 160;

            dgvBanks.Columns[4].HeaderText = "Transaction amounts this month";
            dgvBanks.Columns[4].Width = 300;
            dgvBanks.Columns[4].Visible = false;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            frmAddEditBanks Add = new frmAddEditBanks();
            Add.ShowDialog(); 
            _RefreshBanks();
        }

        private void ToolEditBank_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            frmAddEditBanks edit = new frmAddEditBanks(dgvBanks.CurrentRow.Cells[1].Value.ToString());
            edit.ShowDialog();
            _RefreshBanks();
        }

        private void ToolListBankBranches_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            frmAddEditBanks show = new frmAddEditBanks(dgvBanks.CurrentRow.Cells[1].Value.ToString());
            show.ShowBanksBranchesOnly();
            show.ShowDialog();


        }

        private void حذفالبنكToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف  [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف  [" + dgvBanks.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsBankAccount.DeleteBank((byte)dgvBanks.CurrentRow.Cells[0].Value))
                    {
                        Task Task1 = _RefreshBanks();
                        MessageBox.Show("تم حذف البنك بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف البنك, هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

    }

}
