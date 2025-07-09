using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using DocumentFormat.OpenXml.Spreadsheet;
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
    public partial class frmCustomerAccountStatementByDetails : Form
    {
        public frmCustomerAccountStatementByDetails(int ClientID )
        {
            InitializeComponent();
            _ClientID = ClientID;
        }
        int _ClientID = -1;

        private DataTable _dtAllHistorySales;

        private async Task _RefreshSalesForRetuenGoods()
        {

            _dtAllHistorySales = clsClient.SP_GetAllClientAccountStatement(_ClientID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();


        }

        private async Task _RefreshSalesForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsSale.GetAllValuesOfPurchasesPerClientsInThisYear();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmCustomerAccountStatementByDetails_Load(object sender, EventArgs e)
        {
            // Task task1 = _RefreshSalesForRetuenGoods();
            cbFilterBy.SelectedIndex = 3;
            DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
            _dtAllHistorySales = clsClient.GetAllClientAccountStatementByDate(_ClientID, startOfYear, DateTime.Now);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();



            dgvProducts.Columns[0].HeaderText = "نوع المستند";
            dgvProducts.Columns[0].Width = 350;

            dgvProducts.Columns[1].HeaderText = "التاريخ";
            dgvProducts.Columns[1].Width = 175;

            dgvProducts.Columns[2].HeaderText = "SaleID";
            dgvProducts.Columns[2].Width = 0;

            dgvProducts.Columns[3].HeaderText = "الموظف";
            dgvProducts.Columns[3].Width = 200;

            dgvProducts.Columns[4].HeaderText = "المبلغ";
            dgvProducts.Columns[4].Width = 180;

            dgvProducts.Columns[5].HeaderText = "الرصيد";
            dgvProducts.Columns[5].Width = 180;

            dgvProducts.Columns[6].HeaderText = "CheckID";
            dgvProducts.Columns[6].Width = 0;

            dgvProducts.Columns[7].HeaderText = "ID";
            dgvProducts.Columns[7].Width = 0;



            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvProducts.Columns[2].Visible = false;
            dgvProducts.Columns[6].Visible = false;
            dgvProducts.Columns[7].Visible = false;

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilterBy.SelectedIndex == 3)
            {
                txtFilterValue.Visible = false;
                ctrlGetBetweenDate1.Visible = true;
                _SubscribeToEvent();
                return;
            }

            ctrlGetBetweenDate1.Visible = false;
            if (cbFilterBy.Text != "الكل")
                txtFilterValue.Visible = true;

            else
            {
                txtFilterValue.Visible = false;
                Task task1 = _RefreshSalesForRetuenGoods();
            }


            txtFilterValue.Text = "0";
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {

                case "نوع المستند":
                    FilterColumn.Clear();
                    FilterColumn.Append("DefaultValueAsString");
                    break;

                case "الموظف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllHistorySales.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }

           
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
      
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty( dgvProducts.CurrentRow.Cells[2].Value.ToString()))
                return;


            int InvoiceID = (int)dgvProducts.CurrentRow.Cells[2].Value;

            frmViewInvoice frm = new frmViewInvoice(InvoiceID, 0);
            frm.ShowDialog();
        }

        private void ToolClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;
            frmShowClientInfo FRM = new frmShowClientInfo(_ClientID);
            FRM.ShowDialog();
        }

        private void ToolEmployeeInfo_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty(dgvProducts.CurrentRow.Cells[3].Value.ToString()))
                return;

            frmShowEmployeeInfo FRM = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvProducts.CurrentRow.Cells[3].Value.ToString()));
            FRM.ShowDialog();
        }
        private void _SubscribeToEvent()
        {
            ctrlGetBetweenDate1.DataBack += MyUserControl_OnButtonClicked; 

        }
        private  void MyUserControl_OnButtonClicked(object sender, DateTime StartDate, DateTime EndDate)
        {
            _dtAllHistorySales = clsClient.GetAllClientAccountStatementByDate(_ClientID, StartDate,EndDate);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void toolViewCheck_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty(dgvProducts.CurrentRow.Cells[6].Value.ToString()))
                return;

            frmAddEditCheckIncoming frm = new frmAddEditCheckIncoming((int)dgvProducts.CurrentRow.Cells[6].Value, true);
            frm.ShowDialog();
        }

    }
}
