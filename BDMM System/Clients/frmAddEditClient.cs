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
    public partial class frmAddEditClient : Form
    {
        public frmAddEditClient()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditClient(int ClientID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _ClientID = ClientID;
        }

        int _ClientID = -1;
        clsClient _Client;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _FillClientTypesInComoboBox()
        {
            DataTable dtClientType = clsClientType.GetAllClientType();

            foreach (DataRow row in dtClientType.Rows)
            {
                cbClientType.Items.Add(row["Name"]);
            }
            if (cbClientType.Items.Count > 0)
                cbClientType.SelectedIndex = 0;

            cmClientClassification.SelectedIndex = 0;

        }


        private void _ResetDefualtValues()
        {
            txtName.Text = "";
            txtPhone.Text = "";
            lbName.Text = "اضافة عميل جديد";
            txtAddress.Text = "";

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);


            _FillClientTypesInComoboBox();

            if (Mode == enMode.AddNew)
            {
                _Client = new clsClient();
                lbOutstandingDebts.Visible = true;
                txtOutstandingDebts.Visible = true;
            }

            else
            {
                _Client = clsClient.Find(_ClientID); 
                lbOutstandingDebts.Visible = false;
                txtOutstandingDebts.Visible = false;
            }

        }

        private void _LoadData()
        {
            if (_Client == null)
            {
                MessageBox.Show("هناك خطأ عند استرجاع بيانات العمبل ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lbName.Text = "تعديل بيانات العميل";
           // lbName.Location = new Point(446, 10);
            txtName.Text = _Client.PersonInfo.Name;
            txtAddress.Text = _Client.PersonInfo.Address;
            txtPhone.Text = _Client.PersonInfo.PhoneNumber;
            cbClientType.SelectedItem = _Client.ClientTypeInfo.Name;
            txtLimit.Text = _Client.Limit.ToString();
            cmClientClassification.SelectedItem = _Client.ClientClassification;
           
            if (_Client.PersonInfo.Address != null)
                txtAddress.Text = _Client.PersonInfo.Address;

            if (_Client.Note != null)
                txtNote.Text = _Client.Note;

        }

        private void frmAddEditClient_Load(object sender, EventArgs e)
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
     

        private void txtLimit_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private bool _HandleNameForAddNewMode()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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

            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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

        private bool _HandleNameForUpdateMode()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()) && txtName.Text != _Client.PersonInfo.Name)
            {
                if (MessageBox.Show("يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام موظف ومورد بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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

            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && txtName.Text != _Client.PersonInfo.Name)
            {
                if (MessageBox.Show("يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد موظف بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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

            if (clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()) && txtName.Text != _Client.PersonInfo.Name)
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
            if (clsClient.IsClientExistsByName(txtName.Text.Trim()) && _Client.PersonInfo.Name != txtName.Text.Trim())
            {
                if (txtName.Text.Trim() != _Client.PersonInfo.Name)
                {
                    MessageBox.Show("هذا الشخص موجود بالفعل, الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }


            if (!_HandleNameForUpdateMode())
                return false;

            if (clsPerson.IsPersonExistsByPhone(txtPhone.Text.Trim()) && txtPhone.Text.Trim() != _Client.PersonInfo.PhoneNumber)
            {
                MessageBox.Show("هذا الرقم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool _HandleNameAndPhoneIfWasExsistsForAddNew()
        {
            if (clsClient.IsClientExistsByName(txtName.Text.Trim()))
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
   
            if (txtLimit.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء وضغ مبلغ حد السحب بالاجل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (!clsPerson.IsPersonExistsByName(txtName.Text.Trim()) && !clsPerson.IsPhoneNumberExists(txtPhone.Text.Trim()))
                return true;


            if (Mode == enMode.AddNew)
            {
                if (String.IsNullOrEmpty( txtOutstandingDebts.Text.Trim()))
                {
                    MessageBox.Show("الرجاء وضغ الديون المستحقة على العميل , ان لم يكن هناك ديون ضع 0", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtOutstandingDebts.Focus();
                    return false;
                }

                if (!_HandleNameAndPhoneIfWasExsistsForAddNew())
                    return false;
            }
            else
            {
                if (!_HandleNameAndPhoneIfWasExsistsForUpdate())
                    return false;
            }


            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_IsSkipValidation())
                return;

            _Client.PersonInfo.Name = txtName.Text.Trim();
            _Client.PersonInfo.PhoneNumber = txtPhone.Text.Trim();
            _Client.ClientClassification = cmClientClassification.Text.Trim();
            if (txtAddress.Text.Trim() == "")
                _Client.PersonInfo.Address = null;
            else
                _Client.PersonInfo.Address = txtAddress.Text.Trim();



            _Client.Limit = clsValidatoin.GetOnlyNumberFromTextDecimal(txtLimit.Text.Trim());

            if (txtNote.Text.Trim() == "")
                _Client.Note = null;
            else
                _Client.Note = txtNote.Text.Trim();
           
            _Client.ClientTypeID = clsClientType.GetClientTypeIDByName(cbClientType.SelectedItem.ToString());

            if (Mode == enMode.AddNew)
            {
                if (string.IsNullOrEmpty(txtOutstandingDebts.Text.Trim()))
                {
                    _Client.OutstandingDebtsAddNew = 0;
                }
                else
                {
                    _Client.OutstandingDebtsAddNew = clsValidatoin.GetOnlyNumberFromTextDecimal(txtOutstandingDebts.Text.Trim());
                }
            }
            if (_Client.Save()) 
            {
                lbName.Text = "تعديل بيانات العميل";
                this.Close();
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtOutstandingDebts_KeyPress(object sender, KeyPressEventArgs e)
        {

            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void frmAddEditClient_KeyDown(object sender, KeyEventArgs e)
        {
            btnSave_Click(null, null);
        }
    }
}