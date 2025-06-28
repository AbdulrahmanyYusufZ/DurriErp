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
    public partial class frmListOrdersRequested : Form
    {
        public frmListOrdersRequested()
        {
            InitializeComponent();
        }

        private DataTable _dtAllOrderRequested;

       
        private async Task _RefreshOrderRequestedList()
        {
            _dtAllOrderRequested = clsOrder.GetAllOrderRequested();
            dgvOrderRequested.DataSource = _dtAllOrderRequested;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvOrderRequested.Rows.Count.ToString();
        }

        private void frmListOrders_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshOrderRequestedList();

          
                dgvOrderRequested.Columns[0].HeaderText = "ID";
                dgvOrderRequested.Columns[0].Width = 80;

                dgvOrderRequested.Columns[1].HeaderText = "بيان";
                dgvOrderRequested.Columns[1].Width = 260;

                dgvOrderRequested.Columns[2].HeaderText = "اجمالي السعر";
                dgvOrderRequested.Columns[2].Width = 180;

                dgvOrderRequested.Columns[3].HeaderText = "تاريخ الطلب";
                dgvOrderRequested.Columns[3].Width = 185;

                dgvOrderRequested.Columns[4].HeaderText = "تاريخ الوصول المتوقع";
                dgvOrderRequested.Columns[4].Width = 185;

                dgvOrderRequested.Columns[5].HeaderText = "المورد";
                dgvOrderRequested.Columns[5].Width = 185; 
                
                dgvOrderRequested.Columns[6].HeaderText = "المخزن";
                dgvOrderRequested.Columns[6].Width = 185;
            
                dgvOrderRequested.Columns[7].HeaderText = "الدفع";
                dgvOrderRequested.Columns[7].Width = 100;
            
            
                dgvOrderRequested.Columns[8].HeaderText = "تم بواسطة";
                dgvOrderRequested.Columns[8].Width = 120; 
            
            cbFilterBy.Visible = true;

        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvOrderRequested.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("OrderID");
                    break;

                case "المورد":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;

                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllOrderRequested.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvOrderRequested.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "OrderID")
            {
                _dtAllOrderRequested.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllOrderRequested.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvOrderRequested.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.IsTextBoxNumberOnly(e);
        }
      
        private void toolAddOrder_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(toolAddOrder.Tag)))
            {
                return;
            }
            frmAddEditOrder addEditOrder = new frmAddEditOrder();
            addEditOrder.Show();
            Task task1 = _RefreshOrderRequestedList();        
        }

        private void ToolEditOrder_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolEditOrder.Tag)))
            {
                return;
            }
            if (dgvOrderRequested.Rows.Count > 0)
            {

                short Index = (short)dgvOrderRequested.CurrentRow.Index;
                frmAddEditOrder addEditOrder = new frmAddEditOrder((int)dgvOrderRequested.CurrentRow.Cells[0].Value);
                addEditOrder.Show();
                Task task1 = _RefreshOrderRequestedList();
                dgvOrderRequested.Rows[0].Selected = false;
                dgvOrderRequested.Rows[Index].Selected = true;
            }

        }

        private void ToolViewInvoice_Click(object sender, EventArgs e)
        {
            if (dgvOrderRequested.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvOrderRequested.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        private void ToolCancleOrder_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(ToolCancleOrder.Tag)))
            {
                return;
            }
            if (dgvOrderRequested.Rows.Count <= 0)
                return;

            //if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية ", "تأكيد الالغاء", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            //{
            //    if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية", "تأكيد الالغاء", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            //    {
            //        if (clsOrder.CancleOrder((int)dgvOrderRequested.CurrentRow.Cells[0].Value, false)) 
            //        {
            //            MessageBox.Show("تم الغاء الطلبية بنجاح", "Done",MessageBoxButtons.OK,MessageBoxIcon.Information);
            //         Task Task1 =   _RefreshOrderRequestedList();
            //        }
            //        else
            //        {
            //            MessageBox.Show("Something is wrong !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        }


            //    }
            //}
            frmAddEditOrder frm = new frmAddEditOrder((int)dgvOrderRequested.CurrentRow.Cells[0].Value,true);
            frm.ShowDialog();
            Task Task1 =   _RefreshOrderRequestedList();

        }
        private string _GetTheEntireInvoice()
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (!row.IsNewRow)
                {
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[1].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[3].Value?.ToString() ?? string.Empty).Append("//")
                      .Append(row.Cells[4].Value?.ToString() ?? string.Empty).Append("@@");
                }
            }
            return sb.ToString();
        }
        private void _HandleInvoice()
        {
            DataTable _dtPurchaseInvoice = clsOrder.GetAllPurchaseInvoiceByOrderID((int)dgvOrderRequested.CurrentRow.Cells[0].Value);
            if (_dtPurchaseInvoice == null)
            {
                MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }
            foreach (DataRow row in _dtPurchaseInvoice.Rows)
            {
                dgvProductList.Rows.Add(row[0].ToString(), row[1].ToString(), row[2].ToString(), row[3].ToString());
            }
        }

        private void toolOrderReceived_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight(Convert.ToInt32(toolOrderReceived.Tag)))
            {
                return;
            }
            if (dgvOrderRequested.Rows.Count <= 0)
                return;

       //  if ((string)dgvOrderRequested.CurrentRow.Cells[7].Value == "قيد الانتظار")
       //     {
       //         MessageBox.Show("قم بتسوية الدفع اولا", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
       //        return;
       //   }
            if (MessageBox.Show("هل أنت متأكد من وصول الطلبية ؟ ", "", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد من وصول الطلبية ؟", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    _HandleInvoice();

                    if (clsOrder.OrderReceivedDone((int)dgvOrderRequested.CurrentRow.Cells[0].Value,  clsGlobal.CurrentUser.UserID))
                    {
                        MessageBox.Show("تم اضافة الطلبية بالمخزن بنجاح", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task task1 = _RefreshOrderRequestedList();
                    }
                    else
                        MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

       
    }
}