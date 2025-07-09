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
    public partial class frmListOfCurrentTransportationsExpenses : Form
    {
        public frmListOfCurrentTransportationsExpenses(enMode mode)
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


        private async Task _RefreshGetAllPreviousTransportationsForOrderByPage()
        {
            _dtAllSupplier = clsCar.GetAllPreviousTransportationsForOrderByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;
        }

        private async Task _RefreshGetAllPreviousTransportationsForOrder()
        {
            _dtAllSupplier = clsCar.GetAllPreviousTransportationsForOrder();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;
        }



        private async Task _RefreshGetAllPreviousTransportationsForSalesByPage()
        {
            _dtAllSupplier = clsCar.GetAllPreviousTransportationsForSalesByPage(_PageNumber);
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private async Task _RefreshGetAllPreviousTransportationsForSales()
        {
            _dtAllSupplier = clsCar.GetAllPreviousTransportationsForSales();
            dgvActivedChecks.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvActivedChecks.Rows.Count.ToString();
            cbFilterBy.SelectedIndex = 0;

        }

        private void FillFilterAccordingToMode(enMode Mode)
        {
            if (Mode == enMode.Incoming)
            {
                cbFilterBy.Items[2] = "العميل";
                dgvActivedChecks.Columns[3].HeaderText = "العميل";
            }
            else
            {
                cbFilterBy.Items[2] = "المورد";
                dgvActivedChecks.Columns[3].HeaderText = "المورد";
            }

        }
        private async Task _ReseateDefualtValue()
        {
            FillFilterAccordingToMode(_Mode);
            switch (_Mode)
            {
                case enMode.Outgoing:

                    toolSalesInformation.Visible = false;
                    ToolShowClientInfo.Visible = false;

                    toolOrderInformation.Visible = true;
                    ToolShowSupplierInfo.Visible = true;

                    break;
                case enMode.Incoming:

                    toolSalesInformation.Visible = true;
                    ToolShowClientInfo.Visible = true;

                    toolOrderInformation.Visible = false;
                    ToolShowSupplierInfo.Visible = false;

                    break;
                default:
                    break;
            }
        }

        private void frmListOfCurrentTransportationsExpenses_Load(object sender, EventArgs e)
        {
            cbOutGoingOrIncoming.SelectedIndex = 0;

            Task task = _ReseateDefualtValue();
            if (_Mode == enMode.Outgoing)
            {
                Task task1 = _RefreshGetAllPreviousTransportationsForOrderByPage();

                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 110;

                    dgvActivedChecks.Columns[1].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[1].Width = 200;

                    dgvActivedChecks.Columns[2].HeaderText = "التاريخ";
                    dgvActivedChecks.Columns[2].Width = 200;

                    dgvActivedChecks.Columns[3].HeaderText = "المورد";
                    dgvActivedChecks.Columns[3].Width = 195;

                    dgvActivedChecks.Columns[4].HeaderText = "السيارة";
                    dgvActivedChecks.Columns[4].Width = 220;

                    dgvActivedChecks.Columns[5].HeaderText = "السائق";
                    dgvActivedChecks.Columns[5].Width = 200;

                    dgvActivedChecks.Columns[6].HeaderText = "ID العملية";
                    dgvActivedChecks.Columns[6].Width = 110;
                
            }
            else
            {
                Task Task1 = _RefreshGetAllPreviousTransportationsForSales();
               
                    dgvActivedChecks.Columns[0].HeaderText = "ID";
                    dgvActivedChecks.Columns[0].Width = 110;

                    dgvActivedChecks.Columns[1].HeaderText = "المبلغ";
                    dgvActivedChecks.Columns[1].Width = 200;

                    dgvActivedChecks.Columns[2].HeaderText = "التاريخ";
                    dgvActivedChecks.Columns[2].Width = 200;

                    dgvActivedChecks.Columns[3].HeaderText = "العميل";
                    dgvActivedChecks.Columns[3].Width = 195;

                    dgvActivedChecks.Columns[4].HeaderText = "السيارة";
                    dgvActivedChecks.Columns[4].Width = 220;

                    dgvActivedChecks.Columns[5].HeaderText = "السائق";
                    dgvActivedChecks.Columns[5].Width = 200;

                    dgvActivedChecks.Columns[6].HeaderText = "ID العملية";
                    dgvActivedChecks.Columns[6].Width = 110;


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
                    FilterColumn.Append("TransportationExpensesID");
                    break;

                case "السائق":
                    FilterColumn.Clear();
                    FilterColumn.Append("Driver");
                    break;

                case "المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("PersonName");
                    break;


                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("PersonName");
                    break;


                case "السيارة":
                    FilterColumn.Clear();
                    FilterColumn.Append("Brand");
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

            if (FilterColumn.ToString() == "TransportationExpensesID")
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
                    Task task1 = _RefreshGetAllPreviousTransportationsForSalesByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshGetAllPreviousTransportationsForSales();
                }
            }
            else
            {
                _Mode = enMode.Outgoing;
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshGetAllPreviousTransportationsForOrderByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshGetAllPreviousTransportationsForOrder();

                }
            }
            Task task = _ReseateDefualtValue();
            FillFilterAccordingToMode(_Mode);
        }

        private void ToolShowDriverInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count == 0)
                return;


            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvActivedChecks.CurrentRow.Cells[5].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolShowSupplierInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvActivedChecks.CurrentRow.Cells[3].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;


            if (!string.IsNullOrEmpty(dgvActivedChecks.CurrentRow.Cells[3].Value.ToString()))
            {
                frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvActivedChecks.CurrentRow.Cells[3].Value.ToString()));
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

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOutGoingOrIncoming.SelectedIndex == 0)
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshGetAllPreviousTransportationsForSalesByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshGetAllPreviousTransportationsForSales();

                }
            }
            else
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshGetAllPreviousTransportationsForOrderByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshGetAllPreviousTransportationsForOrder();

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
                    Task task1 = _RefreshGetAllPreviousTransportationsForSalesByPage();
                }
                else
                {
                    Task task1 = _RefreshGetAllPreviousTransportationsForOrderByPage();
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
                    Task task1 = _RefreshGetAllPreviousTransportationsForSalesByPage();
                }
                else
                {
                    Task task1 = _RefreshGetAllPreviousTransportationsForOrderByPage();
                }
            }
        }

        private void toolOrderInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvActivedChecks.CurrentRow.Cells[6].Value);
            frm.ShowDialog();
        }

        private void toolSalesInformation_Click(object sender, EventArgs e)
        {
            if (dgvActivedChecks.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvActivedChecks.CurrentRow.Cells[6].Value, 0);
            frm.ShowDialog();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
                clsValidatoin.TextBoxNumberOnly(e);
        }
    }
}
