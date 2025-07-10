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

    public partial class frmReceiveCashing : Form
    {
        public frmReceiveCashing(enMode Mode)
        {
            InitializeComponent();
            _Mode = Mode;
        }
        public enum enMode { FromSupplier = 0, PersonalTansfer, FromClient};

        public enMode _Mode = enMode.FromClient;


        private int? _ClientID = 0;
        private short? _FromSupplierID = null;
        private decimal _AllAmouunt = 0;
        private void _FillTreasuryInComboBox()
        {
            DataTable _dtTreasury = clsTreasury.GetAllTreasury();

            foreach (DataRow row in _dtTreasury.Rows)
            {
                cmToTreasurys.Items.Add(row["Name"]);
            }

            if (cmToTreasurys.Items.Count > 0)
            {
                cmToTreasurys.SelectedIndex = 0;

                lbAmountTreasuryTo.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim())));
            }
        }

        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
            txtNoteCheak.Text = "";
            txtAmount.Text = "";
            lbUserName.Text = clsGlobal.CurrentUser.EmployeeInfo.PersonInfo.Name;
        }

        private void frmReceiveCashing_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            _FillTreasuryInComboBox();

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

        private void txtAmountCheck_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private void txtFromPersonName_TextChanged(object sender, EventArgs e)
        {
            lbAmountTreasuryTo.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim())));
        }
        private void _HandleMode()
        {
             txtFromPersonName.Text = "";   txtFromSupplier.Text = "";
            if (rbFromClient.Checked)
            {

                txtFromPersonName.Visible = true;
                btnSearchName.Visible = true;
                lbFromPersonName.Visible = true;
                btnSearchName.Visible = true;
                _FromSupplierID = null;


                lbFromSupplier.Visible = false;
                txtFromSupplier.Visible = false;
                btnGetSupplierName.Visible = false;
                lbBalance.Visible = false;
                lbAmountOnSupplier.Visible = false;


                
            }
            else if (rbPersonalTransfer.Checked)
            {

                txtFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                lbFromPersonName.Visible = false;
                btnSearchName.Visible = false;


                lbFromSupplier.Visible = false;
                txtFromSupplier.Visible = false;
                btnGetSupplierName.Visible = false;
                lbBalance.Visible = false;
                lbAmountOnSupplier.Visible = false;



                _ClientID = null;
                _FromSupplierID = null;
            }

            else if (rbFromSupplier.Checked)
            {

                lbFromSupplier.Visible = true;
                txtFromSupplier.Visible = true;
                btnGetSupplierName.Visible = true;
                lbBalance.Visible = true;
                lbAmountOnSupplier.Visible = true;

                txtFromPersonName.Visible = false;
                btnSearchName.Visible = false;
                lbFromPersonName.Visible = false;
                btnSearchName.Visible = false;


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
        private bool ValaditionPayment()
        {

            if (rbFromClient.Checked && txtFromPersonName.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال اسم العميل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmToTreasurys.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال الخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            if (rbFromSupplier.Checked && Convert.ToDecimal(txtAmount.Text.Trim()) > _AllAmouunt)
            {
                MessageBox.Show(" المبلغ المحول اكبر من المبلغ اللي عليه , تأكد من المبلغ من فضلك", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (MessageBox.Show(" هل أنت متأكد أنك استلمت المبلغ ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;


        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;


            if (clsCashing.AddNewReceivingCashingSpecified(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim()),
                txtNoteCheak.Text.Trim(), Convert.ToDecimal(txtAmount.Text.Trim())
               , clsGlobal.CurrentUser.UserID, _ClientID , _FromSupplierID))
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void rbFromSupplier_CheckedChanged(object sender, EventArgs e)
        {
            _HandleMode();
        }

        private void frmReceiveCashing_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (!ValaditionPayment())
                    return;


                if (clsCashing.AddNewReceivingCashingSpecified(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim()),
                    txtNoteCheak.Text.Trim(), Convert.ToDecimal(txtAmount.Text.Trim())
                   , clsGlobal.CurrentUser.UserID, _ClientID, _FromSupplierID))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cmToTreasurys_SelectedIndexChanged(object sender, EventArgs e)
        {

            lbAmountTreasuryTo.Text = clsFormat.FormatNumberWithCommas(clsTreasury.GetBalanceInTreasuryByID(clsTreasury.GetTreasuryIDByName(cmToTreasurys.Text.Trim())));
        }
    }
}

