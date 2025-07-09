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
    public partial class frmListPaymentReminders : Form
    {
        public frmListPaymentReminders()
        {
            InitializeComponent();
        }

        private DataTable _dtAllHistorySales;

        private async Task _RefreshSalesForRetuenGoods()
        {
            _dtAllHistorySales = clsUser.GetAllPaymentReminders(comboBox1.SelectedIndex == 0 ? false : true);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
       
        private void frmListPaymentReminders_Load(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = 0;

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 106;

            dgvProducts.Columns[1].HeaderText = "المبلغ";
            dgvProducts.Columns[1].Width = 195;

            dgvProducts.Columns[2].HeaderText = "التاريخ";
            dgvProducts.Columns[2].Width = 188;

            dgvProducts.Columns[3].HeaderText = "تصنيفه";
            dgvProducts.Columns[3].Width = 80;

            dgvProducts.Columns[4].HeaderText = "ID";
            dgvProducts.Columns[4].Width = 195;

            dgvProducts.Columns[5].HeaderText = "الجهة";
            dgvProducts.Columns[5].Width = 203;

            dgvProducts.Columns[6].HeaderText = "ملاحظات";
            dgvProducts.Columns[6].Width = 333;

            dgvProducts.Columns[7].HeaderText = "الموظف";
            dgvProducts.Columns[7].Width = 160;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

            dgvProducts.Columns[4].Visible = false;
           cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
            dgvProducts.Visible = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            Task task = _RefreshSalesForRetuenGoods();

            if (comboBox1.SelectedIndex == 0)
            {
                ToolCash.Text = "دفع نقدي";
                ToolBank.Text = "دفع بنكي";
            }
            else
            {
                ToolCash.Text = "استلام نقدي";
                ToolBank.Text = "استلام بنكي";
            }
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

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();
             
            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("ReminderID");
                    break;
  
                case "التصنيف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Type");
                    break;

                case "الجهة":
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
                _dtAllHistorySales.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "ReminderID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void ToolcmAddNewPaymentReminders_Click(object sender, EventArgs e)
        {
            frmAddPaymentReminders frm = new frmAddPaymentReminders();
            frm.ShowDialog();
            comboBox1_SelectedIndexChanged(null, null);
        }

        private void ToolClientPurchases_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            switch (dgvProducts.CurrentRow.Cells[3].Value.ToString())
            {
                case "عميل":
                    frmShowClientInfo frm = new frmShowClientInfo(clsClient.GetClientIDByName(dgvProducts.CurrentRow.Cells[5].Value.ToString()));
                    frm.ShowDialog();
                    break;

                case "مورد":
                    frmShowSupplierInfo frm1 = new frmShowSupplierInfo(clsSupplier.GetSupplierIDByName(dgvProducts.CurrentRow.Cells[5].Value.ToString()));
                    frm1.ShowDialog();
                    break;

                case "موظف":
                    frmShowEmployeeInfo frm2 = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvProducts.CurrentRow.Cells[5].Value.ToString()));
                    frm2.ShowDialog();
                    break;
            } 
        }

        private void ToolClientInfo_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmShowEmployeeInfo frm2 = new frmShowEmployeeInfo(clsEmployee.GetEmployeeIDByName(dgvProducts.CurrentRow.Cells[7].Value.ToString()));
            frm2.ShowDialog();
        }

        private void ToolDelete_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;
            if (MessageBox.Show(" هل أنت متأكد من انك تريد حذف التذكير ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
            {
                if(clsUser.DeletePaymentReminders(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString())))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    comboBox1_SelectedIndexChanged(null, null);
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void ToolCash_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                frmAddCashPayment frm = new frmAddCashPayment(frmAddCashPayment.enMode.All);
                frm.ShowDialog();
                if (MessageBox.Show(" هل تريد حذف التذكير ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (clsUser.DeletePaymentReminders(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString())))
                    {
                        MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comboBox1_SelectedIndexChanged(null, null);
                    }
                    else
                        MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                frmReceiveCashing frm1 = new frmReceiveCashing(frmReceiveCashing.enMode.FromClient);
                frm1.ShowDialog();
                if (MessageBox.Show(" هل تريد حذف التذكير ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (clsUser.DeletePaymentReminders(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString())))
                    {
                        MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comboBox1_SelectedIndexChanged(null, null);
                    }
                    else
                        MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

        private void ToolBank_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == 0)
            {
                frmBankTransferTo frm = new frmBankTransferTo(frmBankTransferTo.enMode.All);
                frm.ShowDialog();
                if (MessageBox.Show(" هل تريد حذف التذكير ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (clsUser.DeletePaymentReminders(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString())))
                    {
                        MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comboBox1_SelectedIndexChanged(null, null);
                    }
                    else
                        MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                frmReceivingBankTransfers frm1 = new frmReceivingBankTransfers(frmReceivingBankTransfers.enMode.FromClient);
                frm1.ShowDialog();
                if (MessageBox.Show(" هل تريد حذف التذكير ؟", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                {
                    if (clsUser.DeletePaymentReminders(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value.ToString())))
                    {
                        MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        comboBox1_SelectedIndexChanged(null, null);
                    }
                    else
                        MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            
        }
    }
}
