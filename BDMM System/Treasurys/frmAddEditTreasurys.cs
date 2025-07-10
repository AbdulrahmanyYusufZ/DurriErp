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
    public partial class frmAddEditTreasurys : Form
    {
        public frmAddEditTreasurys()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditTreasurys(short TreasuryID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _TreasuryID = TreasuryID;
        }

        short _TreasuryID = 0;
        clsTreasury _Treasury;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;

        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";

            if (Mode == enMode.AddNew)
                _Treasury = new clsTreasury();
            else
                _Treasury = clsTreasury.Find(_TreasuryID);
        }

        private void _LoadData()
        {
            if (_Treasury == null)
            {
                MessageBox.Show("somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }

            txtName.Text = _Treasury.Name;
            lbBalance.Visible = false;
            txtBalance.Visible = false;
        }

        private void frmAddEditTreasurys_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }
        private bool _HandleValidation()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ضع اسم القسم", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtBalance.Text == "" && Mode == enMode.AddNew)
            {
                MessageBox.Show("من فضلك ضع قيمة صالحة في قيمة الخزينة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBalance.Focus();
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleValidation())
                return;


            _Treasury.Name = txtName.Text.Trim();
            if (Mode == enMode.AddNew || _TreasuryID == 0)
            {
                _Treasury.Balance = Convert.ToDecimal(txtBalance.Text.Trim());
            }
            if (_Treasury.Save())
            {
                this.Close();
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
    }
}
