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

namespace BDMM_System
{
    public partial class frmBankTransferTo : Form
    {
        public frmBankTransferTo(enMode Mode)
        {
            InitializeComponent();
            _Mode = Mode;
        }

        public  enum enMode { ToSupplier  = 0 , Custody , ToMyAccBank , Treasury , EmployeeSalaries , Expense , All };

        public enMode _Mode = enMode.ToSupplier;

        short? _SupplierID = null;

        short _FromAccountID = 0;

        decimal? _BalanceInMyAccount = null;

        short? _Treasury = null;

        short? _ExpensesID = null;

        short? _EmployeeIDForCustodyID = null;

        short? _ToEmployeeID = null;

        short? _ToMyAccountID = null;

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Supplier, frmGetNamePerson.enMode.Supplier);
            getNamePerson.DataBack += DataBackEventGetNameSupplier;
            getNamePerson.ShowDialog();
        }

        private void DataBackEventGetNameSupplier(object sender, string PersonType, string Name, int PersonID)
        {
            txtToPersonName.Text = Name;
            _SupplierID = (short)PersonID;
            
            //if (txtFromBankAccount.Text.Trim() != "" && txtToPersonName.Text.Trim() != "")
            //    txtAmountTransfer.Enabled = true;
            //else
            //    txtAmountTransfer.Enabled = false;
        }

        private void btnGetMyPersonalAccountTransfer_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }
        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtFromBankAccount.Text = AccountNumber;
            _FromAccountID = AccountID;
            _BalanceInMyAccount = Convert.ToDecimal(Balance);

            lbAmountMyEstablishmentAccount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(Balance));


            //if (txtFromBankAccount.Text.Trim() != "" && ((txtToPersonName.Visible && txtToPersonName.Text.Trim() != "") || (cmTreasurys.Visible ) ) )
            //    txtAmountTransfer.Enabled = true;
            //else
            //    txtAmountTransfer.Enabled = false;
        }

        private void txtAmountCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }
        private bool ValaditionPayment()
        {
            if (txtFromBankAccount.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال رقم حسابك البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtAmountTransfer.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountTransfer.Focus();
                return false;
            }
            if (Convert.ToDecimal(txtAmountTransfer.Text.Trim()) > _BalanceInMyAccount)
            {
                MessageBox.Show("! المبلغ المراد تحويله أكبر من الرصيد بالحساب", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountTransfer.Focus();
                return false;
            }

            if (rbToSupplier.Checked && txtToPersonName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم المورد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (rbTreasury.Checked && cmTreasurys.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال خزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (rbCustody.Checked && txtCustody.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم الموظف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            if (rbExpense.Checked && txtExpense.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال المصروف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (rbToMyAcc.Checked && txtToBankAccount.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال رقم حسابك البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (rbToMyAcc.Checked && txtToBankAccount.Text.Trim() == txtFromBankAccount.Text.Trim())
            {
                MessageBox.Show("! لا يمكنك التحويل لنفس الحساب", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (MessageBox.Show(" هل أنت متأكد من عملية التحويل ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;


            if (clsBankAccount.AddNewBankTransferToSpecified(Convert.ToDecimal(txtAmountTransfer.Text.Trim()), _FromAccountID, clsGlobal.CurrentUser.UserID, _Treasury, _ExpensesID, _SupplierID, _EmployeeIDForCustodyID, _ToEmployeeID, _ToMyAccountID ,txtNoteCheak.Text.Trim()))
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }


        private void _HandleMode()
        {





            if (rbToSupplier.Checked)
            {
                btnSearchName.Visible = true;
                txtToPersonName.Visible = true;
                lbSupplier.Visible = true;
                txtToPersonName.Text = "";
                cmTreasurys.Visible = false;
                lbAmountCashHardText.Visible = false;
                lbAmountTreasury.Visible = false;
                lbTreasurys.Visible = false;
                _Treasury = null;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;

                // To Custody
                lbCustody.Visible = false;
                btnGetCustody.Visible = false;
                txtCustody.Visible = false;
                _EmployeeIDForCustodyID = null;

                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTo.Visible = false;
                lbAmountMyEstablishmentAccountTo.Visible = false;
                lbHardEstablishmentAccount.Visible = false;
                _ToMyAccountID = null;

            }
            else if (rbTreasury.Checked)
            {
                // Treasury
                cmTreasurys.Visible = true;
                lbAmountCashHardText.Visible = true;
                lbAmountTreasury.Visible = true;
                lbTreasurys.Visible = true;

                // Supplier
                btnSearchName.Visible = false;
                txtToPersonName.Visible = false;
                lbSupplier.Visible = false;
                _SupplierID = null;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;


                // To Custody
                lbCustody.Visible = false;
                btnGetCustody.Visible = false;
                txtCustody.Visible = false;
                _EmployeeIDForCustodyID = null;


                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTo.Visible = false;
                lbAmountMyEstablishmentAccountTo.Visible = false;
                lbHardEstablishmentAccount.Visible = false;
                _ToMyAccountID = null;

            }
            else if (rbExpense.Checked)
            {
                // To Expense
                lbExpense.Visible = true;
                txtExpense.Visible = true; txtExpense.Text = "";
                btnGetExpense.Visible = true;


                btnSearchName.Visible = false;
                txtToPersonName.Visible = false;
                lbSupplier.Visible = false;
                _SupplierID = null;

                cmTreasurys.Visible = false;
                lbAmountCashHardText.Visible = false;
                lbAmountTreasury.Visible = false;
                lbTreasurys.Visible = false;
                _Treasury = null;

                // To Custody
                lbCustody.Visible = false;
                btnGetCustody.Visible = false;
                txtCustody.Visible = false;
                _EmployeeIDForCustodyID = null;

                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTo.Visible = false;
                lbAmountMyEstablishmentAccountTo.Visible = false;
                lbHardEstablishmentAccount.Visible = false;
                _ToMyAccountID = null;

            }
            else if (rbCustody.Checked)
            {

                // To Custody
                lbCustody.Visible = true;
                btnGetCustody.Visible = true;
                txtCustody.Visible = true;
                txtCustody.Text = "";

                // Treasury
                cmTreasurys.Visible = false;
                lbAmountCashHardText.Visible = false;
                lbAmountTreasury.Visible = false;
                lbTreasurys.Visible = false;
                _Treasury = null;


                // Supplier
                btnSearchName.Visible = false;
                txtToPersonName.Visible = false;
                lbSupplier.Visible = false;
                _SupplierID = null;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;

                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTo.Visible = false;
                lbAmountMyEstablishmentAccountTo.Visible = false;
                lbHardEstablishmentAccount.Visible = false;
                _ToMyAccountID = null;


            }
            else if (rbEmployeeSalaries.Checked)
            {


                // To Employee

                lbToEmolyee.Visible = true;
                txtToEmplyeeName.Visible = true;
                btnGetEmployee.Visible = true;
                txtToEmplyeeName.Text = "";
  
                // To Custody
                lbCustody.Visible = false;
                btnGetCustody.Visible = false;
                txtCustody.Visible = false;
                _EmployeeIDForCustodyID = null;

                // Treasury
                cmTreasurys.Visible = false;
                lbAmountCashHardText.Visible = false;
                lbAmountTreasury.Visible = false;
                lbTreasurys.Visible = false;
                _Treasury = null;


                // Supplier
                btnSearchName.Visible = false;
                txtToPersonName.Visible = false;
                lbSupplier.Visible = false;
                _SupplierID = null;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTo.Visible = false;
                lbAmountMyEstablishmentAccountTo.Visible = false;
                lbHardEstablishmentAccount.Visible = false;
                _ToMyAccountID = null;


            }
            else if (rbToMyAcc.Checked)
            {
                // To My Acc
                lbToMyAccBank.Visible = true;
                txtToBankAccount.Visible = true;
                txtToBankAccount.Text = "";
                btnGetMyPersonalAccountTo.Visible = true;
                lbAmountMyEstablishmentAccountTo.Visible = true;
                lbHardEstablishmentAccount.Visible = true;


                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


                // To Custody
                lbCustody.Visible = false;
                btnGetCustody.Visible = false;
                txtCustody.Visible = false;
                _EmployeeIDForCustodyID = null;

                // Treasury
                cmTreasurys.Visible = false;
                lbAmountCashHardText.Visible = false;
                lbAmountTreasury.Visible = false;
                lbTreasurys.Visible = false;
                _Treasury = null;


                // Supplier
                btnSearchName.Visible = false;
                txtToPersonName.Visible = false;
                lbSupplier.Visible = false;
                _SupplierID = null;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;



            }
        }

        private void rbToSupplier_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbTreasury_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }
        private void _FillTreasuryInComboBox()
        {
            DataTable _dtTreasury = clsTreasury.GetAllTreasury();

            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmTreasurys.Items.Add(row["Name"]);
            }

            if (cmTreasurys.Items.Count > 0)
            {
                cmTreasurys.SelectedIndex = 0;
            }

        }
        private void _ResetDefualtValues()
        {
            //    lbNameBank.Text = "";
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
            txtNoteCheak.Text = "";
            lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;
           
        }
        private void frmBankTransferTo_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            _FillTreasuryInComboBox();

            switch (_Mode)
            {
                case enMode.ToSupplier:
                    rbToSupplier.Checked = true;
                    break;
                case enMode.Custody:
                    rbCustody.Checked = true;
                    break;
                case enMode.ToMyAccBank:
                    rbToMyAcc.Checked = true;
                    break;
                case enMode.Treasury:
                    rbTreasury.Checked = true;
                    break;
                case enMode.EmployeeSalaries:
                    rbEmployeeSalaries.Checked = true;
                    break;
                case enMode.Expense:
                    rbExpense.Checked = true;
                    break;
                case enMode.All:
                    rbToSupplier.Checked = true;
                    break;
                default:
                    break;
            }
            _HandleMode();
        }

        private void cmTreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {
            _Treasury = clsTreasury.GetTreasuryIDByName(cmTreasurys.Text.Trim());
            lbAmountTreasury.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmTreasurys.Text)));
        }


        private void DataBackEventGetExpense(object sender, string ExpensesName, short ExpensesID)
        {
            txtExpense.Text = ExpensesName;
            _ExpensesID = (short)ExpensesID;
        }

        private void btnGetExpense_Click(object sender, EventArgs e)
        {
            frmListExpenses getNamePerson = new frmListExpenses(true);
            getNamePerson.DataBack += DataBackEventGetExpense;
            getNamePerson.ShowDialog();
        }

        private void rbCustody_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void btnGetCustody_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Employees);
            getNamePerson.DataBack += DataBackEventGetEmployeeForCustdy;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetEmployeeForCustdy(object sender, string PersonType, string Name, int PersonID)
        {
            txtCustody.Text = Name;
            _EmployeeIDForCustodyID = (short)PersonID;
        }


        private void btnGetEmployee_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Employees);
            getNamePerson.DataBack += DataBackEvent1;
            getNamePerson.ShowDialog();
        }
        private void DataBackEvent1(object sender, string PersonType, string Name, int PersonID)
        {
            txtToEmplyeeName.Text = Name;
            _ToEmployeeID = (short)PersonID;
        }

        private void rbEmployeeSalaries_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void btnGetMyPersonalAccountTo_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountDataTo;
            frm.ShowDialog();
        }
        private void DataBackEventGetMyEstablishmentAccountDataTo(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBankAccount.Text = AccountNumber;
            _ToMyAccountID = AccountID;

            lbAmountMyEstablishmentAccountTo.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(Balance));

        }

        private void rbToMyAcc_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbExpense_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }
    }
}