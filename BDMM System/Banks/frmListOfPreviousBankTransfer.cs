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
    public partial class frmListOfPreviousBankTransfer : Form
    {
        public frmListOfPreviousBankTransfer()
        {
            InitializeComponent();
        }

        private DataTable _dtAllSupplier;
        private async Task _RefreshPreviousBankTransferFromMeByPage()
        {
            _dtAllSupplier = clsBankAccount.GetAllPreviousBankTransferFromMeByPage(_PageNumber);
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshPreviousBankTransferFromMe()
        {
            _dtAllSupplier = clsBankAccount.GetAllPreviousBankTransferFromMe();
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }


        private async Task _RefreshAllPreviousBankTransferIncomingByPage()
        {
            _dtAllSupplier = clsBankAccount.GetAllPreviousBankTransferIncomingByPage(_PageNumber);
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }


        private async Task _RefreshAllPreviousBankTransferIncoming()
        {
            _dtAllSupplier = clsBankAccount.GetAllPreviousBankTransferIncoming();
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void frmListOfPreviousBankTransfer_Load(object sender, EventArgs e)
        {
            cbOutGoingOrIncoming.SelectedIndex = 0;

            Task Task1 = _RefreshPreviousBankTransferFromMe();

            if (dgvSupplier.Rows.Count > 0)
            {
                dgvSupplier.Columns[0].HeaderText = "ID";
                dgvSupplier.Columns[0].Width = 110;

                dgvSupplier.Columns[1].HeaderText = "المبلغ";
                dgvSupplier.Columns[1].Width = 200;

                dgvSupplier.Columns[2].HeaderText = "التاريخ";
                dgvSupplier.Columns[2].Width = 270;

                dgvSupplier.Columns[3].HeaderText = "رقم الحساب";
                dgvSupplier.Columns[3].Width = 230;
                
                dgvSupplier.Columns[4].HeaderText = "البنك";
                dgvSupplier.Columns[4].Width = 180;

                dgvSupplier.Columns[5].HeaderText = "الجهة";
                dgvSupplier.Columns[5].Width = 180;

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
                    Task task1 = _RefreshPreviousBankTransferFromMeByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshPreviousBankTransferFromMe();

                }
            }
            else
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshAllPreviousBankTransferIncomingByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshAllPreviousBankTransferIncoming();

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
                    Task task1 = _RefreshPreviousBankTransferFromMeByPage();
                }
                else
                {
                    Task task1 = _RefreshAllPreviousBankTransferIncomingByPage();
                }
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count == 15)
            {
                _PageNumber++;
                if (cbOutGoingOrIncoming.SelectedIndex == 0)
                {
                    Task task1 = _RefreshPreviousBankTransferFromMeByPage();
                }
                else
                {
                    Task task1 = _RefreshAllPreviousBankTransferIncomingByPage();
                }
            }
        }

        private void cbOutGoingOrIncoming_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbOutGoingOrIncoming.SelectedIndex == 0)
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshPreviousBankTransferFromMeByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshPreviousBankTransferFromMe();

                }
            }
            else
            {
                if (cbPageOrAll.SelectedIndex == 0)
                {
                    _Disable_EnablePage(true);
                    _PageNumber = 1;
                    Task task1 = _RefreshAllPreviousBankTransferIncomingByPage();
                }
                else
                {
                    _Disable_EnablePage(false);
                    Task Task1 = _RefreshAllPreviousBankTransferIncoming();

                }
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("BankTransferID");
                    break;


                case "الجهة":
                    FilterColumn.Clear();
                    FilterColumn.Append("TheSide");
                    break;


                case "البنك":
                    FilterColumn.Clear();
                    FilterColumn.Append("NameBank");
                    break;

              

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSupplier.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "BankTransferID")
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
        }


    }
}
