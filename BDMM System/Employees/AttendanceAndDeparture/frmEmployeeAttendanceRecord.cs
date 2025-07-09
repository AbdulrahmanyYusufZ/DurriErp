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
    public partial class frmEmployeeAttendanceRecord : Form
    {
        public frmEmployeeAttendanceRecord(short EmployeeID)
        {
            InitializeComponent();
            _EmployeeID = EmployeeID;
        }
        short _EmployeeID = -1;

        private DataTable _dtAllEmployees;
        private async Task _RefreshClientList()
        {
            _dtAllEmployees = clsEmployee.GetEmployeeAttendanceRecord(_EmployeeID,(short)nupYear.Value, (byte)nupMounth.Value);
            dgvClients.DataSource = _dtAllEmployees;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }
        private void frmEmployeeAttendanceRecord_Load(object sender, EventArgs e)
        {
            nupYear.Minimum = 2024; nupYear.Maximum = DateTime.Now.Year;
            nupYear.Value = DateTime.Now.Year;
            nupMounth.Value = DateTime.Now.Month;

            Task Task1 = _RefreshClientList();

             
                dgvClients.Columns[0].HeaderText = "التاريخ";
                dgvClients.Columns[0].Width = 180;

                dgvClients.Columns[1].HeaderText = "موعد دخوله";
                dgvClients.Columns[1].Width = 140;

                dgvClients.Columns[2].HeaderText = "دخوله الفعلي";
                dgvClients.Columns[2].Width = 140;

                dgvClients.Columns[3].HeaderText = "موظف الدخول";
                dgvClients.Columns[3].Width = 160;

                dgvClients.Columns[4].HeaderText = "موعد خروجه";
                dgvClients.Columns[4].Width = 140;

                dgvClients.Columns[5].HeaderText = "خروجه الفعلي";
                dgvClients.Columns[5].Width = 140;


                dgvClients.Columns[6].HeaderText = "موظف الخروج";
                dgvClients.Columns[6].Width = 160;

               

             

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            nupMounth.Visible = true;
            nupYear.Visible = true;
            lblRecordsCount.Visible = true;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
        }

        private void nupMounth_ValueChanged(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientList();
        }

        private void nupYear_ValueChanged(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientList();
        }

        private void ToolEmployeeExitInfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            if (string.IsNullOrEmpty(dgvClients.CurrentRow.Cells[6].Value.ToString()))
                return;
            else
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[6].Value.ToString()));
                frm.ShowDialog();
            }

        }

        private void ToolEmployeeEntryInfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            if (string.IsNullOrEmpty(dgvClients.CurrentRow.Cells[3].Value.ToString()))
                return;
            else
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[3].Value.ToString()));
                frm.ShowDialog();
            }
           
        }
    }
}
