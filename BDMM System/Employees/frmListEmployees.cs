using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmListEmployees : Form
    {
        public frmListEmployees()
        {
            InitializeComponent();
        }

        private DataTable _dtAllEmployees;

        private async Task _RefreshEmployeeListByPage()
        {
            _dtAllEmployees = clsEmployee.GetAllEmployeeByPage(_PageNumber);
            dgvEmployee.DataSource = _dtAllEmployees;

            txtPageNumber.Text = _PageNumber.ToString();

            
            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }


        private async Task _RefreshEmployeeList()
        {
            _dtAllEmployees = clsEmployee.GetAllEmployee();
            dgvEmployee.DataSource = _dtAllEmployees;


          

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvEmployee.Rows.Count.ToString();
        }

        private void frmListEmployees_Load(object sender, EventArgs e)
        {

            Task Task1 = _RefreshEmployeeListByPage();


            if (dgvEmployee.Rows.Count > 0)
            {
                dgvEmployee.Columns[0].HeaderText = "ID";
                dgvEmployee.Columns[0].Width = 80;

                dgvEmployee.Columns[1].HeaderText = "الاسم";
                dgvEmployee.Columns[1].Width = 300;

                dgvEmployee.Columns[2].HeaderText = "الوظيفة";
                dgvEmployee.Columns[2].Width = 190;

                dgvEmployee.Columns[3].HeaderText = "الراتب";
                dgvEmployee.Columns[3].Width = 160;

                dgvEmployee.Columns[4].HeaderText = "رقم التليفون";
                dgvEmployee.Columns[4].Width = 200;

                dgvEmployee.Columns[5].HeaderText = "القسم";
                dgvEmployee.Columns[5].Width = 190;
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.SelectedIndex = 0;

            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            btnPrevious.Visible = true;
            txtPageNumber.Visible = true;
            btnNext.Visible = true;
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


                case "رقم التليفون":
                    FilterColumn.Clear();
                    FilterColumn.Append("PhoneNumber");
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
            if (cbFilterBy.Text == "ID" || cbFilterBy.Text == "رقم التليفون")
                clsValidatoin.TextBoxNumberOnly(e);
        }
  
        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count <= 0)
                return;

   

            if (clsEmployee.IsEmployeeExistsByName((string)dgvEmployee.CurrentRow.Cells[1].Value))
            {
                frmAddEditEmoloyee frm = new frmAddEditEmoloyee((Int16)dgvEmployee.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
               
                //refresh
                frmListEmployees_Load(null, null);
            }
        }

        private void ToolcmAddEmployee_Click(object sender, EventArgs e)
        {
            frmAddEditEmoloyee frm = new frmAddEditEmoloyee();
            frm.ShowDialog();
            //refresh
            frmListEmployees_Load(null, null);
        }

        private void ToolcmDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count <= 0)
                return;

            if ((short)dgvEmployee.CurrentRow.Cells[0].Value == 1)
            {
                MessageBox.Show("نظراً لأن حساب المسؤول يتحكم في جميع جوانب النظام، فإن إجراء أي تعديل عليه قد يؤدي إلى عواقب وخيمة، لذلك تم تقييد الوصول إليه.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }




            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الموظف [" + dgvEmployee.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الموظف [" + dgvEmployee.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsEmployee.DeleteEmployee((Int16)dgvEmployee.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف الموظف بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task Task1 = _RefreshEmployeeList();
                    }
                    else
                        MessageBox.Show("لم يتم حذف الشخص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvEmployee_DoubleClick(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;

            frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvEmployee.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (clsEmployee.IsEmployeeExsist((Int16)dgvEmployee.CurrentRow.Cells[0].Value))
                  {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvEmployee.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }

      

        short _PageNumber = 1;

        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 15)
            {
                _PageNumber++;

                _RefreshEmployeeListByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshEmployeeListByPage();

            }
        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshEmployeeListByPage();
            }
            else
            {
                Task Task1 = _RefreshEmployeeList();
                _Disable_EnablePage(false);


            }
        }
        private PrintDocument printDocument1 = new PrintDocument();


        private void btnPrint_Click(object sender, EventArgs e)
        {
            printDocument1.PrintPage += new PrintPageEventHandler(printDocument1_PrintPage);
            printDocument1.Print();
        }
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            // Calculate the starting point for the DataGridView
            int startX = 10;
            int startY = 10;

            // Calculate the width and height of each cell
            int cellWidth = 100;
            int cellHeight = 20;

            // Iterate through the DataGridView rows and columns
            for (int i = 0; i < dgvEmployee.Rows.Count; i++)
            {
                for (int j = 0; j < dgvEmployee.Columns.Count; j++)
                {
                    // Draw the cell border
                    e.Graphics.DrawRectangle(Pens.Black, startX, startY, cellWidth, cellHeight);

                    // Draw the cell content
                    e.Graphics.DrawString(dgvEmployee.Rows[i].Cells[j].Value.ToString(),
                                          new Font("Arial", 10),
                                          Brushes.Black,
                                          startX + 5,
                                          startY + 5);

                    // Move to the next cell
                    startX += cellWidth;
                }

                // Move to the next row
                startX = 10;
                startY += cellHeight;
            }

            // Set the HasMorePages property to false to indicate the end of printing
            e.HasMorePages = false;
        }

        private void ToolEmployeeListDeleted_Click(object sender, EventArgs e)
        {
            frmrecoveryEmployee frm = new frmrecoveryEmployee();
            frm.ShowDialog();
             cbPageOrAll_SelectedIndexChanged(null,null);
        }

        private void ToolSalaryDisbursementDate_Click(object sender, EventArgs e)
        {
            if (dgvEmployee.Rows.Count == 0)
                return;

            frmSalaryHistoryForEmployee frm = new frmSalaryHistoryForEmployee((Int16)dgvEmployee.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
    }
}