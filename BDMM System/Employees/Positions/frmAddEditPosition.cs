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
    public partial class frmAddEditPosition : Form
    {
        public frmAddEditPosition()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditPosition(short PositionID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _PositionID = PositionID;
        }

        short  _PositionID = -1;
        clsPosition _Position;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _FilSectionesInComoboBox()
        {
            DataTable dtSections = clsSection.GetAllSection();

            foreach (DataRow row in dtSections.Rows)
            {
                cbSectionType.Items.Add(row["Name"]);
            }
            if (cbSectionType.Items.Count > 0)
                cbSectionType.SelectedIndex = 0;
        }


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";
            txtNumberOfWorkingDays.Text = "";
            lbName.Text = "اضافة وظيفة جديدة";

            _FilSectionesInComoboBox();

            if (Mode == enMode.AddNew)
                _Position = new clsPosition();
            else
                _Position = clsPosition.Find(_PositionID);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات الوظيفة";

            txtName.Text = _Position.Name;

            cbSectionType.SelectedItem = _Position.SectionInfo.Name;

            if (_Position.Salary != null)
                txtSalary.Text = _Position.Salary.ToString();
            else
                txtSalary.Text = "";

            if (_Position.NumberOfWorkingDays != null)
                txtNumberOfWorkingDays.Text = _Position.NumberOfWorkingDays.ToString(); 
             else
                txtNumberOfWorkingDays.Text = "";


            if (_Position.NumberOfVacationsDays != null)
                txtNumberOfVacitionDays.Text = _Position.NumberOfVacationsDays.ToString();
             else
                txtNumberOfVacitionDays.Text = "";


            txtNumberOfWorkingHours.Text = _Position.NumberOfWorkingHours.ToString();
        }

        private void frmAddEditPosition_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }


        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void txtLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
        private bool _HandleValidation()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show("من فضلك ضع اسم الوظيفة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (Mode == enMode.AddNew)
            {
                if (clsPosition.ISExistsPositionByName(txtName.Text.Trim()))
                {
                    MessageBox.Show("من فضلك الوظيفة موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
            else
            {
                if ((clsPosition.ISExistsPositionByName(txtName.Text.Trim()) && txtName.Text.Trim() != _Position.Name))
                {
                    MessageBox.Show("من فضلك الوظيفة موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            
            if (txtNumberOfWorkingHours.Text == "")
            {
                MessageBox.Show("من فضلك ضع عدد ساعات العمل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleValidation())
                return;
            _Position.SectionsID = Convert.ToByte(cbSectionType.SelectedIndex + 1);
            _Position.Name = txtName.Text;

            if (txtSalary.Text != "")
                _Position.Salary = Convert.ToDecimal(txtSalary.Text);
            else
                _Position.Salary = null;

            if (txtNumberOfWorkingDays.Text != "")
                _Position.NumberOfWorkingDays = Convert.ToByte(txtNumberOfWorkingDays.Text);
            else
                _Position.NumberOfWorkingDays = null;

            if (txtNumberOfVacitionDays.Text != "")
                _Position.NumberOfVacationsDays = Convert.ToByte(txtNumberOfVacitionDays.Text);
            else
                _Position.NumberOfVacationsDays = null;

            _Position.NumberOfWorkingHours = Convert.ToByte(txtNumberOfWorkingHours.Text.Trim());




            if (_Position.Save())
            {
                lbName.Text = "تعديل بيانات الوظيفة";
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtNumberOfWorkingHours_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
    }
}