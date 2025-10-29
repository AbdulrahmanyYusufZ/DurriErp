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
    public partial class frmListSupplier : Form
    {
        public frmListSupplier()
        {
            InitializeComponent();

        }
        private DataTable _dtAllSupplier;


      

        private async Task _RefreshSupplierListByPage()
        {
            _dtAllSupplier = clsSupplier.GetAllSupplierByPage(_PageNumber);
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();

            cbFilterBy.SelectedIndex = 0;
            

        }

        private async Task _RefreshSupplierList()
        {
            _dtAllSupplier = clsSupplier.GetAllSupplier();
            dgvSupplier.DataSource = _dtAllSupplier;
            lblRecordsCount.Text = dgvSupplier.Rows.Count.ToString();


            cbFilterBy.SelectedIndex = 0;

        }

        private void frmListSupplier_Load(object sender, EventArgs e)
        {
            cbPageOrAll.SelectedIndex = 0;


            dgvSupplier.Columns[0].HeaderText = "ID";
            dgvSupplier.Columns[0].Width = 90;

            dgvSupplier.Columns[1].HeaderText = "اسم المورد";
            dgvSupplier.Columns[1].Width = 360;

            dgvSupplier.Columns[2].HeaderText = "المبلغ المستحق له";
            dgvSupplier.Columns[2].Width = 250;

            dgvSupplier.Columns[3].HeaderText = "تصنيف المورد";
            dgvSupplier.Columns[3].Width = 220;

            dgvSupplier.Columns[4].HeaderText = "رقم التليفون";
            dgvSupplier.Columns[4].Width = 180;

            txtPageNumber.Text = _PageNumber.ToString();


            clsFormat.FormStyler.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            lbRecord.Visible = true;
            lblRecordsCount.Visible = true;
            txtPageNumber.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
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

                case "الاسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "تصنيف المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("SupplierType");
                    break;

                case "رقم التليفون":
                    FilterColumn.Clear();
                    FilterColumn.Append("PhoneNumber");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllSupplier.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();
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
            lblRecordsCount.Text = _dtAllSupplier.Rows.Count.ToString();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID" || cbFilterBy.Text == "رقم التليفون")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolcmEditClient_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count <= 0)
                return;
            if (clsSupplier.IsSupplierExsis((short)dgvSupplier.CurrentRow.Cells[0].Value))
            {
                frmAddEditSupplier frm = new  frmAddEditSupplier((short)dgvSupplier.CurrentRow.Cells[0].Value);

                frm.ShowDialog();

                frmListSupplier_Load(null, null);
            }
        }

        private void ToolDeleteClient_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count <= 0)
                return;
        
            if (Convert.ToDecimal( dgvSupplier.CurrentRow.Cells[2].Value.ToString()) != 0)
            {
                MessageBox.Show("لا يمكن حذف المورد, يجب  تصفية الحساب اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المورد [" + dgvSupplier.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف المورد [" + dgvSupplier.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsSupplier.DeleteSupplier((Int16)dgvSupplier.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف المورد بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        cbPageOrAll_SelectedIndexChanged(null, null);
                    }
                    else
                        MessageBox.Show("لم يتم حذف الشخص", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ToolAddClient_Click(object sender, EventArgs e)
        {
            frmAddEditSupplier addEditSupplier = new frmAddEditSupplier();
            addEditSupplier.ShowDialog();

            if (cbPageOrAll.SelectedIndex == 0)
            {

                Task Task1 = _RefreshSupplierListByPage();
            }
            else
            {
                Task Task1 = _RefreshSupplierList();
                _Disable_EnablePage(false);


            }
        }

        private void ToolShowClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count <= 0)
                return;

            if (clsSupplier.IsSupplierExsis((Int16)dgvSupplier.CurrentRow.Cells[0].Value))
            {
                frmShowSupplierInfo frm = new frmShowSupplierInfo((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }

        private void dgvSupplier_DoubleClick(object sender, EventArgs e)
        {

            if (clsSupplier.IsSupplierExsis((Int16)dgvSupplier.CurrentRow.Cells[0].Value))
            {
                frmShowSupplierInfo frm = new frmShowSupplierInfo((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
                frm.ShowDialog();
            }
        }

        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }
        short _PageNumber = 1;
        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshSupplierListByPage();
            }
            else
            {
                Task Task1 = _RefreshSupplierList();
                _Disable_EnablePage(false);


            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvSupplier.Rows.Count == 15)
            {
                _PageNumber++;
                txtPageNumber.Text = _PageNumber.ToString();
                _RefreshSupplierListByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                txtPageNumber.Text = _PageNumber.ToString();
                _RefreshSupplierListByPage();

            }
        }

        private void قائمةالموردينالمحToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmrecoverySuppliers frm = new frmrecoverySuppliers();
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged(null, null);
        }

        private void ToolSupplierSupplies_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvSupplier.Rows.Count == 0)
                return;

            frmListSuppliersOrdersProducts frm = new frmListSuppliersOrdersProducts((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolcmCustomerAccountStatement_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvSupplier.Rows.Count == 0)
                return;

            frmHistoryOfOrdersFromSupplier frm = new frmHistoryOfOrdersFromSupplier((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolReturnProducts_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolReturnProducts.Tag)))
            {
                return;
            } 
            if (dgvSupplier.Rows.Count == 0)
                return;

            frmRemainingGoodsFromOrders frm = new frmRemainingGoodsFromOrders((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            cbPageOrAll_SelectedIndexChanged(null, null);
        }

        private void ToolcmSupplierAccountStatementByDetails_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolcmCustomerAccountStatement.Tag)))
            {
                return;
            }
            if (dgvSupplier.Rows.Count == 0)
                return;

            frmSupplierAccountStatementByDetails frm = new frmSupplierAccountStatementByDetails((Int16)dgvSupplier.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

        }
    }
}
