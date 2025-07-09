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
using static BDMM_Buisness.clsSale;
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmListUser : Form
    {
        public frmListUser()
        {
            InitializeComponent();
        }
        private DataTable _dtAllClients;
        private async Task _RefreshClientList()
        {
            _dtAllClients = clsUser.GetAllUser();
            dgvClients.DataSource = _dtAllClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();


            cbFilterBy.SelectedIndex = 0;
        }
        private void frmListUser_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshClientList();
            cbFilterBy.Visible = true;
            
            {
                dgvClients.Columns[0].HeaderText = "ID";
                dgvClients.Columns[0].Width = 70;

                dgvClients.Columns[1].HeaderText = "الاسم";
                dgvClients.Columns[1].Width = 280;

                dgvClients.Columns[2].HeaderText = "الوظيفة";
                dgvClients.Columns[2].Width = 280;

                dgvClients.Columns[3].HeaderText = "حالة الحساب";
                dgvClients.Columns[3].Width = 150;

            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        { 
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            StringBuilder FilterColumn = new StringBuilder();
            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("UserID");
                    break;

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;



                case "الوظيفة":
                    FilterColumn.Clear();
                    FilterColumn.Append("Position");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "UserID")
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID" )
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolAddUser_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser();
            frm.ShowDialog();
            Task task1 = _RefreshClientList();
        }

        private void ToolcmEditUser_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            if ((short)dgvClients.CurrentRow.Cells[0].Value == 1)
            {
                MessageBox.Show("نظراً لأن حساب المسؤول يتحكم في جميع جوانب النظام، فإن إجراء أي تعديل عليه قد يؤدي إلى عواقب وخيمة، لذلك تم تقييد الوصول إليه.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (clsGlobal.CurrentUser.Permission != -1)
            {
                MessageBox.Show("تعديل هذه البيانات من صلاحيات المسؤول المباشر فقط.\n يرجى توجيه طلبك الى مديرك.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!clsEmployee.IsEmployeeIsActive(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[1].Value.ToString())))
            {
                MessageBox.Show("تم إنهاء خدمة الموظف.", "!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmAddEditUser frm = new frmAddEditUser((short)dgvClients.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            Task task1 = _RefreshClientList();
        }

        private void ToolShowUserInfo_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;
            frmShowEmployeeInfo frm = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[1].Value.ToString()));
            frm.ShowDialog();
        }

        private void ToolPauseUser_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            if ((short)dgvClients.CurrentRow.Cells[0].Value == 1)
            {
                MessageBox.Show("نظراً لأن حساب المسؤول يتحكم في جميع جوانب النظام، فإن إجراء أي تعديل عليه قد يؤدي إلى عواقب وخيمة، لذلك تم تقييد الوصول إليه.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }


            if (!clsEmployee.IsEmployeeIsActive(clsEmployee.GetEmployeeIDByName(dgvClients.CurrentRow.Cells[1].Value.ToString())))
            {
                MessageBox.Show("تم إنهاء خدمة الموظف.", "!", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            clsUser _User = clsUser.Find(clsUser.GetUserNameByUserID((short)dgvClients.CurrentRow.Cells[0].Value));
            if ((bool)dgvClients.CurrentRow.Cells[3].Value == true)
            {
                _User.IsActive = false;
                if (_User.Save())
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    if (clsGlobal.CurrentUser.UserID == _User.UserID)
                    {
                        Application.Exit();
                    }
                    Task task1 = _RefreshClientList();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                _User.IsActive = true;
                if (_User.Save())
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Task task1 = _RefreshClientList();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void cmClient_Opening(object sender, CancelEventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;
            if ((bool)dgvClients.CurrentRow.Cells[3].Value == true)
            {
                cmClient.Items[3].Text = "تعليق حساب المستخدم";
                return;
            }
            else
            {
                cmClient.Items[3].Text = "تفعيل حساب المستخدم";
            }

        }
    }
}
