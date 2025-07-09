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
    public partial class frmVacationsHistory : Form
    {
        public frmVacationsHistory()
        {
            InitializeComponent();
        }
        private DataTable _dtAllVacationRecord;


        private void _FillPositionInComoboBox()
        {
            DataTable dtPosition = clsPosition.GetAllPosition();

            foreach (DataRow row in dtPosition.Rows)
            {
                cbPositionType.Items.Add(row["Name"]);
            }
            if (cbPositionType.Items.Count > 0)
                cbPositionType.SelectedIndex = 0;

            cbPositionType.SelectedIndex = 0;
        }

        private async Task _RefreshVacationEmployeeList()
        {
            _dtAllVacationRecord = clsVacationsRecord.GetAllPreviousVacationsRecordHistory();
            dgvVacationsRecord.DataSource = _dtAllVacationRecord;
            dgvVacationsRecord.Text = dgvVacationsRecord.Rows.Count.ToString();
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
            _FillPositionInComoboBox();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshVacationEmployeeListByPage()
        {
            _dtAllVacationRecord = clsVacationsRecord.GetAllPreviousVacationsRecordHistoryByPage(_PageNumber);
            dgvVacationsRecord.DataSource = _dtAllVacationRecord;
            dgvVacationsRecord.Text = dgvVacationsRecord.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
            _FillPositionInComoboBox();

            cbFilterBy.SelectedIndex = 0;

        }


        private void frmVacationsHistory_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshVacationEmployeeListByPage();


         
                dgvVacationsRecord.Columns[0].HeaderText = "ID";
                dgvVacationsRecord.Columns[0].Width = 70;

                dgvVacationsRecord.Columns[1].HeaderText = "الاسم";
                dgvVacationsRecord.Columns[1].Width = 300;

                dgvVacationsRecord.Columns[2].HeaderText = "تاريخ البداية";
                dgvVacationsRecord.Columns[2].Width = 170;

                dgvVacationsRecord.Columns[3].HeaderText = "تاريخ العودة";
                dgvVacationsRecord.Columns[3].Width = 170;

                dgvVacationsRecord.Columns[4].HeaderText = "تاريخ العودة الفعلي";
                dgvVacationsRecord.Columns[4].Width = 170;

                dgvVacationsRecord.Columns[5].HeaderText = "عدد الايام";
                dgvVacationsRecord.Columns[5].Width = 140;

                dgvVacationsRecord.Columns[6].HeaderText = "الوظيفة";
                dgvVacationsRecord.Columns[6].Width = 140;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            cbPageOrAll.SelectedIndex = 0;
            cbPageOrAll.Visible = true;
            cbFilterBy.Visible = true;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "الوظيفة")
            {
                txtFilterValue.Visible = false;
                cbPositionType.Visible = true;
                return;
            }
            cbPositionType.Visible = false;
            cbPositionType.SelectedIndex = 0;
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = cbFilterBy.Text;
            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn = "EmployeeID";
                    break;

                case "الاسم":
                    FilterColumn = "Name";
                    break;


                default:
                    FilterColumn = "None";
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllVacationRecord.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "EmployeeID")
            {
                _dtAllVacationRecord.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllVacationRecord.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
        }

        private void cbPositionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPositionType.Text == "الكل")
            {
                _dtAllVacationRecord.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
            }
            else
            {
                _dtAllVacationRecord.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Position", cbPositionType.Text.Trim());
                lblRecordsCount.Text = _dtAllVacationRecord.Rows.Count.ToString();
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.IsTextBoxNumberOnly(e);
        }

        short _PageNumber = 1;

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

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 15)
            {
                _PageNumber++;

                _RefreshVacationEmployeeListByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshVacationEmployeeListByPage();

            }
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {

            if (dgvVacationsRecord.Rows.Count == 0)
                return;


            if (clsEmployee.IsEmployeeExsist((Int16)dgvVacationsRecord.CurrentRow.Cells[0].Value))
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvVacationsRecord.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }

        private void dgvVacationsRecord_DoubleClick(object sender, EventArgs e)
        {
            if (dgvVacationsRecord.Rows.Count == 0)
                return;
            if (clsEmployee.IsEmployeeExsist((Int16)dgvVacationsRecord.CurrentRow.Cells[0].Value))
            {
                frmShowEmployeeInfo frm = new frmShowEmployeeInfo((Int16)dgvVacationsRecord.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }
    }
}
