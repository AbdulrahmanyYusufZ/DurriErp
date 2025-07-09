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
    public partial class frmAllExpensesCustodyBySection : Form
    {
        public frmAllExpensesCustodyBySection(byte SectionID)
        {
            InitializeComponent();
            _SectionID = SectionID;
        }
        private DataTable _dtAllSection;
        byte _SectionID = 0;

        private async Task _RefreshSecionsWithStatistics()
        {
            _dtAllSection = clsExpense.GetAllExpensesCustodyBySection(_SectionID);
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }
        private async Task _RefreshSecionsWithStatisticsInThisYear()
        {
            _dtAllSection = clsExpense.GetAllExpensesCustodyBySectionInThisYear(_SectionID);
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }

        private void frmAllExpensesCustodyBySection_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSecionsWithStatisticsInThisYear();

            if (dgvSection.Rows.Count > 0)
            {
                dgvSection.Columns[0].HeaderText = "ID";
                dgvSection.Columns[0].Width = 70;

                dgvSection.Columns[1].HeaderText = "المصروف";
                dgvSection.Columns[1].Width = 185;


                dgvSection.Columns[2].HeaderText = "المبلغ";
                dgvSection.Columns[2].Width = 185;

                dgvSection.Columns[3].HeaderText = "التاريخ";
                dgvSection.Columns[3].Width = 185;

                dgvSection.Columns[4].HeaderText = "تم بواسطة";
                dgvSection.Columns[4].Width = 190;

                dgvSection.Columns[5].HeaderText = "ملاحظات";
                dgvSection.Columns[5].Width = 268;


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
                    FilterColumn.Append("ExpensesCustodyID");
                    break;

                case "المصروف":
                    FilterColumn.Clear();
                    FilterColumn.Append("ExpensesName");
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

            if (FilterColumn.ToString() == "ExpensesCustodyID")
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

        private void ToolShowUserInfo_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvSection.CurrentRow.Cells[4].Value.ToString()));
            frm.ShowDialog();
        }
    }
}
