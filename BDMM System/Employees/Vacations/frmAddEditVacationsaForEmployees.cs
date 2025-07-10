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
using System.Windows;
using System.Windows.Forms;
using System.Xml.Linq;


namespace BDMM_System
{
    public partial class frmAddEditVacationsaForEmployees : Form
    {
        public frmAddEditVacationsaForEmployees()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditVacationsaForEmployees(int VacationID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _VacationID = VacationID;
        }

        int _VacationID = -1;
        clsVacationsRecord _VacationsRecord ;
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

            DataTable dtEmployee = clsEmployee.GetAllEmployeeInWorkByByPositionName(cbPosition.Text);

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
            _FillSectionInComoboBox();

            lbName.Text = "تحديد موعد الاجازة";
            dtStart.Value = DateTime.Now;
            dtStart.MinDate = DateTime.Today.AddDays(-7);
            dtStart.MaxDate = DateTime.Now.AddMonths(2);

            dtEnd.Value = DateTime.Now;
            dtEnd.MinDate = DateTime.Today.AddDays(-7);
            dtEnd.MaxDate = DateTime.Now.AddMonths(2);


            if (Mode == enMode.AddNew)
                _VacationsRecord  = new clsVacationsRecord();
            else
                _VacationsRecord  = clsVacationsRecord.Find(_VacationID);

        }
        private void _LoadData()
        {
            lbName.Text = "تعديل / تمديد موعد الاجازة";

            cbSection.SelectedItem = _VacationsRecord.EmployeeInfo.PositionInfo.SectionInfo.Name;
            cbPosition.SelectedItem = _VacationsRecord.EmployeeInfo.PositionInfo.Name;

            cbEmployees.Items.Add(_VacationsRecord.EmployeeInfo.PersonInfo.Name);
            cbEmployees.SelectedItem =_VacationsRecord.EmployeeInfo.PersonInfo.Name;

            dtStart.Value = _VacationsRecord.StartDate;
            dtEnd.Value = _VacationsRecord.EndDate;
           

        }

        private void frmAddEditVacationsaForEmployees_Load(object sender, EventArgs e)
        { 
            _ResetDefualtValues();
             
            if (Mode == enMode.Update)
            {
                _LoadData();
            }
        }

        private void cbSection_SelectedIndexChanged(object sender, EventArgs e)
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
                System.Windows.Forms.MessageBox.Show($"الرجاء اضافة موظف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            short differenceDays = (short)((dtEnd.Value - dtStart.Value).Days + 2);
            if (dtEnd.Value.Day == dtStart.Value.Day)
                differenceDays = 1;

            if (dtStart.Value > dtEnd.Value)
            {
                System.Windows.Forms.MessageBox.Show($"التايخ خاطئ , يجب ان يكون تاريخ البداية قبل تاريخ النهاية", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (Mode == enMode.AddNew)
            {
                if (System.Windows.Forms.MessageBox.Show($"هل انت متأكد أنك تريد إعطاءه اجازة مدتها {differenceDays} يوم؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                    return true;
                else
                    return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           if(!Checked())
                return;

            _VacationsRecord.StartDate = dtStart.Value;
            _VacationsRecord.EndDate = dtEnd.Value;
            _VacationsRecord.EmployeeID = clsEmployee.GetEmployeeIDByName(cbEmployees.Text);
            _VacationsRecord.ActualReturnDate = DateTime.MinValue;
          

            if (_VacationsRecord.Save())
            {
                this.Close();
                lbName.Text = "تعديل / تمديد موعد الاجازة";
                Mode = enMode.Update;
                System.Windows.Forms.MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                System.Windows.Forms.MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

        }


        }
    }

