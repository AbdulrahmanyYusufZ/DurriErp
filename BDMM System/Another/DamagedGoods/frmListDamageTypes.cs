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
    public partial class frmListDamageTypes : Form
    {
        public frmListDamageTypes()
        {
            InitializeComponent();
        }
        private DataTable _dtAllSupplierType;

        private async Task _RefreshSupplierType()
        {
            _dtAllSupplierType = clsDamagedGood.GetGetAllDamagedType();
            dgvSupplierType.DataSource = _dtAllSupplierType;
            lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
        }

        public delegate void DataBackEventHandler(object sender, string NameDamagedType, byte DamageTypeID);


        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private void frmListDamageTypes_Load(object sender, EventArgs e)
        {
           Task task1 = _RefreshSupplierType();


            dgvSupplierType.Columns[0].HeaderText = "ID";
            dgvSupplierType.Columns[0].Width = 75;

            dgvSupplierType.Columns[1].HeaderText = "الاسم";
            dgvSupplierType.Columns[1].Width = 320;



            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            cbFilterBy.SelectedIndex = 0;
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();


            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("DamagedTypeID");
                    break;




                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;



                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSupplierType.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "DamagedTypeID")
            {
                _dtAllSupplierType.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSupplierType.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvSupplierType.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text != "الكل")
                txtFilterValue.Visible = true;

            else
                txtFilterValue.Visible = false;

            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);

        }

        private void ToolcmAddSupplierType_Click(object sender, EventArgs e)
        {
            frmAddEditDamagedType frm = new frmAddEditDamagedType();
            frm.ShowDialog();
            Task task1 = _RefreshSupplierType(); 
            
        }

        private void dgvSupplierType_DoubleClick(object sender, EventArgs e)
        {
            if (dgvSupplierType.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvSupplierType.CurrentRow.Cells[1].Value, Convert.ToByte(dgvSupplierType.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvSupplierType.Rows.Count > 0)
            {
                frmAddEditDamagedType frm = new frmAddEditDamagedType(dgvSupplierType.CurrentRow.Cells[1].Value.ToString(), Convert.ToByte(dgvSupplierType.CurrentRow.Cells[0].Value));
                frm.ShowDialog();
                Task task1 = _RefreshSupplierType();
            }
        }

        private void dgvSupplierType_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgvSupplierType.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvSupplierType.CurrentRow.Cells[1].Value, Convert.ToByte(dgvSupplierType.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }
    }
}