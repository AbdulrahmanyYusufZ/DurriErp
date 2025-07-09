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
    public partial class frmrecoveryEmployee : Form
    {
        public frmrecoveryEmployee()
        {
            InitializeComponent();
        }

        private DataTable _dtAlClients;
        private async Task _RefreshEmployee()
        {
            _dtAlClients = clsEmployee.GetAllDeletedEmployees();
            dgvClients.DataSource = _dtAlClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }
        private void frmrecoveryEmployee_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshEmployee();


            dgvClients.Columns[0].HeaderText = "ID";
            dgvClients.Columns[0].Width = 85;

            dgvClients.Columns[1].HeaderText = "الاسم";
            dgvClients.Columns[1].Width = 250;

            dgvClients.Columns[2].HeaderText = "الوظيفة";
            dgvClients.Columns[2].Width = 195;

            dgvClients.Columns[3].HeaderText = "اختيار";
            dgvClients.Columns[3].Width = 195;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvClients.Columns[0].ReadOnly = true;
            dgvClients.Columns[1].ReadOnly = true;
            dgvClients.Columns[2].ReadOnly = true;

            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();



            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("EmployeeID");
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
                _dtAlClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "EmployeeID")
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvClients.Rows.Count; i++)
            {
                if ((bool)dgvClients.Rows[i].Cells[3].Value == true)
                {
                    result = clsEmployee.RecoverEmployeeByID((short)dgvClients.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Task task1 = _RefreshEmployee();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            for (short i = 0; i < dgvClients.Rows.Count; i++)
            {
                dgvClients.Rows[i].Cells[3].Value = true;
            }
        }
    }
}
