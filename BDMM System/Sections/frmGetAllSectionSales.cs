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
    public partial class frmGetAllSectionSales : Form
    {
        public frmGetAllSectionSales(byte SectionID)
        {
            InitializeComponent();
            _SectionID = SectionID;
        }
        private DataTable _dtAllSection;
        byte _SectionID = 0;

        private async Task _RefreshSecionsWithStatistics()
        {
            _dtAllSection =  clsSection.GetAllSectionSales(_SectionID);
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }
        private async Task _RefreshSecionsWithStatisticsInThisYear()
        {
            _dtAllSection = clsSection.GetAllSectionSalesInThisYear(_SectionID);
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }
        private void frmGetAllSectionSales_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSecionsWithStatisticsInThisYear();

            if (dgvSection.Rows.Count > 0)
            {
                dgvSection.Columns[0].HeaderText = "ID";
                dgvSection.Columns[0].Width = 70;

                dgvSection.Columns[1].HeaderText = "بيان";
                dgvSection.Columns[1].Width = 240;


                dgvSection.Columns[2].HeaderText = "العميل";
                dgvSection.Columns[2].Width = 160;

                dgvSection.Columns[3].HeaderText = "قيمة الفاتورة";
                dgvSection.Columns[3].Width = 150;

                dgvSection.Columns[4].HeaderText = "تاريخ البيع";
                dgvSection.Columns[4].Width = 150;

                dgvSection.Columns[5].HeaderText = "المخزن";
                dgvSection.Columns[5].Width = 160;

                dgvSection.Columns[6].HeaderText = "تم بواسطة";
                dgvSection.Columns[6].Width = 140;

            }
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
                    FilterColumn.Append("SaleID");
                    break;

                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientName");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;

                case "الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("UserName");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSection.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "SaleID")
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

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvSection.CurrentRow.Cells[0].Value, 0);
            frm.ShowDialog();
        }

        private void ToolShowUserInfo_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo( clsEmployee.GetEmployeeIDByName(dgvSection.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty(dgvSection.CurrentRow.Cells[2].Value.ToString()))
            {
                MessageBox.Show("هذه عملية بيع سريع , لا يوجد عميل مسجل", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvSection.CurrentRow.Cells[2].Value.ToString()));
            frm.ShowDialog();
        }
    }
}
