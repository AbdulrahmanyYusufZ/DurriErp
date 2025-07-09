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
    public partial class frmStatisticsPerUsersForOrders : Form
    {
        public frmStatisticsPerUsersForOrders()
        {
            InitializeComponent();
        }
        private DataTable _dtAllHistorySales;

        private async Task _RefreshStatisticsPerUsersAllTime()
        {
            _dtAllHistorySales = clsSale.GetAllStatisticsPerUsersForOrders();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshStatisticsPerUsersAllTimeInSpecifiedTime(byte Time)
        {
            _dtAllHistorySales = clsSale.GetAllStatisticsPerUsersForOrdersInSpecifiedTime(Time);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private void frmStatisticsPerUsersForOrders_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshStatisticsPerUsersAllTime();


            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 100;

            dgvProducts.Columns[1].HeaderText = "الموظف";
            dgvProducts.Columns[1].Width = 230;

            dgvProducts.Columns[2].HeaderText = " المبلغ الاجمالي";
            dgvProducts.Columns[2].Width = 250;

            dgvProducts.Columns[3].HeaderText = "نسبته من التوريدات";
            dgvProducts.Columns[3].Width = 180;

            dgvProducts.Columns[4].HeaderText = "منصب الموظف";
            dgvProducts.Columns[4].Width = 250;

            dgvProducts.Columns[5].HeaderText = "في الخدمة";
            dgvProducts.Columns[5].Width = 130;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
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
                    FilterColumn.Append("UserID");
                    break;



                case "اسم الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "منصب الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Position");
                    break;



                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllHistorySales.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "UserID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1)
                clsValidatoin.TextBoxNumberOnly(e);
        }
        private void rbIAllTime_CheckedChanged(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            Task task1 = _RefreshStatisticsPerUsersAllTime();
        }
        private void rbInThisMonth_CheckedChanged(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            Task task1 = _RefreshStatisticsPerUsersAllTimeInSpecifiedTime(2);
        }
        private void rbInThisYear_CheckedChanged(object sender, EventArgs e)
        {

            cbFilterBy.SelectedIndex = 0;
            Task task1 = _RefreshStatisticsPerUsersAllTimeInSpecifiedTime(1);
        }

        private void rbInThisDay_CheckedChanged(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            Task task1 = _RefreshStatisticsPerUsersAllTimeInSpecifiedTime(3);
        }

        private void ToolUserInfo_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;
            frmShowEmployeeInfo frm = new frmShowEmployeeInfo((short)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolcmListOrders_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmHistoryOfOrdersFromUserID frm = new frmHistoryOfOrdersFromUserID((short)dgvProducts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
