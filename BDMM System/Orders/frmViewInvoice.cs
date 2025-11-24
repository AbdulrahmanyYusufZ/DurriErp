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
using System.Windows.Markup;
using DocumentFormat.OpenXml.Office.CoverPageProps; 
using FastReport;
using System.Drawing.Printing; 
namespace BDMM_System
{
    public partial class frmViewInvoice : BaseForm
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
        public enum enSaleOrOrder { Sale = 0 , Order }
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

            if(clsGlobal.CurrentLanguage == clsGlobal.enDefaultLanguage.English)
                lbNameOfTheEntity.Text = "Supplier Name : ";
            else
                lbNameOfTheEntity.Text = " :اسم المورد";
                
            lbTextForLastEditDate.Visible = false; lbDateoflastModification.Visible = false;
            lblInvoiceNumber.Text = _Order.OrderID.ToString(); 
            lbDate.Text = clsFormat.GetArabicDate(_Order.ActualReceiptDate.Value);
            lblCustomer.Text = _Order.SupplierName;
            foreach (DataRow row in _dtPurchaseInvoice.Rows)
            {
                int rowIndex = dgvItems.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvItems, args);
            }

            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(_Order.TotalPriceAll);
            lbPriceTransaction.Text = clsFormat.FormatNumberWithCommas(clsOrder.GetTransportationPriceForOrder(_OrderID));


            // Payment Method



            lbCashAmount.Text = clsFormat.FormatNumberWithCommas(_Order.AmountCash.GetValueOrDefault());
            lbPostPaidAmount.Text = clsFormat.FormatNumberWithCommas(_Order.AmountPostpaid.GetValueOrDefault());
            lbBankTranAmount.Text = clsFormat.FormatNumberWithCommas(_Order.AmountBankTransfer.GetValueOrDefault());
            lbCheckAmount.Text = clsFormat.FormatNumberWithCommas(_Order.AmountCheck.GetValueOrDefault());



            nupNumberInvoiceSales.Visible = false;
           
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

            lblCustomer.Text = _Sale.ClientName == "" ? "بيع نقدي" : _Sale.ClientName;
            lblInvoiceNumber.Text = _Sale.SaleID.ToString();

            if (clsGlobal.CurrentLanguage == clsGlobal.enDefaultLanguage.English)
                lbNameOfTheEntity.Text = "Client Name : ";
            else
                lbNameOfTheEntity.Text = " :اسم العميل";


            lbDate.Text = clsFormat.GetArabicDate(_Sale.SaleDate);
            DateTime DateOfLastModification = DateTime.Now;

            lbDiscountAmount.Text = _Sale.Discount.ToString("N2");
            lbPriceTransaction.Text = _Sale.TransportationExpensesPrice?.ToString("N2") ?? "0.00";
            lbAmountTax.Text = _Sale.Tax.ToString("N2");
            lbTextForLastEditDate.Visible = false; lbDateoflastModification.Visible = false;
            lbTotalPrice.Text = _Sale.TotalPrice.ToString("N2");

            lbCashAmount.Text = clsFormat.FormatNumberWithCommas(_Sale.AmountCash.GetValueOrDefault());
            lbPostPaidAmount.Text = clsFormat.FormatNumberWithCommas(_Sale.AmountPostpaid.GetValueOrDefault());
            lbBankTranAmount.Text = clsFormat.FormatNumberWithCommas(_Sale.AmountBankTransfer.GetValueOrDefault());
            lbCheckAmount.Text = clsFormat.FormatNumberWithCommas(_Sale.AmountCheck.GetValueOrDefault());



            DataTable _dtSalesInvoice = clsSale.GetAllInvoiceSaleByID(_SaleID);
            if (_dtSalesInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            foreach (DataRow row in _dtSalesInvoice.Rows)
            {
                int rowIndex = dgvItems.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvItems, args);
            }


            /*  nupNumberInvoiceSales.Maximum =  clsSale.GetTheNumberOfInvoiceModifications(_SaleID, ref DateOfLastModification);
          nupNumberInvoiceSales.Value = nupNumberInvoiceSales.Maximum;

           if (nupNumberInvoiceSales.Maximum > 1)
           {
               lbTextForLastEditDate.Visible = true;
               lbDateoflastModification.Text =   $"{DateOfLastModification.Day} - {DateOfLastModification.Month} - {DateOfLastModification.Year}";
               lbDateoflastModification.Visible = true;

           }
           */
        }

        private void _SetDefaultValue()
        {
            lblCompanyName.Text = clsGlobal.CompanyName;
            picLogo.Load(clsGlobal.logoImage);

        }
        private void frmViewInvoice_Load(object sender, EventArgs e)
        {
            _SetDefaultValue();

            if (_OrderID != -1)
            {
                Task task1 = _LoadOrder();
            }
            else
            {
                Task task1 = _LoadSaleInvoice();
            } 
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
            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvItems, 4)).ToString();
        }



        // New Version for print
        PrintDocument printDoc = new PrintDocument();
        Bitmap memoryImage;

        private void CapturePanel()
        {
            memoryImage = new Bitmap(panelInvoice.Width, panelInvoice.Height);
            panelInvoice.DrawToBitmap(memoryImage, new Rectangle(0, 0, panelInvoice.Width, panelInvoice.Height));
        }

        private void printDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            e.Graphics.DrawImage(memoryImage, 0, 0);
        }
        public void LoadInvoice(  DataGridView sourceGrid, decimal total)
        {    

            dgvItems.Columns.Clear();
            dgvItems.Rows.Clear();

            foreach (DataGridViewColumn col in sourceGrid.Columns)
            {
                dgvItems.Columns.Add((DataGridViewColumn)col.Clone());
            }

            foreach (DataGridViewRow row in sourceGrid.Rows)
            {
                if (!row.IsNewRow)
                {
                    int index = dgvItems.Rows.Add();
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        dgvItems.Rows[index].Cells[i].Value = row.Cells[i].Value;
                    }
                }
            }

            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Cairo", 11, System.Drawing.FontStyle.Bold);
            dgvItems.DefaultCellStyle.Font = new System.Drawing.Font("Cairo", 10, System.Drawing.FontStyle.Regular);

            dgvItems.RowTemplate.Height = 28;

            lbTotalPrice.Text = total.ToString("N2");

            if (clsValidatoin.IsValidPath(clsGlobal.logoImage) && clsValidatoin.CheckPathExists(clsGlobal.logoImage))
            {
                picLogo.Load(clsGlobal.logoImage);
            }
        }


        private async Task _FillInvoice()
        {
            DataTable _dtSaleseInvoice = clsSale.GetAllInvoiceSaleByIDAndNumberInvoiceSales(_SaleID, Convert.ToByte(nupNumberInvoiceSales.Value));
            if (_dtSaleseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            dgvItems.Rows.Clear();
            foreach (DataRow row in _dtSaleseInvoice.Rows)
            {
                int rowIndex = dgvItems.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvItems, args);
            }
            if (nupNumberInvoiceSales.Value == nupNumberInvoiceSales.Maximum)
            {
                dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(219, 178, 55);
                lbTextForLastEditDate.Text = " : تاريخ اخر تعديل";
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
                dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.IndianRed;
                lbTextForLastEditDate.Text = " : تاريخ الالغاء";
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
                lbTextForLastEditDate.Text = " : تاريخ اخر تعديل";
            else
                lbTextForLastEditDate.Text = " : تاريخ الالغاء";
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            dgvItems.ClearSelection();
            dgvItems.EnableHeadersVisualStyles = false; 
            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(224, 224, 224);
            dgvItems.RowsDefaultCellStyle.BackColor = System.Drawing.Color.White;


            btnPrint.Visible = false;
            CapturePanel();
            printDoc.DefaultPageSettings.PaperSize =
                new PaperSize("A4", 827, 1169);   

            PrintPreviewDialog preview = new PrintPreviewDialog();
            printDoc.PrintPage += printDoc_PrintPage;
            preview.Document = printDoc;
            preview.ShowDialog();


            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(219, 178, 55);
            dgvItems.RowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(246, 230, 176);
            btnPrint.Visible = true;
        }
         
        private void dgvProductList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                var currentRow = dgvItems.Rows[e.RowIndex];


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
                var currentRow = dgvItems.Rows[e.RowIndex];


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
                var currentRow = dgvItems.Rows[e.RowIndex];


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

        //ReportDataSource rs = new ReportDataSource();

        //public class Class_Invoice
        //{
        //    public string Product { get; set; }
        //    public string Unit { get; set; }
        //    public string Amount { get; set; }
        //    public string UnitPrice { get; set; }
        //    public string TotalPrice { get; set; }
        //}
        //public class Class_AnotherData
        //{
        //    public byte[] LogoImagePath { get; set; }
        //    public byte[] LogoTextPath { get; set; }

        //    public string lbDate { get; set; }
        //    public string lbSaleID { get; set; }
        //    public string lbClientName { get; set; }
        //    public string lbTransferPrice { get; set; }
        //    public string lbDiscount { get; set; }
        //    public string lbTax { get; set; }
        //    public string lbTotalPrice { get; set; }
        //} 

        //async Task   _ViewReportInvoiceSales()
        //{
        //    ReportDataSource rs1 = new ReportDataSource();

        //    List<Class_Invoice> LE = dgvItems.Rows
        //        .Cast<DataGridViewRow>()
        //        .Where(row => !row.IsNewRow)
        //        .Select(row => new Class_Invoice
        //        {
        //            Product = row.Cells[0].Value?.ToString() ?? string.Empty,
        //            Unit = row.Cells[1].Value?.ToString() ?? string.Empty,
        //            Amount = row.Cells[2].Value?.ToString() ?? string.Empty,
        //            UnitPrice = row.Cells[3].Value?.ToString() ?? string.Empty,
        //            TotalPrice = row.Cells[4].Value?.ToString() ?? string.Empty,
        //        })
        //        .ToList();

        //    rs1.Name = "DataSet1";
        //    rs1.Value = LE;

        //    ReportDataSource rs2 = new ReportDataSource();
        //    //clsMainSettings.GetValueInSetingByName


        //    byte[] LogoImagePathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoImagePath"));
        //    byte[] LogoTextPathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoTextPath"));

        //    Class_AnotherData anotherData = new Class_AnotherData
        //    {
        //        LogoImagePath = LogoImagePathBytes,
        //        LogoTextPath = LogoTextPathBytes,
        //        lbDate = lbDate.Text,
        //        lbSaleID = _SaleID.ToString(),
        //        lbClientName = _Sale.ClientName == "" ? "بيع نقدي" : _Sale.ClientName,
        //        lbTransferPrice = lbPriceTransaction.Text,
        //        lbDiscount = lbDiscountAmount.Text,
        //        lbTax = lbAmountTax.Text,
        //        lbTotalPrice = lbTotalPrice.Text

        //    };

        //    rs2.Name = "DataSet2";
        //    rs2.Value = new List<Class_AnotherData> { anotherData };


        //    string reportPath = clsMainSettings.GetValueInSetingByName("ReportViewInvoiceSales");

        //    if (!File.Exists(reportPath))
        //    {
        //        MessageBox.Show("Report file not found: " + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    frmReportAsLength RE = new frmReportAsLength(reportPath);


        //    RE.reportViewer1.LocalReport.DataSources.Clear();
        //    RE.reportViewer1.LocalReport.DataSources.Add(rs1);
        //    RE.reportViewer1.LocalReport.DataSources.Add(rs2);

        //    RE.reportViewer1.RefreshReport();
        //    RE.ShowDialog();
        //}


        //async Task _ViewReportInvoiceOrder()
        //{
        //    ReportDataSource rs1 = new ReportDataSource();
            
        //    List<Class_Invoice> LE = dgvItems.Rows
        //        .Cast<DataGridViewRow>()
        //        .Where(row => !row.IsNewRow)
        //        .Select(row => new Class_Invoice
        //        {
        //            Product = row.Cells[0].Value?.ToString() ?? string.Empty,
        //            Unit = row.Cells[1].Value?.ToString() ?? string.Empty,
        //            Amount = row.Cells[2].Value?.ToString() ?? string.Empty,
        //            UnitPrice = row.Cells[3].Value?.ToString() ?? string.Empty,
        //            TotalPrice = row.Cells[4].Value?.ToString() ?? string.Empty,
        //        })
        //        .ToList();

        //    rs1.Name = "DataSet1";
        //    rs1.Value = LE;

        //    ReportDataSource rs2 = new ReportDataSource();
        //    //clsMainSettings.GetValueInSetingByName


        //    byte[] LogoImagePathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoImagePath"));
        //    byte[] LogoTextPathBytes = clsFormat.ImageToByteArray(clsMainSettings.GetValueInSetingByName("LogoTextPath"));

        //    Class_AnotherData anotherData = new Class_AnotherData
        //    {
        //        LogoImagePath = LogoImagePathBytes,
        //        LogoTextPath = LogoTextPathBytes,
        //        lbDate = lbDate.Text,
        //        lbSaleID = _OrderID.ToString(),
        //        lbClientName = _Order.SupplierName ,
        //        lbTransferPrice = lbPriceTransaction.Text,
        //        lbTax = lbAmountTax.Text,
        //        lbTotalPrice = lbTotalPrice.Text

        //    };

        //    rs2.Name = "DataSet2";
        //    rs2.Value = new List<Class_AnotherData> { anotherData };


        //    string reportPath = clsMainSettings.GetValueInSetingByName("ReportViewInvoiceOrder");

        //    if (!File.Exists(reportPath))
        //    {
        //        MessageBox.Show("Report file not found: " + reportPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        return;
        //    }

        //    frmReportAsLength RE = new frmReportAsLength(reportPath);


        //    RE.reportViewer1.LocalReport.DataSources.Clear();
        //    RE.reportViewer1.LocalReport.DataSources.Add(rs1);
        //    RE.reportViewer1.LocalReport.DataSources.Add(rs2);

        //    RE.reportViewer1.RefreshReport();
        //    RE.ShowDialog();
        //}


        //private void btnPrint_Click(object sender, EventArgs e)
        //{
        //    DataTable dt = (DataTable)dgvItems.DataSource;
        //    // جدول الأصناف

        //    frmPrintA4 f = new frmPrintA4();
        //    f.LoadInvoice(
               
                
        //        "152",
        //        DateTime.Now,
        //        "العميل: أحمد حسن",
        //        dgvItems,
        //        5400m 
        //    );
        //    f.ShowDialog();
        //    return;


        //    //if (_SaleID != -1)
        //    //{
        //    //  Task task1 =  _ViewReportInvoiceSales();
        //    //}
        //    //else
        //    //{
        //    //    Task task1 = _ViewReportInvoiceOrder();
        //    //}
        //}

        //private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        //{ 
        //    if (_OrderID  != -1)
        //    {
        //        float margin = 40;
        //        Font f = new Font("Arial", 15, FontStyle.Bold);
        //        string strNo = "#No : " + _Order.OrderID.ToString();
        //        string strDate = "Date : " + clsFormat.FormatDateToNumber(DateTime.Now);
        //        string strName = "Supplier : " + _Order.SupplierName;

        //        // Measure text sizes
        //        SizeF FontSizeNo = e.Graphics.MeasureString(strNo, f);
        //        SizeF FontSizeData = e.Graphics.MeasureString(strDate, f);
        //        SizeF FontSizeName = e.Graphics.MeasureString(strName, f);

        //        // Draw logo
        //        e.Graphics.DrawImage(Properties.Resources.MyLogo_TranperantBackGround, 28, 5, 200, 200);

        //        // Draw invoice number
        //        e.Graphics.DrawString(strNo, f, Brushes.Red, 220, 15);

        //        // Draw date
        //        e.Graphics.DrawString(strDate, f, Brushes.Black, 220, 75);

        //        // Draw name
        //        e.Graphics.DrawString(strName, f, Brushes.Navy, 220, 120);

        //        // Calculate table starting point
        //        float PreHeLight = margin + FontSizeNo.Height + FontSizeData.Height + FontSizeName.Height + 70;

        //        // Adjusted table rectangle (add extra width for better spacing)
        //        e.Graphics.DrawRectangle(Pens.Black, margin, PreHeLight, (e.PageBounds.Width - margin * 2) + 30, (e.PageBounds.Height - margin * 2) - PreHeLight);

        //        // Table header settings
        //        float ColHeight = 40;
        //        float Col1Width = 0;
        //        float Col2Width = 190 + Col1Width; // Adjusted column width
        //        float Col3Width = 140 + Col2Width; // Adjusted column width
        //        float Col4Width = 140 + Col3Width; // Adjusted column width
        //        float Col5Width = 150 + Col4Width; // Adjusted column width

        //        // Draw table header line
        //        e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + ColHeight);

        //        // Draw headers
        //        e.Graphics.DrawString("المنتــج", f, Brushes.Black, e.PageBounds.Width - Col1Width - margin * 2 - 45, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col2Width, PreHeLight, e.PageBounds.Width - Col2Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("وحدة القياس", f, Brushes.Black, e.PageBounds.Width - Col2Width - margin * 2 - 50, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col3Width, PreHeLight, e.PageBounds.Width - Col3Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("الكمية", f, Brushes.Black, e.PageBounds.Width - Col3Width - margin * 2, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col4Width, PreHeLight, e.PageBounds.Width - Col4Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("سعر الوحدة", f, Brushes.Black, e.PageBounds.Width - Col4Width - margin * 2 - 30, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col5Width, PreHeLight, e.PageBounds.Width - Col5Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("السعر الاجمالي", f, Brushes.Black, e.PageBounds.Width - Col5Width - margin * 2 - 50, PreHeLight + 14);

        //        float RowsHeight = 40; // Reduced from 65 to 40

        //        Font fRows = new Font("Arial", 13, FontStyle.Bold);
        //        StringFormat rtlFormat = new StringFormat
        //        {
        //            Alignment = StringAlignment.Far, // Align text to the right
        //            LineAlignment = StringAlignment.Center,
        //            FormatFlags = StringFormatFlags.DirectionRightToLeft // Render Arabic text correctly
        //        };

        //        for (short i = 0; i < dgvItems.Rows.Count; i++)
        //        {
        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[0].Value.ToString(), fRows, Brushes.Blue,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col1Width - 90, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[1].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col2Width - 45, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[2].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col3Width - 50, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[3].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[4].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 100, PreHeLight + RowsHeight, 150, ColHeight), rtlFormat);

        //            e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

        //            RowsHeight += 40; // Reduced from 65 to 40
        //        }


        //        e.Graphics.DrawString("الاجمالي", fRows, Brushes.Red,
        //            new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //        e.Graphics.DrawString(lbTotalPrice.Text, fRows, Brushes.Blue,
        //            new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 105, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //        e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

        //        string strTransport = "Transportation : " + clsFormat.FormatNumberWithCommas(_Order.TransportationExpensesPrice ?? 0);
        //        // Draw Transport
        //        e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1040);
        //    }
        //    else
        //    {
        //        float margin = 40;
        //        Font f = new Font("Arial", 18, FontStyle.Bold);
        //        string strNo = "#No : " + _Sale.SaleID.ToString();
        //        string strDate = "Date : " + clsFormat.FormatDateToNumber(DateTime.Now);

        //        string strName = _Sale.ClientName == ""
        //          ? "Client : " + "بيع نقدي"
        //          : "Client : " + _Sale.ClientName;

        //        // Measure text sizes
        //        SizeF FontSizeNo = e.Graphics.MeasureString(strNo, f);
        //        SizeF FontSizeData = e.Graphics.MeasureString(strDate, f);
        //        SizeF FontSizeName = e.Graphics.MeasureString(strName, f);

        //        // Draw logo
        //        e.Graphics.DrawImage(Properties.Resources.MyLogo_TranperantBackGround, 28, 5, 200, 200);

        //        // Draw invoice number
        //        e.Graphics.DrawString(strNo, f, Brushes.Red, 220, 15);

        //        // Draw date
        //        e.Graphics.DrawString(strDate, f, Brushes.Black, 220, 60);

        //        // Draw name
        //        e.Graphics.DrawString(strName, f, Brushes.Navy, 220, 105);

        //        // Calculate table starting point
        //        float PreHeLight = margin + FontSizeNo.Height + FontSizeData.Height + FontSizeName.Height + 70;

        //        // Adjusted table rectangle (add extra width for better spacing)
        //        e.Graphics.DrawRectangle(Pens.Black, margin, PreHeLight, (e.PageBounds.Width - margin * 2) + 30, (e.PageBounds.Height - margin * 2) - PreHeLight);

        //        // Table header settings
        //        float ColHeight = 60;
        //        float Col1Width = 0;
        //        float Col2Width = 190 + Col1Width; // Adjusted column width
        //        float Col3Width = 140 + Col2Width; // Adjusted column width
        //        float Col4Width = 140 + Col3Width; // Adjusted column width
        //        float Col5Width = 150 + Col4Width; // Adjusted column width

        //        // Draw table header line
        //        e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + ColHeight);

        //        // Draw headers
        //        e.Graphics.DrawString("المنتــج", f, Brushes.Black, e.PageBounds.Width - Col1Width - margin * 2 - 45, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col2Width, PreHeLight, e.PageBounds.Width - Col2Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("وحدة القياس", f, Brushes.Black, e.PageBounds.Width - Col2Width - margin * 2 - 50, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col3Width, PreHeLight, e.PageBounds.Width - Col3Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("الكمية", f, Brushes.Black, e.PageBounds.Width - Col3Width - margin * 2, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col4Width, PreHeLight, e.PageBounds.Width - Col4Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("سعر الوحدة", f, Brushes.Black, e.PageBounds.Width - Col4Width - margin * 2 - 30, PreHeLight + 14);
        //        e.Graphics.DrawLine(Pens.Black, e.PageBounds.Width - Col5Width, PreHeLight, e.PageBounds.Width - Col5Width, e.PageBounds.Height - margin - 40);

        //        e.Graphics.DrawString("السعر الاجمالي", f, Brushes.Black, e.PageBounds.Width - Col5Width - margin * 2 - 50, PreHeLight + 14);

        //        float RowsHeight = 65;
        //        Font fRows = new Font("Arial", 16, FontStyle.Bold);
        //        StringFormat rtlFormat = new StringFormat
        //        {
        //            Alignment = StringAlignment.Far, // Align text to the right
        //            LineAlignment = StringAlignment.Center,
        //            FormatFlags = StringFormatFlags.DirectionRightToLeft // Render Arabic text correctly
        //        };

        //        for (short i = 0; i < dgvItems.Rows.Count; i++)
        //        {
        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[0].Value.ToString(), fRows, Brushes.Blue,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col1Width - 90, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[1].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col2Width - 45, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[2].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col3Width - 50, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[3].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //            e.Graphics.DrawString(dgvItems.Rows[i].Cells[4].Value.ToString(), fRows, Brushes.Navy,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 100, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //            e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

        //            RowsHeight += 65;

        //        }
        //        e.Graphics.DrawString("الاجمالي", fRows, Brushes.Red,
        //                new RectangleF(e.PageBounds.Width - margin * 2 - Col4Width - 60, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //        e.Graphics.DrawString(lbTotalPrice.Text, fRows, Brushes.Blue,
        //            new RectangleF(e.PageBounds.Width - margin * 2 - Col5Width - 105, PreHeLight + RowsHeight, 150, 50), rtlFormat);

        //        e.Graphics.DrawLine(Pens.Black, margin, PreHeLight + RowsHeight + ColHeight, e.PageBounds.Width - margin + 30, PreHeLight + RowsHeight + ColHeight);

        //        if (_Sale.Discount != 0)
        //        {
        //            string strDiscount = "Discount : " + _Sale.Discount;
        //            // Draw Discount
        //            e.Graphics.DrawString(strDiscount, f, Brushes.DarkGreen, 220, 150);
        //        }
        //        string strTaxes = "Taxes : " + lbAmountTax.Text;
        //        // Draw Taxes
        //        e.Graphics.DrawString(strTaxes, f, Brushes.Red, 30, 1022);

        //        string strTransport = "Transportation : " + _Sale.TransportationExpensesPrice;
        //        // Draw Transport
        //        e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1061);

        //    }
        //}


        //private void FormatTotalPrice(decimal DiscountAmount = 0)
        //{
        //    decimal Amount = -1;
        //    Amount = CalculateColumnSum(dgvItems, 4);

        //    lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(Amount).ToString();
 
        //}


    }
}
