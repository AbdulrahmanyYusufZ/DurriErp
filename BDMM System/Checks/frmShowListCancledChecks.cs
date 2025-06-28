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

namespace BDMM_System
{
    public partial class frmShowListCancledChecks : Form
    {
        public frmShowListCancledChecks(enMode mode)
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


        private async Task _RefreshOutgoingCancledCheckByPage()
        {
            _dtAllSupplier = clsCheck.GetAllCancledChecksForSupplierByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshOutgoingCancledCheck()
        {
            _dtAllSupplier = clsCheck.GetAllCancledChecksForSupplier();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }



        private async Task _RefreshIncomingCancledCheckByPage()
        {
            _dtAllSupplier = clsCheck.GetAllCancledChecksFromClientByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshIncomingCancledCheck()
        {
            _dtAllSupplier = clsCheck.GetAllCancledChecksFromClient();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;

        }

        private void FillFilterAccordingToMode(enMode Mode)
        {
            if (Mode == enMode.Incoming)
            {
                cbFilterBy.Items[4] = "العميل";
                dgvActivedChecks.Columns[5].HeaderText = "من العميل";
            }
            else
            {
                cbFilterBy.Items[4] = "المورد";
                dgvActivedChecks.Columns[5].HeaderText = "لأمر المورد";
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

        private void frmShowListCancledChecks_Load(object sender, EventArgs e)
        {
            cbOutGoingOrIncoming.SelectedIndex = 0;

            Task task = _ReseateDefualtValue();

            if (_Mode == enMode.Outgoing)
            {
                Task Task1 = _RefreshOutgoingCancledCheckByPage();

                if (dgvActivedChecks.Rows.Count > 0)
                {
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 90;
               
                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 220;
               
                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 240;
               
                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ اصداره";
                    dgvActivedChecks.Columns[3].Width = 230;
              

                    dgvActivedChecks.Columns[4].HeaderText = "البنك";
                    dgvActivedChecks.Columns[4].Width = 190;


                    dgvActivedChecks.Columns[5].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[5].Width = 220;
               
                    dgvActivedChecks.Columns[6].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[6].Width = 195;
                }
            }
            else
            {
                Task Task1 = _RefreshIncomingCancledCheckByPage();

                if (dgvActivedChecks.Rows.Count > 0)
                {
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 90;

                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 220;

                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 240;

                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ استلامه";
                    dgvActivedChecks.Columns[3].Width = 230;


                    dgvActivedChecks.Columns[4].HeaderText = "البنك";
                    dgvActivedChecks.Columns[4].Width = 190;


                    dgvActivedChecks.Columns[5].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[5].Width = 220;

                    dgvActivedChecks.Columns[6].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[6].Width = 195;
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
                    FilterColumn.Append("PersonName");
                    break;

                case "البنك":
                    FilterColumn.Clear();
                    FilterColumn.Append("BankName");
                    break;


                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("PersonName");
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
                    Task task1 = _RefreshIncomingCancledCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshIncomingCancledCheck();
                }
            }
            else
            {
                _Mode = enMode.Outgoing;
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshOutgoingCancledCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshOutgoingCancledCheck();

                }
            }
            Task task = _ReseateDefualtValue();
            FillFilterAccordingToMode(_Mode);
        }

        private void ToolShowSupplierInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvActivedChecks.CurrentRow.Cells[5].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvActivedChecks.CurrentRow.Cells[5].Value.ToString()));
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
                    Task task1 = _RefreshIncomingCancledCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshIncomingCancledCheck();

                }
            }
            else
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshOutgoingCancledCheckByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshOutgoingCancledCheck();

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
                    Task task1 = _RefreshIncomingCancledCheckByPage();
                }
                else
                {
                    Task task1 = _RefreshOutgoingCancledCheckByPage();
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
                    Task task1 = _RefreshIncomingCancledCheckByPage();
                }
                else
                {
                    Task task1 = _RefreshOutgoingCancledCheckByPage();
                }
            }
        }

        private void toolIncomingCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog();
        }

        private void toolCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog();
        }

    
    }
}