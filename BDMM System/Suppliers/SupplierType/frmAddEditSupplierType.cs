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
    public partial class frmAddEditSupplierType : Form
    {
        public frmAddEditSupplierType()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditSupplierType(short SupplierType)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _SupplierTypeID = SupplierType;
        }

        short _SupplierTypeID = 0;
        clsSupplierType _SupplierType;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";

            lbName.Text = "اضافة نوع جديد";


            if (Mode == enMode.AddNew)
                _SupplierType = new clsSupplierType();
            else
                _SupplierType = clsSupplierType.Find(_SupplierTypeID);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل الاسم ";
            txtName.Text = _SupplierType.Name;

        }
        private bool _HandleValidation()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ضع اسم ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (Mode == enMode.AddNew)
            {
                if (clsSupplierType.ISExistsSupplierTypByName(txtName.Text.Trim()))
                {
                    MessageBox.Show("من فضلك الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (clsSupplierType.ISExistsSupplierTypByName(txtName.Text.Trim()) && txtName.Text.Trim() != _SupplierType.Name)
                {
                    MessageBox.Show("من فضلك الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private void frmAddEditSupplierType_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }

      

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleValidation())
                return;



            _SupplierType.Name = txtName.Text.Trim();

            if (_SupplierType.Save())
            {
             
                this.Close();
                lbName.Text = "تعديل الاسم ";
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
}
