using BDMM_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BDMM_Buisness.clsSale;
using System.Xml.Linq;
using BDMMSystem;

namespace BDMM_System
{
    public partial class frmAddEditDamagedType : Form
    {
        public frmAddEditDamagedType()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditDamagedType(string NameDamagedType, byte DamagedTypeID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _DamagedTypeID = DamagedTypeID;
            OldDamageTypeName = NameDamagedType;
        }

        byte _DamagedTypeID = 0;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        string OldDamageTypeName = "";



        private void _LoadData()
        {
            txtName.Text = OldDamageTypeName;
            label1.Text = "تعديل سبب اهلاك";
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }
        private void frmAddEditDamagedType_Load(object sender, EventArgs e)
        { 
            if (Mode == enMode.Update)
                _LoadData();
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
                if (clsDamagedGood.ISExistsDamagedTypeByName(txtName.Text.Trim()))
                {
                    MessageBox.Show("من فضلك الاسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (clsDamagedGood.ISExistsDamagedTypeByName(txtName.Text.Trim()) && txtName.Text.Trim() != OldDamageTypeName)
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


            if (Mode == enMode.AddNew)
            {
               if(clsDamagedGood.AddNewDamagedType(txtName.Text.Trim()))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (clsDamagedGood.UpdateDamagedType(_DamagedTypeID, txtName.Text.Trim()))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


            
        }
    }
}
