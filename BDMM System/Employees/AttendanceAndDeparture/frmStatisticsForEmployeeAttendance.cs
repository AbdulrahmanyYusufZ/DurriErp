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
    public partial class frmStatisticsForEmployeeAttendance : Form
    {
        public frmStatisticsForEmployeeAttendance()
        {
            InitializeComponent();
        }


        private DataTable _dtAllEmployees;
        private async Task _RefreshClientList()
        {
            _dtAllEmployees = clsEmployee.GetStatisticsForEmployeeAttendance((short)nupYear.Value, (byte)nupMounth.Value);
            dgvClients.DataSource = _dtAllEmployees;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;
        }
        private void frmStatisticsForEmployeeAttendance_Load(object sender, EventArgs e)
        {
            nupYear.Minimum = 2024; nupYear.Maximum = DateTime.Now.Year;
            nupYear.Value = DateTime.Now.Year;
            nupMounth.Value = DateTime.Now.Month;

            Task Task1 = _RefreshClientList();
            cbFilterBy.Visible = true;

            {
                dgvClients.Columns[0].HeaderText = "ID";
                dgvClients.Columns[0].Width = 50;

                dgvClients.Columns[1].HeaderText = "الموظف";
                dgvClients.Columns[1].Width = 200;

                dgvClients.Columns[2].HeaderText = "الوظيفة";
                dgvClients.Columns[2].Width = 160;

                dgvClients.Columns[3].HeaderText = "القسم";
                dgvClients.Columns[3].Width = 155;

                dgvClients.Columns[4].HeaderText = "عدد ايام الحضور";
                dgvClients.Columns[4].Width = 140;

                dgvClients.Columns[5].HeaderText = "عدد ايام العمل";
                dgvClients.Columns[5].Width = 140;


                dgvClients.Columns[6].HeaderText = "عدد ايام الاجازة";
                dgvClients.Columns[6].Width = 140;

                dgvClients.Columns[7].HeaderText = "مخصص الاجازةالشهري";
                dgvClients.Columns[7].Width = 160;

                dgvClients.Columns[8].HeaderText = "حالة الموظف";
                dgvClients.Columns[8].Width = 100;

                dgvClients.Columns[9].HeaderText = "معدل الحضور";
                dgvClients.Columns[9].Width = 100;

            }


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            nupMounth.Visible = true;
            nupYear.Visible = true;
            lblRecordsCount.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
        }

        private void nupYear_ValueChanged(object sender, EventArgs e)
        {

            Task Task1 = _RefreshClientList();
        }

        private void nupMounth_ValueChanged(object sender, EventArgs e)
        {

            Task Task1 = _RefreshClientList();
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":

                    FilterColumn.Clear();
                    FilterColumn.Append("EmployeeID");
                    break;

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");

                    break;

                case "الوظيفة":

                    FilterColumn.Clear();
                    FilterColumn.Append("Position");
                    break;

                case "القسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Section");
                    break;


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllEmployees.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllEmployees.Rows.Count.ToString();
                return;
            }


            if (FilterColumn.ToString() == "EmployeeID")
            {
                _dtAllEmployees.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllEmployees.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1)
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void ToolEmployeeAttendanceRecord_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            frmEmployeeAttendanceRecord frm = new frmEmployeeAttendanceRecord((Int16)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}
