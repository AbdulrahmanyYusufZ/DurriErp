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
    public partial class frmrecoveryClients : Form
    {
        public frmrecoveryClients()
        {
            InitializeComponent();
        }
        private DataTable _dtAlClients;

        private void _FillItemInComboBox()
        {
            DataTable dtItem = clsClientType.GetAllClientType();
            cbItemName.Items.Clear();
            cbItemName.Items.Add("الكل");
            foreach (DataRow row in dtItem.Rows)
            {
                cbItemName.Items.Add(row["Name"]);
            }
            if (cbItemName.Items.Count > 0)
                cbItemName.SelectedIndex = 0;
        }

        private async Task _RefreshClientsByPage()
        {
            _dtAlClients = clsClient.GetAllDeletedClientByPage(_PageNumber);
            dgvClients.DataSource = _dtAlClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshClient()
        {
            _dtAlClients = clsClient.GetAllDeletedClient();
            dgvClients.DataSource = _dtAlClients;
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void _ReseteDefultValue()
        {
            _FillItemInComboBox();
            cbFilterBy.SelectedIndex = 0;
        }

        private void frmrecoveryClients_Load(object sender, EventArgs e)
        {

            Task task1 = _RefreshClientsByPage();
            _ReseteDefultValue();

            dgvClients.Columns[0].HeaderText = "ID";
            dgvClients.Columns[0].Width = 85;

            dgvClients.Columns[1].HeaderText = "الاسم";
            dgvClients.Columns[1].Width = 280;

            dgvClients.Columns[2].HeaderText = "تصنيف العميل";
            dgvClients.Columns[2].Width = 200;

            dgvClients.Columns[3].HeaderText = "اختيار";
            dgvClients.Columns[3].Width = 200;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvClients.Columns[0].ReadOnly = true;
            dgvClients.Columns[1].ReadOnly = true;
            dgvClients.Columns[2].ReadOnly = true;
            cbPageOrAll.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "تصنيف العميل")
            {
                txtFilterValue.Visible = false;
                cbItemName.Visible = true;
                return;
            }
            cbItemName.Visible = false;
            cbItemName.SelectedIndex = 0;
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
                    FilterColumn.Append("ClientID");
                    break;

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "تصنيف العميل":
                    FilterColumn.Clear();
                    FilterColumn.Append("ClientType");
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

            if (FilterColumn.ToString() == "ClientID")
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void cbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbItemName.Text == "الكل")
            {
                _dtAlClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            }
            else
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "ClientType", cbItemName.Text.Trim());
                lblRecordsCount.Text = dgvClients.Rows.Count.ToString();
            }
        }
        short _PageNumber = 1;
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }
        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshClientsByPage();
            }
            else
            {
                Task Task1 = _RefreshClient();
                _Disable_EnablePage(false);
            }

        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (dgvClients.Rows.Count >= 10)
            {
                _PageNumber++;

                _RefreshClientsByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshClientsByPage();

            }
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
                    result = clsClient.RecoverClientByID((int)dgvClients.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

          Task task1 =  _RefreshClientsByPage();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            for (short i = 0; i < dgvClients.Rows.Count; i++)
            {
                dgvClients.Rows[i].Cells[3].Value = true;
            }
        }

        private void frmrecoveryClients_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvClients.Rows.Count; i++)
            {
                if ((bool)dgvClients.Rows[i].Cells[3].Value == true)
                {
                    result = clsClient.RecoverClientByID((int)dgvClients.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Task task1 = _RefreshClientsByPage();
        }

        private void dgvClients_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvClients.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvClients.Rows.Count; i++)
            {
                if ((bool)dgvClients.Rows[i].Cells[3].Value == true)
                {
                    result = clsClient.RecoverClientByID((int)dgvClients.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            Task task1 = _RefreshClientsByPage();
        }
    }
}
