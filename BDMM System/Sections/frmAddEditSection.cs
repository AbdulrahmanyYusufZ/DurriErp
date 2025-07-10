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
    public partial class frmAddEditSection : Form
    {
        public frmAddEditSection()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditSection(byte ClientID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _SectionID = ClientID;
        }

        byte _SectionID = 0;
        clsSection _Section;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string Section);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;



        private void _ResetDefualtValues()
        {
            txtName.Text = "";

            lbName.Text = "اضافة قسم جديد";


            if (Mode == enMode.AddNew)
                _Section = new clsSection();
            else
                _Section = clsSection.Find(_SectionID);

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void _LoadData()
        {
            lbName.Text = "تعديل اسم القسم";
            txtName.Text = _Section.Name;

        }

        private void frmAddEditSection_Load(object sender, EventArgs e)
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
            if (Mode == enMode.AddNew)
            {
                if (clsSection.IsSectionExistsByName(txtName.Text.Trim()))
                {
                    MessageBox.Show("من فضلك اسم القسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if (clsSection.IsSectionExistsByName(txtName.Text.Trim()) && txtName.Text.Trim() != _Section.Name)
                {
                    MessageBox.Show("اسم القسم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleValidation())
                return;



            _Section.Name = txtName.Text.Trim();

            if (_Section.Save())
            {
                this.Close();
                lbName.Text = "تعديل اسم القسم";
                Mode = enMode.Update;
                DataBack?.Invoke(this, txtName.Text.Trim());
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        
        }

    }
}
