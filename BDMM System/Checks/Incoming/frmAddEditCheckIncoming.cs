using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmAddEditCheckIncoming : Form
    {
        public frmAddEditCheckIncoming()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }

        public frmAddEditCheckIncoming(bool DeleteCheck, int CheckID)
        {
            InitializeComponent();


            Mode = enMode.Update;
            _DisableButton();
            _CheckID = CheckID;
            _DeleteCheck = DeleteCheck;
            btnSave.Visible = false;
            btnDelete.Visible = true;

        }

        public frmAddEditCheckIncoming(int CheckID, bool ShowInformationOnly)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _CheckID = CheckID;
            _DisableButton();
        }


        public frmAddEditCheckIncoming(int CheckID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _CheckID = CheckID;
        }

        int _CheckID = -1;
        short _ToAccountID = 0;
        clsCheck _Check;
        private byte _FromBankID = 0;
        private int _ClientID = 0;
        private bool _DeleteCheck = false; 
        
        decimal TotalAmountPaid = 0;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Client, frmGetNamePerson.enMode.Client);
            getNamePerson.DataBack += DataBackEvent1;
            getNamePerson.ShowDialog();
        }
        private void DataBackEvent1(object sender, string PersonType, string Name, int PersonID)
        {
            txtFromPersonName.Text = Name;
            _ClientID = PersonID;

            if (txtFromBankCheck.Text.Trim() != "" && txtFromPersonName.Text.Trim() != "")
                txtAmountCheck.Enabled = true;
            else
                txtAmountCheck.Enabled = false;
        }

        private void btnGetMyPersonalAccountCheck_Click(object sender, EventArgs e)
        {
            frmSmallerListofBanks frm = new frmSmallerListofBanks();
            frm.DataBack += DataBackEventGetBankForCheck;
            frm.ShowDialog();
        }
        private void DataBackEventGetBankForCheck(object sender, string BankName ,  byte BamkID)
        {
            lbNameBank.Text = BankName;
            txtFromBankCheck.Text = BankName;
            _FromBankID = BamkID;
            txtAmountCheck.Enabled = true;


            if (txtFromBankCheck.Text.Trim() != "" && txtFromPersonName.Text.Trim() != "") 
                txtAmountCheck.Enabled = true;
            else
                txtAmountCheck.Enabled = false;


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

        private void _DisableButton()
        {
            btnSave.Visible = false;
            btnSearchName.Enabled = false;
            btnGetBanks.Enabled = false;
            txtFromPersonName.Enabled = false;

            txtFromBankCheck.Enabled = false;
            txtCheckNumber.Enabled = false;
            txtNoteCheak.Enabled = false;
            txtAmountCheck.Enabled = false;

            dtCheckCashingDate.Enabled = false;
            gbCheckStatus.Enabled = false;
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
            UpdateDateTimePickerDisplay(dtCheckCashingDate);
        }

        private void _FormatDate()
        {
            InitializeArabicMonthNames();


            dtCheckCashingDate.Format = DateTimePickerFormat.Custom;
            dtCheckCashingDate.CustomFormat = "dd   MMMM   yyyy";

            dtCheckCashingDate.ValueChanged += DateTimePicker1_ValueChanged;
            UpdateDateTimePickerDisplay(dtCheckCashingDate);
        }

        private void _FillTreasuryInComboBox()
        {
            DataTable _dtTreasury = clsTreasury.GetAllTreasury();

            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmTreasurys.Items.Add(row["Name"].ToString());
            }

            if (cmTreasurys.Items.Count > 0)
            {
                cmTreasurys.SelectedIndex = 0;
                lbAmountTreasury.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmTreasurys.Text)));
            }
        }

        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _FillTreasuryInComboBox();
            lbNameBank.Text = "";
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
            txtFromBankCheck.Text = "";
            txtCheckNumber.Text = "";
            txtNoteCheak.Text = "";
            txtAmountCheck.Text = "";
            lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;

            dtCheckCashingDate.MaxDate = DateTime.Now.AddYears(1);
            dtCheckCashingDate.MinDate = DateTime.Now;
            dtCheckCashingDate.Value = DateTime.Now;


            if (Mode == enMode.AddNew)
                _Check = new clsCheck();
            else
                _Check = clsCheck.FindIncoming(_CheckID);

        }

        private void _LoadData()
        {
            if (_Check == null)
            {
                MessageBox.Show("هناك خطأ عند استرجاع بيانات الشيك ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if (_Check.SaleID != null)
            {
                lbErrorMessageDontAlterAmount.Visible = true;
                lbErrorMessageDontAlterAmount2.Visible = true;
                lbSaleID.Visible = true;
                lbSaleID.Text = _Check.SaleID.ToString();
                txtAmountCheck.Enabled = false;
            }
            else
            {
                txtAmountCheck.Enabled = true;

            }
                    



            lbReleaseDate.Text = _Check.CheckDate.Year.ToString() + " - " + _Check.CheckDate.Month.ToString() + " - " + _Check.CheckDate.Day.ToString();
            txtCheckNumber.Text = _Check.CheckNumber;
            _ClientID = _Check.ClientID ?? 0;
            _FromBankID = (byte)_Check.FromBankIDForCheck;

            txtAmountCheck.Text = _Check.Amount.ToString();
            lbUserName.Text = _Check.NameUser;

            txtNoteCheak.Text = _Check.NoteCheck;
            txtFromPersonName.Text = _Check.ClientName;
            lbNameBank.Text = clsBankAccount.Find(_Check.FromBankIDForCheck ?? 0).BankName.ToString();

            txtFromBankCheck.Text = clsBankAccount.GetBankNamByID((byte)_Check.FromBankIDForCheck);
            lbNameBank.Text = txtFromBankCheck.Text;
            dtCheckCashingDate.MaxDate = DateTime.Now.AddYears(1);

            if (_Check.CheckCashingDate < DateTime.Now)
                dtCheckCashingDate.MinDate = _Check.CheckCashingDate;

            dtCheckCashingDate.Value = _Check.CheckCashingDate;


            if (_Check.CheckStatus == true)
                rbCheckIsDone.Checked = true;
            else if (_Check.CheckStatus == null)
                rbCheckIsLater.Checked = true;
          
            
            else if (_Check.CheckStatus == false)
            {
                gbCheckStatus.Visible = false;
                label27.Visible = false;
                lbChecckIsCancle.Visible = true;
            }


            if (_DeleteCheck)
            {
                txtAmountCheck.Enabled = false;
            }


            if (rbCheckIsDone.Checked)
            {
                gbTransferBalance.Enabled = false;
              //  if (txtAmountBank.Text.Trim() != "")
                {
                    _ToAccountID =  _Check.ToBankAccountIDForCheck ?? 0;
                    txtAmountBank.Text = _Check.AmountTransferBank.ToString();
                }

              //  if (txtAmountCash.Text.Trim() != "")
                {
                    string TreasuryName = clsTreasury.Find(_Check.TreasuryID ?? 0).Name;
                    cmTreasurys.Items.Add(TreasuryName);
                    cmTreasurys.SelectedItem = TreasuryName;
                    txtAmountCash.Text = _Check.AmountTransferCash.ToString();
                }
            }

        }
        private void frmAddEditCheckIncoming_Load(object sender, EventArgs e)
        {
            _FormatDate();
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void rbCheckIsDone_CheckedChanged(object sender, EventArgs e)
        {
            lbCheckCashingDate.Visible = false;
            dtCheckCashingDate.Visible = false;
            gbTransferBalance.Enabled = true;
            lbRemainingAmount.Visible = true;
        }

        private void rbCheckIsLater_CheckedChanged(object sender, EventArgs e)
        {
            lbCheckCashingDate.Visible = true;
            dtCheckCashingDate.Visible = true;
            gbTransferBalance.Enabled = false;
            lbRemainingAmount.Visible = false; 
            ReseteDefultValueForTransferAmount();
        }

        private void txtCheckNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtAmountCash_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBank.Text = AccountNumber;

            _ToAccountID = AccountID;
            if (txtToBank.Text != "")
                txtAmountBank.Enabled = true;

        }



        private void btnGetMyPersonalAccountTransfer_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }

        private void txtAmountCheck_TextChanged(object sender, EventArgs e)
        {
            if(txtAmountCheck.Text.Trim() != "")
            {
          //      txtAmountCash.Enabled = true;
           //     txtAmountBank.Enabled = true;

                TotalAmountPaid = Convert.ToDecimal(txtAmountCheck.Text.Trim());
                lbRemainingAmount.Text = clsFormat.FormatNumberWithCommas(TotalAmountPaid);

                if (rbCheckIsDone.Checked)
                {
                    lbRemainingAmount.Visible = true; 
                }
                else
                    lbRemainingAmount.Visible = false;

            }
            else
            {
                lbRemainingAmount.Text = "0";
            }
            txtAmountCash.Text = "";
            txtAmountBank.Text = "";




        }
        private void _CalculateRemainingAmount()
        {
            TotalAmountPaid = 0;

            if (txtAmountCash.Text.Trim() != "")
                TotalAmountPaid = Convert.ToDecimal(txtAmountCash.Text.Trim());

          


            if (txtAmountBank.Text.Trim() != "")
                TotalAmountPaid += Convert.ToDecimal((txtAmountBank.Text.Trim()));

         

            if(txtAmountCheck.Text.Trim() != "")
            lbErrorMessageIfAmountMoreThanReq.Visible = (TotalAmountPaid > Convert.ToDecimal(clsFormat.RemoveCommas(txtAmountCheck.Text.Trim())));


            if (txtAmountCheck.Text.Trim() != "")
                lbRemainingAmount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(clsFormat.RemoveCommas(txtAmountCheck.Text.Trim())) - TotalAmountPaid);


            if (Convert.ToDecimal(lbRemainingAmount.Text) != 0)
                lbRemainingAmount.ForeColor = Color.Red;
            else
                lbRemainingAmount.ForeColor = Color.Gray;


        }
        private void txtAmountBank_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
        }

        private void txtAmountCash_TextChanged(object sender, EventArgs e)
        {
            _CalculateRemainingAmount();
        }

        private void ReseteDefultValueForTransferAmount()
        {
            txtToBank.Text = "";
            txtAmountBank.Text = "";
            txtAmountCash.Text = "";
            txtAmountBank.Enabled = false;
            _CalculateRemainingAmount();
        }
        private bool ValaditionPayment()
        {

            if (txtFromPersonName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم العميل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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


            if (rbCheckIsDone.Checked)
            {
                if (TotalAmountPaid != Convert.ToDecimal(txtAmountCheck.Text.Trim()))
                {
                    MessageBox.Show("المبلغ المحول لحساباتي لا تساوي مبلغ الشيك , الرجاء ضبط المبلغ   ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtAmountCheck.Focus();
                    return false;
                }
            }
            if (_DeleteCheck)
            {
                if (MessageBox.Show(" هل أنت متأكد من أنك تريد حذف الشيك ? لن تستطيع ارجاعه مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    return true;
            }

            if (rbCheckIsDone.Checked)
            {
                if (MessageBox.Show(" هل أنت متأكد من أن الشيك قد تم صرفه ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    return true;
                else
                    return false;
            }
            else
            {
                if (MessageBox.Show("هل أنت متأكد من أن بيانات الشيك صحيحة ? ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    return true;
                else
                    return false;
                
            }

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;

            _Check.CheckNumber = txtCheckNumber.Text.Trim();
            _Check.ClientID = _ClientID;
            _Check.FromBankIDForCheck = _FromBankID;
            _Check.Amount = Convert.ToDecimal(txtAmountCheck.Text.Trim());
            _Check.UserID = clsGlobal.CurrentUser.UserID;


            if (!_DeleteCheck)
            {
                if (rbCheckIsDone.Checked)
                {
                    _Check.CheckStatus = true;
                    _Check.CheckCashingDate = DateTime.Now;
                }
                else
                {
                    _Check.CheckStatus = null;
                    _Check.CheckCashingDate = dtCheckCashingDate.Value;
                }
            }
            else
            {
                _Check.CheckStatus = false;
            }

            _Check.NoteCheck = txtNoteCheak.Text.Trim();

            if (rbCheckIsDone.Checked)
            {
                if (txtAmountBank.Text.Trim() != "" )
                {
                    _Check.ToBankAccountIDForCheck = _ToAccountID;
                    _Check.AmountTransferBank = Convert.ToDecimal(txtAmountBank.Text.Trim());
                }

                if (txtAmountCash.Text.Trim() != "")
                {
                    _Check.TreasuryID = clsTreasury.GetTreasuryIDByName(cmTreasurys.Text.Trim());
                    _Check.AmountTransferCash = Convert.ToDecimal(txtAmountCash.Text.Trim());
                }
            }
            else
            {
                _Check.TreasuryID = null;
                _Check.AmountTransferCash = null;
                _Check.ToBankAccountIDForCheck = null;
                _Check.AmountTransferBank = null;
            }

            if (_Check.SaveIncoming())
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            btnSave_Click(null, null);
        }
    }
}