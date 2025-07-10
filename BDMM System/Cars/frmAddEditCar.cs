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
    public partial class frmAddEditCar : Form
    {
        public frmAddEditCar()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditCar(short CarID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _CarID = CarID;
        }

        short _CarID = -1;
        clsCar _Car;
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
            cmDriver.Items.Clear();

            DataTable dtEmployee = clsEmployee.GetAllEmployeeInWorkByByPositionName(cbPosition.Text);

            foreach (DataRow row in dtEmployee.Rows)
            {
                cmDriver.Items.Add(row["Name"]);
            }
            if (cmDriver.Items.Count > 0)
                cmDriver.SelectedIndex = 0;
        }

        private void _ResetDefualtValues()
        {
            txtBrand.Text = "";
            txtReleaseDate.Text = "";
            txtNote.Text = "";
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _FillSectionInComoboBox();

            if (Mode == enMode.AddNew)
                _Car = new clsCar();
            else
                _Car =  clsCar.Find(_CarID);

        }

        private void _LoadData()
        {
            if (_Car == null)
            {
                MessageBox.Show("هناك خطأ عند استرجاع بيانات السيارة ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtBrand.Text = _Car.Brand;
            txtReleaseDate.Text = _Car.ReleaseDate;
            txtNote.Text = _Car.Note;

            cbSection.SelectedItem = _Car.EmployeeInfo.PositionInfo.SectionInfo.Name;
            cbPosition.SelectedItem = _Car.EmployeeInfo.PositionInfo.Name;
            cmDriver.SelectedItem = _Car.EmployeeInfo.PersonInfo.Name;
        }



        private void txtProudactionDate_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void frmAddEditCar_Load(object sender, EventArgs e)
        {
                _ResetDefualtValues();

                if (Mode == enMode.Update)
                    _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtBrand.Text.Trim() == "" || txtReleaseDate.Text.Trim() == "" || cmDriver.Text.Trim() == "")
            {
                MessageBox.Show("يرجى ملء البيانات", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtReleaseDate.Text.Trim().Length != 4 )
            {
                MessageBox.Show("يرجى اضافة تاريخ صالح", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _Car.EmployeeID = clsEmployee.GetEmployeeIDByName(cmDriver.Text.Trim());
            _Car.Brand = txtBrand.Text.Trim();
            _Car.ReleaseDate = txtReleaseDate.Text.Trim();
            _Car.Note = txtNote.Text.Trim();


            if (_Car.Save())
            {
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void cbSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSection.Text == "")
            {
                cbPosition.Items.Clear();
                cmDriver.Items.Clear();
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
                cmDriver.Items.Clear();
                cbEmployees_SelectedIndexChanged(null, null);
                return;
            }
            _FillEmployeeInWorkInComoboBox();
            cbEmployees_SelectedIndexChanged(null, null);
        }

        private void cbEmployees_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void frmAddEditCar_KeyDown(object sender, KeyEventArgs e)
        {
            if (txtBrand.Text.Trim() == "" || txtReleaseDate.Text.Trim() == "" || cmDriver.Text.Trim() == "")
            {
                MessageBox.Show("يرجى ملء البيانات", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (txtReleaseDate.Text.Trim().Length != 4)
            {
                MessageBox.Show("يرجى اضافة تاريخ صالح", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }


            _Car.EmployeeID = clsEmployee.GetEmployeeIDByName(cmDriver.Text.Trim());
            _Car.Brand = txtBrand.Text.Trim();
            _Car.ReleaseDate = txtReleaseDate.Text.Trim();
            _Car.Note = txtNote.Text.Trim();


            if (_Car.Save())
            {
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
