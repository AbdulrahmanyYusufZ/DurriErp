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

namespace BDMM_System
{
    public partial class ctrlPersonInfo : UserControl
    {
        public ctrlPersonInfo()
        {
            InitializeComponent();
        }
        private clsEmployee _Employee;

        private Int16 _EmployeeID = -1;

        public Int16 EmployeeID
        {
            get { return _EmployeeID; }
        }

        public clsEmployee SelectedEmployeeInfo
        {
            get { return _Employee; }
        }

        public void ResetEmployeeInfo()
        {
            lbName.Text = "[???]";
            txtAddress.Text = "[???]";
            lbPhone.Text = "[???]";
            txtID.Text = "[???]";
            lbPosition.Text = "[???]";
            lbSalary.Text = "[???]";
            lbSection.Text = "[???]";
            txtNumberOfVacationsDays.Text = "[???]";
            txtNumberOfWorkingDays.Text = "[???]";
            txtDateAdded.Text = "[???]";
        }

        private void _FillEmployeeInfo()
        {
            lbName.Text = _Employee.PersonInfo.Name;
            if (string.IsNullOrEmpty(_Employee.PersonInfo.Address))
                txtAddress.Text = _Employee.PersonInfo.Address;

            lbPhone.Text = _Employee.PersonInfo.PhoneNumber;
            txtID.Text = _Employee.EmployeeID.ToString();
            lbPosition.Text = _Employee.PositionInfo.Name;
            if (_Employee.PositionInfo.Salary != 0)
                lbSalary.Text = clsFormat.FormatNumberWithCommas( _Employee.PositionInfo.Salary ?? 0);

            lbSection.Text = _Employee.PositionInfo.SectionInfo.Name;

            if (_Employee.PositionInfo.NumberOfVacationsDays != 0)
            {
                txtNumberOfVacationsDays.Text = _Employee.PositionInfo.NumberOfVacationsDays.ToString();
                txtNumberOfWorkingDays.Text = _Employee.PositionInfo.NumberOfWorkingDays.ToString();
            }
            txtDateAdded.Text = clsFormat.GetArabicDate(_Employee.PersonInfo.DateAdded);

            _EmployeeID = _Employee.EmployeeID;
          //  txtDateAdded.Text = clsFormat.DateToShort(_Employee.PersonInfo.DateAdded);

        }

        public void LoadEmployeeInfo(Int16 EmployeeID)
        {
           

            _Employee = clsEmployee.Find(EmployeeID);
            if (_Employee == null)
            {
                ResetEmployeeInfo();
                MessageBox.Show($"معرف الموظف {EmployeeID} غير صحيح " , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!clsEmployee.IsEmployeeIsActive(EmployeeID))
            {
                ResetEmployeeInfo();
                MessageBox.Show("تم إنهاء خدمة الموظف.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillEmployeeInfo();
        }
       
        public void LoadEmployeeInfo(string Name)
        {
            _Employee = clsEmployee.Find(clsEmployee.GetEmployeeIDByName(Name));
            if (_Employee == null)
            {
                ResetEmployeeInfo();
                MessageBox.Show($"اسم الموظف {Name} غير صحيح ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!clsEmployee.IsEmployeeIsActive(_Employee.EmployeeID))
            {
                ResetEmployeeInfo();
                MessageBox.Show("تم إنهاء خدمة الموظف.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillEmployeeInfo();
        }

      
    }
}
