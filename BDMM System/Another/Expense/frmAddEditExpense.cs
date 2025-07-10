using BDMM_Buisness;
using BDMMSystem;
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
    public partial class frmAddEditExpense : Form
    {
        public frmAddEditExpense()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditExpense(short ExpenseID)
        {
            InitializeComponent();
            _ExpenseID = ExpenseID;
            Mode = enMode.Update;
        }
        clsExpense _Expense = new clsExpense();

        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;

        short _ExpenseID = 0;


        private bool ValaditionPayment()
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("اسم المصروف فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (clsExpense.IsExpenseExists(txtName.Text, cmSections.Text))
            {
                if (Mode == enMode.AddNew)
                {
                    MessageBox.Show(" المصروف موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
                else if (txtName.Text != _Expense.Name)
                {
                    MessageBox.Show(" المصروف موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

            }


            return true;
        }


        private void btnSave_Click(object sender, EventArgs e)
        { 
            if (!ValaditionPayment())
                return;

            _Expense.Name = txtName.Text.Trim();

            if(cmSections.SelectedIndex == 0)
                _Expense.Section = string.Empty;
            else
            _Expense.Section = cmSections.Text;

            if (_Expense.Save())
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }

        private void frmAddEditExpense_Load(object sender, EventArgs e)
        {
            DataTable _dtSections = clsSection.GetAllSection();
            foreach (DataRow row in _dtSections.Rows)
                cmSections.Items.Add(row["Name"]);

            if (cmSections.Items.Count > 0)
                cmSections.SelectedIndex = 0;


            if (Mode == enMode.Update)
            {
                _Expense = clsExpense.Find(_ExpenseID);
                txtName.Text = _Expense.Name;
                if (_Expense.Section == null)
                    cmSections.SelectedIndex = 0;
                else
                cmSections.SelectedItem = _Expense.Section;
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }
    }
}
