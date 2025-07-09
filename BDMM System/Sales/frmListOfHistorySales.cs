using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmListOfHistorySales : Form
    {
        public frmListOfHistorySales(enMode Mode)
        {
            InitializeComponent();

            _Mode = Mode;
            switch (_Mode)
            {
                case enMode.ReturnGoods:
                    ToolAddInWareHouses.Visible = true;
                    break;

                case enMode.SalesHistory:
                    ToolAddInWareHouses.Visible = false;
                    break;
                case enMode.CanledSales:
                    break;



                default:
                    break;
            }

        }

       public enum enMode { ReturnGoods = 1, SalesHistory , CanledSales };
        enMode _Mode = enMode.SalesHistory;

        private DataTable _dtAllHistorySales;

        private async Task _RefreshSalesForClientsByPage()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForClientsByPage(_PageNumber);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();

        }

        private async Task _RefreshSalesForClients()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForClients();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();

        }

        private async Task _RefreshSalesForBookSaleByPage()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForBookSaleByPage(_PageNumber);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();

        }

        private async Task _RefreshSalesForBookSale()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForBookSale();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();

        }


        private async Task _RefreshSalesForQuickSaleByPage()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForQuickSaleByPage(_PageNumber);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshSalesForQuickSale()
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesForQuickSale();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }



        private async Task _RefreshSalesForRetuenGoodsByPage(byte SaleType)
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesWithForReturnGoodsByPage(_PageNumber, SaleType);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshSalesForRetuenGoods(byte SaleType)
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesWithForReturnGoods(SaleType);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }



        private async Task _RefreshSalesForReturnSalesByPage(byte SaleType)
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesWithForReturnSalesByPage(_PageNumber, SaleType);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshSalesForReturnSales(byte SaleType)
        {
            _dtAllHistorySales = clsSale.GetAllHistorySalesWithForReturnSales(SaleType);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        // Date
        private Dictionary<int, string> _arabicMonthNames;

        private void InitializeArabicMonthNames()
        {
            _arabicMonthNames = new Dictionary<int, string>
        {
            { 1, "يناير" },
            { 2, "فبراير" },
            { 3, "مارس" },
            { 4, "ابريل" },
            { 5, "مايو" },
            { 6, "يونيو" },
            { 7, "يوليو" },
            { 8, "أغسطس" },
            { 9, "سبتمبر" },
            { 10, "أكتوبر" },
            { 11, "نوفمبر" },
            { 12, "ديسمبر" }
        };
        }
        private void UpdateDateTimePickerDisplay(DateTimePicker dateTimePicker1)
        {
            int month = dateTimePicker1.Value.Month;
            string arabicMonthName = _arabicMonthNames[month];


            string formattedDate = $"{dateTimePicker1.Value.Day}   {arabicMonthName}   {dateTimePicker1.Value.Year}";


            dateTimePicker1.CustomFormat = $"{formattedDate}";
        }
        private void DateTimeFordtNextPaymentDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtFromDate);
        }
        private void DateTimeFordtCheckCashingDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtToDate);
        }
        private void _ReseteDefultValue()
        {

            dtFromDate.Value = DateTime.Now;
            dtToDate.Value = DateTime.Now;
            if (_Mode == enMode.ReturnGoods)
            {
                dtFromDate.MaxDate = DateTime.Now;
                dtFromDate.MinDate = DateTime.Now.AddDays(-clsSale.GetDurationOfDaysToReturnGoods());

                dtToDate.MaxDate = DateTime.Now;
                dtToDate.MinDate = DateTime.Now.AddDays(-clsSale.GetDurationOfDaysToReturnGoods());
            }


            cbFilterByForMainProcces.SelectedIndex = 1;
            cbFilterBy.SelectedIndex = 0;

            InitializeArabicMonthNames();

            dtFromDate.Format = DateTimePickerFormat.Custom;
            dtFromDate.CustomFormat = "dd   MMMM   yyyy";

            dtFromDate.ValueChanged += DateTimeFordtNextPaymentDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtFromDate);


            //
            dtToDate.Format = DateTimePickerFormat.Custom;
            dtToDate.CustomFormat = "dd   MMMM   yyyy";

            dtToDate.ValueChanged += DateTimeFordtCheckCashingDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtToDate);

            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            cbFilterByForMainProcces.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;


        }

        private void frmListOfHistorySales_Load(object sender, EventArgs e)
        {
            //    Task t1  = _ReseteDefultValue();

            Thread t2 = new Thread(() =>
            {
                this.Invoke(new Action(() => _ReseteDefultValue()));
            });
            t2.Start();

            if (_Mode == enMode.ReturnGoods)
            {
                Task t1 = _RefreshSalesForRetuenGoodsByPage(1);
            }

            else if (_Mode == enMode.SalesHistory)
            {
                Task task2 = _RefreshSalesForBookSaleByPage();
                ToolReturnTheGoodsInFull.Visible = false;
            }
            else
            {
                Task t1 = _RefreshSalesForReturnSalesByPage(1);
            }
            // if (dgvProducts.Rows.Count > 0)
            {
                dgvProducts.Columns[0].HeaderText = "ID";
                dgvProducts.Columns[0].Width = 80;

                dgvProducts.Columns[1].HeaderText = "اسم العملية";
                dgvProducts.Columns[1].Width = 300;

                dgvProducts.Columns[2].HeaderText = "المبلغ";
                dgvProducts.Columns[2].Width = 170;

                dgvProducts.Columns[3].HeaderText = "التاريخ";
                dgvProducts.Columns[3].Width = 160;

                dgvProducts.Columns[4].HeaderText = "الوقت";
                dgvProducts.Columns[4].Width = 130;

                dgvProducts.Columns[5].HeaderText = "المخزن";
                dgvProducts.Columns[5].Width = 160;

                dgvProducts.Columns[6].HeaderText = "العميل";
                dgvProducts.Columns[6].Width = 160;

                dgvProducts.Columns[7].HeaderText = "الموظف";
                dgvProducts.Columns[7].Width = 140;
            }

            if (_Mode == enMode.CanledSales)
            {
                dgvProducts.Columns[4].HeaderText = "تاريخ الارجاع";
                dgvProducts.Columns[7].HeaderText = "موظف البيع";


                dgvProducts.Columns[8].HeaderText = "موظف الارجاع";
                dgvProducts.Columns[8].Width = 115;
                cbFilterBy.Items[5] = "تاريخ الارجاع";
                cbFilterBy.Items.RemoveAt(4);
                ToolAddInWareHouses.Visible = false;
                ToolReturnTheGoodsInFull.Visible = false;
            }

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.SelectedIndex = 0;
        }

        private void cbFilterByForMainProcces_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbFilterByForMainProcces.SelectedIndex)
            {
                case 0:
                    if (_Mode == enMode.ReturnGoods)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForRetuenGoodsByPage(3);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForRetuenGoods(3);
                        }
                    }
                    else if (_Mode == enMode.SalesHistory)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForQuickSaleByPage();
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForQuickSale();
                        }
                    }
                    else
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForReturnSalesByPage(3);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForReturnSales(3);
                        }

                    }

                    break;

                case 1:
                    if (_Mode == enMode.ReturnGoods)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForRetuenGoodsByPage(2);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForRetuenGoods(2);
                        }
                    }
                    else if (_Mode == enMode.SalesHistory)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForBookSaleByPage();
                        }
                        else
                            _RefreshSalesForBookSale();
                    }
                    else
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForReturnSalesByPage(2);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForReturnSales(2);
                        }

                    }

                    break;

                case 2:
                    if (_Mode == enMode.ReturnGoods)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForRetuenGoodsByPage(1);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForRetuenGoods(1);
                        }
                    }
                    else if (_Mode == enMode.SalesHistory)
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForClientsByPage();
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForClients();
                        }
                    }
                    else
                    {
                        if (cbPageOrAll.SelectedIndex == 0)
                        {
                            Task t1 = _RefreshSalesForReturnSalesByPage(1);
                        }
                        else
                        {
                            Task t1 = _RefreshSalesForReturnSales(1);
                        }

                    }


                    break;

                default:
                    break;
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
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                cbFilterByForMainProcces_SelectedIndexChanged(null, null);
            }
            else
            {
                _Disable_EnablePage(false);
                cbFilterByForMainProcces_SelectedIndexChanged(null, null);

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count >= 15)
            {
                _PageNumber++;

                cbFilterByForMainProcces_SelectedIndexChanged(null, null);
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                cbFilterByForMainProcces_SelectedIndexChanged(null, null);

            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 5)
            {
                lbFromDate.Visible = true;
                lbToDate.Visible = true;
                dtFromDate.Visible = true;
                dtToDate.Visible = true;
                btnApplyDate.Visible = true;
                txtFilterValue.Visible = false;
                cbPageOrAll.SelectedIndex = 1;
            }

            if (cbFilterBy.Text != "الكل" && cbFilterBy.SelectedIndex != 5)
                txtFilterValue.Visible = true;
            else
                txtFilterValue.Visible = false;


            txtFilterValue.Text = "";
            txtFilterValue.Focus();

            if (cbFilterBy.SelectedIndex != 5)
            {
                lbFromDate.Visible = false;
                lbToDate.Visible = false;
                dtFromDate.Visible = false;
                dtToDate.Visible = false;
                btnApplyDate.Visible = false;
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("SaleID");
                    break;

                case "العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientName");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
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

            if (FilterColumn.ToString() == "SaleID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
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

        private void btnApplyDate_Click(object sender, EventArgs e)
        {
            switch (cbFilterByForMainProcces.SelectedIndex)
            {
                case 0:
                    if (_Mode == enMode.ReturnGoods)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDateForReturnGoods(3, dtFromDate.Value, dtToDate.Value);
                    else if (_Mode == enMode.SalesHistory)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDate(3, dtFromDate.Value, dtToDate.Value);
                    else
                        _dtAllHistorySales = clsSale.GetAllHistorySalesWithBetwwenDateForReturnSales(3, dtFromDate.Value, dtToDate.Value);
                    break;

                case 1:
                    if (_Mode == enMode.ReturnGoods)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDateForReturnGoods(2, dtFromDate.Value, dtToDate.Value);
                    else if (_Mode == enMode.SalesHistory)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDate(2, dtFromDate.Value, dtToDate.Value);
                    else
                        _dtAllHistorySales = clsSale.GetAllHistorySalesWithBetwwenDateForReturnSales(2, dtFromDate.Value, dtToDate.Value);
                    break;

                case 2:

                    if (_Mode == enMode.ReturnGoods)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDateForReturnGoods(1, dtFromDate.Value, dtToDate.Value);
                    else if (_Mode == enMode.SalesHistory)
                        _dtAllHistorySales = clsSale.GetAllHistorySalesBetwwenDate(1, dtFromDate.Value, dtToDate.Value);
                    else
                        _dtAllHistorySales = clsSale.GetAllHistorySalesWithBetwwenDateForReturnSales(1, dtFromDate.Value, dtToDate.Value);
                    break;

                default:
                    break;
            }
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvProducts.CurrentRow.Cells[0].Value, 0);
            frm.ShowDialog();
        }

        private void ToolAddInWareHouses_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvProducts.Rows.Count <= 0)
                return;

            frmAddEditSale frm = new frmAddEditSale((int)dgvProducts.CurrentRow.Cells[0].Value);
            frm.Show();
            cbFilterByForMainProcces_SelectedIndexChanged(null, null);
        }

        private void ToolReturnTheGoodsInFull_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvProducts.Rows.Count <= 0)
                return;

            frmAddEditSale frm = new frmAddEditSale((int)dgvProducts.CurrentRow.Cells[0].Value,true);
            frm.ShowDialog();
            cbFilterByForMainProcces_SelectedIndexChanged(null, null);
        }
    }
}
