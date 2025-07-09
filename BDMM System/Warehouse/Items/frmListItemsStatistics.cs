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
    public partial class frmListItemsStatistics : Form
    {
        public frmListItemsStatistics()
        {
            InitializeComponent();
        }
        private DataTable _dtAllSection;

        private async Task _RefreshSecionsWithStatistics()
        {
            _dtAllSection = clsItem.GetAllItemsStatistics();
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }
        private async Task _RefreshSecionsWithStatisticsInThisYear()
        {
            _dtAllSection = clsItem.GetAllItemsStatisticsInThisYear();
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }
        private void frmListItemsStatistics_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSecionsWithStatisticsInThisYear();

            dgvSection.Columns[0].HeaderText = "ID";
            dgvSection.Columns[0].Width = 70;

            dgvSection.Columns[1].HeaderText = "الاسم";
            dgvSection.Columns[1].Width = 180;


            dgvSection.Columns[2].HeaderText = "تكاليف الشراء";
            dgvSection.Columns[2].Width = 170;

            dgvSection.Columns[3].HeaderText = "قيمة المخزون";
            dgvSection.Columns[3].Width = 170;

            dgvSection.Columns[4].HeaderText = "تكلفة الهالك";
            dgvSection.Columns[4].Width = 170;

            dgvSection.Columns[5].HeaderText = "تكاليف المباع";
            dgvSection.Columns[5].Width = 170;

            dgvSection.Columns[6].HeaderText = "المبيعات";
            dgvSection.Columns[6].Width = 170;

            dgvSection.Columns[7].HeaderText = "صافي الربح";
            dgvSection.Columns[7].Width = 170;

            dgvSection.Columns[8].HeaderText = "نسبة الربح";
            dgvSection.Columns[8].Width = 120;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;

        }

        private void chInThisYear_CheckedChanged(object sender, EventArgs e)
        {

            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshSecionsWithStatisticsInThisYear();

            }
            else
            {
                Task task1 = _RefreshSecionsWithStatistics();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");

            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":

                    FilterColumn.Clear();
                    FilterColumn.Append("ItemID");
                    break;

                case "الصنف":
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
                _dtAllSection.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllSection.Rows.Count.ToString();
                return;
            }


            if (FilterColumn.ToString() == "ItemID")
            {
                _dtAllSection.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSection.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolcmAddEmployee_Click(object sender, EventArgs e)
        {
            frmAddEditItem AddEditItem = new frmAddEditItem();
            AddEditItem.ShowDialog();
            if (chInThisYear.Checked)
            { 
                Task task1 = _RefreshSecionsWithStatisticsInThisYear(); 
            }
            else
            {
                Task task1 = _RefreshSecionsWithStatistics();
            }
        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

           
                frmAddEditItem AddEditItem = new frmAddEditItem(((Int16)dgvSection.CurrentRow.Cells[0].Value));
                AddEditItem.ShowDialog();

            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshSecionsWithStatisticsInThisYear();
            }
            else
            {
                Task task1 = _RefreshSecionsWithStatistics();
            }

        }

        private void ToolcmDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            if ((short)dgvSection.CurrentRow.Cells[2].Value <= 0)
            {
                MessageBox.Show("لم ولن يتم حذف الصنف ,هناك عمليات ومنجات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الصنف [" + dgvSection.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الصنف [" + dgvSection.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsItem.DeleteItem((Int16)dgvSection.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف الصنف بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (chInThisYear.Checked)
                        {
                            Task task1 = _RefreshSecionsWithStatisticsInThisYear();
                        }
                        else
                        {
                            Task task1 = _RefreshSecionsWithStatistics();
                        }
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف الصنف ,هناك عمليات ومنجات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolGetAllItemSales_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmGetAllItemSales frm = new frmGetAllItemSales(Convert.ToInt16(dgvSection.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void toolItemOrders_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmGetAllItemOrders frm = new frmGetAllItemOrders(Convert.ToInt16(dgvSection.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            
        }

        private void ToolListProductItems_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmListProducts frm = new frmListProducts(dgvSection.CurrentRow.Cells[1].Value.ToString());
            frm.ShowDialog();
            
        }
    }
}