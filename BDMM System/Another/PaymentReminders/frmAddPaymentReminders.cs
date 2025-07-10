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
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmAddPaymentReminders : Form
    {
        public frmAddPaymentReminders()
        {
            InitializeComponent();
        }
        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
             cbSellType.SelectedIndex = 0;
            dtNextPaymentDate.MinDate = DateTime.Now;

            dtNextPaymentDate.Value = DateTime.Now;
        }

        byte PaymentDeadlineType = 2;

       // Instead of defining a variable for each person
        int PaymentDeadlineID = 0;

        // Date
        private Dictionary<int, string> _arabicMonthNames;

        private void UpdateDateTimePickerDisplay(DateTimePicker dateTimePicker1)
        {

            int month = dateTimePicker1.Value.Month;
            string arabicMonthName = _arabicMonthNames[month];


            string formattedDate = $"{dateTimePicker1.Value.Day}   {arabicMonthName}   {dateTimePicker1.Value.Year}";


            dateTimePicker1.CustomFormat = $"{formattedDate}";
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
        private void DateTimeFordtNextPaymentDate_ValueChanged(object sender, EventArgs e)
        {
            UpdateDateTimePickerDisplay(dtNextPaymentDate);
        }
        private void _FormatDate()
        {


            InitializeArabicMonthNames();

            dtNextPaymentDate.Format = DateTimePickerFormat.Custom;
            dtNextPaymentDate.CustomFormat = "dd   MMMM   yyyy";

            dtNextPaymentDate.ValueChanged += DateTimeFordtNextPaymentDate_ValueChanged;
            UpdateDateTimePickerDisplay(dtNextPaymentDate);


             
        }
        private void frmAddPaymentReminders_Load(object sender, EventArgs e)
        {
            Thread t1 = new Thread(_FormatDate);
            t1.Start();

            _ResetDefualtValues();
        }

        private void txtAmountTransfer_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }


        private void rbExpense_CheckedChanged(object sender, EventArgs e)
        {
            txtTo.Text = "";
            txtAmountTransfer.Text = "";
            txtNote.Text = "";
            lbTo.Visible = true;
            txtTo.Visible = true;
            btnGetPerson.Visible = true;
            label26.Visible = true;



            if (rbToSupplier.Checked)
            {
                lbTo.Text = "المورد";
                PaymentDeadlineType = 2;
            }
            else if (rbClient.Checked)
            {
                lbTo.Text = "العميل";
                PaymentDeadlineType = 1;
            }
            else if (rbEmployee.Checked)
            {
                lbTo.Text = "الموظف";
                PaymentDeadlineType = 4;
            }

            else if (rbExpense.Checked)
            {
                lbTo.Text = "المصروف";
                PaymentDeadlineType = 3;
            }
            else
            {
                lbTo.Visible = false;
                txtTo.Visible = false;
                btnGetPerson.Visible = false;
                label26.Visible = false;
                PaymentDeadlineType = 5;
            }



        }

        // 1 - client |  2 - Supplier | 3 - Expenses  |   Employee = 4 |  Another = 5

        private void btnGetPerson_Click(object sender, EventArgs e)
        {
            if (rbToSupplier.Checked)
            {
                frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Supplier);
                getNamePerson.DataBack += DataBackEventGetEmployeeForCustdy;
                getNamePerson.ShowDialog();

            }
            else if (rbClient.Checked)
            {
                frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Client);
                getNamePerson.DataBack += DataBackEventGetEmployeeForCustdy;
                getNamePerson.ShowDialog();
            }
            else if (rbEmployee.Checked)
            {
                frmGetNamePerson getNamePerson = new frmGetNamePerson(frmGetNamePerson.enMode.Employees);
                getNamePerson.DataBack += DataBackEventGetEmployeeForCustdy;
                getNamePerson.ShowDialog();
            }
            else if (rbExpense.Checked)
            {
                frmListExpenses getNamePerson = new frmListExpenses(true);
                getNamePerson.DataBack += DataBackEventGetExpense;
                getNamePerson.ShowDialog();
            }
        }
        private void DataBackEventGetEmployeeForCustdy(object sender, string PersonType, string Name, int PersonID)
        {
            txtTo.Text = Name;

            PaymentDeadlineID =  PersonID;
        }
        private void DataBackEventGetExpense(object sender, string ExpensesName, short ExpensesID)
        {
            txtTo.Text = ExpensesName;
            PaymentDeadlineID = ExpensesID;
        }


        private bool ValaditionPayment()
        { 

            if (txtAmountTransfer.Text.Trim() == "")
            {
                MessageBox.Show("! الرجاء ادخال مبلغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtAmountTransfer.Focus();
                return false;
            }

            if (rbAnother.Checked) 
            {
                if (txtNote.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال ملاحظات لكي لا تنسى الجهة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (txtTo.Text.Trim() == "")
                {
                    MessageBox.Show("! الرجاء ادخال الجهة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            } 
            if (MessageBox.Show(" هل أنت متأكد من التذكير ؟ ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValaditionPayment())
                return;

            if (clsUser.AddNewPaymentReminders(Convert.ToDecimal(txtAmountTransfer.Text.Trim()), PaymentDeadlineType,PaymentDeadlineID,dtNextPaymentDate.Value,
                 (cbSellType.SelectedIndex == 0 ? false : true), clsGlobal.CurrentUser.UserID, txtNote.Text))
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void cbSellType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSellType.SelectedIndex == 0)
            {
                rbClient.Enabled = false;
                rbToSupplier.Enabled = true;
                rbEmployee.Enabled = true;
                rbExpense.Enabled = true;
            }
            else
            {
                rbEmployee.Enabled = false;
                rbExpense.Enabled = false;
                rbClient.Enabled = true;
                rbAnother.Enabled = true;
            }
        }
    }
}
