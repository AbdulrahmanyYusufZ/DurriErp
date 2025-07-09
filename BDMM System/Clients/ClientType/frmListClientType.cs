using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmListClientType : Form
    {
        public frmListClientType()
        {
            InitializeComponent();
        }
        private DataTable _dtAllClientType;

        private async Task _RefreshClientType()
        {
            _dtAllClientType = clsClientType.GetAllClientType();
            dgvClientType.DataSource = _dtAllClientType;
            lblRecordsCount.Text = dgvClientType.Rows.Count.ToString();
        }

        private void frmListClientType_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshClientType();


            dgvClientType.Columns[0].HeaderText = "ID";
            dgvClientType.Columns[0].Width = 150;

            dgvClientType.Columns[1].HeaderText = "الاسم";
            dgvClientType.Columns[1].Width = 350;

            dgvClientType.Columns[2].HeaderText = "المبلغ الاجمالي للمشتريات";
            dgvClientType.Columns[2].Width = 280;

            dgvClientType.Columns[3].HeaderText = "عدد مرات الشراء";
            dgvClientType.Columns[3].Width = 130;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
        }

        private void ToolcmAddEmployee_Click(object sender, EventArgs e)
        {
           frmAddEditClientType frm = new frmAddEditClientType();
            frm.ShowDialog(); 
            Task task1 = _RefreshClientType();
        }

        private void ToolcmDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvClientType.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الاسم [" + dgvClientType.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الاسم [" + dgvClientType.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsClientType.DeleteClientType((short)dgvClientType.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف الاسم بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task task1 = _RefreshClientType();
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف الاسم ,هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvClientType.Rows.Count <= 0)
                return;

            if (clsClientType.ISClientTypeExistsByName((string)dgvClientType.CurrentRow.Cells[1].Value))
            {
                frmAddEditClientType frm = new frmAddEditClientType((short)dgvClientType.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
                Task task1 = _RefreshClientType();
            }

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

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientTypeID");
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
                _dtAllClientType.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClientType.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "ClientTypeID")
            {
                _dtAllClientType.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllClientType.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClientType.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }
    }
}