using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.IO;
 
 
 


namespace BDMM_System
{
    public partial class frmAddEditOrder : Form
    {
        public frmAddEditOrder()
        {
            InitializeComponent();
            Mode = enMode.AddNew; 
        }

        public frmAddEditOrder(int OrderID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _OrderID = OrderID;
        }

        public frmAddEditOrder(int OrderID, bool RecoverAllGoods)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _OrderID = OrderID;
            _RecoverAllGoods = RecoverAllGoods;
        }
        bool _RecoverAllGoods = false;


        int _OrderID = -1;
        short? _CarID = null;

        decimal TotalAmountPaid = 0;
        decimal MyBankBalanceTransfer = 0;
        decimal MyBankBalanceCheck = 0;
        decimal TreasurysBalance = 0;
        private short _SupplierAccountID = -1;


        private short _EstablishmentTransferAccountID = -1;
        private short _EstablishmentCheakAccountID = -1;



        private clsOrder _Order;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;

        clsProduct _Product;
        DataTable _dtTreasury;


        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            frmShowAllProductsName showAllProductsName = new frmShowAllProductsName();
            showAllProductsName.DataBack += DataBackEvent; // Subscribe to the event
            showAllProductsName.ShowDialog();
        }
        private void DataBackEvent(object sender, string ProductName, string MeasuringUnit)
        {
            //StringBuilder ExpritDate = new StringBuilder();

            //ExpritDate.Clear();

            dgvProductList.Rows.Add(ProductName, MeasuringUnit, "", clsProduct.GetLastPurchasePrice(ProductName, MeasuringUnit,cmWareHouse.Text.Trim()), "0",
                (DateTime.Now.Year +  " - " + DateTime.Now.Month + " - " + DateTime.Now.Day),
                clsProduct.GetExpiryDateByProductName(ProductName,true,DateTime.Now));
        }


        private void _FillWareHouseInComboBox()
        {
            DataTable dtClientType = clsWareHouse.GetAllWareHouses();

            foreach (DataRow row in dtClientType.Rows)
            {
                cmWareHouse.Items.Add(row["Name"]);
            }
            if (cmWareHouse.Items.Count > 0)
                cmWareHouse.SelectedIndex = 0;
        }
        private void _FillSupplierInComboBox()
        {
            DataTable dtSupplier = clsSupplier.GetAllSupplierBNameAndIDOnly();

            foreach (DataRow row in dtSupplier.Rows)
            {
                cmSuppliers.Items.Add(row["Name"]);
            }
            if (cmSuppliers.Items.Count > 0)
                cmSuppliers.SelectedIndex = 0;
        }
        private void _FillTreasuryInComboBox()
        {
            _dtTreasury = clsTreasury.GetAllTreasury();
            dgvTreasurys.DataSource = _dtTreasury;


            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmTreasurys.Items.Add(row["Name"]);
            }
            if (cmTreasurys.Items.Count > 0)
                cmTreasurys.SelectedIndex = 0;
        }


        private void HidePaymentTab()
        {
            tcProduct.TabPages.Remove(tabPageCash);
        }
        private async Task _ResetDefaultValue()
        {
            clsFormat.FormStyler.ApplyStandardStyle(this);
            txtName.Text = "";
            _FillSupplierInComboBox();
            _FillWareHouseInComboBox();
            _FillTreasuryInComboBox();
            cmDelivery.SelectedIndex = 0;
            txtNote.Text = "";

            dtExpectedDeliveryDate.MaxDate = DateTime.Now.AddYears(1);
            dtExpectedDeliveryDate.MinDate = DateTime.Now;
            dtExpectedDeliveryDate.Value = DateTime.Now;

            dtNextPaymentDate.MinDate = DateTime.Now;
            dtNextPaymentDate.Value = DateTime.Now;

            dtCheckCashingDate.MinDate = DateTime.Now;
            dtCheckCashingDate.Value = DateTime.Now;

            dtActualReceiptDate.Value = DateTime.Now;
            dtActualReceiptDate.Enabled = false;
            dtActualReceiptDate.Visible = false;
            lbActualReceiptDatePart1.Visible = false;
            lbActualReceiptDatePart2.Visible = false;
            txtReceivingStatus.Text = "عملية توريد جديدة";
            _DisableTabs();
            tabPage1.Enabled = true;
            HidePaymentTab();
            tcProduct.TabPages.Remove(tabPageTest);

            if (Mode == enMode.AddNew)
                _Order = new clsOrder();
                 else
              _Order = clsOrder.Find(_OrderID);




            // new edit 

            cmPaymentMethod.SelectedIndex = 1;
            cmPaymentMethod.Enabled = false;

        }

        private async Task  _LoadData()
        {

            if (_Order == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DataTable _dtPurchaseInvoice = clsOrder.GetAllPurchaseInvoiceByOrderID(_OrderID,false);
            if (_dtPurchaseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            foreach (DataRow row in _dtPurchaseInvoice.Rows)
            {

                int rowIndex = dgvProductList.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString() , "" ,clsFormat.GetDateToTextYYMMDD(row[4].ToString()) , clsFormat.GetDateToTextYYMMDD( row[5].ToString()));
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvProductList, args);
            }

            

            if (_Order.AmountBankTransfer != null)
            {
                _EstablishmentTransferAccountID = (short)_Order.FromBankAccountID;
                _SupplierAccountID = (short)_Order.FromBankAccountID;
            }
            if(_Order.AmountCheck != null)
            _EstablishmentCheakAccountID = (short)_Order.FromBankAccountIDForCheck;


            txtName.Text = _Order.ProcessName;
            txtNote.Text = _Order.Note;
            cmSuppliers.SelectedItem = _Order.SupplierName;
            cmWareHouse.Text = _Order.WareHouse;

            if (_Order.ExpectedDeliveryDate < DateTime.Now)
            {
                dtExpectedDeliveryDate.MinDate = _Order.ExpectedDeliveryDate;
            }

            dtExpectedDeliveryDate.Value = _Order.ExpectedDeliveryDate;
            cmDelivery.SelectedIndex = _Order.Delivery == null ? 2 : _Order.Delivery == true ? 1 : 2;
            if (_Order.ActualReceiptDate != null)
            {
                rbConfirmDelivery.Checked = true;
                dtActualReceiptDate.MinDate = _Order.ActualReceiptDate.Value;
                dtActualReceiptDate.Value = _Order.ActualReceiptDate.Value;
                dtActualReceiptDate.Visible = true;
            }
            else
                rbWaitDelivery.Checked = true;




            if (cmDelivery.SelectedIndex == 1)
            {
                string S1 = "نوع السيارة : " + _Order.CarInfo.Brand + "\n  " + "السائق : " + _Order.CarInfo.EmployeeInfo.PersonInfo.Name;
                txtVehicleData.Text = S1;
                txtTransferValue.Text = _Order.TransportationExpensesPrice.ToString();
             }
       //     cmPaymentMethod.SelectedIndex = _Order.PaymentMethod == "" ? 0 : 1;

            // Payments

            cmSuppliers.Enabled = false;
            gbStatusOfGoods.Enabled = false;


            if (_RecoverAllGoods)
            {
                btnRecoverGoods.Visible = true;

                if (_Order.PaymentMethod == "")
                {
                    tcProduct.SelectedIndex = 1;
                    btnNextForTab2.Visible = false;
                    btnPreviousForTab2.Visible = false;
                }
                else
                {
                    tcProduct.SelectedIndex = 3;

                    btnPreviousForTab5.Visible = false;
                    btnSave2.Visible = false;
                }


                _DisableTabs();

                btnRecoverGoods.Enabled = true;
            }

            // Cancled this because cancle To be determined later .
            //if (_Order.PaymentMethod == "")
            //    return;


            // Cash
            if (_Order.AmountCash != null)
            {
                chCash.Checked = true;
                txtAmountCash.Text = _Order.AmountCash.ToString();
                cmTreasurys.SelectedItem = _Order.TreasuryInfo.Name;
                cmTreasurys.Enabled = false;
                _CalculateRemainingAmount();
            }

            // Postpaid
            if (_Order.AmountPostpaid != null)
            {
                chPsotpaid.Checked = true;
                txtAmountPostpaid.Text = _Order.AmountPostpaid.ToString();
                txtNotepostpaid.Text = _Order.Notepostpaid;


                dtNextPaymentDate.MinDate = _Order.NextPaymentDateForPostPaid.Value;

                dtNextPaymentDate.Value = _Order.NextPaymentDateForPostPaid.Value;
                _CalculateRemainingAmount();
            }

            // Bank
            if (_Order.AmountBankTransfer != null)
            {


                chBanks.Checked = true;
                txtAmountBank.Enabled = true;
                MyBankBalanceTransfer = clsBankAccount.GetBalanceInAccount((short)_Order.FromBankAccountID);
                lbAmountMyEstablishmentAccount.Text = clsFormat.FormatNumberWithCommas(MyBankBalanceTransfer);
                txtFromBankTransfer.Text = clsBankAccount.Find((short)_Order.FromBankAccountID).AccountNumber;
                txtToBank.Text = clsBankAccount.Find((short)_Order.ToBankAccountID).AccountNumber;
                txtNoteBank.Text = _Order.NoteBankTransfer;
                txtAmountBank.Text = _Order.AmountBankTransfer.ToString();
                _CalculateRemainingAmount();
                _SupplierAccountID =(short)_Order.ToBankAccountID;
            }

            // cheak
            //if (_Order.CheckStatus != null )
            if (_Order.AmountCheck != null)
            {
                chCheaks.Checked = true;
                txtAmountCheck.Enabled = true;
                MyBankBalanceCheck = clsBankAccount.GetBalanceInAccount((short)_Order.FromBankAccountIDForCheck);
                txtFromBankCheck.Text = clsBankAccount.Find((short)_Order.FromBankAccountIDForCheck).AccountNumber;
                txtCheckNumber.Text = _Order.CheckNumber;
                lbAmountMyEstablishmentAccount2.Text = clsFormat.FormatNumberWithCommas(clsBankAccount.GetBalanceInAccount((short)_Order.FromBankAccountIDForCheck));
                txtNoteCheak.Text = _Order.NoteCheck;
                txtAmountCheck.Text = _Order.AmountCheck.ToString();
                rbCheckIsDone.Checked = _Order.CheckStatus == true ? true : false;
                _CalculateRemainingAmount();

                if (_Order.CheckCashingDate.Value < DateTime.Now)
                {
                    dtCheckCashingDate.MinDate = _Order.CheckCashingDate.Value;
                }

                dtCheckCashingDate.Value = _Order.CheckCashingDate.Value;
 
            }

           


            if (_Order.ReceivingStatus == true)
                _Order.ReturnTheGoods = true ;
            else
                _Order.ReturnTheGoods = false;
        }

        private void frmAddEditOrder_Load(object sender, EventArgs e)
        {
                        
            Task task1 = _FormatDate();

            Task task2 = _ResetDefaultValue();

            if (Mode == enMode.Update)
            {
                Task task3 = _LoadData();
            }
        }

        // Date
        private Dictionary<int, string> _arabicMonthNames;

        private async Task _FormatDate()
        {
            dgvProductList.Columns[0].ReadOnly = true; dgvProductList.Columns[1].ReadOnly = true;
            InitializeArabicMonthNames();


            dtExpectedDeliveryDate.Format = DateTimePickerFormat.Custom;
            dtExpectedDeliveryDate.CustomFormat = "dd   MMMM   yyyy";

            dtExpectedDeliveryDate.ValueChanged += DateTimePicker1_ValueChanged;
            UpdateDateTimePickerDisplay(dtExpectedDeliveryDate);
            //

            

            dtNextPaymentDate.Format = DateTimePickerFormat.Custom;
            dtNextPaymentDate.CustomFormat = "dd   MMMM   yyyy";

            dtNextPaymentDate.ValueChanged += DateTimeFordtNextPaymentDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtNextPaymentDate);


            //
            
            dtCheckCashingDate.Format = DateTimePickerFormat.Custom;
            dtCheckCashingDate.CustomFormat = "dd   MMMM   yyyy";

            dtCheckCashingDate.ValueChanged += DateTimeFordtCheckCashingDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtCheckCashingDate);





            //
            dtActualReceiptDate.Format = DateTimePickerFormat.Custom;
            dtActualReceiptDate.CustomFormat = "dd   MMMM   yyyy";

            dtActualReceiptDate.ValueChanged += dateTimePicker3_ValueChanged;
            UpdateDateTimePickerDisplay(dtActualReceiptDate);



        }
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
        private void DateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtExpectedDeliveryDate);
        }
       
        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtActualReceiptDate);
        }
        //
        private void DateTimeFordtNextPaymentDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtNextPaymentDate);
        }
        private void DateTimeFordtCheckCashingDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtCheckCashingDate);
        }

        private void dgvProductList_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
        }


        private void FormatTotalPrice()
        {
            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList, 4)).ToString();
            _CalculateRemainingAmount();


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
                FormatTotalPrice();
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
                FormatTotalPrice();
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

                FormatTotalPrice();

                return;
            }

            if (e.ColumnIndex == 5 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];

                string DateAsString = currentRow.Cells[5].Value.ToString();
                if (DateAsString != "")
                {

                    DateTime dt = clsFormat.ConvertStringToDate(DateAsString);

                    currentRow.Cells[6].Value = clsProduct.GetExpiryDateByProductName(currentRow.Cells[0].Value.ToString(), false, dt);


                }
                return;
            }
        }

        private void ToolDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count != 0)
            {
                dgvProductList.Rows.Remove(dgvProductList.CurrentRow);
                FormatTotalPrice();
            }
        }

        private void ToolChangeMeasuringUnit_Click(object sender, EventArgs e)
        {
            if (clsProduct.IsProductNotExistsInWareHouse(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text))
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[0].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
            else
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text);
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }

        }
        private void DataBackEventGetMeasuringUnit(object sender, string MeasuringUnit)
        {
            // Handle the data received

            dgvProductList.CurrentRow.Cells[1].Value = MeasuringUnit;
            dgvProductList.CurrentRow.Cells[3].Value = clsProduct.GetLastPurchasePrice(dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit,cmWareHouse.Text.Trim());
            FormatTotalPrice();
        }
        private void _DisableTabs()
        {
            tabPage1.Enabled = false;
            tabPage2.Enabled = false;
            tabPage3.Enabled = false;
            tabPage3.Enabled = false;
            tabPageCash.Enabled = false;
        }

        private bool _ValaditonBaseInformationForTab1()
        {
            if (cmSuppliers.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء وضع مورد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmWareHouse.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء اختيار مخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }


        private void btnNextForTab1_Click(object sender, EventArgs e)
        {
            if (_ValaditonBaseInformationForTab1())
            {
                tcProduct.SelectedIndex = 1;
                _DisableTabs();
                tabPage2.Enabled = true;
            }
        }

        public bool _ValadationInvoiceAmount()
        {

            if (dgvProductList.Rows.Count == 0)
            {
                MessageBox.Show("الفاتورة فارغة !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (string.IsNullOrEmpty(row.Cells[2].Value?.ToString()) ||
                    string.IsNullOrEmpty(row.Cells[3].Value?.ToString()) ||
                    string.IsNullOrEmpty(row.Cells[4].Value?.ToString()) ||
                    string.IsNullOrEmpty(row.Cells[5].Value?.ToString()) ||
                    string.IsNullOrEmpty(row.Cells[6].Value?.ToString())
                   )
                {
                    MessageBox.Show($"هناك بعض الحقول فارغة عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[0];
                    return false;
                }

                if (!decimal.TryParse(row.Cells[2].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[3].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[4].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط, الخطأ عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[2];
                    return false;
                }

                if (row.Cells[2].Value != null && row.Cells[2].Value != DBNull.Value)
                {
                    if (
                        (decimal.TryParse(row.Cells[3].Value.ToString(), out decimal value3) && value3 <= 0) ||
                        (decimal.TryParse(row.Cells[4].Value.ToString(), out decimal value4) && value4 <= 0) ||
                        (decimal.TryParse(row.Cells[2].Value.ToString(), out decimal value2) && value2 <= 0))
                    {
                        MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} الرجاء تعديله لاستكمال العملية", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                        return false;
                    }
                }

                DateTime dateValue;
                bool isValidDate = DateTime.TryParseExact(
                    row.Cells[5].Value?.ToString(), 
                    "yyyy - M - d",  
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out dateValue
                                 );
                DateTime dateValue2;
                bool isValidDate2 = DateTime.TryParseExact(
                    row.Cells[6].Value?.ToString(),
                    "yyyy - M - d",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None,
                    out dateValue2
                    );
                
                if (!isValidDate || !isValidDate2)
                {
                    MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} الرجاء تعديل التاريخ لاستكمال العملية", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[5];
                    return false;
                }
            }
            return true;
        }

        private void btnNextForTab2_Click(object sender, EventArgs e)
        {
            if (!_ValadationInvoiceAmount())
                return;
          
            tcProduct.SelectedIndex = 2;
            _DisableTabs();
           
            tabPage3.Enabled = true;

        }

        private void btnPreviousForTab2_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 0;
            _DisableTabs();
            tabPage1.Enabled = true;


        }

        private void btnPreviousForTab3_Click(object sender, EventArgs e)
        {
            _DisableTabs();
            tabPage2.Enabled = true;

            tcProduct.SelectedIndex = 1;
        }

        private void btnNextForTab3_Click(object sender, EventArgs e)
        {
            _DisableTabs();
            tcProduct.SelectedIndex = 3;
            tabPage3.Enabled = true;
            btnSave.Enabled = true;
            textBox1.Focus();
        }

        private void btnPreviousForTab4_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 1;
            _DisableTabs();
            tabPage2.Enabled = true;


        }

        private void btnSearchSupplier_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Supplier, frmGetNamePerson.enMode.Supplier);
            getNamePerson.DataBack += DataBackEventGetNameSupplier;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetNameSupplier(object sender, string PersonType, string Name, int PersonID)
        {
            cmSuppliers.SelectedItem = Name;
        }


        public bool _ValadationPayments()
        {
            if (cmPaymentMethod.Text == "")
            {
                MessageBox.Show($"الرجاء اضافة طريقة دفع", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (rbConfirmDelivery.Checked && cmPaymentMethod.SelectedIndex == 0)
            {
                MessageBox.Show($"لقد تم استلام البضاعة, يجب اختيار طريقة دفع", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            return true;
        }


        private string _GetTheEntireInvoice()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (!row.IsNewRow)
                {
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[1].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(clsFormat.RemoveCommas(row.Cells[3].Value?.ToString()) ?? string.Empty).Append("//")
                      .Append(clsFormat.RemoveCommas(row.Cells[4].Value?.ToString()) ?? string.Empty).Append("//")
                      .Append(clsFormat.ConvertToDateAsString(row.Cells[5].Value?.ToString()) ?? string.Empty).Append("//")
                      .Append(clsFormat.ConvertToDateAsString(row.Cells[6].Value?.ToString()) ?? string.Empty).Append("@@");

                }
            }
            return sb.ToString();
        } 
        private bool _IsProductExsitsInWareHouse()
        {
            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (clsProduct.IsProductDeleted(row.Cells[0].Value.ToString(), cmWareHouse.Text))
                {
                    clsProduct.RecoverProductByID(clsProduct.GetProductIDByName(row.Cells[0].Value.ToString(), cmWareHouse.Text));
                }
                else if (clsProduct.IsProductNotExistsInWareHouse(row.Cells[0].Value.ToString(), cmWareHouse.Text))
                {
                    _Product = clsProduct.Find(clsProduct.GetAnyProductIDByProductNameOnly(row.Cells[0].Value.ToString()));

                    if (_Product == null)
                    {
                        MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                    _Product.WareHouse = cmWareHouse.Text;
                    if (!_Product.AddAnExistingProductInSpecifiedWareHouse())
                    {
                        MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                }
            }
            return true;
        }

        private void _CancledPayments()
        {
            
            
                _Order.AmountCash = null;
                _Order.TreasuryID = null;
            
         
            
                _Order.AmountPostpaid = null;
                _Order.Notepostpaid = null;
          

            
                _Order.FromBankAccountID = null;
                _Order.ToBankAccountID = null;
                _Order.AmountBankTransfer = null;
                _Order.NoteBankTransfer = null;
            

                    _Order.CheckStatus = null;
                    _Order.CheckCashingDate = dtCheckCashingDate.Value;
                

     


                _Order.CheckNumber = null;
                _Order.FromBankAccountIDForCheck = null;
                _Order.AmountCheck = null;
                _Order.CheckStatus = false;
                _Order.NoteCheck = null;
            
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValadationPayments())
                return;

            if (!_IsProductExsitsInWareHouse())
                return;


            _Order.CountOfInvoiceRows = (short)dgvProductList.Rows.Count;
            _Order.InvoiceString = _GetTheEntireInvoice();
            _Order.ProcessName = txtName.Text.Trim();
            _Order.SupplierName = cmSuppliers.Text.Trim();
            _Order.TotalPrice = CalculateColumnSum(dgvProductList, 4);

            if (cmDelivery.SelectedIndex == 0)
                _Order.Delivery = null;
            else if (cmDelivery.SelectedIndex == 1)
                _Order.Delivery = true;
            else
                _Order.Delivery = false;


            _Order.ExpectedDeliveryDate = dtExpectedDeliveryDate.Value;

            _Order.ActualReceiptDate = rbConfirmDelivery.Checked ? (DateTime?)dtActualReceiptDate.Value : null;

            _Order.ReceivingStatus = rbConfirmDelivery.Checked ? true : (bool?)null;

            _Order.PaymentMethod = cmPaymentMethod.SelectedIndex == 0 ? null : "شامل";    // cmPaymentMethod.Text.Trim();

            if(_Order.PaymentMethod == null)
            {
                _CancledPayments();
            }

            _Order.Note = txtNote.Text.Trim();

            _Order.WareHouse = cmWareHouse.Text.Trim();

            _Order.Discount = 0;

            if (cmDelivery.SelectedIndex == 1)
            {
                if (_CarID != null)
                    _Order.CarID = _CarID;
            }
            else
                _Order.CarID = null;

            _Order.UserID = clsGlobal.CurrentUser.UserID;

            if (cmDelivery.SelectedIndex == 1)
                _Order.TransportationExpensesPrice = Convert.ToDecimal(txtTransferValue.Text.Trim());
            else
                _Order.TransportationExpensesPrice = null;

            if (_Order.Save())
            { 
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                if (rbConfirmDelivery.Checked)
                {
                    _DisableTabs();

                }
                Mode = enMode.Update;
                btnPrint.Visible = true; 
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void cmDelivery_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmDelivery.SelectedIndex == 0 && rbConfirmDelivery.Checked)
            {
                MessageBox.Show(" اذا غير معلوم النقل فالبضاعة لم تسلم بعد, تم تحويل  الى ان البضاعة لم تأتي بعد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rbWaitDelivery.Checked = true;
                return;
            }

            if (cmDelivery.SelectedIndex == 1)
            {
                lbCar.Visible = true;
                lbTransferValue.Visible = true;
                txtVehicleData.Visible = true;
                txtTransferValue.Visible = true;
                btnGetCar.Visible = true;
            }
            else
            {
                lbCar.Visible = false;
                lbTransferValue.Visible = false;
                txtVehicleData.Visible = false;
                txtTransferValue.Visible = false;
                btnGetCar.Visible = false;
            }
        }
        private void iconButton1_Click(object sender, EventArgs e)
        {
            frmListCars frm = new frmListCars(1);
            frm.DataBack += DataBackEventGetCarData;
            frm.ShowDialog();
        }
        private void DataBackEventGetCarData(object sender, short CarID, string VehicleData)
        {
            _CarID = CarID;
            txtVehicleData.Text = VehicleData;
        }

        private void txtTransferValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }


        private void rbConfirmDelivery_CheckedChanged(object sender, EventArgs e)
        {

            if (dtActualReceiptDate.Value.Day == DateTime.Now.Day)
            {
                dtActualReceiptDate.Value = DateTime.Now;

            }
            dtExpectedDeliveryDate.Value = DateTime.Now;

            if (cmDelivery.SelectedIndex == 0 && rbConfirmDelivery.Checked)
            {
                MessageBox.Show("اذا تم التسليم يجب ان يكون النقل حدد كيف تم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                rbWaitDelivery.Checked = true;
            }
        }

        private void cmPaymentMethod_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmPaymentMethod.SelectedIndex == 0)
            {
                HidePaymentTab();
                btnNextForTab4.Visible = false;
                btnSave.Visible = true;
                tabPageCash.Enabled = false;
                return;
            }
            else
            {
                if (!tabPageCash.Enabled && !tcProduct.TabPages.Contains(tabPageCash))
                {
                    tcProduct.TabPages.Add(tabPageCash); }

         //       tabPageCash.Enabled = true;

                btnNextForTab4.Visible = true;
                btnSave.Visible = false;
                return;
            }

        }

        private bool ValaditionTransportations()
        {
            if (cmDelivery.SelectedIndex == 1 && txtVehicleData.Visible && (txtVehicleData.Text.Trim() == "" || txtTransferValue.Text.Trim() == ""))
            {
                MessageBox.Show("اكمل بيانات النقل من فضلك ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }
        private void btnNextForTab4_Click(object sender, EventArgs e)
        {
            if (cmPaymentMethod.SelectedIndex == 0)
                return;
            else

               if (!ValaditionTransportations())
                return;


            tcProduct.SelectedIndex = 3;
            _DisableTabs();
            tabPageCash.Enabled = true;

        }

        private void btnPreviousForTab5_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 2;
            _DisableTabs(); 
            tabPage3.Enabled = true;

   
        }

        private bool ValaditionPayments()
        {

            if (chCash.Checked)
            {
                if (txtAmountCash.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountCash.Focus();
                    return false;
                }
                if (cmTreasurys.Text == "")
                {
                    MessageBox.Show("الرجاء ادخال خزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;

                }

                if ((Mode == enMode.AddNew && (TreasurysBalance < Convert.ToDecimal(txtAmountCash.Text))) ||
             (Mode == enMode.Update && (_Order.AmountCash == null ? TreasurysBalance < Convert.ToDecimal(txtAmountCash.Text) :
             ((TreasurysBalance + _Order.AmountCash) < Convert.ToDecimal(txtAmountCash.Text)))))
                {
                    MessageBox.Show("! لا يوجد هذا المبلغ في الخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountCash.Focus();
                    return false;
                }

            }

            if (chPsotpaid.Checked)
            {
                if (txtAmountPostpaid.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountPostpaid.Focus();
                    return false;
                }

            }

            if (chBanks.Checked)
            {
                if (txtFromBankTransfer.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال حسابك البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (txtToBank.Text == "")
                {
                    MessageBox.Show(" ! الرجاء ادخال حساب المورد البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (txtAmountBank.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountBank.Focus();
                    return false;
                }

                if ((Mode == enMode.AddNew && (MyBankBalanceTransfer < Convert.ToDecimal(txtAmountBank.Text))) ||
                 (Mode == enMode.Update && (_Order.AmountBankTransfer == null ? MyBankBalanceTransfer < Convert.ToDecimal(txtAmountBank.Text) :
                ((MyBankBalanceTransfer + _Order.AmountBankTransfer) < Convert.ToDecimal(txtAmountBank.Text)))))
                {
                    MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountBank.Focus();
                    return false;
                }

            }

            if (chCheaks.Checked)
            {
                if (txtFromBankCheck.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال حسابك البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (txtCheckNumber.Text.Trim() == "")
                {
                    MessageBox.Show(" ! الرجاء ادخال رقم الشيك", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                if (txtAmountCheck.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountCheck.Focus();
                    return false;
                }

                if (rbCheckIsDone.Checked)
                {
                    if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
                        (Mode == enMode.Update && (_Order.AmountCheck == null ? MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text) : 
               _Order.CheckStatus != null ?
              ((MyBankBalanceCheck + _Order.AmountCheck) < Convert.ToDecimal(txtAmountCheck.Text))
              : (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))
              )))
                    {
                        MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        txtAmountCheck.Focus();
                        return false;
                    }
                }
            }

            if (chBanks.Checked && chCheaks.Checked)
            {
                if (rbCheckIsDone.Checked && txtFromBankTransfer.Text == txtFromBankCheck.Text && ((Convert.ToDecimal(txtAmountCheck.Text) + Convert.ToDecimal(( txtAmountBank.Text.Trim()))) > Convert.ToDecimal((lbAmountMyEstablishmentAccount.Text.Trim()))))
                {
                    MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountCheck.Focus();
                    return false;
                }
            }

            if (TotalAmountPaid > Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text)))
            {
                MessageBox.Show(" ! المبلغ اكثر من المبلغ المطلوب", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (Convert.ToDecimal(clsFormat.RemoveCommas(lbRemainingAmount.Text)) != 0 && (TotalAmountPaid != Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text))))
            {
                MessageBox.Show("اكمل باقي الحساب للاستمرار", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        private void btnSave2_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayments())
                return;

            if (chCash.Checked)
            {
                _Order.AmountCash = Convert.ToDecimal(txtAmountCash.Text.Trim());
                _Order.TreasuryID = Convert.ToInt16(dgvTreasurys.Rows[cmTreasurys.SelectedIndex].Cells[0].Value);
            }
            else
            {
                _Order.AmountCash = null;
                _Order.TreasuryID = null;
            }
            if (chPsotpaid.Checked)
            {
                _Order.AmountPostpaid = Convert.ToDecimal(txtAmountPostpaid.Text.Trim());
                _Order.Notepostpaid = txtNotepostpaid.Text.Trim();
                _Order.NextPaymentDateForPostPaid = dtNextPaymentDate.Value;
            }
            else
            {
                _Order.AmountPostpaid = null;
                _Order.Notepostpaid = null;
            }
            if (chBanks.Checked)
            {
                _Order.FromBankAccountID = _EstablishmentTransferAccountID;
                _Order.ToBankAccountID = _SupplierAccountID;
                
                _Order.AmountBankTransfer = Convert.ToDecimal( txtAmountBank.Text.Trim());
                _Order.NoteBankTransfer = txtNoteBank.Text.Trim();
            }
            else
            {
                _Order.FromBankAccountID = null;
                _Order.ToBankAccountID = null;
                _Order.AmountBankTransfer = null;
                _Order.NoteBankTransfer = null;
            }

            if (chCheaks.Checked)
            {
                _Order.CheckNumber = txtCheckNumber.Text.Trim();   
                _Order.FromBankAccountIDForCheck = _EstablishmentCheakAccountID;
                _Order.AmountCheck =  Convert.ToDecimal(txtAmountCheck.Text.Trim());
                if (rbCheckIsDone.Checked)
                {
                    _Order.CheckStatus = true;
                    _Order.CheckCashingDate = DateTime.Now;
                }
                else
                {
                    _Order.CheckStatus = null;
                    _Order.CheckCashingDate = dtCheckCashingDate.Value;
                }

                _Order.NoteCheck = txtNoteCheak.Text.Trim();
            }
            else
            {
                _Order.CheckNumber = null;
                _Order.FromBankAccountIDForCheck = null;
                _Order.AmountCheck = null;
                _Order.CheckStatus = false;
                _Order.NoteCheck = null;
            }

             btnSave_Click(null,null);

            if (chCash.Checked)
                lbAmountTreasury.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmTreasurys.Text)));

            if (chBanks.Checked)
            {
                lbAmountMyEstablishmentAccount.Text = clsFormat.FormatNumberWithCommas(clsBankAccount.GetBalanceInAccount((short)_Order.FromBankAccountID));
            }


            if (chCheaks.Checked)
            {

               lbAmountMyEstablishmentAccount2.Text = clsFormat.FormatNumberWithCommas(clsBankAccount.GetBalanceInAccount((short)_Order.FromBankAccountIDForCheck));
            }
           
        
        }

        private void cmTreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {
            TreasurysBalance = clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmTreasurys.Text));
            lbAmountTreasury.Text = clsFormat.FormatNumberWithCommas(TreasurysBalance);
            txtAmountCash_TextChanged(null, null);
        }

        private void txtAmountCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }


        private void _CalculateRemainingAmount()
        {
            TotalAmountPaid = 0;

            if (txtAmountCash.Text.Trim() != "")
                TotalAmountPaid = Convert.ToDecimal(txtAmountCash.Text.Trim());

            if (txtAmountPostpaid.Text.Trim() != "")
            TotalAmountPaid += Convert.ToDecimal(txtAmountPostpaid.Text.Trim()); 
            
            
            if (txtAmountBank.Text.Trim() != "")
                TotalAmountPaid += Convert.ToDecimal((txtAmountBank.Text.Trim()));

            if (txtAmountCheck.Text.Trim() != "")
                TotalAmountPaid += Convert.ToDecimal(txtAmountCheck.Text.Trim());


            
            lbErrorMessageIfAmountMoreThanReq.Visible = (TotalAmountPaid > Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text.Trim())));
            lbRemainingAmount.Text = (clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList,4) - TotalAmountPaid));


            if (Convert.ToDecimal(lbRemainingAmount.Text) != 0)
                lbRemainingAmount.ForeColor = Color.Red;
            else
                lbRemainingAmount.ForeColor = Color.Gray;


        }

        private void txtAmountCash_TextChanged(object sender, EventArgs e)
        {
           
            _CalculateRemainingAmount();

            if (txtAmountCash.Text.Trim() == "")
            {
                lbErrorMessageIfAmountCashMoreThanReq.Visible = false;
                return;
             }

            if ((Mode == enMode.AddNew && (TreasurysBalance < Convert.ToDecimal(txtAmountCash.Text))) || 
                (Mode == enMode.Update && (_Order.AmountCash == null ? TreasurysBalance  < Convert.ToDecimal(txtAmountCash.Text) : 
               ((TreasurysBalance +_Order.AmountCash )< Convert.ToDecimal(txtAmountCash.Text)) )))
            {
                lbErrorMessageIfAmountCashMoreThanReq.Visible = true;
                lbErrorMessageIfAmountCashMoreThanReq.Text = "لا يوجد هذا المبلغ في الخزينة !";
            }
            else
                lbErrorMessageIfAmountCashMoreThanReq.Visible = false;
        }

        private void txtAmountPostpaid_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtAmountPostpaid_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();

         
        }

        private void dgvProductList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            FormatTotalPrice();
        }

        private void chCash_CheckedChanged(object sender, EventArgs e)
        {
            if (chCash.Checked)
            {
                gbCash.Enabled = true;
                if (cmTreasurys.Text != "")
                    txtAmountCash.Enabled = true;
            }
            else
            {
                txtAmountCash.Enabled = false;
                gbCash.Enabled = false;
                txtAmountCash.Text = "";
            }
        }

        private void chPsotpaid_CheckedChanged(object sender, EventArgs e)
        {
            if (chPsotpaid.Checked)
            {
                gbPostpaid.Enabled = true;
                lbNextPaymentDate.Visible = true;
                dtNextPaymentDate.Visible = true;

            }
            else
            {
                lbNextPaymentDate.Visible = false;
                dtNextPaymentDate.Visible = false;
                gbPostpaid.Enabled = false;
                txtAmountPostpaid.Text = "";
                txtNotepostpaid.Text = "";
            }
            
        }
        private void chBanks_CheckedChanged(object sender, EventArgs e)
        {
            if (chBanks.Checked)
            {
                gbBanks.Enabled = true;
                lbAmountMyEstablishmentAccount.Visible = true;
                lbAmountBanHardText.Visible = true;
            }
            else
            {
                lbAmountBanHardText.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                gbBanks.Enabled = false;
                txtAmountBank.Enabled = false;
                txtFromBankTransfer.Text = "";
                txtToBank.Text = "";
                txtAmountBank.Text = "";
                txtNoteBank.Text = "";
                lbErrorMessageIfAmountBankMoreThanExsitInAccount.Visible = false;
            }
        }

        private bool ValadirionSameAccountBank()
        {
            if (txtToBank.Text.Trim() != "" && txtFromBankTransfer.Text.Trim() != "")
                txtAmountBank.Enabled = true;
            else
                txtAmountBank.Enabled = false;


            if (txtToBank.Text == txtFromBankTransfer.Text)
                return false;
            else
                return true;
        }
        private void DataBackEventGeSupllierAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBank.Text = AccountNumber;


            _SupplierAccountID = AccountID;
            
            if (txtFromBankTransfer.Text != "" && txtToBank.Text != "")
                txtAmountBank.Enabled = true;

            if (!ValadirionSameAccountBank())
            {
                MessageBox.Show("لا يمكن التحويل الى نفس الحساب , الرجاء وضع حساب اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtToBank.Text = "";

                _SupplierAccountID = -1;
            }
        }

        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtFromBankTransfer.Text = AccountNumber;
            if (Balance != "" || Convert.ToDecimal(Balance) > 0)
            {
               MyBankBalanceTransfer = Convert.ToDecimal(Balance);
                lbAmountMyEstablishmentAccount.Text = Balance;
            }

            _EstablishmentTransferAccountID = AccountID;
            if(txtFromBankTransfer.Text != "" && txtToBank.Text != "")
                txtAmountBank.Enabled = true;

            if (!ValadirionSameAccountBank())
            {
                MessageBox.Show("لا يمكن التحويل الى نفس الحساب , الرجاء وضع حساب اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFromBankTransfer.Text = "";
                lbAmountMyEstablishmentAccount.Text = "";
                _SupplierAccountID = -1;
            }
        }
        private void btnGetMyPersonalAccount_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4,"");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }

        private void btnGetSupplierAccountData_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(3,cmSuppliers.Text.Trim());
            frm.DataBack += DataBackEventGeSupllierAccountData;
            frm.ShowDialog();
        }

        private void txtAmountBank_TextChanged(object sender, EventArgs e)
        {
          

            _CalculateRemainingAmount();
 
            if(txtAmountBank.Text.Trim() == "")
            {
                lbErrorMessageIfAmountCashMoreThanReq.Visible = false;
                return;
            }

            if ((Mode == enMode.AddNew && (MyBankBalanceTransfer < Convert.ToDecimal(txtAmountBank.Text))) ||
                 (Mode == enMode.Update && (_Order.AmountBankTransfer == null ? MyBankBalanceTransfer < Convert.ToDecimal(txtAmountBank.Text) :
                ((MyBankBalanceTransfer + _Order.AmountBankTransfer) < Convert.ToDecimal(txtAmountBank.Text)))))
            {
                lbErrorMessageIfAmountBankMoreThanExsitInAccount.Visible = true;
                lbErrorMessageIfAmountBankMoreThanExsitInAccount.Text = "! لا يوجد هذا المبلغ في الحساب";
            }
            else
                lbErrorMessageIfAmountBankMoreThanExsitInAccount.Visible = false;
        }

        private void txtAmountBank_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void cmSuppliers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (chBanks.Checked)
                chBanks.Checked = false;



        }

        private void chCheaks_CheckedChanged(object sender, EventArgs e)
        {
            if (chCheaks.Checked)
            {
                if (rbCheckIsLater.Checked)
                {
                    lbCheckCashingDate.Visible = true;
                    dtCheckCashingDate.Visible = true;
                }
                gbChecks.Enabled = true;
                lbAmountBankCheckHardText.Visible = true;
                lbAmountMyEstablishmentAccount2.Visible = true;
               
            }

            else
            {
                lbCheckCashingDate.Visible = false;
                dtCheckCashingDate.Visible = false;
                lbAmountBankCheckHardText.Visible = false;
                lbAmountMyEstablishmentAccount2.Visible = false;
                txtAmountCheck.Enabled = false;
                gbChecks.Enabled = false;
                txtFromBankCheck.Text = "";
                txtNoteCheak.Text = "";
                txtAmountCheck.Text = "";
                txtCheckNumber.Text = "";
                rbCheckIsLater.Checked = true;
            }
        }

        private void txtAmountCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtAmountCheck_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();


            if (txtAmountCheck.Text.Trim() == "")
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
                return;
            }
            if (!rbCheckIsDone.Checked)
                return;


            if (rbCheckIsDone.Checked)
            {

                if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
                (Mode == enMode.Update && (_Order.AmountCheck == null ? MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text) :
                _Order.CheckStatus != null ?
               ((MyBankBalanceCheck + _Order.AmountCheck) < Convert.ToDecimal(txtAmountCheck.Text))
               : (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))
               )))
                {
                    // if (rbCheckIsDone.Checked && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text)))

                    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = true;
                }
                else
                {
                    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
                }
            }
            else
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            }
        }

        private void DataBackEventGetMyEstablishmentAccountDataForChecks(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtFromBankCheck.Text = AccountNumber;
            MyBankBalanceCheck = Convert.ToDecimal(Balance);
            lbAmountMyEstablishmentAccount2.Text = Balance;
            _EstablishmentCheakAccountID = AccountID;
            txtAmountCheck.Enabled = true;
        }
        private void btnGetMyPersonalAccountCheck_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountDataForChecks;
            frm.ShowDialog();
        }

        private void txtCheckNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void _HandleErrorMessageForAmountVBankCheak()
        {
            if (txtAmountCheck.Text.Trim() == "")
                return;



            //   if (rbCheckIsDone.Checked && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text)))




            //if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
            //       (Mode == enMode.Update && (_Order.AmountCheck == null ? MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text) :
            //      ((MyBankBalanceCheck + _Order.AmountCheck) < Convert.ToDecimal(txtAmountCheck.Text)))))
            //{



            if (rbCheckIsDone.Checked)
            {
                if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
                (Mode == enMode.Update && (_Order.AmountCheck == null ? MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text) :
               _Order.CheckStatus != null ?
              ((MyBankBalanceCheck + _Order.AmountCheck) < Convert.ToDecimal(txtAmountCheck.Text))
              : (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))
              )))
                {

                    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = true;
                }
                else
                {
                    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
                }
            }
            else
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            }


            //if(rbCheckIsLater.Checked)
            //    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            //else
            //    lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = true;

        }

        private void rbCheckIsDone_CheckedChanged(object sender, EventArgs e)
        {
            _HandleErrorMessageForAmountVBankCheak();
            lbCheckCashingDate.Visible = false;
            dtCheckCashingDate.Visible = false;
        }

        private void rbCheckIsLater_CheckedChanged(object sender, EventArgs e)
        {
            _HandleErrorMessageForAmountVBankCheak();

            lbCheckCashingDate.Visible = true;
            dtCheckCashingDate.Visible = true;
        }

        private void btnRecoverGoods_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية ", "تأكيد الالغاء", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية", "تأكيد الالغاء", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsOrder.CancleOrder(_OrderID, false,clsGlobal.CurrentUser.UserID))
                    { 
                        MessageBox.Show("تم الغاء الطلبية وارجاع المبلغ المدفوع بنفس طريقة الدفع الأصلية", "تم الغاء الطلبية بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (_Order.CheckStatus == true)
                        {
                            MessageBox.Show("تم صرف الشيك المرفق بالفاتورة، ولا يمكن التعديل عليه.\nسيتم رد المبلغ عن طريق إضافته كرصيد للعميل.", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Something is wrong !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // print 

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
                lbDate = $"{DateTime.Now.Day} - {DateTime.Now.Month} - {DateTime.Now.Year}",
                lbSaleID = _OrderID.ToString(),
                lbClientName = _Order.SupplierName,
                lbTransferPrice = txtTransferValue.Visible == true ? clsFormat.FormatNumberWithCommas(Convert.ToDecimal(txtTransferValue.Text)) : "0",
                lbTax = "0",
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
            //((Form)printPreviewDialog1).WindowState = FormWindowState.Maximized; // Maximized
            //if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            //{
            //    printDocument1.Print();
            //}
        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float margin = 40;
            Font f = new Font("Arial", 18, FontStyle.Bold);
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


            string strTransport = "Transportation : " + clsFormat.FormatNumberWithCommas( _Order.TransportationExpensesPrice ?? 0);
            // Draw Transport
            e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1040);

        }
    }
}