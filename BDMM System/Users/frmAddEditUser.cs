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
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmAddEditUser : Form
    {
        public frmAddEditUser()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditUser(Int16 UserID, bool ChangePassword = false)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _UserID = UserID;
            _ChangePassword = ChangePassword;

            if (ChangePassword)
            {

                tabControl1.SelectedIndex = 1;
            }
        }
        bool _ChangePassword = false;
        Int16 _UserID = -1;
        clsUser _User;
        enum enMode { AddNew = 0, Update = 1 };

        enMode Mode = enMode.AddNew;

        private void btnNextForTab1_Click(object sender, EventArgs e)
        {
            if (ctrlEmployeeInfoWithFilter1.EmployeeID == -1)
            {
                MessageBox.Show("البيانات التي أدخلتها عن الموظف غير صحيحة. يرجى التأكد من كتابة الرقم التعريفي أو الاسم بشكل صحيح.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (Mode == enMode.AddNew && clsUser.IsEmployeeIsUser(ctrlEmployeeInfoWithFilter1.EmployeeID))
            {
                MessageBox.Show("هذا الموظف لديه بالفعل حساب في النظام.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            tabControl1.SelectedIndex = 1;
            _DisableTabs();
            tabPage2.Enabled = true;

        }
        private void _DisableTabs()
        {
            tabPage1.Enabled = false;
            tabPage2.Enabled = false;
            tabPage3.Enabled = false;
        }
        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _DisableTabs(); tabPage1.Enabled = true;

            if (Mode == enMode.AddNew)
                _User = new clsUser();
            else
            {
                string UserName = clsUser.GetUserNameByUserID(_UserID);
                if (UserName == "")
                {
                    MessageBox.Show("Somthing is wrong", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                _User = clsUser.Find(UserName);
            }
        }
      
        private void _HandlePermissionForUpdateMode()
        {

            IsEndLoadUpdte = false;
            chAllPermissions.Checked = true;
            IsEndLoadUpdte = true;
            chAllPermissions.Checked = false;

            chAllPermissionsForSuppliers.Checked = false;

            chAllPermissionsForWareHouses.Checked = false;
            chAllPermissionsForOrders.Checked = false;
            chAllPermissionsForEmployee.Checked = false;
            chAllPermissionsForTreasurys.Checked = false;
            chAllPermissionsForBanks.Checked = false;
            chAllPermissionsForClient.Checked = false;
            chAllPermissionsForSales.Checked = false;
        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات الموظف";
            ctrlEmployeeInfoWithFilter1.FilterEnabled = false;

            ctrlEmployeeInfoWithFilter1.LoadEmployeeInfo(_User.EmployeeID);

            txtUserName.PasswordChar = '*';
            txtUserName.Text = _User.UserName;
            txtPassword.Text = _User.Password;
            txtConfirmPassword.Text = _User.Password;
            lblUserID.Text = _User.UserID.ToString();
            gbLoginInfo.Enabled = false;

            chkIsActive.Checked = _User.IsActive;
            if (_User.Permission == -1)
                chAllPermissions.Checked = true;
            else
                _HandlePermissionForUpdateMode();



            if (_ChangePassword)
            {

                _DisableTabs(); gbLoginInfo.Enabled = true;
                txtUserName.PasswordChar = '\0';
                tabPage2.Enabled = true;
                btnNextForTab2.Visible = false;
                btnPreviousForTab2.Visible = false;
                btnChangePassword.Visible = true;
                chkIsActive.Visible = false; txtPassword.Text = "";
                txtConfirmPassword.Text = ""; label41.Visible = true; pictureBox4.Visible = true; txtCurrentPassword.Visible = true;
            }

        }
        
        private void frmAddEditUser_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();
            if (Mode == enMode.Update)
                _LoadData();
        }

        private void btnPreviousForTab2_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 0;
            _DisableTabs();
            tabPage1.Enabled = true;
        }
        public bool _ValadationLoginInfo()
        {
            if (txtUserName.Text.Length <= 3)
            {
                MessageBox.Show("اسم المستخدم لا يجب ان يقل عن اربع حروف .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
                return false;
            }
            if (txtPassword.Text.Length <= 3)
            {
                MessageBox.Show("الرقم السري لا يجب ان يقل عن اربع حروف .", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPassword.Focus();
                return false;
            }
            if (txtPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
            {
                MessageBox.Show("كلمة السر غير متطابقة.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtConfirmPassword.Focus();
                return false;
            }
            if (clsUser.IsUserNameExsit(txtUserName.Text.Trim()) && Mode == enMode.AddNew)
            {

                MessageBox.Show("اسم المستخدم هذا مرتبط بالفعل بموظف آخر في النظام.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtUserName.Focus();
                return false;
            }

            return true;
        }
        private void btnNextForTab2_Click(object sender, EventArgs e)
        {
            if (!_ValadationLoginInfo())
                return;
            tabControl1.SelectedIndex = 2;
            _DisableTabs();

            tabPage3.Enabled = true;


        }

        private void btnPreviousForTab3_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedIndex = 1;
            _DisableTabs();
            tabPage2.Enabled = true;
        }

        private void btnSave2_Click(object sender, EventArgs e)
        {
            if (chAllPermissions.Checked)
                _User.Permission = -1;

            _User.EmployeeID = ctrlEmployeeInfoWithFilter1.EmployeeID;
            _User.IsActive = chkIsActive.Checked;
            _User.UserName = txtUserName.Text.Trim();
            _User.Password = txtPassword.Text.Trim();


            if (_User.Save())
            {
                lbName.Text = "تعديل بيانات الموظف";
                Mode = enMode.Update;
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        bool IsEndLoadUpdte = true;
        private void checkboxPermission_CheckedChanged(object sender, EventArgs e)
        {
            if(IsEndLoadUpdte)
            _SetPermission((CheckBox)sender);
            else
                _SetPermissionForUpdateMode((CheckBox)sender);
        }
        private void _SetPermission(CheckBox chk)
        {
            if (chk.Checked == true)
            {
                _User.Permission += Convert.ToInt64(chk.Tag);
            }
            else
            {
                _User.Permission -= Convert.ToInt64(chk.Tag);
            }
        }
        private void _SetPermissionForUpdateMode(CheckBox chk)
        {
            if (!((Convert.ToInt64(chk.Tag) & _User.Permission) == Convert.ToInt64(chk.Tag)))
                chk.Checked = false;
        }

        // All Select
        private void chAllPermissionsForOrders_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForOrders.Checked)
            {
                ckPossibilityOfOrder.Checked = true;
                ckReturningProductsForOrders.Checked = true;
            }
        }

        private void chAllPermissionsForBanks_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForBanks.Checked)
            {
                ckReceivingBankTransfers.Checked = true;
             
                ckIssuingBankTransfers.Checked = true;
            }
        }
      

      
        private void chAllPermissionsForSales_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForSales.Checked)
            {
                ckPossibilityOfSale.Checked = true;
                ckReturningProductsForSales.Checked = true;
            }
        }
      
        private void chAllPermissionsForWareHouses_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForWareHouses.Checked)
            {
                ckListWareHouse.Checked = true;
                ckTransferringGoodsBetweenWarehouses.Checked = true;
                ckListItems.Checked = true;
                ckListProducs.Checked = true;
                ckStatisticsProducts.Checked = true;
                ckShortageOfStock.Checked = true;
                ckListOfFinishedGoods.Checked = true;
            }
        }



        private void chAllPermissionsForSuppliers_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForSuppliers.Checked)
            {
                ckStatisticsForSupplier.Checked = true;
                ckSupplierDetails.Checked = true;
                ckSupplierManagement.Checked = true;
            }
        }
        private void chAllPermissionsForClient_CheckedChanged(object sender, EventArgs e)
        {

            if (chAllPermissionsForClient.Checked)
            {
                ckStatisticsForClient.Checked = true;
                ckDetailsOfClient.Checked = true;
                ckClientManagement.Checked = true;
            }
        }

        private void chAllPermissionsForEmployee_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForEmployee.Checked)
            {
                ckStatisticsEmployeesForSales.Checked = true;
                ckEmployeesVacations.Checked = true;
                ckVacationsHistory.Checked = true;
                ckListPosition.Checked = true;
                ckAttendanceAndDeparture.Checked = true;
                ckAttendanceStatistics.Checked = true;
                ckStatisticsEmployeesForOrders.Checked = true;
                ckEmployeeManagement.Checked = true;
            }
        }

        private void chAllPermissionsForTreasurys_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissionsForTreasurys.Checked)
            {
                ckReceivingCash.Checked = true;
                ckPaymentCash.Checked = true;
            }
        }

        private void chAllPermissions_CheckedChanged(object sender, EventArgs e)
        {
            if (chAllPermissions.Checked)
            {
                chAllPermissionsForSuppliers.Checked = true;
                chAllPermissionsForChecks.Checked = true;
                chAllPermissionsForTransportation.Checked = true;
                chAllPermissionsForWareHouses.Checked = true;
                chAllPermissionsForOrders.Checked = true;
                chAllPermissionsForEmployee.Checked = true;
                chAllPermissionsForSettings.Checked = true;
                chAllPermissionsForTreasurys.Checked = true;
                chAllPermissionsForExpenses.Checked = true;
                chAllPermissionsForBanks.Checked = true;
                chAllPermissionsForClient.Checked = true;
                chAllPermissionsForSection.Checked = true;
                chAllPermissionsForSales.Checked = true;
            }
        }
        byte Count = 0;
        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (txtCurrentPassword.Text != clsGlobal.CurrentUser.Password)
            {
                Count += 1;
                MessageBox.Show("كلمة المرور التي أدخلتها لا تتطابق مع كلمة المرور المرتبطة بهذا الحساب.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                if (Count == 3)
                {
                    MessageBox.Show("تم إدخال كلمة المرور بشكل خاطئ عدة مرات. سيتم إغلاق البرنامج لحماية بياناتك.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Application.Exit();

                }
                return;
            }

            if (!_ValadationLoginInfo())
                return;
 
            btnSave2_Click(null, null);
        }



        // End
    }
}
