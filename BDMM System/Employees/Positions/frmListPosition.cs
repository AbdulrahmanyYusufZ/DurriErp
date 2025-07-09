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
    public partial class frmListPosition : Form
    {
        public frmListPosition()
        {
            InitializeComponent();
        }
        private DataTable _dtAlPosition;

        private async Task _RefreshPosition()
        {
            _dtAlPosition = clsPosition.GetAllPosition();
            dgvPosition.DataSource = _dtAlPosition;

            lblRecordsCount.Text = dgvPosition.Rows.Count.ToString();
        }

        private void frmListPosition_Load(object sender, EventArgs e)
        {
            Task Task1 =_RefreshPosition();

            
                dgvPosition.Columns[0].HeaderText = "ID";
                dgvPosition.Columns[0].Width = 80;

                dgvPosition.Columns[1].HeaderText = "الاسم";
                dgvPosition.Columns[1].Width = 250;

                dgvPosition.Columns[2].HeaderText = "الراتب";
                dgvPosition.Columns[2].Width = 200;

                dgvPosition.Columns[3].HeaderText = "ايام العمل";
                dgvPosition.Columns[3].Width = 160;

                dgvPosition.Columns[4].HeaderText = "ايام الاجازة";
                dgvPosition.Columns[4].Width = 160;

                dgvPosition.Columns[5].HeaderText = "القسم";
                dgvPosition.Columns[5].Width = 160;
                
                dgvPosition.Columns[6].HeaderText = "عدد الموظفين";
                dgvPosition.Columns[6].Width = 160;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }


     


        private void ToolcmAdd_Click(object sender, EventArgs e)
        {
            frmAddEditPosition frmAddPosiion = new frmAddEditPosition();
            frmAddPosiion.ShowDialog();
            Task task1 = _RefreshPosition();
        }

        private void ToolEdit_Click(object sender, EventArgs e)
        {
            if (dgvPosition.Rows.Count <= 0)
                return;
            if (clsPosition.IsPositionExistsByName((string)dgvPosition.CurrentRow.Cells[1].Value))
            {
                frmAddEditPosition frm = new frmAddEditPosition((short)dgvPosition.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                Task task1 = _RefreshPosition();
            }
        }

        //private void ToolcmDelete_Click(object sender, EventArgs e)
        //{
        //    //    if (dgvPosition.Rows.Count <= 0)
        //    //        return;

        //    //    if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الوظيفة [" + dgvPosition.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
        //    //    {
        //    //        if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الوظيفة [" + dgvPosition.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
        //    //        {
        //    //            if (clsPosition.DeletePosition((short)dgvPosition.CurrentRow.Cells[0].Value))
        //    //            {
        //    //                MessageBox.Show("تم حذف الوظيفة بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    //                _RefreshPosition();
        //    //            }
        //    //            else
        //    //                MessageBox.Show("لم ولن يتم حذف الوظيفة ,هناك موظفين مربوطين به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        }

        //    //    }
        //    //}
        //}
    }
}

