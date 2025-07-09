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
    public partial class frmListMergeCustody : Form
    {
        public frmListMergeCustody(string NameEmployee,int MainCustodyID)
        {
            InitializeComponent();
            lbNameEmployee.Text = NameEmployee;
            _EmployeeID = clsEmployee.GetEmployeeIDByName(NameEmployee);
            _MainCustodyID = MainCustodyID;
        }
        short _EmployeeID = -1;
        int _MainCustodyID = -1;
        private DataTable _dtAllCustody;

        private async Task _RefreshExpensesList()
        {
            _dtAllCustody = clsFinancialCustody.GetAllCustodyByEmployeeID(_EmployeeID);
            dgvMergeCustody.DataSource = _dtAllCustody;
            lblRecordsCount.Text = dgvMergeCustody.Rows.Count.ToString();

            dgvMergeCustody.Columns[0].ReadOnly = true; dgvMergeCustody.Columns[1].ReadOnly = true; dgvMergeCustody.Columns[2].ReadOnly = true; dgvMergeCustody.Columns[3].ReadOnly = true;

            foreach (DataGridViewRow row in dgvMergeCustody.Rows)
            {

                if (Convert.ToInt32(row.Cells[0].Value) == _MainCustodyID)
                    row.Cells[4].Value = true;
            }


        }
        private void frmListMergeCustody_Load(object sender, EventArgs e)
        {

            Task task1 = _RefreshExpensesList();
             
          
                dgvMergeCustody.Columns[0].HeaderText = "ID";
                dgvMergeCustody.Columns[0].Width = 106;

                dgvMergeCustody.Columns[1].HeaderText = "المبلغ";
                dgvMergeCustody.Columns[1].Width = 200;

                dgvMergeCustody.Columns[2].HeaderText = "المبلغ المتبقي";
                dgvMergeCustody.Columns[2].Width = 200; 
                
                dgvMergeCustody.Columns[3].HeaderText = "التاريخ";
                dgvMergeCustody.Columns[3].Width = 200;

                dgvMergeCustody.Columns[4].HeaderText = "اختيار";
                dgvMergeCustody.Columns[4].Width = 70;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private string _GetTheEntireInvoice()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvMergeCustody.Rows)
            {
                if (!row.IsNewRow)
                {
                    if(Convert.ToInt32( row.Cells[0].Value) != _MainCustodyID)
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("@@");  // ID 
                }
            }
            return sb.ToString();
        }


        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvMergeCustody.Rows.Count == 1)
            {
                MessageBox.Show(" لا يوجد سوى عهدة واحدة لدى هذا الموظف", "error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _dtAllCustody.DefaultView.RowFilter = string.Format("[{0}] = {1}", "Select", true);

            if (dgvMergeCustody.Rows.Count <= 1)
            {
                MessageBox.Show(" يلزم أقل شئ دمج عهدتين على الأقل", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
               Task task1 = _RefreshExpensesList();
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من عملية الدمج ؟ لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                return;


            if (clsFinancialCustody.AddNewMergeCustody(_MainCustodyID, _GetTheEntireInvoice(), (byte)dgvMergeCustody.Rows.Count, clsGlobal.CurrentUser.UserID)) 
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

           
        }

        private void dgvMergeCustody_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvMergeCustody.Rows.Count == 1)
                {
                    MessageBox.Show(" لا يوجد سوى عهدة واحدة لدى هذا الموظف", "error", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                _dtAllCustody.DefaultView.RowFilter = string.Format("[{0}] = {1}", "Select", true);

                if (dgvMergeCustody.Rows.Count <= 1)
                {
                    MessageBox.Show(" يلزم أقل شئ دمج عهدتين على الأقل", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Task task1 = _RefreshExpensesList();
                    return;
                }

                if (MessageBox.Show("هل أنت متأكد من عملية الدمج ؟ لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                    return;


                if (clsFinancialCustody.AddNewMergeCustody(_MainCustodyID, _GetTheEntireInvoice(), (byte)dgvMergeCustody.Rows.Count, clsGlobal.CurrentUser.UserID))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
 
    }
}