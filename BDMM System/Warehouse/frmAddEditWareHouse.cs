using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditWareHouse : Form
    {
        public frmAddEditWareHouse()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditWareHouse(short WareHouseID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _WareHouseID = WareHouseID;
        }

        short _WareHouseID = -1;
        clsWareHouse _WareHouse;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _FillSectionInComoboBox()
        {
            cbSection.Items.Clear();
            DataTable dtPosition = clsSection.GetAllSection();

            foreach (DataRow row in dtPosition.Rows)
            {
                cbSection.Items.Add(row["Name"]);
            }
            if (cbSection.Items.Count > 0)
                cbSection.SelectedIndex = 0;
        }

        private void _FillPositionInComoboBox()
        {
            cbPosition.Items.Clear();
            DataTable dtPosition = clsPosition.GetAllPositionBySectionName(cbSection.Text.Trim());

            foreach (DataRow row in dtPosition.Rows)
            {
                cbPosition.Items.Add(row["Name"]);
            }
            if (cbPosition.Items.Count > 0)
                cbPosition.SelectedIndex = 0;
        }
        private void _FillEmployeeInWorkInComoboBox()
        {
            cbEmployees.Items.Clear();

            DataTable dtEmployee = clsEmployee.GetAllEmployeeByByPositionName(cbPosition.Text);

            foreach (DataRow row in dtEmployee.Rows)
            {
                cbEmployees.Items.Add(row["Name"]);
            }
            if (cbEmployees.Items.Count > 0)
                cbEmployees.SelectedIndex = 0;
        }


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            lbName.Text = "اضافة مخزن جديد";
            _FillSectionInComoboBox();

            if (Mode == enMode.AddNew)
                _WareHouse = new clsWareHouse();
            else
                _WareHouse = clsWareHouse.Find(_WareHouseID);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات المخزن";

            txtName.Text = _WareHouse.Name;
            txtAddress.Text = _WareHouse.Address;
            txtPhone.Text = _WareHouse.PhoneNumber;
            cbSection.SelectedItem = (_WareHouse.EmployeeInfo.PositionInfo.SectionInfo.Name);
            cbPosition.SelectedItem = (_WareHouse.EmployeeInfo.PositionInfo.Name);
            cbEmployees.SelectedItem = _WareHouse.EmployeeInfo.PersonInfo.Name;
        }

        private void frmAddEditWareHouse_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void cbSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            DataTable Position = clsPosition.GetAllPositionBySectionName(cbSection.Text.Trim());
            cbPosition.Items.Clear();

            foreach (DataRow row in Position.Rows)
            {
                cbPosition.Items.Add(row["Name"]);
            }
            if (cbPosition.Items.Count > 0)
                cbPosition.SelectedIndex = 0;
        }

        private void cbSection_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (cbSection.Text == "")
            {
                cbPosition.Items.Clear();
                cbEmployees.Items.Clear();
                cbPosition_SelectedIndexChanged(null, null);
                return;
            }
            _FillPositionInComoboBox();
            cbPosition_SelectedIndexChanged(null, null);
        }

        private void cbPosition_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPosition.Text == "")
            {
                cbEmployees.Items.Clear();
                cbEmployees_SelectedIndexChanged(null, null);
                return;
            }
            _FillEmployeeInWorkInComoboBox();
            cbEmployees_SelectedIndexChanged(null, null);
        }

        private void cbEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private bool Checked()
        {
            if (cbEmployees.Text.Trim() == "")
            {
                MessageBox.Show($"الرجاء اضافة موظف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtPhone.Text.Trim() == "")
            {
                MessageBox.Show($"الرجاء اضافة رقم تليفون", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtAddress.Text.Trim() == "")
            {
                MessageBox.Show($"الرجاء اضافة عنوان", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (Mode == enMode.AddNew && clsWareHouse.ISExistsWareHousByName(txtName.Text.Trim()))
            {
                MessageBox.Show($"المخزن موجود بالفعل, الرجاء اختيار اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            return true;
        }
        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!Checked())
                return;

            _WareHouse.Name = txtName.Text.Trim();
            _WareHouse.PhoneNumber = txtPhone.Text.Trim();
            _WareHouse.EmployeeID = clsEmployee.GetEmployeeIDByName(cbEmployees.Text.Trim());
            _WareHouse.Address = txtAddress.Text.Trim();

            if (_WareHouse.Save())
            {
                this.Close();
                lbName.Text = "تعديل بيانات المخزن";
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
