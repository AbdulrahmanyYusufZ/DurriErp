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
    public partial class frmAddEditSupplier : Form
    {
        public frmAddEditSupplier()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditSupplier(Int16 SupplierID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _SupplierID = SupplierID;
        }

        Int16 _SupplierID = -1;
        clsSupplier _Supplier;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _FillSupplierTypesInComoboBox()
        {
            DataTable dtSupplierType = clsSupplierType.GetAllSupplierType();

            foreach (DataRow row in dtSupplierType.Rows)
            {
                cbSupplierType.Items.Add(row["Name"]);
            }
            if (cbSupplierType.Items.Count > 0)
                cbSupplierType.SelectedIndex = 0;
        }


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";
            txtPhone.Text = "";
            lbName.Text = "اضافة مورد جديد";
            txtAddress.Text = "";
            _FillSupplierTypesInComoboBox();





            if (Mode == enMode.AddNew)
            {
                _Supplier = new clsSupplier();
                txtPayable.Visible = true;
                lbPayable.Visible = true;
            }
            else
            {
                _Supplier = clsSupplier.Find(_SupplierID);
                txtPayable.Visible = false;
                lbPayable.Visible = false;
            }

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات المورد";

            txtName.Text = _Supplier.PersonInfo.Name;
            txtAddress.Text = _Supplier.PersonInfo.Address;
            txtPhone.Text = _Supplier.PersonInfo.PhoneNumber;
            cbSupplierType.SelectedItem = _Supplier.SupplierTypeInfo.Name;

            if (_Supplier.PersonInfo.Address != null)
                txtAddress.Text = _Supplier.PersonInfo.Address;

            if (_Supplier.Note != null)
                txtNote.Text = _Supplier.Note;

        }

        private void frmAddEditSupplier_Load(object sender, EventArgs e)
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

     

        private bool _HandleNameForAddNewMode()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && clsClient.IsClientExistsByName(txtName.Text.Trim()))
            {
                if (MessageBox.Show("يوجد شخص في النظام موظف وعميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام موظف وعميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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
            return true;
        }

        private bool _HandleNameForUpdateMode()
        {
            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && clsClient.IsClientExistsByName(txtName.Text.Trim()) && txtName.Text != _Supplier.PersonInfo.Name)
            {
                if (MessageBox.Show("يوجد شخص في النظام موظف وعميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    if (MessageBox.Show("يوجد شخص في النظام موظف وعميل بنفس الاسم , هل هو نفس الشخص ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) == DialogResult.No)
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

            if (clsEmployee.IsEmployeeExistsByName(txtName.Text.Trim()) && txtName.Text != _Supplier.PersonInfo.Name)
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

            if (clsClient.IsClientExistsByName(txtName.Text.Trim()) && txtName.Text != _Supplier.PersonInfo.Name)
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

            return true;

        }

        private bool _HandleNameAndPhoneIfWasExsistsForUpdate()
        {
            if (clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()) && _Supplier.PersonInfo.Name != txtName.Text.Trim())
            {
                if (txtName.Text.Trim() != _Supplier.PersonInfo.Name)
                {
                    MessageBox.Show("هذا الشخص موجود بالفعل, الرجاء ادخال اسم اخر", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }


            if (!_HandleNameForUpdateMode())
                return false;

            if (clsPerson.IsPersonExistsByPhone(txtPhone.Text.Trim()) && txtPhone.Text.Trim() != _Supplier.PersonInfo.PhoneNumber)
            {
                MessageBox.Show("هذا الرقم موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private bool _HandleNameAndPhoneIfWasExsistsForAddNew()
        {
            if (clsSupplier.IsSupplierExistsByName(txtName.Text.Trim()))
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


            if (!clsPerson.IsPersonExistsByName(txtName.Text.Trim()) && !clsPerson.IsPhoneNumberExists(txtPhone.Text.Trim()))
                return true;


            if (Mode == enMode.AddNew)
            {
                if (String.IsNullOrEmpty(txtPayable.Text.Trim()))
                {
                    MessageBox.Show("الرجاء وضغ مستحقات الدفع للمورد , ان لم يكن هناك مستحق الدفع ضع 0", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPayable.Focus();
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

            _Supplier.PersonInfo.Name = txtName.Text.Trim();
            _Supplier.PersonInfo.PhoneNumber = txtPhone.Text.Trim();
            if (txtAddress.Text.Trim() == "")
                _Supplier.PersonInfo.Address = null;
            else
                _Supplier.PersonInfo.Address = txtAddress.Text.Trim();



        
            if (txtNote.Text.Trim() == "")
                _Supplier.Note = null;
            else
                _Supplier.Note = txtNote.Text.Trim();

            _Supplier.SupplierTypeID = clsSupplierType.GetSupplierTypeIDByName(cbSupplierType.SelectedItem.ToString());


            if (Mode == enMode.AddNew)
            {
                if (string.IsNullOrEmpty( txtPayable.Text.Trim()))
                {
                    _Supplier.PayableAddNew = 0;
                }
                else
                _Supplier.PayableAddNew = clsValidatoin.GetOnlyNumberFromTextDecimal(txtPayable.Text.Trim());
            }
            if (_Supplier.Save())
            {
                this.Close();
                lbName.Text = "تعديل بيانات المورد";
                Mode = enMode.Update;



                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
