using BDMM_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BDMM_Buisness.clsSale;

namespace BDMM_System
{
    public partial class frmShowListCompletedChecks : Form
    {
        public frmShowListCompletedChecks(enMode mode)
        {
            InitializeComponent();
            _Mode = mode;

            switch (_Mode)
            {
                case enMode.Outgoing:
                    cbOutGoingOrIncoming.SelectedIndex = 0;
                    break;
                case enMode.Incoming:
                    cbOutGoingOrIncoming.SelectedIndex = 1;
                    break;
                default:
                    break;
            }
        }

        private DataTable _dtAllSupplier;


        public enum enMode { Outgoing = 1, Incoming = 2 }
        public enMode _Mode;


        private async Task _RefreshOutgoingCheckByPage()
        {
            _dtAllSupplier = clsCheck.GetAllCompletedChecksForSupplierByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshOutgoingCheck()
        {
            _dtAllSupplier = clsCheck.GetAllCompletedChecksForSupplier();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;
        }

        private async Task _RefreshIncomingCheckByPage()
        {
            _dtAllSupplier = clsCheck.GetAllCompletedChecksFromClientByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshIncomingCheck()
        {
            _dtAllSupplier = clsCheck.GetAllCompletedChecksFromClient();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }


        private void FillFilterAccordingToMode(enMode Mode)
        {
            if (Mode == enMode.Incoming)
            {
                cbFilterBy.Items[4] = "العميل";
                dgvActivedChecks.Columns[6].HeaderText = "من العميل";
            }
            else
            {
                cbFilterBy.Items[4] = "المورد";
                dgvActivedChecks.Columns[6].HeaderText = "لأمر المورد";
            }
        }
        private async Task _ReseateDefualtValue()
        {
            FillFilterAccordingToMode(_Mode);
            switch (_Mode)
            {
                case enMode.Outgoing:
                    ToolShowClientInfo.Visible = false;
                    toolIncomingCheckInformation.Visible = false;

                   
                    toolCheckInformation.Visible = true;
                    ToolShowSupplierInfo.Visible = true;

                    break;
                case enMode.Incoming:

                    ToolShowClientInfo.Visible = true;
                    toolIncomingCheckInformation.Visible = true;

                    toolCheckInformation.Visible = false;
                    ToolShowSupplierInfo.Visible = false;

                    break;
                default:
                    break;
            }
        }

        private void frmShowListCompletedChecks_Load(object sender, EventArgs e)
        {
            cbOutGoingOrIncoming.SelectedIndex = 0;

            Task task = _ReseateDefualtValue();

            if (_Mode == enMode.Outgoing)
            {
                Task Task1 = _RefreshOutgoingCheckByPage();

                if (dgvActivedChecks.Rows.Count > 0)
                {
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 80;

                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 160;

                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 180;

                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ اصداره";
                    dgvActivedChecks.Columns[3].Width = 195;

                    dgvActivedChecks.Columns[4].HeaderText = "تاريخ الصرف";
                    dgvActivedChecks.Columns[4].Width = 195;

                    dgvActivedChecks.Columns[5].HeaderText = "البنك";
                    dgvActivedChecks.Columns[5].Width = 185;

                    dgvActivedChecks.Columns[6].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[6].Width = 190;

                    dgvActivedChecks.Columns[7].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[7].Width = 180;
                }
            }
            else
            {
                Task Task1 = _RefreshIncomingCheckByPage();

                if (dgvActivedChecks.Rows.Count > 0)
                {
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 80;

                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 160;

                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 180;

                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ استلامه";
                    dgvActivedChecks.Columns[3].Width = 195;

                    dgvActivedChecks.Columns[4].HeaderText = "تاريخ الصرف";
                    dgvActivedChecks.Columns[4].Width = 195;

                    dgvActivedChecks.Columns[5].HeaderText = "البنك";
                    dgvActivedChecks.Columns[5].Width = 185;

                    dgvActivedChecks.Columns[6].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[6].Width = 190;

                    dgvActivedChecks.Columns[7].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[7].Width = 180;
                }
            }
            cbPageOrAll.SelectedIndex = 0;

        }



        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {

                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("CheckID");
                    break;

                case "رقم الشيك":
                    FilterColumn.Clear();
                    FilterColumn.Append("CheckNumber");
                    break;

                case "المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("EmployeeName");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSupplier.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "CheckID")
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void cbOutGoingOrIncoming_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOutGoingOrIncoming.SelectedIndex == 0)
            {
                _Mode = enMode.Incoming;
                if (cbPageOrAll.SelectedIndex == 0)
                {

                    _Disable_EnablePage(true);

                    _PageNumber = 1;
                    Task task1 = _RefreshIncomingCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshIncomingCheck();
                }
            }
            else
            {
                _Mode = enMode.Outgoing;
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshOutgoingCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshOutgoingCheck();

                }
            }
            Task task = _ReseateDefualtValue();
            FillFilterAccordingToMode(_Mode);
        }

        private void ToolShowSupplierInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvActivedChecks.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();

        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvActivedChecks.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();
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
            if (cbOutGoingOrIncoming.SelectedIndex == 0)
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshIncomingCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshIncomingCheck();

                }
            }
            else
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshOutgoingCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshOutgoingCheck();

                }
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {

                _PageNumber--;
                if (cbOutGoingOrIncoming.SelectedIndex == 0)
                {
                    Task task1 = _RefreshIncomingCheckByPage();
                }
                else
                {
                    Task task1 = _RefreshOutgoingCheckByPage();
                }

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count == 15)
            {
                _PageNumber++;
                if (cbOutGoingOrIncoming.SelectedIndex == 0)
                {
                    Task task1 = _RefreshIncomingCheckByPage();
                }
                else
                {
                    Task task1 = _RefreshOutgoingCheckByPage();
                }
            }
        }

        private void toolCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog();
        }

        private void toolIncomingCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog();
        }
    }
}
