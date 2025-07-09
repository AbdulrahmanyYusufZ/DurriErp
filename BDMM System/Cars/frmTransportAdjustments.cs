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
    public partial class frmTransportAdjustments : Form
    {
        public frmTransportAdjustments()
        {
            InitializeComponent();
        }
        public frmTransportAdjustments(bool GetDataBackEvent)
        {
            InitializeComponent();
            _GetDataBackEvent = GetDataBackEvent;
        }
        bool _GetDataBackEvent = false;
        public delegate void DataBackEventHandler(object sender, short SupplierID, string SuupplierName, decimal AllAmouunt);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;



        private DataTable _dtAllSupplier;
        private void _FillSupplierTypeInComboBox()
        {
            DataTable dtClientType = clsSupplierType.GetAllSupplierType();

            foreach (DataRow row in dtClientType.Rows)
            {
                cbSupplierType.Items.Add(row["Name"]);
            }
            if (cbSupplierType.Items.Count > 0)
                cbSupplierType.SelectedIndex = 0;
        }
        private async Task _RefreshCarsList()
        {
            _dtAllSupplier = clsCar.GetAllTransportAdjustments();
            dgvCars.DataSource = _dtAllSupplier;


            // Supplier Type
            _FillSupplierTypeInComboBox();

            cbFilterBy.SelectedIndex = 0;
             
            lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
             
        }
        private void frmTransportAdjustments_Load(object sender, EventArgs e)
        {

            Task Task1 = _RefreshCarsList();


            dgvCars.Columns[0].HeaderText = "ID";
            dgvCars.Columns[0].Width = 100;

            dgvCars.Columns[1].HeaderText = "المورد";
            dgvCars.Columns[1].Width = 260;

            dgvCars.Columns[2].HeaderText = "تصنيف المورد";
            dgvCars.Columns[2].Width = 200;

            dgvCars.Columns[3].HeaderText = "المبلغ المستحق";
            dgvCars.Columns[3].Width = 200;

            cbFilterBy.Visible = true;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {

            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("SupplierID");
                    break;

                case "المورد":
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
                _dtAllSupplier.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "SupplierID")
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "تصنيف المورد")
            {
                txtFilterValue.Visible = false;
                cbSupplierType.Visible = true;
                return;
            }
            cbSupplierType.Visible = false;
            cbSupplierType.SelectedIndex = 0;
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void cbSupplierType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSupplierType.Text == "الكل")
            {
                _dtAllSupplier.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();
            }
            else
            {
                _dtAllSupplier.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "SupplierType", cbSupplierType.Text.Trim());
                lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();
            }
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.IsTextBoxNumberOnly(e);
        }

        private void dgvCars_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count > 0 && _GetDataBackEvent)
            {
                DataBack?.Invoke(this, (short)dgvCars.CurrentRow.Cells[0].Value, (string)dgvCars.CurrentRow.Cells[1].Value, Convert.ToDecimal(dgvCars.CurrentRow.Cells[3].Value));
                this.Close();
            }
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count > 0 && _GetDataBackEvent)
            {
                DataBack?.Invoke(this, (short)dgvCars.CurrentRow.Cells[0].Value, (string)dgvCars.CurrentRow.Cells[1].Value, Convert.ToDecimal(dgvCars.CurrentRow.Cells[3].Value));
                this.Close();
            }
        }

        private void ToolcmAddCar_Click(object sender, EventArgs e)
        {
            frmReceiveCashing frm = new frmReceiveCashing(frmReceiveCashing.enMode.FromSupplier);
            frm.ShowDialog();
           Task task1= _RefreshCarsList();
        }

        private void ToolReceivingAtransferBank_Click(object sender, EventArgs e)
        {
            frmReceivingBankTransfers frm = new frmReceivingBankTransfers(frmReceivingBankTransfers.enMode.FromSupplier);
            frm.ShowDialog();
            Task task1 = _RefreshCarsList();
        }

        private void ToolcmSupplierInfo_Click(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count <= 0)
                return;

            frmShowSupplierInfo frm = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvCars.CurrentRow.Cells[1].Value.ToString()));
            frm.ShowDialog();
        }

        private void frmTransportAdjustments_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvCars.Rows.Count > 0 && _GetDataBackEvent)
                {
                    DataBack?.Invoke(this, (short)dgvCars.CurrentRow.Cells[0].Value, (string)dgvCars.CurrentRow.Cells[1].Value, Convert.ToDecimal(dgvCars.CurrentRow.Cells[3].Value));
                    this.Close();
                }
            }
        }

        private void dgvCars_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvCars.Rows.Count > 0 && _GetDataBackEvent)
                {
                    DataBack?.Invoke(this, (short)dgvCars.CurrentRow.Cells[0].Value, (string)dgvCars.CurrentRow.Cells[1].Value, Convert.ToDecimal(dgvCars.CurrentRow.Cells[3].Value));
                    this.Close();
                }
            }
        }
    }
}
