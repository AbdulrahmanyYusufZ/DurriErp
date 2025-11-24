using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Markup;
using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using DocumentFormat.OpenXml.Office.CoverPageProps;
using DocumentFormat.OpenXml.Spreadsheet;
using FastReport;
using System.Drawing.Printing;

 
namespace BDMM_System
{
    public partial class frmPrintA4 : Form
    {
        public frmPrintA4()
        {
            InitializeComponent();
        } 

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
        public void LoadInvoice(string invoiceNumber, DateTime date, string customerName, DataGridView sourceGrid, decimal total)
        {
            lblCompanyName.Text = clsGlobal.CompanyName;
            lblInvoiceNumber.Text = invoiceNumber;
            lblDate.Text = clsFormat.GetArabicDate(date);
            lblCustomer.Text = customerName;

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

        private void frmPrintA4_Load(object sender, EventArgs e)
        {
 

        }
        private void btnPrint_Click(object sender, EventArgs e)
        {
            btnPrint.Visible = false;
            CapturePanel();
    printDoc.DefaultPageSettings.PaperSize =
        new PaperSize("A4", 827, 1169); // A4 بالبيكسل عند 96 DPI

    PrintPreviewDialog preview = new PrintPreviewDialog();
    printDoc.PrintPage += printDoc_PrintPage;
    preview.Document = printDoc;
    preview.ShowDialog();
        }
    }
}