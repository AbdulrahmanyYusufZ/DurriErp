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
    public partial class frmListSupplierType : Form
    {
        public frmListSupplierType()
        {
            InitializeComponent();
        }

        private DataTable _dtAllSupplierType;

        private async Task _RefreshSupplierType()
        {
            _dtAllSupplierType = clsSupplierType.GetAllSupplierType();
            dgvSupplierType.DataSource = _dtAllSupplierType;
            lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
        }

        private void frmListSupplierType_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSupplierType();

             
                dgvSupplierType.Columns[0].HeaderText = "ID";
                dgvSupplierType.Columns[0].Width = 150;

                dgvSupplierType.Columns[1].HeaderText = "الاسم";
                dgvSupplierType.Columns[1].Width = 280;

                dgvSupplierType.Columns[2].HeaderText = "المبلغ الاجمالي للتوريدات";
                dgvSupplierType.Columns[2].Width = 280;

                dgvSupplierType.Columns[3].HeaderText = "عدد مرات التوريد";
                dgvSupplierType.Columns[3].Width = 180;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
        }

        private void ToolcmAddSupplierType_Click(object sender, EventArgs e)
        {
            frmAddEditSupplierType frm = new frmAddEditSupplierType();
            frm.ShowDialog();
            Task task1 = _RefreshSupplierType();
        }

        private void ToolcmDelete_Click(object sender, EventArgs e)
        {
            if (dgvSupplierType.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الاسم [" + dgvSupplierType.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الاسم [" + dgvSupplierType.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsSupplierType.DeleteSupplierType((short)dgvSupplierType.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف الاسم بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task task1 = _RefreshSupplierType();
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف الاسم ,هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSupplierType.Rows.Count <= 0)
                return;

            if (clsSupplierType.ISExistsSupplierTypByName((string)dgvSupplierType.CurrentRow.Cells[1].Value))
            {
                frmAddEditSupplierType frm = new frmAddEditSupplierType((short)dgvSupplierType.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                Task task1 = _RefreshSupplierType();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("SuppliersTypeID");
                    break;


               

                case "التصنيف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;



                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSupplierType.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "SuppliersTypeID")
            {
                _dtAllSupplierType.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSupplierType.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text != "الكل")
                txtFilterValue.Visible = true;

            else
                txtFilterValue.Visible = false;

            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
            
        }
    }
}
