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
    public partial class frmAddEditEmoloyee : Form
    {
        public frmAddEditEmoloyee()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditEmoloyee(Int16 EmployeeID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _EmployeeID = EmployeeID;
        }

        Int16 _EmployeeID = -1;
        clsEmployee _Employee;
        enum enMode { AddNew = 0, Update = 1 };

        enMode Mode = enMode.AddNew;

        private void _FillSectionInComoboBox()
        {
            DataTable dtPosition = clsSection.GetAllSection();

            foreach (DataRow row in dtPosition.Rows)
            {
                cbSection.Items.Add(row["Name"]);
            }
            if (cbSection.Items.Count > 0)
                cbSection.SelectedIndex = 0;
        }


        private void _ResetDefualtValues()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            txtAddress.Text = "";
            lbName.Text = "تعيين موظف جديد";

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _FillSectionInComoboBox();

            cmStartTimaAMorPM.SelectedIndex = 0;
            cmEndTimaAMorPM.SelectedIndex = 0;
         
            if (Mode == enMode.AddNew)
                _Employee = new clsEmployee();
            else
                _Employee = clsEmployee.Find(_EmployeeID);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات الموظف";

            txtName.Text = _Employee.PersonInfo.Name;
            txtAddress.Text = _Employee.PersonInfo.Address;
            txtPhone.Text = _Employee.PersonInfo.PhoneNumber;
            cbSection.SelectedItem = (_Employee.PositionInfo.SectionInfo.Name);
            cbPosition.SelectedItem = (_Employee.PositionInfo.Name);


            if (_Employee.WorkStartTime.Hours <= 12)
                udStartTimeHours.Value = _Employee.WorkStartTime.Hours;
            else
            { 
                udStartTimeHours.Value = (_Employee.WorkStartTime.Hours - 5 );
                cmStartTimaAMorPM.SelectedIndex = 1;

            }


            if (_Employee.WorkEndTime.Hours <= 12)
                udEndTimeHours.Value = _Employee.WorkEndTime.Hours;
            else
            {
                udEndTimeHours.Value = (_Employee.WorkEndTime.Hours - 12);
                cmEndTimaAMorPM.SelectedIndex = 0;
            }




            if (_Employee.PersonInfo.Address != null)
                txtAddress.Text = _Employee.PersonInfo.Address;
        }

        private void frmAddEditEmoloyee_Load(object sender, EventArgs e)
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

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }

        private void txtPhone_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
       
        private bool _HandleNameForAddUpdate()
        {
            if (clsClient.IsClientExistsByName(txtName.Text.Trim()) && clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()) && _Employee.PersonInfo.Name != txtName.Text.Trim())
            {
                if (MessageBox.Show("يوجد شخص في النظام عميل ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام عميل ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsClient.IsClientExistsByName(txtName.Text.Trim()) && _Employee.PersonInfo.Name != txtName.Text.Trim())
            {
                if (MessageBox.Show("يوجد عميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد عميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()) && _Employee.PersonInfo.Name != txtName.Text.Trim())
            {
                if (MessageBox.Show("يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            return true;
        }

        private bool _HandleNameForAddNewMode()
        {
            if (clsClient.IsClientExistsByName(txtName.Text.Trim()) && clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد شخص في النظام عميل ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام عميل ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsClient.IsClientExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد عميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد عميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }

            if (clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد مورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
                    {
                        MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
                else
                {
                    MessageBox.Show("الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            return true;
        }

        private bool _HandleNameAndPhoneIfWasExsistsForUpdate()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && _Employee.PersonInfo.Name != txtName.Text.Trim())
            {
                if (txtName.Text.Trim() != _Employee.PersonInfo.Name)
                {
                    MessageBox.Show("هذا الشخص موجود بالفعل, الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }


            if (!_HandleNameForAddUpdate())
                return false;

            if (clsPerson.IsPersonExistsByPhone(txtPhone.Text.Trim()) && txtPhone.Text.Trim() != _Employee.PersonInfo.PhoneNumber)
            {
                MessageBox.Show("هذا الرقم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool _HandleNameAndPhoneIfWasExsistsForAddNew()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()))
            {
                MessageBox.Show("هذا الشخص موجود بالفعل, الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!_HandleNameForAddNewMode())
                return false;



            if ((clsPerson.IsPhoneNumberExists(txtPhone.Text.Trim()) == true) && (txtPhone.Text.Trim() != clsPerson.GetNumberByName(txtName.Text.Trim())))
            {
                MessageBox.Show("رقم الهاتف هذا موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtPhone.Text.Trim() != clsPerson.GetNumberByName(txtName.Text.Trim()))
            {
                MessageBox.Show("رقم الهاتف الذي ادخلته غير مطابق للرقم الذي لدينا في النظام , تم تعديل الرقم");
            }
            if (txtAddress.Text.Trim() != clsPerson.GetAddressByName(txtName.Text.Trim()))
            {
                MessageBox.Show("العنوان الذي ادخلته غير مطابق للعنوان الذي لدينا في النظام , تم تعديل العنوان");
            }


            return true;
        }

        private bool _IsSkipValidation()
        {
            if (txtName.Text == "" || txtPhone.Text == "")
            {
                MessageBox.Show("يرجى ملء البيانات", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtName.Text.Trim().Length < 3)
            {
                MessageBox.Show("الاسم قصير جدا", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtPhone.Text.Trim().Length < 10)
            {
                MessageBox.Show("الرقم قصير", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (txtPhone.Text.Trim().Length > 11)
            {
                MessageBox.Show("الرقم كبير", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cbPosition.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء اختيار وظيفة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (!clsPerson.IsPersonExistsByName(txtName.Text.Trim()) && !clsPerson.IsPhoneNumberExists(txtPhone.Text.Trim()))
                return true;


            if (Mode == enMode.AddNew)
            {
                if (!_HandleNameAndPhoneIfWasExsistsForAddNew())
                    return false;
            }
            else
            {
                if (!_HandleNameAndPhoneIfWasExsistsForUpdate())
                    return false;
            }


            _Employee.NumberOfWorkingHours = Convert.ToDecimal(lbNumberOfWorkingTime.Text.ToString());

            if (_Employee.NumberOfWorkingHours >= 24 && _Employee.NumberOfWorkingHours < 1)
            {
                MessageBox.Show("الرجاء تصحيح وقت العمل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_IsSkipValidation())
                return;

            _Employee.IsActive = true;
            _Employee.PersonInfo.Name = txtName.Text.Trim();
            _Employee.PersonInfo.PhoneNumber = txtPhone.Text.Trim();
            if (txtAddress.Text == "")
                _Employee.PersonInfo.Address = null;
            else
                _Employee.PersonInfo.Address = txtAddress.Text.Trim();

            _Employee.PositionInfo.PositionID = clsPosition.GetPositionIDByName(cbPosition.Text.ToString());


            // this get Time Working
            GetTimeWorking();



            if (_Employee.Save())
            {
                this.Close();
                lbName.Text = "تعديل بيانات الموظف";
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public void GetTimeWorking()
        {
            try
            {
                byte startHour = Convert.ToByte(udStartTimeHours.Value);
                byte startMinute = Convert.ToByte(udStartTimeMinuts.Value);
                string startPeriod = cmStartTimaAMorPM.Text;
                byte endHour = Convert.ToByte(udEndTimeHours.Value);
                byte endMinute = Convert.ToByte(udEndTimeMinuts.Value);
                string endPeriod = cmEndTimaAMorPM.Text;


                if (startPeriod == "PM" && startHour != 12)
                    startHour += 12;
                if (startPeriod == "AM" && startHour == 12)
                    startHour = 0;

                if (endPeriod == "PM" && endHour != 12)
                    endHour += 12;
                if (endPeriod == "AM" && endHour == 12)
                    endHour = 0;

                TimeSpan startTime = new TimeSpan(startHour, startMinute, 0);
                TimeSpan endTime = new TimeSpan(endHour, endMinute, 0);


                _Employee.WorkStartTime = startTime;
                _Employee.WorkEndTime = endTime;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while calculating working hours: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }







        public void CalculateWorkingHours()
        {                                  
            try
            {
                byte startHour = Convert.ToByte(udStartTimeHours.Value);
                byte startMinute = Convert.ToByte(udStartTimeMinuts.Value);
                string startPeriod = cmStartTimaAMorPM.Text;
                byte endHour = Convert.ToByte(udEndTimeHours.Value);
                byte endMinute = Convert.ToByte(udEndTimeMinuts.Value);
                string endPeriod = cmEndTimaAMorPM.Text;


                if (startPeriod == "PM" && startHour != 12)
                    startHour += 12;
                if (startPeriod == "AM" && startHour == 12)
                    startHour = 0;

                if (endPeriod == "PM" && endHour != 12)
                    endHour += 12;
                if (endPeriod == "AM" && endHour == 12)
                    endHour = 0;

                TimeSpan startTime = new TimeSpan(startHour, startMinute, 0);
                TimeSpan endTime = new TimeSpan(endHour, endMinute, 0);



                TimeSpan duration;
                if (endTime < startTime)
                {
                    duration = (endTime + TimeSpan.FromHours(24)) - startTime;
                }
                else
                {
                    duration = endTime - startTime;
                }

                lbNumberOfWorkingTime.Text = Math.Round(duration.TotalHours, 2).ToString("F2");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while calculating working hours: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmStartTimaAMorPM_SelectedIndexChanged(object sender, EventArgs e)
        {
            CalculateWorkingHours();
        }

        private void udEndTimeMinuts_ValueChanged(object sender, EventArgs e)
        {
            CalculateWorkingHours();
        }

       
    }
}