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
    public partial class frmAddCashPayment : Form
    {
        public frmAddCashPayment(enMode Mode)
        {
            InitializeComponent();
            _Mode = Mode;
        }
         
        public enum enMode { ToSupplier = 0, Custody, ToMyAccBank, Treasury, EmployeeSalaries, Expense, All };

        public enMode _Mode = enMode.ToSupplier;


        short? _ToSupplierID = null;

        short _FromTreasurys = 0;

        short? _ToTreasurys = null;

        short? _ToEmployeeID = null;

        short? _ToMyAccountID = null;

        short? _ExpensesID = null;

        short? _EmployeeIDForCustodyID = null;

        private void _FillTreasuryInComboBox()
        {
            DataTable _dtTreasury = clsTreasury.GetAllTreasury();

            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmFromTreasurys.Items.Add(row["Name"]);
                cmToreasurys.Items.Add(row["Name"]);
            }

            if (cmFromTreasurys.Items.Count > 0)
            {
                cmFromTreasurys.SelectedIndex = 0;
                cmToreasurys.SelectedIndex = 0;

                lbAmountTreasuryFrom.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmFromTreasurys.Text.Trim())));
                lbAmountTreasuryTo.Text = lbAmountTreasuryFrom.Text;
            }
        }
        private void _HandleMode()
        {

            txtToBankAccount.Text = "";
            txtToEmplyeeName.Text = "";
            txtExpense.Text = "";
            txtCustody.Text = "";
 
            txtToSupplierName.Text = "";
            if (rbToSupplier.Checked)
            {
                // Supplier
                lbSupplier.Visible = true;
                txtToSupplierName.Visible = true;
                btnSearchName.Visible = true;

                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTransfer.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                lbAmountBanHardText.Visible = false;
                _ToMyAccountID = null;



                // To another treasurys
                lbToTreasurys.Visible = false;
                cmToreasurys.Visible = false;
                lbAmountCashToHardText.Visible = false;
                lbAmountTreasuryTo.Visible = false;
                _ToTreasurys = null;

                // To Employee
                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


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

            }

            else if (rbToMyAcc.Checked)
            {
                
                // To My Acc
                lbToMyAccBank.Visible = true;
                txtToBankAccount.Visible = true;
                btnGetMyPersonalAccountTransfer.Visible = true;
                lbAmountMyEstablishmentAccount.Visible = true;
                lbAmountBanHardText.Visible = true;

                // Supplier
                lbSupplier.Visible = false;
                txtToSupplierName.Visible = false;
                btnSearchName.Visible = false;
                _ToSupplierID = null;


                // To another treasurys
                lbToTreasurys.Visible = false;
                cmToreasurys.Visible = false;
                lbAmountCashToHardText.Visible = false;
                lbAmountTreasuryTo.Visible = false;
                _ToTreasurys = null;

                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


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

            }
            else if (rbToAnotherTreasury.Checked)
            {



                // To another treasurys
                lbToTreasurys.Visible = true;
                cmToreasurys.Visible = true;
                lbAmountCashToHardText.Visible = true;
                lbAmountTreasuryTo.Visible = true;


                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTransfer.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                lbAmountBanHardText.Visible = false;
                _ToMyAccountID = null;

                // Supplier
                lbSupplier.Visible = false;
                txtToSupplierName.Visible = false;
                btnSearchName.Visible = false;
                _ToSupplierID = null;


                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;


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

            }
            else if (rbEmployeeSalaries.Checked)
            {

                // To Employee

                lbToEmolyee.Visible = true;
                txtToEmplyeeName.Visible = true;
                btnGetEmployee.Visible = true;

                // To another treasurys
                lbToTreasurys.Visible = false;
                cmToreasurys.Visible = false;
                lbAmountCashToHardText.Visible = false;
                lbAmountTreasuryTo.Visible = false;
                _ToTreasurys = null;

                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTransfer.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                lbAmountBanHardText.Visible = false;
                _ToMyAccountID = null;

                // Supplier
                lbSupplier.Visible = false;
                txtToSupplierName.Visible = false;
                btnSearchName.Visible = false;
                _ToSupplierID = null;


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

            }

            else if (rbToExpense.Checked)
            {


                // To Expense
                lbExpense.Visible = true;
                txtExpense.Visible = true;
                btnGetExpense.Visible = true;


                // To another treasurys
                lbToTreasurys.Visible = false;
                cmToreasurys.Visible = false;
                lbAmountCashToHardText.Visible = false;
                lbAmountTreasuryTo.Visible = false;
                _ToTreasurys = null;

                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTransfer.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                lbAmountBanHardText.Visible = false;
                _ToMyAccountID = null;

                // Supplier
                lbSupplier.Visible = false;
                txtToSupplierName.Visible = false;
                btnSearchName.Visible = false;
                _ToSupplierID = null;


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
            }
            else if (rbCustody.Checked)
            {

                // To Custody
                lbCustody.Visible = true;
                btnGetCustody.Visible = true;
                txtCustody.Visible = true;


                // To Expense
                lbExpense.Visible = false;
                txtExpense.Visible = false;
                btnGetExpense.Visible = false;
                _ExpensesID = null;

                // To another treasurys
                lbToTreasurys.Visible = false;
                cmToreasurys.Visible = false;
                lbAmountCashToHardText.Visible = false;
                lbAmountTreasuryTo.Visible = false;
                _ToTreasurys = null;

                // To My Acc
                lbToMyAccBank.Visible = false;
                txtToBankAccount.Visible = false;
                btnGetMyPersonalAccountTransfer.Visible = false;
                lbAmountMyEstablishmentAccount.Visible = false;
                lbAmountBanHardText.Visible = false;
                _ToMyAccountID = null;

                // Supplier
                lbSupplier.Visible = false;
                txtToSupplierName.Visible = false;
                btnSearchName.Visible = false;
                _ToSupplierID = null;


                // To Employee

                lbToEmolyee.Visible = false;
                txtToEmplyeeName.Visible = false;
                btnGetEmployee.Visible = false;
                _ToEmployeeID = null;
            }

        }

        private void txtAmountTransfer_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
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

        private void btnGetMyPersonalAccountTransfer_Click(object sender, EventArgs e)
        {
            frmBanksAccountsList frm = new frmBanksAccountsList(4, "");
            frm.DataBack += DataBackEventGetMyEstablishmentAccountData;
            frm.ShowDialog();
        }
        private void DataBackEventGetMyEstablishmentAccountData(object sender, short AccountID, string AccountNumber, string Balance, string BankName)
        {
            txtToBankAccount.Text = AccountNumber;
            _ToMyAccountID = AccountID;

            lbAmountMyEstablishmentAccount.Text = clsFormat.FormatNumberWithCommas(Convert.ToDecimal(Balance));


            //if (txtFromBankAccount.Text.Trim() != "" && ((txtToPersonName.Visible && txtToPersonName.Text.Trim() != "") || (cmTreasurys.Visible)))
            //    txtAmountTransfer.Enabled = true;
            //else
            //    txtAmountTransfer.Enabled = false;
        }

        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Supplier, frmGetNamePerson.enMode.Supplier);
            getNamePerson.DataBack += DataBackEventGetNameSupplier;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetNameSupplier(object sender, string PersonType, string Name, int PersonID)
        {
            txtToSupplierName.Text = Name;
            _ToSupplierID = (short)PersonID;

            //if (txtFromBankAccount.Text.Trim() != "" && txtToPersonName.Text.Trim() != "")
            //    txtAmountTransfer.Enabled = true;
            //else
            //    txtAmountTransfer.Enabled = false;
        }
        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
            txtNoteCheak.Text = "";
            lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;
             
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
                    rbToAnotherTreasury.Checked = true;
                    break;
                case enMode.EmployeeSalaries:
                    rbEmployeeSalaries.Checked = true;
                    break;
                case enMode.Expense:
                    rbToExpense.Checked = true;
                    break;
                case enMode.All:
                    rbToSupplier.Checked = true;
                    break;
                default:
                    break;
            }

        }

          
        private void frmAddCashPayment_Load(object sender, EventArgs e)
        {
            _FillTreasuryInComboBox();
            _ResetDefualtValues();
        }



        private void rbHandleMode_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }
        private bool ValaditionPayment()
        {

            if (cmFromTreasurys.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال خزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (txtAmountTransfer.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountTransfer.Focus();
                return false;
            }

            if (Convert.ToDecimal(txtAmountTransfer.Text.Trim()) > clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmFromTreasurys.Text.Trim())))
            {
                MessageBox.Show("! المبلغ المراد تحويله أكبر من المبلغ الموجود بالخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountTransfer.Focus();
                return false;
            }



            if (rbToSupplier.Checked && txtToSupplierName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم المورد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

          
            if (rbToMyAcc.Checked && txtToBankAccount.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال رقم حسابك البنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (rbToAnotherTreasury.Checked && cmFromTreasurys.Text.Trim() ==  cmToreasurys.Text.Trim())
            {
                MessageBox.Show("! لا يمكن التحويل الى نفس الخزينة ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            
            if (rbEmployeeSalaries.Checked && txtToEmplyeeName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم الموظف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (rbToExpense.Checked && txtExpense.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال المصروف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (rbCustody.Checked && txtCustody.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم الموظف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (MessageBox.Show(" هل أنت متأكد من عملية التحويل ؟ لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;


            clsCashing _Cashing = new clsCashing();

            _Cashing.Amount = Convert.ToDecimal(txtAmountTransfer.Text.Trim());
            _Cashing.TreasuryID = clsTreasury.GetTreasuryIDByName(cmFromTreasurys.Text.Trim());

            _Cashing.Note = txtNoteCheak.Text.Trim();
            _Cashing.UserID = clsGlobal.CurrentUser.UserID;
            _Cashing.SupplierID = _ToSupplierID;
            _Cashing.ToBankAccID = _ToMyAccountID;

            if(rbToAnotherTreasury.Checked)
            _Cashing.ToTreasuryID = clsTreasury.GetTreasuryIDByName(cmToreasurys.Text.Trim());

            _Cashing.ToEmployeeID = _ToEmployeeID;
            _Cashing.ExpensesID = _ExpensesID;
            _Cashing.EmployeeIDForCustodyID = _EmployeeIDForCustodyID;

            if (_Cashing.Save())
            { 
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void cmFromTreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbAmountTreasuryFrom.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmFromTreasurys.Text.Trim())));
        }

        private void cmToreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {
            lbAmountTreasuryTo.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmToreasurys.Text.Trim())));
        }

        private void btnGetExpense_Click(object sender, EventArgs e)
        {
            frmListExpenses getNamePerson = new frmListExpenses(true);
            getNamePerson.DataBack += DataBackEventGetExpense;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetExpense(object sender, string ExpensesName, short ExpensesID)
        {
            txtExpense.Text = ExpensesName;
            _ExpensesID = (short)ExpensesID;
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

        private void rbCustody_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void rbToExpense_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }
    }
}
