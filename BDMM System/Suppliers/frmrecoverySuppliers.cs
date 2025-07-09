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
    public partial class frmrecoverySuppliers : Form
    {
        public frmrecoverySuppliers()
        {
            InitializeComponent();
        }
        private DataTable _dtAlClients;

        private void _FillItemInComboBox()
        {
            DataTable dtItem = clsSupplierType.GetAllSupplierType();
            cbItemName.Items.Clear();
            cbItemName.Items.Add("الكل");
            foreach (DataRow row in dtItem.Rows)
            {
                cbItemName.Items.Add(row["Name"]);
            }
            if (cbItemName.Items.Count > 0)
                cbItemName.SelectedIndex = 0;
        }

        private async Task _RefreshSupplierByPage()
        {
            _dtAlClients = clsSupplier.GetAllDeletedSuppliertByPage(_PageNumber);
            dgvSupplier.DataSource = _dtAlClients;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();
        }

        private async Task _RefreshSupplier()
        {
            _dtAlClients = clsSupplier.GetAllDeletedSupplier();
            dgvSupplier.DataSource = _dtAlClients;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
        }

        private void _ReseteDefultValue()
        {
            _FillItemInComboBox();
            cbFilterBy.SelectedIndex = 0;
        }

        private void frmrecoverySuppliers_Load(object sender, EventArgs e)
        {

            _RefreshSupplierByPage();
            _ReseteDefultValue();

            dgvSupplier.Columns[0].HeaderText = "ID";
            dgvSupplier.Columns[0].Width = 85;

            dgvSupplier.Columns[1].HeaderText = "الاسم";
            dgvSupplier.Columns[1].Width = 260;

            dgvSupplier.Columns[2].HeaderText = "تصنيف المورد";
            dgvSupplier.Columns[2].Width = 165;

            dgvSupplier.Columns[3].HeaderText = "اختيار";
            dgvSupplier.Columns[3].Width = 175;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            dgvSupplier.Columns[0].ReadOnly = true;
            dgvSupplier.Columns[1].ReadOnly = true;
            dgvSupplier.Columns[2].ReadOnly = true;
            cbPageOrAll.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "تصنيف المورد")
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

                case "تصنيف المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("SupplierType");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAlClients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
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
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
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
                lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
            }
            else
            {
                _dtAlClients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "SupplierType", cbItemName.Text.Trim());
                lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();
            }
        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshSupplierByPage();
            }
            else
            {
                Task Task1 = _RefreshSupplier();
                _Disable_EnablePage(false);
            }

        }

        short _PageNumber = 1;
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void btnNext_Click(object sender, EventArgs e)
        {

            if (dgvSupplier.Rows.Count >= 10)
            {
                _PageNumber++;

                _RefreshSupplierByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshSupplierByPage();

            }
        }

        private void btnRecovery_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count == 0)
                return;

            bool result = false;
            for (short i = 0; i < dgvSupplier.Rows.Count; i++)
            {
                if ((bool)dgvSupplier.Rows[i].Cells[3].Value == true)
                {
                    result = clsSupplier.RecoverSupplierByID((short)dgvSupplier.Rows[i].Cells[0].Value);
                }
            }
            if (result)
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            _RefreshSupplierByPage();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            for (short i = 0; i < dgvSupplier.Rows.Count; i++)
            {
                dgvSupplier.Rows[i].Cells[3].Value = true;
            }
        }
    }
}
