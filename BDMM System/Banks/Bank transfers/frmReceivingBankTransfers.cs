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
using static BDMM_Buisness.clsSale;

namespace BDMM_System
{
    public partial class frmReceivingBankTransfers : Form
    {
        public frmReceivingBankTransfers(enMode Mode)
        {
            InitializeComponent();
            _Mode = Mode;
        }
        public enum enMode { FromSupplier = 0, PersonalTansfer, FromClient };

        public enMode _Mode = enMode.FromClient;

        private int? _ClientID = 0; 
        private byte _FromBankID = 0;
        short _ToAccountID = 0;
        private decimal _AllAmouunt = 0;
        private short? _FromSupplierID = null;
        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
            txtFromBankCheck.Text = "";
            txtNoteCheak.Text = "";
            txtAmount.Text = ""; 
            lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;
       
        }
        private void frmReceivingBankTransfers_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            switch (_Mode)
            {
                case enMode.FromSupplier:
                    rbFromSupplier.Checked = true;
                    break;
                case enMode.PersonalTansfer:
                    rbPersonalTransfer.Checked = true;
                    break;
                case enMode.FromClient:
                    rbFromClient.Checked = true;
                    break;
                default:
                    break;
            }
        }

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

            //if (txtFromBankCheck.Text.Trim() != "" && txtFromPersonName.Text.Trim() != "")
            //    txtAmount.Enabled = true;
            //else
            //    txtAmount.Enabled = false;
        }

        private void btnGetBanks_Click(object sender, EventArgs e)
        {
            frmSmallerListofBanks frm = new frmSmallerListofBanks();
            frm.DataBack += DataBackEventGetBankForCheck;
            frm.ShowDialog();
        }
        private void DataBackEventGetBankForCheck(object sender, string BankName, byte BamkID)
        {
            lbNameBank.Text = BankName;
            txtFromBankCheck.Text = BankName;
            _FromBankID = BamkID;
            txtAmount.Enabled = true;


            //if (txtFromBankCheck.Text.Trim() != "" && ( (txtFromPersonName.Text.Trim() != "" && rbFromClient.Checked) || rbPersonalTransfer.Checked ))
            //    txtAmount.Enabled = true;
            //else
            //    txtAmount.Enabled = false;
        }
        private bool ValaditionPayment()
        {

            if (rbFromClient.Checked && txtFromPersonName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم العميل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtFromBankCheck.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم البنك", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtToBank.Text.Trim() == "") 
            {
                MessageBox.Show("! الرجاء ادخال الحساب البنكي المحول له", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
           
                return false;
            }

            if (txtAmount.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmount.Focus();
                return false;
            }
            if (rbFromSupplier.Checked && txtFromSupplier.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم المورد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            //if (rbPersonalTransfer.Checked == false && Convert.ToDecimal(txtAmount.Text.Trim()) > _AllAmouunt)
            //{
            //    MessageBox.Show(" المبلغ المحول اكبر من المبلغ اللي عليه , تأكد من المبلغ من فضلك", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    return false;
            //}

            if (MessageBox.Show(" هل أنت متأكد أنك استلمت المبلغ ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;

        }
        private void txtAmountCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;

            if (clsBankAccount.AddNewReceivingBankTransfers(_ClientID, _FromBankID, Convert.ToDecimal(txtAmount.Text.Trim()),_ToAccountID, clsGlobal.CurrentUser.UserID, txtNoteCheak.Text.Trim()
                ,_FromSupplierID)) 
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnGetMyPersonalAccountTransfer_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }

        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBank.Text = AccountNumber;

            _ToAccountID = AccountID;
          
        }


        private void _HandleMode()
        {
            if (rbFromClient.Checked)
            {
                txtFromPersonName.Visible = true;
                btnSearchName.Visible = true;
                lbFromPersonName.Visible = true;
                btnSearchName.Visible = true;


                lbFromSupplier.Visible = false;
                txtFromSupplier.Visible = false;
                btnGetSupplierName.Visible = false;
                lbBalance.Visible = false;
                lbAmountOnSupplier.Visible = false;
                txtFromSupplier.Text = "";


                //if (txtFromPersonName.Text.Trim() == "")
                //{
                //    txtAmount.Enabled = false;
                //}

                _FromSupplierID = null;
            }
            else if (rbPersonalTransfer.Checked)
            {
                txtFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                lbFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                txtFromPersonName.Text = "";
                _ClientID = null;
                _FromSupplierID = null;

                lbFromSupplier.Visible = false;
                txtFromSupplier.Visible = false;
                btnGetSupplierName.Visible = false;
                lbBalance.Visible = false;
                lbAmountOnSupplier.Visible = false;
                txtFromSupplier.Text = "";

            }
            else if (rbFromSupplier.Checked)
            {
                lbAmountOnSupplier.Text = "-";
                txtFromSupplier.Text = "";
                lbFromSupplier.Visible = true;
                txtFromSupplier.Visible = true;
                btnGetSupplierName.Visible = true;
                lbBalance.Visible = true;
                lbAmountOnSupplier.Visible = true;

                txtFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                lbFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                txtFromPersonName.Text = "";
                _ClientID = null;
            }
        }

        private void rbFromClient_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbPersonalTransfer_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbFromSupplier_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void btnGetSupplierName_Click(object sender, EventArgs e)
        {

            frmTransportAdjustments getNamePerson = new frmTransportAdjustments(true);
            getNamePerson.DataBack += DataBackEventGetNameSupplier;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetNameSupplier(object sender, short SupplierID, string SuupplierName, decimal AllAmouunt)
        {
            txtFromSupplier.Text = SuupplierName;
            _FromSupplierID = SupplierID;
            lbAmountOnSupplier.Text = clsFormat.FormatNumberWithCommas(AllAmouunt);
            _AllAmouunt = AllAmouunt;
        }
    }
}
