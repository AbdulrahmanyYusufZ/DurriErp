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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmListAttendanceAndDeparture : Form
    {
        public frmListAttendanceAndDeparture()
        {
            InitializeComponent();
        }

        private DataTable _dtAllEmployees;

        private async Task _RefreshGetAllYourFurloughedEmployeesToday()
        {
            _dtAllEmployees = clsAttendanceAndDepartureDail.GetAllYourFurloughedEmployeesToday();
            dgvEmployee.DataSource = _dtAllEmployees;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }
        private async Task _RefreshGetAllDailyAttendanceScheduleOfAbsentEmployees()
        {
            _dtAllEmployees = clsAttendanceAndDepartureDail.GetAllDailyAttendanceScheduleOfAbsentEmployees();
            dgvEmployee.DataSource = _dtAllEmployees;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();

        }

        private async Task _RefreshGetAllDailyAttendanceScheduleForEmployees()
        {
            _dtAllEmployees = clsAttendanceAndDepartureDail.GetAllDailyAttendanceScheduleForEmployees();
            dgvEmployee.DataSource = _dtAllEmployees;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();

        }

        private async Task _RefreshGetAllEmployeeAttendanceScheduleNow()
        {
            _dtAllEmployees = clsAttendanceAndDepartureDail.GetAllEmployeeAttendanceScheduleNow();
            dgvEmployee.DataSource = _dtAllEmployees;
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }



        private async Task GetTodaysStatusIfItIsAWorkingDay()
        {
            if(clsAttendanceAndDepartureDail.GetTodaysStatusIfItIsAWorkingDay()) 
            {
                rbIsWorkingDay.Checked = true;
            }
            else
                rbADayOff.Checked = true;
        }
        private bool InsertToDaysDate(bool? Status = true)
        {
            if(Status != null)
            {
                return clsAttendanceAndDepartureDail.InsertToDaysDate(Status.Value);
            }
            else
            return clsAttendanceAndDepartureDail.InsertToDaysDate(clsAttendanceAndDepartureDail.GetTodaysStatusIfItIsAWorkingDay());

        }
        private void frmListAttendanceAndDeparture_Load(object sender, EventArgs e)
        {

            if(!InsertToDaysDate(null))
            {
                MessageBox.Show("Somthig is wrong !", "Eroor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

           _HandleMode();

            Task Task2 = GetTodaysStatusIfItIsAWorkingDay();



            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            lblRecordsCount.Visible = true;
            label2.Visible = true;


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void _GetTheEntireInvoice(ref string EmployeesIDString, ref short RowsCount,byte Index)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvEmployee.Rows)
            {
                if (!row.IsNewRow)
                { 
                    if ((bool)row.Cells[Index].Value == true)
                    {

                        if (rbIAllTime.Checked && clsAttendanceAndDepartureDail.IsEmployeePresentAtWorkNow((short) row.Cells[0].Value))
                        {
                            MessageBox.Show("الموظف حاضر الان بالفعل , يبدو انك نسيت ان تسجل خروجه اخر مرة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        } 
                        sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty)
                            .Append("@@"); 

                        RowsCount++;
                    }
                }
            }
            EmployeesIDString =  sb.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;


            if (rbIAllTime.Checked)
            {

                string EmployeesIDString = "";
                short RowsCount = 0;

                _GetTheEntireInvoice(ref EmployeesIDString, ref RowsCount, 6);

                if (RowsCount == 0)
                    return;


                if (MessageBox.Show(" هل أنت متأكد ان هؤلاء حضروا ؟ ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (MessageBox.Show(" هل أنت متأكد ان هؤلاء حضروا ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    { 
                        if (clsAttendanceAndDepartureDail.RecordingEmployeeAttendance(EmployeesIDString, RowsCount, clsGlobal.CurrentUser.UserID))
                        {

                            MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _HandleMode();
                        }
                        else
                        {
                            MessageBox.Show("Somthig is wrong !", "Eroor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                    }
                }
                else
                {
                }
            }
            else if (rbStaffPresentNow.Checked)
            {
                string EmployeesIDString = "";
                short RowsCount = 0;

                _GetTheEntireInvoice(ref EmployeesIDString, ref RowsCount, 7);

                if (RowsCount == 0)
                    return;


                if (MessageBox.Show(" هل أنت متأكد ان هؤلاء ذاهبون ؟ ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (MessageBox.Show(" هل أنت متأكد ان هؤلاء ذاهبون ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                       


                        if (clsAttendanceAndDepartureDail.RegisteringEmployeesDeparture(EmployeesIDString, RowsCount, clsGlobal.CurrentUser.UserID))
                        {
                            MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            _HandleMode();
                        }
                        else
                        {
                            MessageBox.Show("Somthig is wrong !", "Eroor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                    else
                    {
                    }
                }
                else
                {
                }
            }
        }

        private void rbADayOff_CheckedChanged(object sender, EventArgs e)
        {
            if (!InsertToDaysDate(false))
            {
                MessageBox.Show("Somthig is wrong !", "Eroor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
        }

        private void rbIsWorkingDay_CheckedChanged(object sender, EventArgs e)
        {
            if (!InsertToDaysDate(true))
            {
                MessageBox.Show("Somthig is wrong !", "Eroor", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

        }

        private void _HandleMode()
        {

            if(rbIAllTime.Checked || rbStaffPresentNow.Checked)
                btnSave.Visible = true;
            else
                btnSave.Visible = false;



            if (rbIAllTime.Checked)
            {
               Task task1 =  _RefreshGetAllDailyAttendanceScheduleForEmployees();

                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 80;

                dgvEmployee.Columns[1].HeaderText = "الاسم";
                dgvEmployee.Columns[1].Width = 280;

                dgvEmployee.Columns[2].HeaderText = "الوظيفة";
                dgvEmployee.Columns[2].Width = 200;

                dgvEmployee.Columns[3].HeaderText = "القسم";
                dgvEmployee.Columns[3].Width = 180;

                dgvEmployee.Columns[4].HeaderText = "وقت بدء العمل";
                dgvEmployee.Columns[4].Width = 160;

                dgvEmployee.Columns[5].HeaderText = "وقت انتهاء العمل";
                dgvEmployee.Columns[5].Width = 160;

                dgvEmployee.Columns[6].HeaderText = "الحضور";
                dgvEmployee.Columns[6].Width = 120;

                dgvEmployee.Columns[0].ReadOnly = true; dgvEmployee.Columns[1].ReadOnly = true;
                dgvEmployee.Columns[2].ReadOnly = true; dgvEmployee.Columns[3].ReadOnly = true;
                dgvEmployee.Columns[4].ReadOnly = true; dgvEmployee.Columns[5].ReadOnly = true;
            }
            else if (rbAbsentStaff.Checked)
            {
                Task Task1 = _RefreshGetAllDailyAttendanceScheduleOfAbsentEmployees();

                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 100;

                dgvEmployee.Columns[1].HeaderText = "الاسم";
                dgvEmployee.Columns[1].Width = 340;

                dgvEmployee.Columns[2].HeaderText = "الوظيفة";
                dgvEmployee.Columns[2].Width = 200;

                dgvEmployee.Columns[3].HeaderText = "القسم";
                dgvEmployee.Columns[3].Width = 200;

                dgvEmployee.Columns[4].HeaderText = "وقت بدء العمل";
                dgvEmployee.Columns[4].Width = 170;

                dgvEmployee.Columns[5].HeaderText = "وقت انتهاء العمل";
                dgvEmployee.Columns[5].Width = 170;
            }
            else if (rbStaffPresentNow.Checked)
            {

                Task task1 = _RefreshGetAllEmployeeAttendanceScheduleNow();

                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 100;

                dgvEmployee.Columns[1].HeaderText = "الاسم";
                dgvEmployee.Columns[1].Width = 270;

                dgvEmployee.Columns[2].HeaderText = "الوظيفة";
                dgvEmployee.Columns[2].Width = 170;

                dgvEmployee.Columns[3].HeaderText = "القسم";
                dgvEmployee.Columns[3].Width = 120;

                dgvEmployee.Columns[4].HeaderText = "وقت بدء العمل";
                dgvEmployee.Columns[4].Width = 135;

                dgvEmployee.Columns[5].HeaderText = "وقت الحضور";
                dgvEmployee.Columns[5].Width = 135;

                dgvEmployee.Columns[6].HeaderText = "وقت انتهاء العمل";
                dgvEmployee.Columns[6].Width = 135;

                dgvEmployee.Columns[7].HeaderText = "المنصرفين";
                dgvEmployee.Columns[7].Width = 110;

                dgvEmployee.Columns[0].ReadOnly = true; dgvEmployee.Columns[1].ReadOnly = true; dgvEmployee.Columns[2].ReadOnly = true; dgvEmployee.Columns[3].ReadOnly = true;
                dgvEmployee.Columns[4].ReadOnly = true; dgvEmployee.Columns[5].ReadOnly = true; dgvEmployee.Columns[6].ReadOnly = true;
            }
            else if (rbDismissedStaff.Checked)
            {

                Task task1 = _RefreshGetAllYourFurloughedEmployeesToday();

                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 60;

                dgvEmployee.Columns[1].HeaderText = "الاسم";
                dgvEmployee.Columns[1].Width = 170;

                dgvEmployee.Columns[2].HeaderText = "الوظيفة";
                dgvEmployee.Columns[2].Width = 120;

                dgvEmployee.Columns[3].HeaderText = "القسم";
                dgvEmployee.Columns[3].Width = 120;

                dgvEmployee.Columns[4].HeaderText = "وقت بدء العمل";
                dgvEmployee.Columns[4].Width = 120;

                dgvEmployee.Columns[5].HeaderText = "وقت الحضور";
                dgvEmployee.Columns[5].Width = 120;

                dgvEmployee.Columns[6].HeaderText = "وقت انتهاء العمل";
                dgvEmployee.Columns[6].Width = 120;

                dgvEmployee.Columns[7].HeaderText = "وقت الانصراف";
                dgvEmployee.Columns[7].Width = 120;


                dgvEmployee.Columns[8].HeaderText = "مسجل الدخول";
                dgvEmployee.Columns[8].Width = 130;


                dgvEmployee.Columns[9].HeaderText = "مسجل الخروج";
                dgvEmployee.Columns[9].Width = 130;

                dgvEmployee.Columns[0].ReadOnly = true; dgvEmployee.Columns[1].ReadOnly = true; dgvEmployee.Columns[2].ReadOnly = true; dgvEmployee.Columns[3].ReadOnly = true;
                dgvEmployee.Columns[4].ReadOnly = true; dgvEmployee.Columns[5].ReadOnly = true; dgvEmployee.Columns[6].ReadOnly = true;
            }

        }




        private void rbIAllTime_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbStaffPresentNow_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbAbsentStaff_CheckedChanged(object sender, EventArgs e)
        {
             _HandleMode();

        }

        private void rbDismissedStaff_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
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
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 1)
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvEmployee.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolEditLoginAndLogoutData_Click(object sender, EventArgs e)
        {

        }
    }
}
