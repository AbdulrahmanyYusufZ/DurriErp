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
    public partial class frmAddEditClientType : Form
    {
        public frmAddEditClientType()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditClientType(short ClientID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _ClientTypeID = ClientID;
        }

        short _ClientTypeID = 0;
        clsClientType _ClientType;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _ResetDefualtValues()
        {
            txtName.Text = "";

            lbName.Text = "اضافة نوع جديد";


            if (Mode == enMode.AddNew)
                _ClientType = new clsClientType();
            else
                _ClientType = clsClientType.Find(_ClientTypeID);


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل الاسم ";
            txtName.Text = _ClientType.Name;

        }

        private void frmAddEditClientType_Load(object sender, EventArgs e)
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
                MessageBox.Show("من فضلك ضع اسم ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (Mode == enMode.AddNew)
            {
                if (clsClientType.ISClientTypeExistsByName( txtName.Text.Trim()))
                {
                    MessageBox.Show("من فضلك الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (clsClientType.ISClientTypeExistsByName(txtName.Text.Trim()) && txtName.Text.Trim() != _ClientType.Name)
                {
                    MessageBox.Show("من فضلك الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!_HandleValidation())
                return;



            _ClientType.Name = txtName.Text.Trim();

            if (_ClientType.Save())
            {
                lbName.Text = "تعديل الاسم ";
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }
    }
    
}
