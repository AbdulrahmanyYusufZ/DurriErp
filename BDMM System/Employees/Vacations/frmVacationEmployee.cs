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
    public partial class frmVacationEmployee : Form
    {
        public frmVacationEmployee()
        {
            InitializeComponent();
        }

        private DataTable _dtAllVacationRecord;

 
   
        private async Task _RefreshVacationEmployeeList()
        {
            _dtAllVacationRecord = clsVacationsRecord.GetAllVacationsRecord();
            dgvVacationsRecord.DataSource = _dtAllVacationRecord;
            dgvVacationsRecord.Text = dgvVacationsRecord.Rows.Count.ToString();
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
 

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshVacationEmployeeListByPage()
        {
            _dtAllVacationRecord = clsVacationsRecord.GetAllVacationsRecordByBage(_PageNumber);
            dgvVacationsRecord.DataSource = _dtAllVacationRecord;
            dgvVacationsRecord.Text = dgvVacationsRecord.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
 

            cbFilterBy.SelectedIndex = 0;

        }

        private void frmVacationEmployee_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshVacationEmployeeListByPage();



            dgvVacationsRecord.Columns[0].HeaderText = "ID";
            dgvVacationsRecord.Columns[0].Width = 90;

            dgvVacationsRecord.Columns[1].HeaderText = "الاسم";
            dgvVacationsRecord.Columns[1].Width = 300;

            dgvVacationsRecord.Columns[2].HeaderText = "تاريخ البداية";
            dgvVacationsRecord.Columns[2].Width = 170;

            dgvVacationsRecord.Columns[3].HeaderText = "تاريخ النهاية";
            dgvVacationsRecord.Columns[3].Width = 170;

            dgvVacationsRecord.Columns[4].HeaderText = "تاريخ العودة الفعلي";
            dgvVacationsRecord.Columns[4].Width = 170;

            dgvVacationsRecord.Columns[5].HeaderText = "عدد الايام";
            dgvVacationsRecord.Columns[5].Width = 140;

            dgvVacationsRecord.Columns[6].HeaderText = "الوظيفة";
            dgvVacationsRecord.Columns[6].Width = 140;

            dgvVacationsRecord.Columns[7].HeaderText = ""; // Start Date
            dgvVacationsRecord.Columns[7].Width = 0;

            dgvVacationsRecord.Columns[8].HeaderText = ""; // VacationsRecordID
            dgvVacationsRecord.Columns[8].Width = 0;

            dgvVacationsRecord.Columns[7].Visible = false;
            dgvVacationsRecord.Columns[8].Visible = false;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvVacationsRecord.Visible = true;
            
            cbPageOrAll.SelectedIndex = 0;
            cbFilterBy.Visible = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
          
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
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


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllVacationRecord.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "EmployeeID")
            {
                _dtAllVacationRecord.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllVacationRecord.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
        }

         

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.IsTextBoxNumberOnly(e);
        }


        short _PageNumber = 1;
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshVacationEmployeeListByPage();

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 15)
            {
                _PageNumber++;

                _RefreshVacationEmployeeListByPage();
            }
        }



        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }


        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshVacationEmployeeListByPage();
            }
            else
            {
                Task Task1 = _RefreshVacationEmployeeList();
                _Disable_EnablePage(false);
           

            }
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
                return;
            short EmployeeID = clsEmployee.GetEmployeeIDByName((string)dgvVacationsRecord.CurrentRow.Cells[1].Value);

            // clsEmployee.IsEmployeeExists(EmployeeID)
            if (clsEmployee.IsEmployeeExistsByName((string)dgvVacationsRecord.CurrentRow.Cells[1].Value))
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo(EmployeeID);
                frm.ShowDialog();
            }
        }

        private void btnAddVacationRecord_Click(object sender, EventArgs e)
        {

            frmAddEditVacationsaForEmployees frm = new frmAddEditVacationsaForEmployees();
            frm.ShowDialog();

            cbPageOrAll_SelectedIndexChanged(null, null);

        }

        private void ToolReturnFromVacation_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
               return;

            DateTime dt = clsFormat.ConvertStringToDate2(dgvVacationsRecord.CurrentRow.Cells[7].Value.ToString());

            if (dt >  DateTime.Now) 
            {
                MessageBox.Show("تاريخ بداية الإجازة لم يحن بعد ، هنا يتم الغاء الإجازة لأنها لم تبدأ بعد.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            StringBuilder Name = new StringBuilder();
            Name.Append(Convert.ToString(dgvVacationsRecord.CurrentRow.Cells[1].Value));

   
            if (MessageBox.Show($"  هل انت متاكد ان الموظف {Name} عاد من الاجازة ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                clsVacationsRecord vacationsRecord = clsVacationsRecord.Find(Convert.ToInt16(dgvVacationsRecord.CurrentRow.Cells[8].Value));

                if (vacationsRecord != null)
                {
                    vacationsRecord.ActualReturnDate = DateTime.Now;
                    if (vacationsRecord.Save())
                    {
                        MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbPageOrAll_SelectedIndexChanged(null, null);

                    }
                    else
                        MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
              
        }

        private void ToolEditVacation_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
                return;

            frmAddEditVacationsaForEmployees frm = new frmAddEditVacationsaForEmployees((int)dgvVacationsRecord.CurrentRow.Cells[8].Value);
            frm.ShowDialog();

            cbPageOrAll_SelectedIndexChanged(null, null);
        }

        private void dgvVacationsRecord_DoubleClick(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
                return;
            
            short EmployeeID = clsEmployee.GetEmployeeIDByName((string)dgvVacationsRecord.CurrentRow.Cells[1].Value);

            // clsEmployee.IsEmployeeExists(EmployeeID)
            if (clsEmployee.IsEmployeeExistsByName((string)dgvVacationsRecord.CurrentRow.Cells[1].Value))
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo(EmployeeID);
                frm.ShowDialog();
            }
        }

        private void ToolCancleVacation_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
                return;
            if (MessageBox.Show($"هل أنت متأكد من رغبتك في إلغاء الإجازة؟ سيتم حذفها بشكل نهائي من السجلات.", "", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                if (clsVacationsRecord.CancleVacation((int)dgvVacationsRecord.CurrentRow.Cells[8].Value))
                {

                    MessageBox.Show("تم إلغاء الإجازة بنجاح. وقد تم حذفها من السجلات", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cbPageOrAll_SelectedIndexChanged(null, null);

                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}