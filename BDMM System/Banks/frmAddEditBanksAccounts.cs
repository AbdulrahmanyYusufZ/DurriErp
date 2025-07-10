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
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditBanksAccounts : Form
    {
        public frmAddEditBanksAccounts()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditBanksAccounts(short ClientID , string PersonType)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _AccountID = ClientID;
            _PersonType = PersonType;
        }
        string _PersonType = "";
        short _AccountID = -1;
        clsBankAccount _Account;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        DataTable _dtPersons;

        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbSection.SelectedIndex = 0;
            txtAccountNumber.Text = "";
            txtIBAN.Text = "";
            _FillBanksNameInComoboBox();

            if (Mode == enMode.AddNew)
                _Account = new clsBankAccount();
            else
                _Account = clsBankAccount.Find(_AccountID);
        }

        private void _LoadData()
        {
            cbSection.SelectedItem = _PersonType;
            cmBanks.Text = _Account.BankName;
            ckPersonalOrNo.Checked = _Account.IsAccountPersonal;
            txtAccountNumber.Text = _Account.AccountNumber;
            txtIBAN.Text = _Account.IBAN;
            txtInitialBalance.Text = _Account.Balance.ToString();
            cbName.SelectedItem = _Account.PersonName;
            txtInitialBalance.Visible = false;
        }

        private void frmAddEditBanksAccounts_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void ckPersonalOrNo_CheckedChanged(object sender, EventArgs e)
        {
            if (cbSection.SelectedIndex != 0 && ckPersonalOrNo.Checked)
            {
                MessageBox.Show("حساب المنشأة يكون للموظفين فقط","",MessageBoxButtons.OK,MessageBoxIcon.Warning);
                ckPersonalOrNo.Checked = false;
                return;
            }

            if (Mode == enMode.Update && _AccountID != -1)
                return;


            if (ckPersonalOrNo.Checked )
            {
                txtInitialBalance.Visible = true;
                lbInitialBalanceName.Visible = true;
                if (txtInitialBalance.Text.Trim() == "")
                    txtInitialBalance.Text= "0";
            }
            else
            {
                txtInitialBalance.Visible = false;
                lbInitialBalanceName.Visible = false;
            }
        }
        private void _FillBanksNameInComoboBox()
        {
            DataTable dtClient = clsBankAccount.GetAllNameBanks();
            cmBanks.Items.Clear();
            foreach (DataRow row in dtClient.Rows)
            {
                cmBanks.Items.Add(row["Name"]);
            }
            if (cmBanks.Items.Count > 0)
                cmBanks.SelectedIndex = 0;
        }
        private void _FillEmployeesNameInComoboBox()
        {
            DataTable dtEmployees = clsEmployee.GetAllEmployeeNameAndIDOnly();
            cbName.Items.Clear();
            foreach (DataRow row in dtEmployees.Rows)
            {
                cbName.Items.Add(row["Name"]);
            }
            if (cbName.Items.Count > 0)
                cbName.SelectedIndex = 0;
        }
        private void _FillClientNameInComoboBox()
        {
            DataTable dtClient = clsClient.GetAllClientBNameAndIDOnly();
            cbName.Items.Clear();
            foreach (DataRow row in dtClient.Rows)
            {
                cbName.Items.Add(row["Name"]);
            }
            if (cbName.Items.Count > 0)
                cbName.SelectedIndex = 0;
        }
        private void _FillSupplierNameInComoboBox()
        {
            DataTable dtSupplier = clsSupplier.GetAllSupplierBNameAndIDOnly();
            cbName.Items.Clear();
            foreach (DataRow row in dtSupplier.Rows)
            {
                cbName.Items.Add(row["Name"]);
            }
            if (cbName.Items.Count > 0)
                cbName.SelectedIndex = 0;
        }
        

        private void cbSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSection.SelectedIndex == 0)
            {
                _FillEmployeesNameInComoboBox();
                return;
            }
            else if (cbSection.SelectedIndex == 1)
            {
                _FillClientNameInComoboBox();
            }
            else
            {
                _FillSupplierNameInComoboBox();
            }

            ckPersonalOrNo.Checked = false;
            txtInitialBalance.Visible = false;
            lbInitialBalanceName.Visible = false;
        }
        private void DataBackEvent1(object sender, string PersonType , string Name, int PersonID)
        {
            cbSection.SelectedItem = PersonType;
            cbName.SelectedItem = Name;
        }
        private void btnSearchName_Click(object sender, EventArgs e)
        {
            frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.All, frmGetNamePerson.enMode.Client);
            getNamePerson. DataBack += DataBackEvent1;
            getNamePerson.ShowDialog();
        }
        private bool _ValidationExsit()
        {
            if (Mode == enMode.AddNew)
            {

                if (clsBankAccount.IsAccountnNumberExists(txtAccountNumber.Text.Trim(), cmBanks.Text))
                {
                    MessageBox.Show(" ! رقم الحساب موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (clsBankAccount.IsIBANExists(txtIBAN.Text.Trim()))
                {
                    MessageBox.Show(" ! موجود بالفعل IBAN", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

            }
            else
            {
                if (clsBankAccount.IsAccountnNumberExists(txtAccountNumber.Text.Trim(), cmBanks.Text) && txtAccountNumber.Text != _Account.AccountNumber)
                {
                    MessageBox.Show(" ! رقم الحساب موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                if (clsBankAccount.IsIBANExists(txtIBAN.Text.Trim()) && txtIBAN.Text != _Account.IBAN)
                {
                    MessageBox.Show(" ! موجود بالفعل IBAN", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            return true;
        }
        private bool _ValidationTextBox()
        {

            if (cmBanks.Text == "")
            {
                MessageBox.Show(" ! اسم البنك فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (cbName.Text == "")
            {
                MessageBox.Show(" ! الاسم فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtAccountNumber.Text.Trim() == "")
            {
                MessageBox.Show(" ! رقم الحساب فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAccountNumber.Focus();
                return false;
            }
            if(txtAccountNumber.Text.Count() < 10 )
            {
                MessageBox.Show(" ! رقم الحساب  قصير", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAccountNumber.Focus();
                return false;
            }

            if (txtIBAN.Text.Count() < 24)
            {
                MessageBox.Show("رقم IBAN يجب ان يتكون من 24 رقم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtIBAN.Focus();
                return false;
            }

            return _ValidationExsit();

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValidationTextBox())
                return;

            _Account.BankName = cmBanks.Text;
            _Account.PersonName = cbName.Text;
            _Account.AccountNumber = txtAccountNumber.Text.Trim();
            _Account.IBAN = txtIBAN.Text.Trim();
            _Account.IsAccountPersonal = ckPersonalOrNo.Checked;
            if (Mode == enMode.AddNew)
                _Account.Balance = ckPersonalOrNo.Checked ? Convert.ToDecimal(txtInitialBalance.Text.Trim()) : -1;
            else
                _Account.Balance = txtInitialBalance.Text.Trim() == "" ? -1 : Convert.ToDecimal(txtInitialBalance.Text.Trim());

            if (_Account.Save())
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
                Mode = enMode.Update;
            }
            else
            {
                MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtInitialBalance_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtAccountNumber_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
    }
}