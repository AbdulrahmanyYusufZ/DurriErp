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
using System.Windows.Controls;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmSupplierAccountStatementByDetails : Form
    {
        public frmSupplierAccountStatementByDetails(short SuppierID)
        {
            InitializeComponent();
            this.SuppierID = SuppierID;
        }
        short SuppierID = -1;

        private DataTable _dtAllHistorySales;

        private async Task _RefreshSalesForRetuenGoods()
        {
            _dtAllHistorySales = clsSupplier.GetAllSupplierAccountStatement(SuppierID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private void frmSupplierAccountStatementByDetails_Load(object sender, EventArgs e)
        {
            // Task task1 = _RefreshSalesForRetuenGoods();
            cbFilterBy.SelectedIndex = 3;
            DateTime startOfYear = new DateTime(DateTime.Now.Year, 1, 1);
            _dtAllHistorySales = clsSupplier.GetAllSupplierAccountStatementByDate(SuppierID, startOfYear, DateTime.Now);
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
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty(dgvProducts.CurrentRow.Cells[2].Value.ToString()))
                return;


            int InvoiceID = (int)dgvProducts.CurrentRow.Cells[2].Value;

            frmViewInvoice frm = new frmViewInvoice(InvoiceID);
            frm.ShowDialog();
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
        private void MyUserControl_OnButtonClicked(object sender, DateTime StartDate, DateTime EndDate)
        {
            _dtAllHistorySales = clsSupplier.GetAllSupplierAccountStatementByDate(SuppierID, StartDate, EndDate);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();


        }
         private void toolViewCheck_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            if (string.IsNullOrEmpty(dgvProducts.CurrentRow.Cells[6].Value.ToString()))
                return;
            frmAddEditCheck frm = new frmAddEditCheck((int)dgvProducts.CurrentRow.Cells[6].Value, true);
            frm.ShowDialog();  
        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            ((Form)printPreviewDialog1).WindowState = FormWindowState.Maximized; // Maximize preview window
            printDocument1.DefaultPageSettings.Landscape = true; // Set page orientation to Landscape
            printDocument1.DefaultPageSettings.PaperSize = new PaperSize("A4", 827, 1169); // Set A4 paper size
            printDocument1.DefaultPageSettings.Margins = new Margins(40, 40, 40, 40); // Set margins
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // Basic variables setup
            float margin = 20; // Margin
            float ColHeight = 40; // Header height
            float RowsHeight = 30; // Row height
            float PreHeLight = margin; // Header position
            Font fHeader = new Font("Arial", 12, FontStyle.Bold); // Header font
            Font fRows = new Font("Arial", 10, FontStyle.Regular); // Row font
            Pen pen = new Pen(Color.Black, 1);

            // Column width setup (adjust these values as needed)
            float Col1Width = 140; // Balance column width
            float Col2Width = 150; // Employee column width
            float Col3Width = 140; // Warehouse column width
            float Col4Width = 150; // Amount column width
            float Col5Width = 160; // Description column width
            float Col6Width = 120; // Receipt date column width
            float Col7Width = 120; // Date column width
            float Col8Width = 140; // Type of document column width

            // Column positions calculation
            float Col1Position = margin;
            float Col2Position = Col1Position + Col1Width;
            float Col3Position = Col2Position + Col2Width;
            float Col4Position = Col3Position + Col3Width;
            float Col5Position = Col4Position + Col4Width;
            float Col6Position = Col5Position + Col5Width;
            float Col7Position = Col6Position + Col6Width;
            float Col8Position = Col7Position + Col7Width;

            // Draw table header
            e.Graphics.FillRectangle(Brushes.LightGray, margin, PreHeLight, Col1Width + Col2Width + Col3Width + Col4Width + Col5Width + Col6Width + Col7Width + Col8Width, ColHeight);
            e.Graphics.DrawRectangle(pen, margin, PreHeLight, Col1Width + Col2Width + Col3Width + Col4Width + Col5Width + Col6Width + Col7Width + Col8Width, ColHeight);

            // Reversed header labels
            e.Graphics.DrawString("الرصيد", fHeader, Brushes.Black, Col1Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("االموظف", fHeader, Brushes.Black, Col2Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("المخزن", fHeader, Brushes.Black, Col3Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("المبلغ", fHeader, Brushes.Black, Col4Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("وصف العملية", fHeader, Brushes.Black, Col5Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("تاريخ الاستلام", fHeader, Brushes.Black, Col6Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("التاريخ", fHeader, Brushes.Black, Col7Position + 10, PreHeLight + 10);
            e.Graphics.DrawString("نوع المستند", fHeader, Brushes.Black, Col8Position + 10, PreHeLight + 10);

            // Draw rows and data (reversed)
            for (int i = 0; i < dgvProducts.Rows.Count; i++)
            {
                float currentRowHeight = PreHeLight + ColHeight + (i * RowsHeight);

                // Draw row background color
                if (i % 2 == 0)
                {
                    e.Graphics.FillRectangle(Brushes.WhiteSmoke, margin, currentRowHeight, Col1Width + Col2Width + Col3Width + Col4Width + Col5Width + Col6Width + Col7Width + Col8Width, RowsHeight);
                }
                else
                {
                    e.Graphics.FillRectangle(Brushes.White, margin, currentRowHeight, Col1Width + Col2Width + Col3Width + Col4Width + Col5Width + Col6Width + Col7Width + Col8Width, RowsHeight);
                }

                // Draw row borders
                e.Graphics.DrawRectangle(pen, margin, currentRowHeight, Col1Width + Col2Width + Col3Width + Col4Width + Col5Width + Col6Width + Col7Width + Col8Width, RowsHeight);

                // Print row data in reverse order
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[9].Value?.ToString(), fRows, Brushes.Black, Col1Position + 10, currentRowHeight + 5); // Balance
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[7].Value?.ToString(), fRows, Brushes.Black, Col2Position + 10, currentRowHeight + 5); // Employee
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[6].Value?.ToString(), fRows, Brushes.Black, Col3Position + 10, currentRowHeight + 5); // Warehouse
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[5].Value?.ToString(), fRows, Brushes.Black, Col4Position + 10, currentRowHeight + 5); // Amount
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[3].Value?.ToString(), fRows, Brushes.Black, Col5Position + 10, currentRowHeight + 5); // Description
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[2].Value?.ToString(), fRows, Brushes.Black, Col6Position + 10, currentRowHeight + 5); // Receipt date
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[1].Value?.ToString(), fRows, Brushes.Black, Col7Position + 10, currentRowHeight + 5); // Date
                e.Graphics.DrawString(dgvProducts.Rows[i].Cells[0].Value?.ToString(), fRows, Brushes.Black, Col8Position + 10, currentRowHeight + 5); // Type of document
            }
        }

      
    }
}
