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
using System.Windows.Controls;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditCheck : Form
    {


        public frmAddEditCheck(int CheckID , bool ShowInformationOnly)
        {
            InitializeComponent();


            Mode = enMode.Update;
            _CheckID = CheckID;
            _DisableButton();
        }
        public frmAddEditCheck(bool DeleteCheck ,int CheckID )
        {
            InitializeComponent();


            Mode = enMode.Update;
            _DisableButton();
            _CheckID = CheckID;
            _DeleteCheck = DeleteCheck;
            btnSave.Visible = false;
            btnDelete.Visible = true;
        }


        public frmAddEditCheck()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditCheck(int CheckID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _CheckID = CheckID;
        }

        int _CheckID = -1;
        clsCheck _Check;
        decimal MyBankBalanceCheck = 0;
        private short _FromBankAccountID = -1;
        private short _SuupplierID = 0;
        private bool _DeleteCheck = false;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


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
            btnGetMyPersonalAccountCheck.Enabled = false;
            txtToPersonName.Enabled = false;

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



        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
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
                _Check = clsCheck.Find(_CheckID);

        }

        private void _LoadData()
        {
            if (_Check == null)
            {
                MessageBox.Show("هناك خطأ عند استرجاع بيانات الشيك ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            if(_Check.OrderID != null)
            {
                lbErrorMessageDontAlterAmount.Visible = true;
                lbErrorMessageDontAlterAmount2.Visible = true;
                lbOrderID.Visible = true;
                lbOrderID.Text = _Check.OrderID.ToString();
                txtAmountCheck.Enabled = false;
            }

            

            txtToPersonName.Text = _Check.SupplierName;
            lbNameBank.Text = clsBankAccount.Find(_Check.FromBankIDForCheck ?? 0).BankName.ToString();
            lbReleaseDate.Text = _Check.CheckDate.Year.ToString() + " - " + _Check.CheckDate.Month.ToString() + " - " + _Check.CheckDate.Day.ToString();

            txtFromBankCheck.Text = clsBankAccount.Find((short)_Check.FromBankIDForCheck).AccountNumber;

            MyBankBalanceCheck = clsBankAccount.GetBalanceInAccount((short)_Check.FromBankIDForCheck);
            lbAmountMyEstablishmentAccount2.Text = clsFormat.FormatNumberWithCommas( MyBankBalanceCheck);

            txtCheckNumber.Text = _Check.CheckNumber;
            txtNoteCheak.Text = _Check.NoteCheck;
            txtAmountCheck.Text = clsFormat.RemoveCommas( _Check.Amount.ToString());
            //    lbUserName.Text = _Check.UserInfo.EmployeeInfo.PersonInfo.Name;
            lbUserName.Text = _Check.NameUser;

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
             

            _FromBankAccountID = _Check.FromBankIDForCheck ?? 0;
            _SuupplierID = _Check.SuupplierID;

        }

        private void frmAddEditCheck_Load(object sender, EventArgs e)
        {
            _FormatDate();
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void btnGetMyPersonalAccountCheck_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountDataForChecks;
            frm.ShowDialog();
        }
        private void DataBackEventGetMyEstablishmentAccountDataForChecks(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            lbNameBank.Text = BankName;
            txtFromBankCheck.Text = AccountNumber;
            MyBankBalanceCheck = Convert.ToDecimal(Balance);
            lbAmountMyEstablishmentAccount2.Text = Balance;
            _FromBankAccountID = AccountID;
            txtAmountCheck.Enabled = true;
           
        }
        private void _HandleErrorMessageForAmountVBankCheak()
        {
            if (txtAmountCheck.Text.Trim() == "")
                return;



            if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
                (Mode == enMode.Update && ((MyBankBalanceCheck + _Check.Amount) < Convert.ToDecimal(txtAmountCheck.Text))))
            {

                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = true;
            }
            else
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            }


        }
        private void rbCheckIsLater_CheckedChanged(object sender, EventArgs e)
        {
            _HandleErrorMessageForAmountVBankCheak();

            lbCheckCashingDate.Visible = true;
            dtCheckCashingDate.Visible = true;
        }

        private void rbCheckIsDone_CheckedChanged(object sender, EventArgs e)
        {
            _HandleErrorMessageForAmountVBankCheak();
            lbCheckCashingDate.Visible = false;
            dtCheckCashingDate.Visible = false;
        }

        private void txtAmountCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private bool ValaditionPayment()
        {

            if (txtToPersonName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم المستفبد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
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
                if ((MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text)))
                {
                    MessageBox.Show("! لا يوجد هذا المبلغ في حسابك البنكي ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
               if(MessageBox.Show(" هل أنت متأكد من أن الشيك قد تم صرفه ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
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
            _Check.SuupplierID = _SuupplierID;
            _Check.FromBankIDForCheck = _FromBankAccountID;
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

            if (_Check.Save())
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void txtAmountCheck_TextChanged(object sender, EventArgs e)
        {

            if (txtAmountCheck.Text.Trim() == "")
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
                return;
            }
            if (!rbCheckIsDone.Checked)
                return;

            if ((Mode == enMode.AddNew && (MyBankBalanceCheck < Convert.ToDecimal(txtAmountCheck.Text))) ||
             (Mode == enMode.Update && ((MyBankBalanceCheck + _Check.Amount) < Convert.ToDecimal(txtAmountCheck.Text))))
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = true;
            }
            else
            {
                lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            }
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Supplier, frmGetNamePerson.enMode.Supplier);
            getNamePerson.DataBack += DataBackEvent1;
            getNamePerson.ShowDialog();
        }
        private void DataBackEvent1(object sender, string PersonType, string Name, int PersonID)
        {
            txtToPersonName.Text = Name; _SuupplierID = (short)PersonID;
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            btnSave_Click(null, null);
           
        }
    }
}
