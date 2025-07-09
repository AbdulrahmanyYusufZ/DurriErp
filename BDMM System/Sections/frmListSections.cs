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

using System.Drawing.Printing;
using PdfiumViewer;

namespace BDMM_System
{
    public partial class frmListSections : Form
    {
        public frmListSections()
        {
            InitializeComponent();
        }
         private DataTable _dtAllSection;


        private PdfViewer pdfViewer;
        private PrintDocument printDocument;
        private string pdfFilePath = "path_to_your_pdf.pdf";




        private async Task _RefreshSecionsWithStatistics()
        {
            _dtAllSection = clsSection.GetAllSectionWithStatistics();
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
            txtAmountForAllExpenses.Text = clsFormat.FormatNumberWithCommas( clsSection.GetAmountExpensesForAllDepartments(false));
        }
        private async Task _RefreshSecionsWithStatisticsInThisYear()
        {
            _dtAllSection = clsSection.GetAllSectionWithStatisticsInThisYear();
            dgvSection.DataSource = _dtAllSection;
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
            txtAmountForAllExpenses.Text = clsFormat.FormatNumberWithCommas(clsSection.GetAmountExpensesForAllDepartments(true));
        }

        private void frmListSections_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshSecionsWithStatisticsInThisYear();


            dgvSection.Columns[0].HeaderText = "ID";
            dgvSection.Columns[0].Width = 70;

            dgvSection.Columns[1].HeaderText = "الاسم";
            dgvSection.Columns[1].Width = 160;


                dgvSection.Columns[2].HeaderText = "تكاليف الشراء";
                dgvSection.Columns[2].Width = 160;

                dgvSection.Columns[3].HeaderText = "قيمة المخزون";
                dgvSection.Columns[3].Width = 160;


                dgvSection.Columns[4].HeaderText = "إجمالي النفقات";
                dgvSection.Columns[4].Width = 160;


                dgvSection.Columns[5].HeaderText = "تكلفة الهالك";
                dgvSection.Columns[5].Width = 160;

                dgvSection.Columns[6].HeaderText = "تكاليف المباع";
                dgvSection.Columns[6].Width = 130;

                dgvSection.Columns[7].HeaderText = "إجمالي الإيرادات";
                dgvSection.Columns[7].Width = 160;

            dgvSection.Columns[8].HeaderText = "صافي الربح";
            dgvSection.Columns[8].Width = 160;

            dgvSection.Columns[9].HeaderText = "نسبة الربح";
            dgvSection.Columns[9].Width = 100;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;

        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;
            if (clsSection.IsSectionExistsByName((string)dgvSection.CurrentRow.Cells[1].Value))
            {
                frmAddEditSection addEditSection = new frmAddEditSection((byte)dgvSection.CurrentRow.Cells[0].Value);
                addEditSection.ShowDialog();


                if (chInThisYear.Checked)
                {
                    Task task1 = _RefreshSecionsWithStatisticsInThisYear();
                }
                else
                {
                    Task task1 = _RefreshSecionsWithStatistics();
                }
                cbFilterBy.SelectedIndex = 0;
            }
        }
        private void ToolcmDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count <= 0)
                return;

            if (dgvSection.CurrentRow.Cells[3].Value.ToString() != "" ||
                dgvSection.CurrentRow.Cells[3].Value.ToString() != "0") 
            {
                MessageBox.Show("لن يتم حذف القسم بسبب وجود بضاعة بالقسم", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف القسم [" + dgvSection.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف القسم [" + dgvSection.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsSection.DeleteSection((byte)dgvSection.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف القسم بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (chInThisYear.Checked)
                        {
                            Task task1 = _RefreshSecionsWithStatisticsInThisYear();
                        }
                        else
                        {
                            Task task1 = _RefreshSecionsWithStatistics();
                        }
                        cbFilterBy.SelectedIndex = 0;
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف القسم ,هناك عمليات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolcmAddEmployee_Click(object sender, EventArgs e)
        {
            frmAddEditSection addEditSection = new frmAddEditSection();
            addEditSection.ShowDialog();
            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshSecionsWithStatisticsInThisYear();
            }
            else
            {
                Task task1 = _RefreshSecionsWithStatistics();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":

                    FilterColumn.Clear();
                    FilterColumn.Append("SectionID");
                    break;

                case "القسم":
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
                _dtAllSection.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllSection.Rows.Count.ToString();
                return;
            }


            if (FilterColumn.ToString() == "SectionID")
            {
                _dtAllSection.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSection.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvSection.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void chInThisYear_CheckedChanged(object sender, EventArgs e)
        {
            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshSecionsWithStatisticsInThisYear();
            }
            else
            {
                Task task1 = _RefreshSecionsWithStatistics();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void ToolGetAllSectionSales_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmGetAllSectionSales frm = new frmGetAllSectionSales(Convert.ToByte( dgvSection.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

        private void ToolSectionOrders_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmGetAllSectionOrders frm = new frmGetAllSectionOrders(Convert.ToByte(dgvSection.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
            
        }

        private void ToolListExpensesCustodyBySection_Click(object sender, EventArgs e)
        {
            if (dgvSection.Rows.Count == 0)
                return;

            frmAllExpensesCustodyBySection frm = new frmAllExpensesCustodyBySection(Convert.ToByte(dgvSection.CurrentRow.Cells[0].Value));
            frm.ShowDialog();
        }

    }
}