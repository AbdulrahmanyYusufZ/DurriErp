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
    public partial class frmTreasurysList : Form
    {
        public frmTreasurysList()
        {
            InitializeComponent();
        }
        private async Task _RefreshTreasurysList()
        {
            _dtAllTreasurys = clsTreasury.GetAllTreasury();
            dgvTreasurys.DataSource = _dtAllTreasurys;
            lblRecordsCount.Text = dgvTreasurys.Rows.Count.ToString();
        }


        private DataTable _dtAllTreasurys;

        private void frmTreasurysList_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshTreasurysList();

            dgvTreasurys.Columns[0].HeaderText = "ID";
            dgvTreasurys.Columns[0].Width = 90;

            dgvTreasurys.Columns[1].HeaderText = "اسم الخزينة";
            dgvTreasurys.Columns[1].Width = 380;

            dgvTreasurys.Columns[2].HeaderText = "الرصيد";
            dgvTreasurys.Columns[2].Width = 380;
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllTreasurys.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());

            lblRecordsCount.Text = dgvTreasurys.Rows.Count.ToString();
        }

        private void ToolAddTreasurys_Click(object sender, EventArgs e)
        {
            frmAddEditTreasurys frm = new frmAddEditTreasurys();
            frm.ShowDialog();
          Task  task1 = _RefreshTreasurysList();
        }

        private void ToolEditTreasurys_Click(object sender, EventArgs e)
        {
            if (dgvTreasurys.Rows.Count <= 0)
                return;

            frmAddEditTreasurys frm = new frmAddEditTreasurys((short)dgvTreasurys.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            Task task1 = _RefreshTreasurysList();
        }

        private void ToolDeleteTreasury_Click(object sender, EventArgs e)
        {
            if (dgvTreasurys.Rows.Count <= 0)
                return;

            decimal cellValue = 0m;
            if (dgvTreasurys.CurrentRow.Cells[2].Value != null && dgvTreasurys.CurrentRow.Cells[2].Value != DBNull.Value)
            {
                if (decimal.TryParse(dgvTreasurys.CurrentRow.Cells[2].Value.ToString(), out cellValue))
                {
                    if (cellValue != 0)
                    {
                        MessageBox.Show("لم ولن يتم حذف الخزينة, يجب ان قيمة ما داخل الخزينة صفر", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }
            }
           
            

            if (MessageBox.Show($"هل أنت متأكد أنك تريد حذف لب   [" + dgvTreasurys.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف  [" + dgvTreasurys.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsTreasury.DeleteTreasury((short)dgvTreasurys.CurrentRow.Cells[0].Value))
                    {
                     
                            Task Task1 = _RefreshTreasurysList();
                        
                        MessageBox.Show("تم حذف الخزينة بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                        MessageBox.Show("لم يتم حذف الخزينة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

     
    }
}
