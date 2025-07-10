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
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditBankLocation : Form
    {
        public frmAddEditBankLocation(string BankName)
        {
            InitializeComponent();
            Mode = enMode.AddNew; 
            _BankName = BankName;

        }
        public frmAddEditBankLocation(string BankName,short BankLocationID,string BranchName , string Location)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _BankLocationID = BankLocationID;
            _BankName = BankName;
            _BranchName = BranchName;
             _Location = Location;
        }


        short _BankLocationID = -1;
        string _BankName = "";
        string _BranchName = "";
        string _Location = "";
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtBranchName.Text = "";
            txtLocation.Text = "";
        }

        private void _LoadData()
        {
            txtBranchName.Text = _BranchName;
            txtLocation.Text = _Location;
        }

        private void frmAddEditBankLocation_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }
        private bool _Valadition()
        {

            if (txtBranchName.Text.Trim() == "")
            {
                MessageBox.Show(" ! الاسم فارغ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBranchName.Focus();
                return false;
            }


            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_Valadition())
                return;


            if (Mode == enMode.AddNew)
            {
                if (clsBankAccount.AddNewBankBranchName(_BankName,txtBranchName.Text.Trim() ,txtLocation.Text.Trim()))
                {
                    Mode = enMode.Update;
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            else
            {
                if (clsBankAccount.UpDateBankBranchName(_BankLocationID, txtBranchName.Text.Trim(), txtLocation.Text.Trim()))
                {
                    Mode = enMode.Update;
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

            }


        }
    }
}
