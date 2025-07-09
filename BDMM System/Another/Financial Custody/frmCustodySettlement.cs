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
    public partial class frmCustodySettlement : Form
    {
        public frmCustodySettlement(int CustodyID,decimal  TotalAmount)
        {
            InitializeComponent();
            _CustodyID = CustodyID;
            _TotalAmount = TotalAmount;
            _ReminingAmount = _TotalAmount;
            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(TotalAmount);
        }
        int _CustodyID = -1;
        decimal _TotalAmount = 0;
        decimal _ReminingAmount = 0;
        short? _ToAccountID = 0;
        byte? _ToBankID = 0;
        clsFinancialCustody _Custody;

        private void btnGetExpenses_Click(object sender, EventArgs e)
        {
            frmListExpenses getNamePerson = new frmListExpenses(true,true);
            getNamePerson.DataBack += DataBackEventGetExpense;
            getNamePerson.ShowDialog();
        }
        private void DataBackEventGetExpense(object sender, string ExpensesName, short ExpensesID)
        {
            dgvExpensesList.Rows.Add(ExpensesID.ToString(),ExpensesName, "","");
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
        private void FormatTotalPrice()
        {
            _ReminingAmount = _TotalAmount - CalculateColumnSum(dgvExpensesList, 2);

            if (txtAmountCash.Text.Trim() != "")
                _ReminingAmount -= Convert.ToDecimal(txtAmountCash.Text.Trim());
            
            if (txtAmountBank.Text.Trim() != "")
                _ReminingAmount -= Convert.ToDecimal(txtAmountBank.Text.Trim());


            lbTotalPrice.Text = clsFormat.FormatNumberWithCommas(_ReminingAmount);
            if (_ReminingAmount == 0)
                lbTotalPrice.ForeColor = Color.Gray;
            else if (_ReminingAmount > 0)
                lbTotalPrice.ForeColor = Color.Green;
            else
                lbTotalPrice.ForeColor = Color.Red;

        }
        private void _FillTreasuryInComboBox()
        {
            DataTable _dtTreasury = clsTreasury.GetAllTreasury();

            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmToTreasurys.Items.Add(row["Name"]);
                cmToTreasurys.Items.Add(row["Name"]);
            }

            if (cmToTreasurys.Items.Count > 0)
            {
                cmToTreasurys.SelectedIndex = 0;
                cmToTreasurys.SelectedIndex = 0;
                lbAmountTreasuryTo.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim())));
            }
        }

        private void frmCustodySettlement_Load(object sender, EventArgs e)
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _FillTreasuryInComboBox();
            dgvExpensesList.Columns[0].Visible = false; dgvExpensesList.Columns[1].ReadOnly = true;
            _Custody = new clsFinancialCustody();
        }

        private void اضافةمصروفجديدToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListExpenses getNamePerson = new frmListExpenses(true, true);
            getNamePerson.DataBack += DataBackEventGetExpense;
            getNamePerson.ShowDialog();
        }

        private void ToolDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvExpensesList.Rows.Count != 0)
            {
                dgvExpensesList.Rows.Remove(dgvExpensesList.CurrentRow);
                FormatTotalPrice();
            }
        }

      
        private void dgvExpensesList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.RowIndex >= 0)
            {
                FormatTotalPrice();

                return;
            }
        }

        private void dgvExpensesList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            FormatTotalPrice();
        }

        public bool _ValadationInvoiceAmount()
        {

            if (dgvExpensesList.Rows.Count == 0 && chReturnToTreasury.Checked == false && chReturnToAccBank.Checked == false)
            {
                MessageBox.Show("لا يوجد أي بيانات", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            foreach (DataGridViewRow row in dgvExpensesList.Rows)
            {
                if (string.IsNullOrEmpty(row.Cells[2].Value?.ToString())
                   )
                {
                    MessageBox.Show($"المبلغ فارغ عند المصروف {row.Cells[1].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvExpensesList.CurrentCell = dgvExpensesList.Rows[row.Index].Cells[1];
                    return false;
                }

                if (!decimal.TryParse(row.Cells[2].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط, الخطأ عند المصروف {row.Cells[1].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvExpensesList.CurrentCell = dgvExpensesList.Rows[row.Index].Cells[2];
                    return false;
                }
             }

            if (_ReminingAmount < 0)
            {
                MessageBox.Show($"المبلغ اكثر من مبلغ العهدة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (chReturnToTreasury.Checked && txtAmountCash.Text.Trim() == "")
            {
                MessageBox.Show($"الرجاء اضافة الخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (chReturnToAccBank.Checked && txtToBankAcc.Text.Trim() == "" )
            {
                MessageBox.Show($"الرجاء اضافة حساب بنكي", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (chReturnToAccBank.Checked && txtFromBank.Text.Trim() == "")
            {
                MessageBox.Show($"الرجاء اضافة البنك المحول منه", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (MessageBox.Show(" هل أنت متأكد من العملية ؟ لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;
        }


        private string _GetTheEntireInvoice()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvExpensesList.Rows)
            {
                if (!row.IsNewRow)
                {
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("//")  // ExpenseID 
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("//")  // AmountID
                      .Append(row.Cells[3].Value?.ToString() ?? string.Empty).Append("@@"); // Note
                }
            }
            return sb.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValadationInvoiceAmount())
                return;
            _Custody.ExpensesListString = _GetTheEntireInvoice();
            _Custody.CustodyID = _CustodyID;
            _Custody.RowsCount = (short)dgvExpensesList.Rows.Count;


            _Custody.UserID = clsGlobal.CurrentUser.UserID;
            _Custody.RemainingAmount = _ReminingAmount;

            if (chReturnToTreasury.Checked)
            {
                _Custody.AmountCash = Convert.ToDecimal(txtAmountCash.Text.Trim());
                _Custody.TreasuryID = (byte)clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim());
            }
            else
            {
                _Custody.AmountCash = null;
                _Custody.TreasuryID = null;
            }
            if (chReturnToAccBank.Checked)
            {
                _Custody.AmountBank = Convert.ToDecimal(txtAmountBank.Text.Trim()); ;
                _Custody.ToBankAccountID = _ToAccountID;
                _Custody.FromBankID = clsBankAccount.GetBankIDByName(txtFromBank.Text.Trim());
            }
            else
            {
                _Custody.AmountBank = null;
                _Custody.ToBankAccountID = null;
                _Custody.FromBankID = null;
            }



            if (_Custody.Save())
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
            txtToBankAcc.Text = AccountNumber;
            _ToAccountID = AccountID;
            txtFromBank.Text = BankName;
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private void chReturnToTreasury_CheckedChanged(object sender, EventArgs e)
        {
            if (!chReturnToTreasury.Checked)
            {
                txtAmountCash.Text = "";
                FormatTotalPrice();
                return;

            }
            txtAmountCash.Enabled = true;

            if (_TotalAmount > 0 && chReturnToTreasury.Checked)
                txtAmountCash.Text = _ReminingAmount.ToString();
        }

        private void chReturnToAccBank_CheckedChanged(object sender, EventArgs e)
        {
            if (!chReturnToAccBank.Checked)
            {
                txtAmountBank.Text = "";
                txtToBankAcc.Text = "";
                FormatTotalPrice();
                txtFromBank.Text = "";
                return;
            }
            txtAmountBank.Enabled = true;

            if (_TotalAmount > 0)
                txtAmountBank.Text = _ReminingAmount.ToString();
        }

        private void txtAmountCash_TextChanged(object sender, EventArgs e)
        {
            FormatTotalPrice();
        }

        private void txtAmountBank_TextChanged(object sender, EventArgs e)
        {
            FormatTotalPrice();
        }

        private void btnGetBanks_Click(object sender, EventArgs e)
        {
            frmSmallerListofBanks frm = new frmSmallerListofBanks();
            frm.DataBack += DataBackEventGetBankForCheck;
            frm.ShowDialog();
        }
        private void DataBackEventGetBankForCheck(object sender, string BankName, byte BankID)
        {
            txtFromBank.Text = BankName;
            _ToBankID = BankID;
        }
    }
    
}
