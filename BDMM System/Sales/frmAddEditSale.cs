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
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using System.Xml.Linq;
using static BDMM_Buisness.clsSale;

namespace BDMM_System
{
    public partial class frmAddEditSale : Form
    {
        public frmAddEditSale()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }

        public frmAddEditSale(int SaleID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _SaleID = SaleID;
        }
        public frmAddEditSale(int SaleID,bool RecoverGoods)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _SaleID = SaleID;
            _RecoverGoods = RecoverGoods;
        }

        bool _RecoverGoods = false;




        int _SaleID = -1;
        short? _CarID = null;
        decimal TotalAmountPaid = 0;

        private clsSale _Sale;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        decimal MyBankBalanceTransfer = 0;
        decimal MyBankBalanceCheck = 0;
        decimal TreasurysBalance = 0;
        private short _ClientAccountID = -1;


        private short _EstablishmentTransferAccountID = -1;
        private short FromBankIDForCheck = 0;
        clsProduct _Product;
        DataTable _dtTreasury;

        private void _DisableTabs()
        {
            tabPage1.Enabled = false;
            tabPage2.Enabled = false;
            tabPageCash.Enabled = false;
        }



        private async Task _FillWareHouseInComboBox()
        {
            DataTable dtClientType = clsWareHouse.GetAllWareHouses();

            foreach (DataRow row in dtClientType.Rows)
            {
                cmWareHouse.Items.Add(row["Name"]);
            }
            if (cmWareHouse.Items.Count > 0)
                cmWareHouse.SelectedIndex = 0;
        }
        private async Task _FillTreasuryInComboBox()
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
        private async Task _ResetDefaultValue()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";

            txtNote.Text = "";

            Task task1 = _FillWareHouseInComboBox();
            Task task2 = _FillTreasuryInComboBox();
         

            dtNextPaymentDate.MinDate = DateTime.Now;
            dtNextPaymentDate.Value = DateTime.Now;

            dtCheckCashingDate.MinDate = DateTime.Now;
            dtCheckCashingDate.Value = DateTime.Now;



            txtReceivingStatus.Text = "عملية بيع جديدة";
            _DisableTabs();
            tabPage1.Enabled = true;
            tcProduct.TabPages.Remove(tabPageTest);


            if (Mode == enMode.AddNew)
                _Sale = new clsSale();
            else
                _Sale = clsSale.Find(_SaleID);


            cbSellType.SelectedIndex = 2;
        }

        private void HandleIsIsClientaTax()
        {
            if (dgvProductList.Rows.Count != 0)
                FormatTotalPrice();
            if (txtClient.Visible)
            {

                if (clsClient.IsClientaTax(txtClient.Text.Trim()))
                {
                    lbAmountTax.Visible = true;
                    lbTax.Visible  = true;
                  
                       

                }
                else
                {
                    lbAmountTax.Visible = false;
                    lbTax.Visible = false;
                }
            }
            else
            {
                lbAmountTax.Visible = false;
                lbTax.Visible = false;
            }

        }

        private void _HandleSaleTypeMode()
        {

            switch (_Sale.ModeSale)
            {
                case _Mode.QuickSale:

                    lbHeaderClient.Visible = false;
                    btnSearchClient.Visible = false;
                    txtClient.Visible = false;
                    chPsotpaid.Checked = false;
                    chCheaks.Checked = false;
                    lbTax.Visible = false;
                    lbAmountTax.Visible = false;
                    lbFromAccount.Visible = false;
                    txtFromBankTransfer.Visible = false;
                    btnGetSupplierAccountData.Visible = false;
                    label9.Visible = false;
                    break;
                case _Mode.NotebookSale:
                    lbHeaderClient.Visible = true;
                    btnSearchClient.Visible = true;
                    txtClient.Visible = true;
                    chCash.Checked = false;
                    chPsotpaid.Checked = false;
                    chBanks.Checked = false;
                    chCheaks.Checked = false;
                    HandleIsIsClientaTax();
                    break;
                case _Mode.SellToClient:
                    lbHeaderClient.Visible = true;
                    btnSearchClient.Visible = true;
                    txtClient.Visible = true;
                    lbFromAccount.Visible = true;
                    txtFromBankTransfer.Visible = true;
                    btnGetSupplierAccountData.Visible = true;
                    label9.Visible = true;

                    HandleIsIsClientaTax();
                    break;
                default:
                    break;
            }
        }
        private void HidePaymentTab()
        {
            tcProduct.TabPages.Remove(tabPageCash);
        }
        private void ShowPaymentTab()
        {
            if (!tabPageCash.Enabled && !tcProduct.TabPages.Contains(tabPageCash))
            {
                tcProduct.TabPages.Add(tabPageCash);
            }

            btnNextForTab2.Visible = true;
            btnSave.Visible = false;
        }

        private void _HandleLocationPayments()
        {

            //switch (_Sale.ModeSale)
            //{
            //    case _Mode.QuickSale:
            //        gbCash.Location = new Point(23, 117);
            //        chCash.Location = new Point(3, 129);
            //        break;
            //    case _Mode.NotebookSale:

            //        break;
            //    case _Mode.SellToClient:
            //        gbCash.Location = new Point(24, 29);
            //        chCash.Location = new Point(3, 41);
            //        break;
            //    default:
            //        break;
            //}
        }


        private void _HandleVisiblePayments()
        {

            switch (_Sale.ModeSale)
            {
                case _Mode.QuickSale:
                    gbPostpaid.Visible = false;
                    gbChecks.Visible = false;
                    chPsotpaid.Visible = false;
                    chCheaks.Visible = false;

                    btnSave.Visible = false;
                    btnNextForTab2.Visible = true;

                    ShowPaymentTab();


                    break;
                case _Mode.NotebookSale:
                    btnSave.Visible = true;
                    btnNextForTab2.Visible = false;
                    HidePaymentTab();
                    break;
                case _Mode.SellToClient:
                    gbPostpaid.Visible = true;
                    gbChecks.Visible = true;
                    chPsotpaid.Visible = true;
                    chCheaks.Visible = true;

                    btnSave.Visible = false;
                    btnNextForTab2.Visible = true;
                    ShowPaymentTab();

                    break;
                default:
                    break;
            }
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
            UpdateDateTimePickerDisplay(dtNextPaymentDate);
        }
        private void DateTimeFordtCheckCashingDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtCheckCashingDate);
        }

        private void _FormatDate()
        {


            InitializeArabicMonthNames();

            dtNextPaymentDate.Format = DateTimePickerFormat.Custom;
            dtNextPaymentDate.CustomFormat = "dd   MMMM   yyyy";

            dtNextPaymentDate.ValueChanged += DateTimeFordtNextPaymentDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtNextPaymentDate);


            //
            dtCheckCashingDate.Format = DateTimePickerFormat.Custom;
            dtCheckCashingDate.CustomFormat = "dd   MMMM   yyyy";

            dtCheckCashingDate.ValueChanged += DateTimeFordtCheckCashingDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtCheckCashingDate);
            // new 
            dgvProductList.Columns[0].ReadOnly = true; dgvProductList.Columns[1].ReadOnly = true; dgvProductList.Columns[5].ReadOnly = true;
            dgvProductList.Columns[5].HeaderCell.Style.BackColor = Color.DarkSeaGreen;
            // .


        }
        private void cbSellType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //if(_Sale != null)
            _Sale.ModeSale = ((clsSale._Mode)(cbSellType.SelectedIndex + 1));

            _HandleSaleTypeMode();
            txtName.Focus();
            HandleIsIsClientaTax();
            _HandleVisiblePayments();
            _HandleLocationPayments();
        }


        bool _GetAmountInWareHouseOnly = false;
        private async Task _FillInvoiceForUpdateMode()
        {
            if (_Sale == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            DataTable _dtPurchaseInvoice = clsSale.GetAllSaleInvoiceBySaleID(_SaleID);

            if (_dtPurchaseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            _GetAmountInWareHouseOnly = true;

            foreach (DataRow row in _dtPurchaseInvoice.Rows)
            {
                int rowIndex = dgvProductList.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString(), "", clsProduct.GetAmountOfProduct(row[0].ToString(), row[1].ToString(), _Sale.WareHouse.ToString()));
                dgvProductList.Rows[rowIndex].Cells[2].Style.BackColor = Color.Salmon;
                int columnIndex = 3;
                DataGridViewCellEventArgs args = new DataGridViewCellEventArgs(columnIndex, rowIndex);
                dgvProductList_CellValueChanged(dgvProductList, args);

                DataTable dtDetailsOldMovementsOfGoods = clsSale.GetAllDetailsOldMovementsOfGoods(_SaleID, row[0].ToString());
                foreach (DataRow rowOld in dtDetailsOldMovementsOfGoods.Rows)
                {
                    dgvFromAnyInvoice.Rows.Add(rowOld[0].ToString(), rowOld[1].ToString(), rowOld[2].ToString(), rowIndex.ToString(),"0");
                }
          
            }
            _GetAmountInWareHouseOnly = false;
        }

        private async Task _FillPayments()
        {
            if (_Sale.AmountCash != null)
            {
                chCash.Checked = true;
                txtAmountCash.Text = _Sale.AmountCash.ToString();
                cmTreasurys.SelectedItem = _Sale.TreasuryInfo.Name;
            }
            if (_Sale.AmountPostpaid != null)
            {
                chPsotpaid.Checked = true;

                txtAmountPostpaid.Text = _Sale.AmountPostpaid.ToString();
                txtNotepostpaid.Text = _Sale.Notepostpaid;

                if (dtNextPaymentDate.Value < DateTime.Now)
                    dtNextPaymentDate.MinDate = _Sale.NextPaymentDateForPostPaid.Value;

                dtNextPaymentDate.Value = _Sale.NextPaymentDateForPostPaid.Value;
            }

            if (_Sale.AmountBankTransfer != null)
            {
                chBanks.Checked = true;

                if (_Sale.FromBankAccountID != null)
                {
                    txtFromBankTransfer.Text = _Sale.FromBankAccountID.ToString();
                    _ClientAccountID = _Sale.FromBankAccountID ?? 0;
                    txtFromBankTransfer.Text = clsBankAccount.Find((short)_Sale.FromBankAccountID).AccountNumber;
                }
                _EstablishmentTransferAccountID = _Sale.ToBankAccountID ?? 0;
                txtToBank.Text = clsBankAccount.Find((short)_Sale.ToBankAccountID).AccountNumber;
                txtAmountBank.Enabled = true;
                txtAmountBank.Text = _Sale.AmountBankTransfer.ToString();
                txtNoteBank.Text = _Sale.NoteBankTransfer.ToString();
            }

            if (_Sale.AmountCheck != null)
            {

                chCheaks.Checked = true;

                txtCheckNumber.Text = _Sale.CheckNumber;
                txtFromBankCheck.Text = clsBankAccount.GetBankNamByID((byte)_Sale.FromBankIDForCheck);
                txtAmountCheck.Text = _Sale.AmountCheck.ToString();

                FromBankIDForCheck = _Sale.FromBankIDForCheck ?? 0;


                if (dtCheckCashingDate.Value < DateTime.Now)
                {
                    dtCheckCashingDate.MinDate = dtCheckCashingDate.Value;
                    dtCheckCashingDate.Value = dtCheckCashingDate.Value;
                }
                txtNoteCheak.Text = _Sale.NoteCheck;
                txtAmountCheck.Enabled = true;


                if (_Sale.CheckStatus == true)
                {
                    chCheaks.Enabled = false;
                    gbChecks.Enabled = false;
                }
            }
        }
 
        private async Task _LoadData()
        {
            txtClient.Text = _Sale.ClientName;

            txtReceivingStatus.Text = "تعديل - ارجاع بالفاتورة";

            cmWareHouse.Text = _Sale.WareHouse;
            txtNote.Text = _Sale.Note;

            cmWareHouse.Enabled = false;
            btnSearchClient.Enabled = false;
            if (cmWareHouse.Text != _Sale.WareHouse)
            {
                MessageBox.Show("لقد تم حذف المخزن", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            Task task1 = _FillInvoiceForUpdateMode();


            if (_Sale.SaleType == 1)
                cbSellType.SelectedIndex = 2;

            else if (_Sale.SaleType == 2)
                cbSellType.SelectedIndex = 1;

            else
                cbSellType.SelectedIndex = 0;


            cbSellType.Enabled = false;

            txtName.Text = _Sale.ProcessName;



            if (_Sale.Tax != 0)
            {
                lbAmountTax.Visible = true; lbAmountTax.Text = clsFormat.FormatNumberWithCommas(_Sale.Tax);
                lbTax.Visible = true;
            }



            if(_Sale.Delivery)
            {
                chDelivery.Checked = true;
                txtVehicleData.Text = "نوع السيارة : " + _Sale.CarInfo.Brand + "\n  " + "السائق : " + _Sale.CarInfo.EmployeeInfo.PersonInfo.Name;
                txtTransferValue.Text = _Sale.TransportationExpensesPrice.ToString();
            }


          //  Thread t1 = new Thread(_FillPayments);
          //  t1.Start();
          Task task2 = _FillPayments();

            FormatTotalPrice(); txtAmouutDiscount.Text = _Sale.Discount.ToString();

            if (_RecoverGoods)
            {
                btnRecoverGoods.Visible = true;
                btnPreviousForTab5.Visible = false;
                btnSave2.Visible = false;

                tcProduct.SelectedIndex = 2;
                _DisableTabs();

                btnRecoverGoods.Enabled = true;

            }



        }

        private void frmAddEditSale_Load(object sender, EventArgs e)
        {
          ////  dgvProductList.Columns[0].ReadOnly = true; dgvProductList.Columns[1].ReadOnly = true; dgvProductList.Columns[5].ReadOnly = true;
      //   //   dgvProductList.Columns[5].HeaderCell.Style.BackColor = Color.DarkSeaGreen;
         // new
            Thread t1 = new Thread(_FormatDate);
            t1.Start();
            // .
            // _FormatDate();

            Task task3 =  _ResetDefaultValue();

            if (Mode == enMode.Update)
            {
                Task task2= _LoadData();
            } 
        }

        private bool _ValaditonBaseInformationForTab1()
        {
            if (!(_Sale.ModeSale == clsSale._Mode.QuickSale) && txtClient.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء وضع عميل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmWareHouse.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء اختيار مخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (chDelivery.Checked && (txtTransferValue.Text.Trim() == "" || txtVehicleData.Text.Trim() == ""))
            {
                MessageBox.Show("اكمل بيانات النقل من فضلك ", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (txtAmouutDiscount.Text.Trim() == "")
            FormatTotalPrice();
            else
                FormatTotalPrice(Convert.ToDecimal(txtAmouutDiscount.Text.Trim()));
        }

        private void cmSuppliers_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chDelivery_CheckedChanged(object sender, EventArgs e)
        {
         
            if (chDelivery.Checked)
            {
                gbDelivery.Enabled = true;
                lbAmountTransfer.Visible = true;

                pbTransfer.Visible = true;
                label2.Visible = true;
            }
            else
            {
                gbDelivery.Enabled = false;
                txtVehicleData.Text = "";
                txtTransferValue.Text = ""; 
                lbAmountTransfer.Text = "";
                lbAmountTransfer.Visible = false;
                pbTransfer.Visible = false; label2.Visible = false;
            }
        }

        private void btnGetCar_Click(object sender, EventArgs e)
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
                    string.IsNullOrEmpty(row.Cells[4].Value?.ToString()))
                {
                    MessageBox.Show($"هناك بعض الحقول فارغة عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                    return false;
                }

                if (!decimal.TryParse(row.Cells[2].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[3].Value?.ToString(), out _) ||
                    !decimal.TryParse(row.Cells[4].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط, الخطأ عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                    return false;
                }
                decimal MinimunPrice = clsProduct.GetMinimumPriceForProductForSale(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString(), cmWareHouse.Text.Trim());

                if (MinimunPrice  > Convert.ToDecimal(row.Cells[3].Value.ToString()))
                {
                    MessageBox.Show($"هذا السعر اقل من السعر الأدنى المعدد وهو {MinimunPrice} , الخطأ عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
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

                if (Mode == enMode.AddNew || (Mode == enMode.Update && !clsSale.IsProductsExistsInSaleInvoice(_SaleID, row.Cells[0].Value.ToString())))
                {
                    if (GetRemainingQuantity(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString(), true) < 0)
                    {
                        MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} هذه الكمية اكبر من الموجودة بالمخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }

                if (Mode == enMode.Update && clsSale.IsProductsExistsInSaleInvoice(_SaleID, row.Cells[0].Value.ToString()))
                {
                    decimal Amount = clsSale.GetQuantityPreviouslySold(_SaleID, row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString());

                    if ((GetRemainingQuantity(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString() , true) + Amount) < 0)
                    {
                        MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} هذه الكمية اكبر من الموجودة بالمخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return false;
                    }
                }
                
                decimal LastPurchasePrice = clsProduct.GetLastPurchasePrice(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString(), cmWareHouse.Text.Trim());

                if (LastPurchasePrice  > Convert.ToDecimal(row.Cells[3].Value.ToString()))
                {
                   if( MessageBox.Show($"تحذير: سيتم بيع {row.Cells[0].Value.ToString()} بخسارة قدرها {LastPurchasePrice - Convert.ToDecimal(row.Cells[3].Value.ToString()) } في ال{row.Cells[1].Value}","",MessageBoxButtons.OKCancel,MessageBoxIcon.Warning) 
                       == DialogResult.Cancel)
                    {
                        dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                        return false;
                    }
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
            tabPageCash.Enabled = true;
        }

        private void btnPreviousForTab2_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 0;
            _DisableTabs();
            tabPage1.Enabled = true; tcProduct.SelectedIndex = 0;
            _DisableTabs();
            tabPage1.Enabled = true;
        }

        private void btnPreviousForTab5_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 1;
            _DisableTabs();
            tabPage2.Enabled = true;
        }
        

        private decimal GetRemainingQuantity(string ProductName, string ToMeasuringUnit, bool CalculateAll)
        {
            decimal RemainingQuantity = 0;

            string WareHouse = cmWareHouse.Text.Trim();

            short NumberSelect = (short)dgvProductList.CurrentRow.Index;

            string MeasuringUnit1 = "";
            decimal? AmountForMeasuringUnit1 = 0;
            string MeasuringUnit2 = ""; 
            decimal? AmountForMeasuringUnit2 = 0;
            string MeasuringUnit3 = "";
            decimal? AmountForMeasuringUnit3 = 0;
            string MeasuringUnit4 = "";
            decimal? AmountForMeasuringUnit4 = 0;

            short Counter = 0;
            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (row.Cells[0].Value.ToString() == ProductName)
                {
                    if (decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal value3))
                    {

                        string currentMeasuringUnit = row.Cells[1].Value.ToString();

                        if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit1 == currentMeasuringUnit || MeasuringUnit1 == ""))
                        {
                            MeasuringUnit1 = currentMeasuringUnit;
                            AmountForMeasuringUnit1 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit2 == currentMeasuringUnit || MeasuringUnit2 == ""))
                        {
                            MeasuringUnit2 = currentMeasuringUnit;
                            AmountForMeasuringUnit2 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit3 == currentMeasuringUnit || MeasuringUnit3 == ""))
                        {
                            MeasuringUnit3 = currentMeasuringUnit;
                            AmountForMeasuringUnit3 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit4 == currentMeasuringUnit || MeasuringUnit4 == ""))
                        {
                            MeasuringUnit4 = currentMeasuringUnit;
                            AmountForMeasuringUnit4 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                    }
                }
                if (NumberSelect == Counter && CalculateAll == false)
                {
                    break;
                }
                Counter++;
            }

            RemainingQuantity = clsProduct.GetRemainingQuantity(ProductName, ToMeasuringUnit, WareHouse, MeasuringUnit1, AmountForMeasuringUnit1, MeasuringUnit2, AmountForMeasuringUnit2, MeasuringUnit3, AmountForMeasuringUnit3, MeasuringUnit4, AmountForMeasuringUnit4);

           

            return RemainingQuantity;
        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            frmShowAllProductsName showAllProductsName = new frmShowAllProductsName(cmWareHouse.Text.Trim());
            showAllProductsName.DataBack += DataBackEvent;
            showAllProductsName.ShowDialog();
        }
        private void DataBackEvent(object sender, string ProductName, string MeasuringUnit)
        {
            bool IsFound = false;
            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (ProductName == row.Cells[0].Value.ToString()) 
                {
                    IsFound = true;
                    break;
                }
            }


            if (IsFound)
                dgvProductList.Rows.Add(ProductName, MeasuringUnit, "", clsProduct.GetPriceOfProductByProductNameAndMeasuringUnitForSale(ProductName, MeasuringUnit,cmWareHouse.Text.Trim()).ToString(), "0", 
                    (GetRemainingQuantity(dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit, true) +
                     (clsSale.GetQuantityPreviouslySold(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit))));
           else
                dgvProductList.Rows.Add(ProductName, MeasuringUnit, "", clsProduct.GetPriceOfProductByProductNameAndMeasuringUnitForSale(ProductName, MeasuringUnit, cmWareHouse.Text.Trim()).ToString(), "0", clsProduct.GetAmountOfProduct(ProductName, MeasuringUnit, cmWareHouse.Text.Trim()).ToString());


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



            lbRemainingAmount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text.Trim())) - TotalAmountPaid);



         /*   if (lbRemainingAmount.InvokeRequired)
            {
                lbRemainingAmount.Invoke(new Action(() =>
                {
                    lbRemainingAmount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text.Trim())) - TotalAmountPaid);
                }));
            }
            else
            {
                lbRemainingAmount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(clsFormat.RemoveCommas(lbTotalPrice.Text.Trim())) - TotalAmountPaid);
            }
         */


            if (Convert.ToDecimal(lbRemainingAmount.Text) != 0)
                lbRemainingAmount.ForeColor = Color.Red;
            else
                lbRemainingAmount.ForeColor = Color.Gray;


        }


        public decimal CalculateColumnSum(DataGridView dgv, int columnIndex)
        {
            decimal sum = 0;
            if (chDelivery.Checked && txtTransferValue.Text.Trim() != "")
                sum = Convert.ToDecimal( txtTransferValue.Text.Trim());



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
        private void FormatTotalPrice(decimal DiscountAmount = 0)
        {
            decimal Amount = -1;
            if (!(clsClient.IsClientaTax(txtClient.Text.Trim())) )
            {
                 Amount = CalculateColumnSum(dgvProductList, 4);
                Amount = Amount - DiscountAmount;
            }
            else
            {
                Amount = CalculateColumnSum(dgvProductList, 4);
                decimal Tax = Amount * clsProduct.GetTaxValue() / 100;

                Amount += Tax;
                Amount = Amount - DiscountAmount;
                lbAmountTax.Text = clsFormat.FormatNumberWithCommas(Tax);
            }
            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(Amount).ToString();
            _CalculateRemainingAmount();
        }
        private void dgvProductList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 3 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];

                if (decimal.TryParse(currentRow.Cells[3].Value?.ToString(), out decimal value3)    &&
                    decimal.TryParse(currentRow.Cells[2].Value?.ToString(), out decimal value2))
                {
                    currentRow.Cells[4].Value = clsFormat.FormatNumberWithCommas((value3 * value2)).ToString();
                }
                else
                {
                    currentRow.Cells[4].Value = "0";
                }
                txtAmouutDiscount.Text = "";
                FormatTotalPrice();
                return;
            }

            if (e.ColumnIndex == 4 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];

                if (decimal.TryParse(currentRow.Cells[4].Value?.ToString(), out decimal value4) &&
                    decimal.TryParse(currentRow.Cells[2].Value?.ToString(), out decimal value2))
                {
                    if(Convert.ToDecimal( currentRow.Cells[4].Value)  != 0 && Convert.ToDecimal(currentRow.Cells[2].Value) != 0)
                        currentRow.Cells[3].Value = clsFormat.FormatNumberWithCommas((value4 / value2)).ToString();
                }
                else
                {
                    currentRow.Cells[3].Value = "0";
                }
                txtAmouutDiscount.Text = "";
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
                if (_GetAmountInWareHouseOnly == false)
                {

                    if (Mode == enMode.Update  && clsSale.IsProductsExistsInSaleInvoice(_SaleID, currentRow.Cells[0].Value.ToString()))
                    {
                        currentRow.Cells[5].Value = (GetRemainingQuantity(currentRow.Cells[0].Value.ToString(), currentRow.Cells[1].Value.ToString(), false) +
                            (clsSale.GetQuantityPreviouslySold(_SaleID, currentRow.Cells[0].Value.ToString(), currentRow.Cells[1].Value.ToString()) )).ToString();
                    
                    
                    }
                    else
                    {
                        currentRow.Cells[5].Value = GetRemainingQuantity(currentRow.Cells[0].Value.ToString(), currentRow.Cells[1].Value.ToString(), false).ToString();
                    }
                    txtAmouutDiscount.Text = "";
                    FormatTotalPrice();
                }
                //   if (dgvFromAnyInvoice.Rows.Count > 0 && dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[0].Value.ToString() != "")
                //{
                
                if (dgvProductList.CurrentRow.Cells[2].Style.BackColor == Color.Salmon && AlterCode)
                {
                    dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.FromArgb(246, 230, 176);
                    if ((Convert.ToInt16(currentRow.Index) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1))
                    {
                        _RemoveSalesFromdgvInvoiceForChange(Convert.ToInt16(e.RowIndex));
                    }
                }

                //    dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[0].Value = "";
                //    dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[1].Value = "";
                //    dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[2].Value = "";
                //}

                return;
            }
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
                      .Append(clsFormat.RemoveCommas(row.Cells[3].Value?.ToString()) ?? string.Empty).Append("//");
                    if (row.Cells[2].Style.BackColor == Color.Salmon)
                        sb.Append("1").Append("//");
                    else
                        sb.Append("0").Append("//");
                    sb.Append(clsFormat.RemoveCommas(row.Cells[4].Value?.ToString()) ?? string.Empty).Append("@@");
                }
            }
            return sb.ToString();
        }

        private string _GetTheSourceOfTheGoodsString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataGridViewRow row in dgvFromAnyInvoice.Rows)
            {
                if (!row.IsNewRow)
                {
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("//") // @purchasesInvoiceID as int
                      .Append(row.Cells[1].Value?.ToString() ?? string.Empty).Append("//") // @MeasuringUnitInInvoice as nvarchar(70)
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("@@"); // @DiffrenceQuantityInString as decimal(12,2)
                }
            }
            return sb.ToString();
        }

        private void dgvProductList_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }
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

        private void _ConvertMainInvoiceToString()
        {
            _Sale.CountOfInvoiceRows = (short)dgvProductList.Rows.Count;
            _Sale.InvoiceString = _GetTheEntireInvoice();

           
        }
        private void _ConvedrtSourseGoodsInvoiceToString()
        { 
            _Sale.SourceOfTheGoodsString = _GetTheSourceOfTheGoodsString();
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (tcProduct.SelectedIndex == 1)
            {
                if (!_ValadationInvoiceAmount())
                    return;
            }

            if (!_IsProductExsitsInWareHouse())
                return;


            //_Sale.CountOfInvoiceRows = (short)dgvProductList.Rows.Count;
            //_Sale.InvoiceString = _GetTheEntireInvoice();

            //_Sale.SourceOfTheGoodsString = _GetTheSourceOfTheGoodsString();
            Task task = Task.Run(() => _ConvertMainInvoiceToString());
            Task task2 = Task.Run(() => _ConvedrtSourseGoodsInvoiceToString());


            _Sale.ProcessName = txtName.Text.Trim();



            if (dgvFromAnyInvoice.Rows.Count != 0)
                _Sale.RowsCountOfSourceOfTheGoods = (short)dgvFromAnyInvoice.Rows.Count;
            else
                _Sale.RowsCountOfSourceOfTheGoods = null;


            if (cbSellType.SelectedIndex == 0)
                _Sale.ClientName = "";
            else
            _Sale.ClientName = txtClient.Text.Trim();


            if(txtAmouutDiscount.Text.Trim() != "")
            _Sale.Discount = Convert.ToDecimal(txtAmouutDiscount.Text.Trim());


            _Sale.TotalPrice = Convert.ToDecimal(lbTotalPrice.Text.Trim());

            if (clsClient.IsClientaTax(txtClient.Text.Trim()))
                _Sale.Tax = Convert.ToDecimal(clsFormat.RemoveCommas(lbAmountTax.Text.Trim()));



            if (chDelivery.Checked)
                _Sale.Delivery = true;
            else
                _Sale.Delivery = false;


            if (cbSellType.SelectedIndex == 0)
                _Sale.SaleType = 3;
            else if (cbSellType.SelectedIndex == 1)
                _Sale.SaleType = 2;
            else
                _Sale.SaleType = 1;
 
         _Sale.Note = txtNote.Text.Trim();

            _Sale.WareHouse = cmWareHouse.Text.Trim();


            if (chDelivery.Checked)
            {
                if (_CarID != null)
                    _Sale.CarID = _CarID;
            }
            else
                _Sale.CarID = null;

            _Sale.UserID = clsGlobal.CurrentUser.UserID;

            if (chDelivery.Checked)
                _Sale.TransportationExpensesPrice = Convert.ToDecimal(txtTransferValue.Text.Trim());
            else
                _Sale.TransportationExpensesPrice = null;

            await task;
            await task2;
            if (_Sale.Save())
            {
                Mode = enMode.Update;
                //if (rbConfirmDelivery.Checked)
                //{
                tcProduct.Enabled = false;
                 //}
                btnPrint.Visible = true;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                cmTreasurys_SelectedIndexChanged(null, null);
 
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);




        }

        private void txtTransferValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithDecimalPoint(e, txtTransferValue);
        }

        private void txtTransferValue_TextChanged(object sender, EventArgs e)
        {
            if (txtTransferValue.Text.Trim() != "")
            {
                lbAmountTransfer.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(txtTransferValue.Text.Trim()));
  
                lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList, 4)).ToString();
            }
            else
            {
                lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList, 4));
            }
        }
        private void DataBackEvent1(object sender, string PersonType, string Name, int PersonID)
        {
            txtClient.Text = Name;
            HandleIsIsClientaTax();
        }
        private void _RemoveSalesFromdgvInvoiceForChange(short SaleIndex)
        {
            short RowsCount = Convert.ToInt16( dgvFromAnyInvoice.Rows.Count);
            RowsCount -= 1;

            for (short i = RowsCount; i >= 0; i--)
            {
                if (Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value) == SaleIndex)
                    dgvFromAnyInvoice.Rows.RemoveAt(i);
            }
        }

        private void _RemoveSalesFromdgvInvoicePart2(short SaleIndex)
        {
            for (short i = 0; i < (dgvFromAnyInvoice.Rows.Count); i++)
            {
                if(Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value) > SaleIndex)
                  dgvFromAnyInvoice.Rows[i].Cells[3].Value = Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value.ToString()) - 1;
            }
        }

        private void _RemoveSalesFromdgvInvoice(short SaleIndex)
        {
            short RowsCount = Convert.ToInt16(dgvFromAnyInvoice.Rows.Count);
            RowsCount -= 1;
            for (short i = RowsCount; i >= 0; i--)
            {
                if (dgvFromAnyInvoice.Rows[i].Cells[3].Value != null &&
                    dgvFromAnyInvoice.Rows[i].Cells[3].Value.ToString() == SaleIndex.ToString())
                {
                    dgvFromAnyInvoice.Rows.RemoveAt(i);
                }
            }
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Client, frmGetNamePerson.enMode.Client);
            getNamePerson.DataBack += DataBackEvent1;
            getNamePerson.ShowDialog();
        }

        private void ToolDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count != 0)
            {
                dgvProductList.Rows.Remove(dgvProductList.CurrentRow);
                FormatTotalPrice();
        //        _RemoveSalesFromdgvInvoice(Convert.ToInt16( dgvProductList.CurrentRow.Index),Convert.ToInt16( dgvProductList.Rows.Count + 1));

            }
        }

        private void ToolChangeMeasuringUnit_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count == 0)
            return;

           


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
            dgvProductList.CurrentRow.Cells[3].Value = clsProduct.GetPriceOfProductByProductNameAndMeasuringUnitForSale(dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit,cmWareHouse.Text.Trim());
            dgvProductList.CurrentRow.Cells[5].Value = clsProduct.GetAmountOfProduct(dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit, cmWareHouse.Text);
            dgvProductList.CurrentRow.Cells[2].Value = 0;
          //  dgvProductList.CurrentRow.Cells[5].Value = GetRemainingQuantity(dgvProductList.CurrentRow.Cells[0].Value.ToString(), MeasuringUnit,false).ToString();
            FormatTotalPrice();

            if (dgvProductList.CurrentRow.Cells[2].Style.BackColor == Color.Salmon)
            {
                //   dgvProductList.Rows.Count;

                _RemoveSalesFromdgvInvoice(Convert.ToInt16(dgvProductList.CurrentRow.Index));
                if ((Convert.ToInt16(dgvProductList.CurrentRow.Index) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1))
                {
                    _RemoveSalesFromdgvInvoicePart2(Convert.ToInt16(dgvProductList.CurrentRow.Index));
                }
                txtAmouutDiscount.Text = "";
                //  dgvFromAnyInvoice.Rows.RemoveAt(e.RowIndex);
                //   FormatTotalPrice();
            }



            dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.FromArgb(246, 230, 176);

      //      _RemoveSalesFromdgvInvoicePart2((short)dgvProductList.CurrentRow.Index);

        //    dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[0].Value = "";
        //   dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[1].Value = "";
        //    dgvFromAnyInvoice.Rows[dgvProductList.CurrentRow.Index].Cells[2].Value = "";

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
            }
            else
            {
                gbBanks.Enabled = false;
                txtAmountBank.Enabled = false;
                txtFromBankTransfer.Text = "";
                txtToBank.Text = "";
                txtAmountBank.Text = "";
                txtNoteBank.Text = "";
            }
        }
        private void DataBackEventGeSupllierAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtFromBankTransfer.Text = AccountNumber;

            _ClientAccountID = AccountID;


            if (!ValadirionSameAccountBank())
            {
                MessageBox.Show("لا يمكن التحويل الى نفس الحساب , الرجاء وضع حساب اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtFromBankTransfer.Text = "";

                _ClientAccountID = -1;
            }
        }

        private void chCheaks_CheckedChanged(object sender, EventArgs e)
        {
            if (chCheaks.Checked)
            {
                lbCheckCashingDate.Visible = true;
                dtCheckCashingDate.Visible = true;
                gbChecks.Enabled = true; 
                txtAmountCheck.Enabled = true;
            }
            else
            {

                gbChecks.Enabled = false;
                txtFromBankCheck.Text = "";
                txtNoteCheak.Text = "";
                txtAmountCheck.Text = "";
                txtCheckNumber.Text = "";
                txtAmountCheck.Enabled = false;
            }
        }

        
        private bool ValadirionSameAccountBank()
        {
            if (txtToBank.Text.Trim() != "")
                txtAmountBank.Enabled = true;
            else
                txtAmountBank.Enabled = false;


            if (txtToBank.Text == txtFromBankTransfer.Text)
                return false;
            else
                return true;
        }
        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBank.Text = AccountNumber;
            if (Balance != "" || Convert.ToDecimal(Balance) > 0)
            {
                MyBankBalanceTransfer = Convert.ToDecimal(Balance);

            }

            _EstablishmentTransferAccountID = AccountID;
            if (txtToBank.Text != "")
                txtAmountBank.Enabled = true;

            if (!ValadirionSameAccountBank())
            {
                MessageBox.Show("لا يمكن التحويل الى نفس الحساب , الرجاء وضع حساب اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtToBank .Text = "";
                _ClientAccountID = -1;
            }
        }

        private void rbCheckIsLater_CheckedChanged(object sender, EventArgs e)
        {


            lbCheckCashingDate.Visible = true;
            dtCheckCashingDate.Visible = true;
        }

        private void rbCheckIsDone_CheckedChanged(object sender, EventArgs e)
        {
            lbCheckCashingDate.Visible = false; 
            dtCheckCashingDate.Visible = false;
        }
      
        private void txtAmountCash_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
        }

        private void txtAmountPostpaid_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
        }
       
        private void btnGetMyPersonalAccountTransfer_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }

        private void btnGetSupplierAccountData_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(2, txtClient.Text.Trim());
            frm.DataBack += DataBackEventGeSupllierAccountData;
            frm.ShowDialog();
        }
        //private void DataBackEventGetMyEstablishmentAccountDataForChecks(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        //{
        //    txtFromBankCheck.Text = AccountNumber;
        //    MyBankBalanceCheck = Convert.ToDecimal(Balance);
        //    _EstablishmentCheakAccountID = AccountID;
        //    txtAmountCheck.Enabled = true;
        //}


        private void btnGetMyPersonalAccountCheck_Click(object sender, EventArgs e)
        {
            //frmBanksAccountsList frm = new frmBanksAccountsList(2, txtClient.Text.Trim());
            //frm.DataBack += DataBackEventGetMyEstablishmentAccountDataForChecks; 
            //frm.ShowDialog();

            frmSmallerListofBanks frm = new frmSmallerListofBanks();
            frm.DataBack += DataBackEventGetBankForCheck;
            frm.ShowDialog();

        }
        private void DataBackEventGetBankForCheck(object sender, string BankName, byte BamkID)
        {
            txtFromBankCheck.Text = BankName;
            FromBankIDForCheck = BamkID;
            txtAmountCheck.Enabled = true;

        }





        private void txtAmountCheck_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
        }

        private void txtAmountBank_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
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

             //   if (
             //Mode == enMode.Update && (_Sale.AmountCash == null ? TreasurysBalance < Convert.ToDecimal(txtAmountCash.Text) :
             //((TreasurysBalance + _Sale.AmountCash) < Convert.ToDecimal(txtAmountCash.Text))))
             //   {
             //       MessageBox.Show("! لا يوجد هذا المبلغ في الخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
             //       txtAmountCash.Focus();
             //       return false;
             //   }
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

                //if (
                // (Mode == enMode.Update && (_Sale.AmountBankTransfer == null ? MyBankBalanceTransfer < Convert.ToDecimal(txtAmountBank.Text) :
                //((MyBankBalanceTransfer + _Sale.AmountBankTransfer) < Convert.ToDecimal(txtAmountBank.Text)))))
                //{
                //    MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    txtAmountBank.Focus();
                //    return false;
                //}

            }

            if (chCheaks.Checked)
            {
                if (txtFromBankCheck.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال اسم البنك", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

                //if (
                //    (Mode == enMode.Update && (_Sale.AmountCheck == null ? MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text) :
                //   ((MyBankBalanceCheck + _Sale.AmountCheck) < Convert.ToDecimal(txtAmountCheck.Text)))))
                //{
                //    MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //    txtAmountCheck.Focus();
                //    return false;
                //}
            }

            //if (chBanks.Checked && chCheaks.Checked)
            //{
            //    if (rbCheckIsDone.Checked && txtFromBankTransfer.Text == txtFromBankCheck.Text && ((Convert.ToDecimal(txtAmountCheck.Text) + Convert.ToDecimal((txtAmountBank.Text.Trim()))) > Convert.ToDecimal((lbAmountMyEstablishmentAccount.Text.Trim()))))
            //    {
            //        MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        txtAmountCheck.Focus();
            //        return false;
            //    }
            //}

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
                _Sale.AmountCash = Convert.ToDecimal(txtAmountCash.Text.Trim());
                _Sale.TreasuryID = Convert.ToInt16(dgvTreasurys.Rows[cmTreasurys.SelectedIndex].Cells[0].Value);
            }
            else
            {
                _Sale.AmountCash = null;
                _Sale.TreasuryID = null;
            }
            if (chPsotpaid.Checked)
            {
                _Sale.AmountPostpaid = Convert.ToDecimal(txtAmountPostpaid.Text.Trim());
                _Sale.Notepostpaid = txtNotepostpaid.Text.Trim();
                _Sale.NextPaymentDateForPostPaid = dtNextPaymentDate.Value;
            }
            else
            {
                _Sale.AmountPostpaid = null;
                _Sale.Notepostpaid = null;
            }
            if (chBanks.Checked)
            {

                if (txtFromBankTransfer.Text.Trim() != "")
                    _Sale.FromBankAccountID = _ClientAccountID;
                else
                    _Sale.FromBankAccountID = null;

                _Sale.ToBankAccountID = _EstablishmentTransferAccountID;        


                _Sale.AmountBankTransfer = Convert.ToDecimal(txtAmountBank.Text.Trim());
                _Sale.NoteBankTransfer = txtNoteBank.Text.Trim();
            }
            else
            {
                _Sale.FromBankAccountID = null;
                _Sale.ToBankAccountID = null;
                _Sale.AmountBankTransfer = null;
                _Sale.NoteBankTransfer = null;
            }

            if (chCheaks.Checked)
            {
                _Sale.CheckNumber = txtCheckNumber.Text.Trim();

                if (txtFromBankCheck.Text.Trim() != "")
                    _Sale.FromBankIDForCheck = FromBankIDForCheck;
                else
                    _Sale.FromBankIDForCheck = null;

                _Sale.AmountCheck = Convert.ToDecimal(txtAmountCheck.Text.Trim());

                _Sale.CheckCashingDate = dtCheckCashingDate.Value;

                _Sale.NoteCheck = txtNoteCheak.Text.Trim();

                //if (rbCheckIsDone.Checked)
                //{
                //    _Order.CheckStatus = true;
                //    _Order.CheckCashingDate = DateTime.Now;
                //}
                //else
                //{
                //    _Order.CheckStatus = null;
                //    _Order.CheckCashingDate = dtCheckCashingDate.Value;
                //}

            }
            else
            {
                _Sale.CheckNumber = null;
                _Sale.FromBankIDForCheck = null;
                _Sale.AmountCheck = null;
                _Sale.NoteCheck = null;
            }

            btnSave_Click(null, null);
        }

        private void cmTreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {
            TreasurysBalance = clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmTreasurys.Text));
            lbAmountTreasury.Text = clsFormat.FormatNumberWithCommas(TreasurysBalance);
            txtAmountCash_TextChanged(null, null);
        }

        private void ToolSelectASpecificExpiryDate_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count <= 0)
                return;

            if (Mode == enMode.AddNew)
            {
                if (dgvProductList.CurrentRow.Cells[2].Style.BackColor != Color.Salmon)
                {
                    frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString());
                    frm.DataBack += DataBackEventGetAmountSelected;
                    frm.ShowDialog();
                }
                else
                {
                        frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString(), clsFormat.ConvertDataGridViewToDataTable(dgvFromAnyInvoice),Convert.ToInt16(dgvProductList.CurrentRow.Index));
                        frm.DataBack += DataBackEventGetAmountSelected;
                        frm.ShowDialog();                    
                }
            }
            else
            {
                frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString(), clsFormat.ConvertDataGridViewToDataTable(dgvFromAnyInvoice), Convert.ToInt16(dgvProductList.CurrentRow.Index));
                frm.DataBack += DataBackEventGetAmountSelected;
                frm.ShowDialog();
            }
        }
        bool AlterCode = true;
        private void DataBackEventGetAmountSelected(object sender, int PurchaseInvoiceID, decimal Amount,string MeasuringUnit, decimal AmountForAll,short SaleIndex,byte OldOrNew)
        {
            AlterCode = false;

            if (SaleIndex != -1 && clsSale.IsProductsExistsInSaleInvoice(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString()) )
            {

                dgvProductList.CurrentRow.Cells[2].Value = AmountForAll.ToString();

                dgvProductList.CurrentRow.Cells[5].Value = (GetRemainingQuantity(dgvProductList.CurrentRow.Cells[0].Value.ToString(),
                    dgvProductList.CurrentRow.Cells[1].Value.ToString(), false) +
                            //        (clsSale.GetQuantityPreviouslySold(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString()))).ToString();
                            //    AmountForAll).ToString();

                            (clsSale.GetQuantityPreviouslySold(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString()))).ToString();


                dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.Salmon;
            }
            else
            {
                dgvProductList.CurrentRow.Cells[2].Value = AmountForAll.ToString();
                //    clsProduct.GetDiffrenceBetwwenMeasuringUnit(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmWareHouse.Text.Trim(), MeasuringUnit, dgvProductList.CurrentRow.Cells[1].Value.ToString(), AmountForAll).ToString();
                dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.Salmon;
            }
            FormatTotalPrice();


            if (SaleIndex != -1)         //  != New
            {
                _RemoveSalesFromdgvInvoice(SaleIndex);
               
            }
            dgvFromAnyInvoice.Rows.Add(PurchaseInvoiceID.ToString(), MeasuringUnit, Amount.ToString(), dgvProductList.CurrentRow.Index.ToString(),OldOrNew.ToString());
            AlterCode = true;
        }

        private void dgvProductList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

            //   dgvProductList.Rows.Count;

            _RemoveSalesFromdgvInvoice(Convert.ToInt16( e.RowIndex));
            if ((Convert.ToInt16(e.RowIndex ) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1 ))
            {
                _RemoveSalesFromdgvInvoicePart2(Convert.ToInt16(e.RowIndex));
            }
            txtAmouutDiscount.Text = "";
            //  dgvFromAnyInvoice.Rows.RemoveAt(e.RowIndex);
            FormatTotalPrice();
        }

        private void txtAmouutDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithDecimalPoint(e, txtPercentDiscount);
        }

        private void txtAmouutDiscount_TextChanged(object sender, EventArgs e)
        {
            if (!clsValidatoin.IsNumber(txtAmouutDiscount.Text.Trim()))
            {
                txtAmouutDiscount.Text = "";
                return;
            }

            if (txtAmouutDiscount.Text.Trim() == "")
            {
                txtPercentDiscount.Text = "";
                FormatTotalPrice();
                return;
            }


            if (Convert.ToDecimal(txtAmouutDiscount.Text.Trim()) >= CalculateColumnSum(dgvProductList, 4))
            {
                MessageBox.Show("مبلغ الخصم أكبر من المبلغ الاجمالي !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmouutDiscount.Text = "";
                txtPercentDiscount.Text = "";
                return;
            }

           FormatTotalPrice(Convert.ToDecimal(txtAmouutDiscount.Text.Trim()));

            decimal Percent = 0;

            if (clsClient.IsClientaTax(txtClient.Text.Trim()))
                Percent = Convert.ToDecimal(Convert.ToDecimal(txtAmouutDiscount.Text.Trim()) / (CalculateColumnSum(dgvProductList, 4) + Convert.ToDecimal(lbAmountTax.Text.Trim())) * 100);
            else
                Percent = Convert.ToDecimal(Convert.ToDecimal(txtAmouutDiscount.Text.Trim()) / CalculateColumnSum(dgvProductList, 4) * 100);

            txtPercentDiscount.Text = clsFormat.ConvertDecimalToStringRemove000(Percent);
        }

        private void txtPercentDiscount_TextChanged(object sender, EventArgs e)
        {
            if(txtPercentDiscount.Text.Trim() == "")
            {
                txtAmouutDiscount.Text = "";
                FormatTotalPrice();
                return;
            }

            if (Convert.ToDecimal(txtPercentDiscount.Text.Trim()) >= 100)
            {
                MessageBox.Show(" الخصم أكبر من المبلغ الاجمالي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmouutDiscount.Text = "";
                txtPercentDiscount.Text = "";
                return;
            }

         }

        private void pbPercent_Click(object sender, EventArgs e)
        {
            decimal Amount = Convert.ToDecimal(CalculateColumnSum(dgvProductList, 4));
            decimal Percent = Convert.ToDecimal(txtPercentDiscount.Text.Trim());

            Amount = Amount * Percent / 100;
            txtAmouutDiscount.Text = clsFormat.ConvertDecimalToStringRemove000(Amount);
            FormatTotalPrice(Amount);
        }


        private void cmWareHouse_TextChanged(object sender, EventArgs e)
        {
            FormatTotalPrice();

            dgvFromAnyInvoice.Rows.Clear();
            dgvProductList.Rows.Clear();
            chCash.Checked = false;
            chPsotpaid.Checked = false;
            chBanks.Checked = false;
            chCheaks.Checked = false;
        }

        private void txtAmountCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithDecimalPoint(e, txtAmountCash);

        }

        private void btnRecoverGoods_Click(object sender, EventArgs e)
        {
           
            if (MessageBox.Show("هل أنت متأكد أنك تريد ارجاع البضاعة ", "تأكيد الارجاع", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد ارجاع البضاعة", "تأكيد الارجاع", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsSale.CancleSale(_SaleID,clsGlobal.CurrentUser.UserID))
                    {
                        MessageBox.Show("تم استلام المرتجعات وارجاع المبلغ المدفوع بنفس طريقة الدفع الأصلية", "تم الاستلام", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        if (_Sale.CheckStatus == true)
                        {
                            MessageBox.Show("تم صرف الشيك المرفق بالفاتورة، ولا يمكن التعديل عليه.\nسيتم رد المبلغ عن طريق إضافته كرصيد للعميل.","تنبيه",MessageBoxButtons.OK,MessageBoxIcon.Information     );                        }
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Something is wrong !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            ((Form)printPreviewDialog1).WindowState = FormWindowState.Maximized; // Maximized
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            float margin = 40;
            Font f = new Font("Arial", 18, FontStyle.Bold);
            string strNo = "#No : " + _Sale.SaleID.ToString();
            string strDate = "Date : " + clsFormat.FormatDateToNumber(DateTime.Now);

            string strName = cbSellType.SelectedIndex == 0
                ? "Client : " + "بيع نقدي"
                : "Client : " + txtClient.Text;
            
            // Measure text sizes
            SizeF FontSizeNo = e.Graphics.MeasureString(strNo, f);
            SizeF FontSizeData = e.Graphics.MeasureString(strDate, f);
            SizeF FontSizeName = e.Graphics.MeasureString(strName, f);

            // Draw logo
            e.Graphics.DrawImage(Properties.Resources.MyLogo_TranperantBackGround, 28, 5, 200, 200);

            // Draw invoice number
            e.Graphics.DrawString(strNo, f, Brushes.Red, 220, 15);

            // Draw date
            e.Graphics.DrawString(strDate, f, Brushes.Black,220, 60);

            // Draw name
            e.Graphics.DrawString(strName, f, Brushes.Navy,  220, 105);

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

            e.Graphics.DrawString("السعر الاجمالي", f, Brushes.Black, e.PageBounds.Width - Col5Width - margin * 2  - 50, PreHeLight + 14);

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

            if (txtAmouutDiscount.Text != "0" && txtAmouutDiscount.Text != "")
            {
                string strDiscount = "Discount : " + txtAmouutDiscount.Text;
                // Draw Discount
                e.Graphics.DrawString(strDiscount, f, Brushes.DarkGreen, 220, 150);
            }
            string strTaxes = "Taxes : " + lbAmountTax.Text;
            // Draw Taxes
            e.Graphics.DrawString(strTaxes, f, Brushes.Red, 30, 1022);

            string strTransport = "Transportation : " + lbAmountTransfer.Text;
            // Draw Transport
            e.Graphics.DrawString(strTransport, f, new SolidBrush(Color.FromArgb(64, 64, 64)), 30, 1061);


        }

       
    }
}
