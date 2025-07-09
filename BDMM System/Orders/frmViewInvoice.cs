using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmViewInvoice : Form
    {
        public frmViewInvoice(int OrderID)
        {
            InitializeComponent();
            _OrderID = OrderID;
        }

        int _OrderID = -1;



        public frmViewInvoice(int SaleID, byte TotalPrice)
        {
            InitializeComponent();
            _SaleID = SaleID;

        }

        int _SaleID = -1;

        clsOrder _Order;
        clsSale _Sale;

        private async Task _LoadOrder()
        {
            _Order = clsOrder.Find(_OrderID);

            if (_Order == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DataTable _dtPurchaseInvoice = clsOrder.GetAllPurchaseInvoiceByOrderID(_OrderID);
            if (_dtPurchaseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lbTax.Visible = false;
            lbAmountTax.Visible = false;
            lbDiscountAmount.Visible = false;
            lbDiscount.Visible = false;


            lbTitleName.Text = _Order.SupplierName;
            foreach (DataRow row in _dtPurchaseInvoice.Rows)
            {
                int rowIndex = dgvProductList.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvProductList, args);
            }

            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(_Order.TotalPriceAll);
            lbPriceTransaction.Text = clsFormat.FormatNumberWithCommas(clsOrder.GetTransportationPriceForOrder(_OrderID));

            if (_Order.ReceivingStatus == false)
            {
                lbDate.Text = $"{_Order.ExpectedDeliveryDate.Day} - {_Order.ExpectedDeliveryDate.Month} - {_Order.ExpectedDeliveryDate.Year}";
            }
            else
            {
                lbDate.Text = $"{_Order.ActualReceiptDate.Value.Day} - {_Order.ActualReceiptDate.Value.Month} - {_Order.ActualReceiptDate.Value.Year}";
            }
        }


        private async Task _LoadSaleInvoice()
        {

            _Sale = clsSale.Find(_SaleID);

            if (_Sale == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            lbTitleName.Text = _Sale.ClientName == "" ? "بيع نقدي" : _Sale.ClientName;

            DateTime DateOfLastModification = DateTime.Now;
            nupNumberInvoiceSales.Maximum =  clsSale.GetTheNumberOfInvoiceModifications(_SaleID, ref DateOfLastModification);
            nupNumberInvoiceSales.Value = nupNumberInvoiceSales.Maximum;

            if (nupNumberInvoiceSales.Maximum > 1)
            {
                label4.Visible = true;
                lbDateoflastModification.Text =  $"{DateOfLastModification.Day} - {DateOfLastModification.Month} - {DateOfLastModification.Year}";
                lbDateoflastModification.Visible = true;

            }
             
            
        }

        private void frmViewInvoice_Load(object sender, EventArgs e)
        {
            if (_OrderID != -1)
            {
                Task task1 = _LoadOrder();
            }
            else
            {
                Task task1 = _LoadSaleInvoice();
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        public decimal CalculateColumnSum(DataGridView dgv, int columnIndex)
        {
            decimal sum = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[columnIndex].Value != null && row.Cells[columnIndex].Value != DBNull.Value)
                {
                    if (decimal.TryParse(row.Cells[columnIndex].Value.ToString(), out decimal value))
                    {
                        sum += value;
                    }
                }
            }

            return sum;
        }
        private void FormatTotalPrice()
        {
            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList, 4)).ToString();


        }
        private void dgvProductList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];


                if (decimal.TryParse(currentRow.Cells[3].Value?.ToString(), out decimal value3) &&
                    decimal.TryParse(currentRow.Cells[2].Value?.ToString(), out decimal value2))
                {

                    currentRow.Cells[4].Value = clsFormat.FormatNumberWithCommas((value3 * value2)).ToString();
                }
                else
                {
                    currentRow.Cells[4].Value = "0";
                }
                // FormatTotalPrice();
                return;
            }

            if (e.ColumnIndex == 4 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];


                if (decimal.TryParse(currentRow.Cells[4].Value?.ToString(), out decimal value4) &&
                    decimal.TryParse(currentRow.Cells[2].Value?.ToString(), out decimal value2))
                {

                    currentRow.Cells[3].Value = clsFormat.FormatNumberWithCommas((value4 / value2)).ToString();
                }
                else
                {
                    currentRow.Cells[3].Value = "0";
                }
                //    FormatTotalPrice();
                return;
            }

            if (e.ColumnIndex == 2 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];


                if (decimal.TryParse(currentRow.Cells[2].Value?.ToString(), out decimal value2) &&
                    decimal.TryParse(currentRow.Cells[3].Value?.ToString(), out decimal value3))
                {
                    currentRow.Cells[4].Value = clsFormat.FormatNumberWithCommas((value2 * value3)).ToString();
                }
                else
                {
                    currentRow.Cells[4].Value = "0";
                }
                //    FormatTotalPrice();


                return;
            }
        }
       

        // Print

        ReportDataSource rs = new ReportDataSource();

        public class Class_Invoice
        {
            public string Product { get; set; }
            public string Unit { get; set; }
            public string Amount { get; set; }
            public string UnitPrice { get; set; }
            public string TotalPrice { get; set; }
        }
        public class Class_AnotherData
        {
            public byte[] LogoImagePath { get; set; }
            public byte[] LogoTextPath { get; set; }

            public string lbDate { get; set; }
            public string lbSaleID { get; set; }
            public string lbClientName { get; set; }
            public string lbTransferPrice { get; set; }
            public string lbDiscount { get; set; }
            public string lbTax { get; set; }
            public string lbTotalPrice { get; set; }
        } 

        async Task   _ViewReportInvoiceSales()
        {
            ReportDataSource rs1 = new ReportDataSource();

            List<Class_Invoice> LE = dgvProductList.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Select(row => new Class_Invoice
                {
                    Product = row.Cells[0].Value?.ToString() ?? string.Empty,
                    Unit = row.Cells[1].Value?.ToString() ?? string.Empty,
                    Amount = row.Cells[2].Value?.ToString() ?? string.Empty,
                    UnitPrice = row.Cells[3].Value?.ToString() ?? string.Empty,
                    TotalPrice = row.Cells[4].Value?.ToString() ?? string.Empty,
                })
                .ToList();

            rs1.Name = "DataSet1";
            rs1.Value = LE;

            ReportDataSource rs2 = new ReportDataSource();
            //clsMainSettings.GetValueInSetingByName


            byte[] LogoImagePathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoImagePath"));
            byte[] LogoTextPathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoTextPath"));

            Class_AnotherData anotherData = new Class_AnotherData
            {
                LogoImagePath = LogoImagePathBytes,
                LogoTextPath = LogoTextPathBytes,
                lbDate = lbDate.Text,
                lbSaleID = _SaleID.ToString(),
                lbClientName = _Sale.ClientName == "" ? "بيع نقدي" : _Sale.ClientName,
                lbTransferPrice = lbPriceTransaction.Text,
                lbDiscount = lbDiscountAmount.Text,
                lbTax = lbAmountTax.Text,
                lbTotalPrice = lbTotalPrice.Text

            };

            rs2.Name = "DataSet2";
            rs2.Value = new List<Class_AnotherData> { anotherData };


            string reportPath = clsMainSettings.GetValueInSetingByName("ReportViewInvoiceSales");

            if (!File.Exists(reportPath))
            {
                MessageBox.Show("Report file not found: " + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmReportAsLength RE = new frmReportAsLength(reportPath);


            RE.reportViewer1.LocalReport.DataSources.Clear();
            RE.reportViewer1.LocalReport.DataSources.Add(rs1);
            RE.reportViewer1.LocalReport.DataSources.Add(rs2);

            RE.reportViewer1.RefreshReport();
            RE.ShowDialog();
        }


        async Task _ViewReportInvoiceOrder()
        {
            ReportDataSource rs1 = new ReportDataSource();
            
            List<Class_Invoice> LE = dgvProductList.Rows
                .Cast<DataGridViewRow>()
                .Where(row => !row.IsNewRow)
                .Select(row => new Class_Invoice
                {
                    Product = row.Cells[0].Value?.ToString() ?? string.Empty,
                    Unit = row.Cells[1].Value?.ToString() ?? string.Empty,
                    Amount = row.Cells[2].Value?.ToString() ?? string.Empty,
                    UnitPrice = row.Cells[3].Value?.ToString() ?? string.Empty,
                    TotalPrice = row.Cells[4].Value?.ToString() ?? string.Empty,
                })
                .ToList();

            rs1.Name = "DataSet1";
            rs1.Value = LE;

            ReportDataSource rs2 = new ReportDataSource();
            //clsMainSettings.GetValueInSetingByName


            byte[] LogoImagePathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoImagePath"));
            byte[] LogoTextPathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoTextPath"));

            Class_AnotherData anotherData = new Class_AnotherData
            {
                LogoImagePath = LogoImagePathBytes,
                LogoTextPath = LogoTextPathBytes,
                lbDate = lbDate.Text,
                lbSaleID = _OrderID.ToString(),
                lbClientName = _Order.SupplierName ,
                lbTransferPrice = lbPriceTransaction.Text,
                lbTax = lbAmountTax.Text,
                lbTotalPrice = lbTotalPrice.Text

            };

            rs2.Name = "DataSet2";
            rs2.Value = new List<Class_AnotherData> { anotherData };


            string reportPath = clsMainSettings.GetValueInSetingByName("ReportViewInvoiceOrder");

            if (!File.Exists(reportPath))
            {
                MessageBox.Show("Report file not found: " + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmReportAsLength RE = new frmReportAsLength(reportPath);


            RE.reportViewer1.LocalReport.DataSources.Clear();
            RE.reportViewer1.LocalReport.DataSources.Add(rs1);
            RE.reportViewer1.LocalReport.DataSources.Add(rs2);

            RE.reportViewer1.RefreshReport();
            RE.ShowDialog();
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (_SaleID != -1)
            {
              Task task1 =  _ViewReportInvoiceSales();
            }
            else
            {
                Task task1 = _ViewReportInvoiceOrder();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        { 
            if (_OrderID  != -1)
            {
                float margin = 40;
                Font f = new Font("Arial", 15, FontStyle.Bold);
                string strNo = "#No : " + _Order.OrderID.ToString();
                string strDate = "Date : " + clsFormat.FormatDateToNumber(DateTime.Now);
                string strName = "Supplier : " + _Order.SupplierName;

                // Measure text sizes
                SizeF FontSizeNo = e.Graphics.MeasureString(strNo, f);
                SizeF FontSizeData = e.Graphics.MeasureString(strDate, f);
                SizeF FontSizeName = e.Graphics.MeasureString(strName, f);

                // Draw logo
                e.Graphics.DrawImage(Properties.Resources.MyLogo_TranperantBackGround, 28, 5, 200, 200);

                // Draw invoice number
                e.Graphics.DrawString(strNo, f, Brushes.Red, 220, 15);

                // Draw date
                e.Graphics.DrawString(strDate, f, Brushes.Black, 220, 75);

                // Draw name
                e.Graphics.DrawString(strName, f, Brushes.Navy, 220, 120);

                // Calculate table starting point
                float PreHeLight = margin + FontSizeNo.Height + FontSizeData.Height + FontSizeName.Height + 70;

                // Adjusted table rectangle (add extra width for better spacing)
                e.Graphics.DrawRectangle(Pens.Black, margin, PreHeLight, (e.PageBounds.Width - margin * 2) + 30, (e.PageBounds.Height - margin * 2) - PreHeLight);

                // Table header settings
                float ColHeight = 40;
                float Col1Width = 0;
                float Col2Width = 190 + Col1Width; // Adjusted column width
                float Col3Width = 140 + Col2Width; // Adjusted column width
                float Col4Width = 140 + Col3Width; // Adjusted column width
                float Col5Width = 150 + Col4Width; // Adjusted column width

                // Draw table header line
                e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + ColHeight);

                // Draw headers
                e.Graphics.DrawString("المنتــج", f, Brushes.Black, e.PageBounds.Width - Col1Width - margin * 2 - 45, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col2Width, PreHeLight, e.PageBounds.Width - Col2Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("وحدة القياس", f, Brushes.Black, e.PageBounds.Width - Col2Width - margin * 2 - 50, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col3Width, PreHeLight, e.PageBounds.Width - Col3Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("الكمية", f, Brushes.Black, e.PageBounds.Width - Col3Width - margin * 2, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col4Width, PreHeLight, e.PageBounds.Width - Col4Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("سعر الوحدة", f, Brushes.Black, e.PageBounds.Width - Col4Width - margin * 2 - 30, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col5Width, PreHeLight, e.PageBounds.Width - Col5Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("السعر الاجمالي", f, Brushes.Black, e.PageBounds.Width - Col5Width - margin * 2 - 50, PreHeLight + 14);

                float RowsHeight = 40; // Reduced from 65 to 40

                Font fRows = new Font("Arial", 13, FontStyle.Bold);
                StringFormat rtlFormat = new StringFormat
                {
                    Alignment = StringAlignment.Far, // Align text to the right
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.DirectionRightToLeft // Render Arabic text correctly
                };

                for (short i = 0; i < dgvProductList.Rows.Count; i++)
                {
                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[0].Value.ToString(), fRows, Brushes.Blue,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col1Width - 90, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[1].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col2Width - 45, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[2].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col3Width - 50, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[3].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[4].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 100, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

                    e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

                    RowsHeight += 40; // Reduced from 65 to 40
                }


                e.Graphics.DrawString("الاجمالي", fRows, Brushes.Red,
                    new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                e.Graphics.DrawString(lbTotalPrice.Text, fRows, Brushes.Blue,
                    new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 105, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

                string strTransport = "Transportation : " + clsFormat.FormatNumberWithCommas(_Order.TransportationExpensesPrice ?? 0);
                // Draw Transport
                e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1040);
            }
            else
            {
                float margin = 40;
                Font f = new Font("Arial", 18, FontStyle.Bold);
                string strNo = "#No : " + _Sale.SaleID.ToString();
                string strDate = "Date : " + clsFormat.FormatDateToNumber(DateTime.Now);

                string strName = _Sale.ClientName == ""
                  ? "Client : " + "بيع نقدي"
                  : "Client : " + _Sale.ClientName;

                // Measure text sizes
                SizeF FontSizeNo = e.Graphics.MeasureString(strNo, f);
                SizeF FontSizeData = e.Graphics.MeasureString(strDate, f);
                SizeF FontSizeName = e.Graphics.MeasureString(strName, f);

                // Draw logo
                e.Graphics.DrawImage(Properties.Resources.MyLogo_TranperantBackGround, 28, 5, 200, 200);

                // Draw invoice number
                e.Graphics.DrawString(strNo, f, Brushes.Red, 220, 15);

                // Draw date
                e.Graphics.DrawString(strDate, f, Brushes.Black, 220, 60);

                // Draw name
                e.Graphics.DrawString(strName, f, Brushes.Navy, 220, 105);

                // Calculate table starting point
                float PreHeLight = margin + FontSizeNo.Height + FontSizeData.Height + FontSizeName.Height + 70;

                // Adjusted table rectangle (add extra width for better spacing)
                e.Graphics.DrawRectangle(Pens.Black, margin, PreHeLight, (e.PageBounds.Width - margin * 2) + 30, (e.PageBounds.Height - margin * 2) - PreHeLight);

                // Table header settings
                float ColHeight = 60;
                float Col1Width = 0;
                float Col2Width = 190 + Col1Width; // Adjusted column width
                float Col3Width = 140 + Col2Width; // Adjusted column width
                float Col4Width = 140 + Col3Width; // Adjusted column width
                float Col5Width = 150 + Col4Width; // Adjusted column width

                // Draw table header line
                e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + ColHeight);

                // Draw headers
                e.Graphics.DrawString("المنتــج", f, Brushes.Black, e.PageBounds.Width - Col1Width - margin * 2 - 45, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col2Width, PreHeLight, e.PageBounds.Width - Col2Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("وحدة القياس", f, Brushes.Black, e.PageBounds.Width - Col2Width - margin * 2 - 50, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col3Width, PreHeLight, e.PageBounds.Width - Col3Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("الكمية", f, Brushes.Black, e.PageBounds.Width - Col3Width - margin * 2, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col4Width, PreHeLight, e.PageBounds.Width - Col4Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("سعر الوحدة", f, Brushes.Black, e.PageBounds.Width - Col4Width - margin * 2 - 30, PreHeLight + 14);
                e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col5Width, PreHeLight, e.PageBounds.Width - Col5Width, e.PageBounds.Height - margin - 40);

                e.Graphics.DrawString("السعر الاجمالي", f, Brushes.Black, e.PageBounds.Width - Col5Width - margin * 2 - 50, PreHeLight + 14);

                float RowsHeight = 65;
                Font fRows = new Font("Arial", 16, FontStyle.Bold);
                StringFormat rtlFormat = new StringFormat
                {
                    Alignment = StringAlignment.Far, // Align text to the right
                    LineAlignment = StringAlignment.Center,
                    FormatFlags = StringFormatFlags.DirectionRightToLeft // Render Arabic text correctly
                };

                for (short i = 0; i < dgvProductList.Rows.Count; i++)
                {
                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[0].Value.ToString(), fRows, Brushes.Blue,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col1Width - 90, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[1].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col2Width - 45, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[2].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col3Width - 50, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[3].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                    e.Graphics.DrawString(dgvProductList.Rows[i].Cells[4].Value.ToString(), fRows, Brushes.Navy,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 100, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                    e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

                    RowsHeight += 65;

                }
                e.Graphics.DrawString("الاجمالي", fRows, Brushes.Red,
                        new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                e.Graphics.DrawString(lbTotalPrice.Text, fRows, Brushes.Blue,
                    new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 105, PreHeLight + RowsHeight, 150, 50), rtlFormat);

                e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

                if (_Sale.Discount != 0)
                {
                    string strDiscount = "Discount : " + _Sale.Discount;
                    // Draw Discount
                    e.Graphics.DrawString(strDiscount, f, Brushes.DarkGreen, 220, 150);
                }
                string strTaxes = "Taxes : " + lbAmountTax.Text;
                // Draw Taxes
                e.Graphics.DrawString(strTaxes, f, Brushes.Red, 30, 1022);

                string strTransport = "Transportation : " + _Sale.TransportationExpensesPrice;
                // Draw Transport
                e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1061);

            }
        }


        private void FormatTotalPrice(decimal DiscountAmount = 0)
        {
            decimal Amount = -1;
            Amount = CalculateColumnSum(dgvProductList, 4);

            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(Amount).ToString();
 
        }


        private async  Task _FillInvoice()
        {
            DataTable _dtSaleseInvoice = clsSale.GetAllInvoiceSaleByIDAndNumberInvoiceSales(_SaleID,Convert.ToByte(nupNumberInvoiceSales.Value));
            if (_dtSaleseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            dgvProductList.Rows.Clear();
            foreach (DataRow row in _dtSaleseInvoice.Rows)
            {
                int rowIndex = dgvProductList.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvProductList, args);
            }
            if (nupNumberInvoiceSales.Value == nupNumberInvoiceSales.Maximum)
            {
                dgvProductList.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(219, 178, 55);
                label4.Text = " : تاريخ اخر تعديل";
                lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(_Sale.TotalPrice);
                lbAmountTax.Text = clsFormat.FormatNumberWithCommas(_Sale.Tax);
                lbPriceTransaction.Text = clsFormat.FormatNumberWithCommas(_Sale.TransportationExpensesPrice ?? 0);
                lbDiscountAmount.Text = clsFormat.FormatNumberWithCommas(_Sale.Discount);
                lbDate.Text = $"{_Sale.SaleDate.Day} - {_Sale.SaleDate.Month} - {_Sale.SaleDate.Year}";

                lbAmountTax.Visible = true;
                lbPriceTransaction.Visible = true;
                lbDiscountAmount.Visible = true;
                lbDiscount.Visible = true;
                label2.Visible = true;
                lbTax.Visible = true;

            }
            else
            {
                dgvProductList.ColumnHeadersDefaultCellStyle.BackColor = Color.IndianRed;
                label4.Text = " : تاريخ الالغاء";
                lbAmountTax.Visible = false;
                lbPriceTransaction.Visible = false;
                lbDiscountAmount.Visible = false;
                lbDiscount.Visible = false;
                label2.Visible = false;
                lbTax.Visible = false;
                FormatTotalPrice();
            }
        }

        private void nupNumberInvoiceSales_ValueChanged(object sender, EventArgs e)
        {
            Task TASK = _FillInvoice();
            if (nupNumberInvoiceSales.Value == nupNumberInvoiceSales.Maximum)
                label4.Text = " : تاريخ اخر تعديل";
            else
                label4.Text = " : تاريخ الالغاء";
        }

        private void dgvProductList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
