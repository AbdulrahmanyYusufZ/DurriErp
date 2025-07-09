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
using System.Windows.Controls;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmShowListActivedChecks : Form
    {
        public frmShowListActivedChecks(enMode mode)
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
            _dtAllSupplier = clsCheck.GetAllActiveChecksForSupplierByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshOutgoingCheck()
        {
            _dtAllSupplier = clsCheck.GetAllActiveChecksForSupplier();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }



        private async Task _RefreshIncomingCheckByPage()
        {
            _dtAllSupplier = clsCheck.GetAllActiveChecksFromClientByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshIncomingCheck()
        {
            _dtAllSupplier = clsCheck.GetAllActiveChecksFromClient();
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
                    ToolReceiveAcheck.Visible = false;
                    ToolExcutePaymentCheckIncoming.Visible = false;
                    ToolcmEditCheckIncoming.Visible = false;
                    ToolDeleteCheckIncoming.Visible = false;
                    ToolShowClientInfo.Visible = false;
                    toolIncomingCheckInformation.Visible = false;

                    toolAddNewCheck.Visible = true;
                    toolCheckInformation.Visible = true;
                    ToolExcutePaymentCheck.Visible = true;
                    ToolcmEditCheck.Visible = true;
                    ToolDeleteCheck.Visible = true;
                    ToolShowSupplierInfo.Visible = true;

                    break;
                case enMode.Incoming:
                    ToolReceiveAcheck.Visible = true;
                    ToolExcutePaymentCheckIncoming.Visible = true;
                    ToolcmEditCheckIncoming.Visible = true;
                    ToolDeleteCheckIncoming.Visible = true;
                    ToolShowClientInfo.Visible = true;
                    toolIncomingCheckInformation.Visible = true;


                    toolAddNewCheck.Visible = false;
                    toolCheckInformation.Visible = false;
                    ToolExcutePaymentCheck.Visible = false;
                    ToolcmEditCheck.Visible = false;
                    ToolDeleteCheck.Visible = false;
                    ToolShowSupplierInfo.Visible = false;




                    break;
                default:
                    break;
            }
        }
        private void frmShowListActivedChecks_Load(object sender, EventArgs e)
        {
          //  _SubscribeToEvent();
            cbOutGoingOrIncoming.SelectedIndex = 0;

            Task task = _ReseateDefualtValue();

            if (_Mode == enMode.Outgoing)
            {
                Task Task1 = _RefreshOutgoingCheckByPage();

                
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 80;

                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 160;

                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 190;

                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ اصداره";
                    dgvActivedChecks.Columns[3].Width = 200;

                    dgvActivedChecks.Columns[4].HeaderText = "موعد الصرف";
                    dgvActivedChecks.Columns[4].Width = 200;

                    dgvActivedChecks.Columns[5].HeaderText = "البنك";
                    dgvActivedChecks.Columns[5].Width = 190;

                    dgvActivedChecks.Columns[6].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[6].Width = 200;

                    dgvActivedChecks.Columns[7].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[7].Width = 160;
   

            }
            else
            {
                Task Task1 = _RefreshIncomingCheckByPage();
 
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 80;

                    dgvActivedChecks.Columns[1].HeaderText = "رقم الشيك";
                    dgvActivedChecks.Columns[1].Width = 160;

                    dgvActivedChecks.Columns[2].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[2].Width = 190;

                    dgvActivedChecks.Columns[3].HeaderText = "تاريخ استلامه";
                    dgvActivedChecks.Columns[3].Width = 200;

                    dgvActivedChecks.Columns[4].HeaderText = "موعد الصرف";
                    dgvActivedChecks.Columns[4].Width = 200;

                    dgvActivedChecks.Columns[5].HeaderText = "البنك";
                    dgvActivedChecks.Columns[5].Width = 190;


                    dgvActivedChecks.Columns[6].HeaderText = "من العميل";
                    dgvActivedChecks.Columns[6].Width = 200;

                    dgvActivedChecks.Columns[7].HeaderText = "الموظف";
                    dgvActivedChecks.Columns[7].Width = 160;

            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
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

        private void ToolcmEditCheck_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        private void cbCheckType_SelectedIndexChanged(object sender, EventArgs e)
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

        private void toolCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value,true);
            frm.ShowDialog();
        }

        private void ToolExcutePaymentCheck_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        private void toolAddNewCheck_Click(object sender, EventArgs e)
        {
            frmAddEditCheck frm = new frmAddEditCheck();
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);

        }

        private void ToolShowSupplierInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvActivedChecks.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();
            
        }

        private void dgvActivedChecks_DoubleClick(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;
            if (cbOutGoingOrIncoming.SelectedIndex == 0)
            {
                //
            }
            else
            {
                frmAddEditCheck frm = new frmAddEditCheck((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
                frm.ShowDialog();
            }
        }

        private void ToolDeleteCheck_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheck frm = new frmAddEditCheck( true , (int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        private void ToolReceiveAcheck_Click(object sender, EventArgs e)
        {
            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming();
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);

        }

        private void ToolcmEditCheckIncoming_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        private void ToolExcutePaymentCheckIncoming_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();

            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {

            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvActivedChecks.CurrentRow.Cells[6].Value.ToString()));
            frm.ShowDialog();
        }

        private void toolIncomingCheckInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvActivedChecks.CurrentRow.Cells[0].Value, true);
            frm.ShowDialog();
        }

        private void ToolDeleteCheckIncoming_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming(true, (int)dgvActivedChecks.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged_1(null, null);
        }

        short _PageNumber = 1;
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void cbPageOrAll_SelectedIndexChanged_1(object sender, EventArgs e)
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
        private void _SubscribeToEvent()
        {
            ctrlGetBetweenDate  myUserControl = new ctrlGetBetweenDate ();
            myUserControl.DataBack += MyUserControl_OnButtonClicked; // الاشتراك في الحدث
            this.Controls.Add(myUserControl);
        }
        private void MyUserControl_OnButtonClicked(object sender, DateTime StartDate, DateTime EndDate)
        {
            // الكود الذي تريد تنفيذه عند الضغط على الزر داخل UserControl
            MessageBox.Show(StartDate.ToString(),EndDate.ToString());
        }




    }
}
