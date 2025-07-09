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
    public partial class frmWareHouseList : Form
    {
        public frmWareHouseList()
        {
            InitializeComponent();
        }
        private DataTable _dtAllWareHouse;

        private void _RefreshWareHouse()
        {
            _dtAllWareHouse = clsWareHouse.GetAllWareHousesWithinventoryCost();
            dgvWareHouse.DataSource = _dtAllWareHouse;
            lblRecordsCount.Text = dgvWareHouse.Rows.Count.ToString();
        }

        private void frmWareHouseList_Load(object sender, EventArgs e)
        {
            _RefreshWareHouse();


                dgvWareHouse.Columns[0].HeaderText = "ID";
                dgvWareHouse.Columns[0].Width = 100;

                dgvWareHouse.Columns[1].HeaderText = "اسم المخزن";
                dgvWareHouse.Columns[1].Width = 180;

                dgvWareHouse.Columns[2].HeaderText = "اسم الموظف";
                dgvWareHouse.Columns[2].Width = 200;

                dgvWareHouse.Columns[3].HeaderText = "رقم التليفون";
                dgvWareHouse.Columns[3].Width = 180;

                dgvWareHouse.Columns[4].HeaderText = "العنوان";
                dgvWareHouse.Columns[4].Width = 200;


                dgvWareHouse.Columns[5].HeaderText = "قيمة المخزن";
                dgvWareHouse.Columns[5].Width = 240;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void ToolcmDeleteWareHouse_Click(object sender, EventArgs e)
        {
            if (dgvWareHouse.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المخزن [" + dgvWareHouse.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المخزن [" + dgvWareHouse.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsWareHouse.DeleteWareHous((short)dgvWareHouse.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف المخزن بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        _RefreshWareHouse();
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف المخزن ,هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolcmAddWareHouse_Click(object sender, EventArgs e)
        {
            frmAddEditWareHouse AddWareHouse = new frmAddEditWareHouse();
            AddWareHouse.ShowDialog();

        }

        private void ToolEditWareHouse_Click(object sender, EventArgs e)
        {
            if (dgvWareHouse.Rows.Count <= 0)
                return;

            if (clsWareHouse.ISExistsWareHousByName((string)dgvWareHouse.CurrentRow.Cells[1].Value))
            {
                frmAddEditWareHouse AddWareHouse = new frmAddEditWareHouse((short)dgvWareHouse.CurrentRow.Cells[0].Value);
                AddWareHouse.ShowDialog();
            }
        }
     }
}
