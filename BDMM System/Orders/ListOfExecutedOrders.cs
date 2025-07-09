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
    public partial class ListOfExecutedOrders : Form
    {
        public ListOfExecutedOrders()
        {
            InitializeComponent();
        }
        private DataTable _dtAllOrderRequested;


        private async Task _RefreshOrderRequestedListByPage()
        {
            _dtAllOrderRequested = clsOrder.GetAllOrderExecutedByPage(_PageNumber);
            dgvOrderRequested.DataSource = _dtAllOrderRequested;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvOrderRequested.Rows.Count.ToString();
        }

        private void ListOfExecutedOrders_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshOrderRequestedListByPage();


            dgvOrderRequested.Columns[0].HeaderText = "ID";
            dgvOrderRequested.Columns[0].Width = 80;

            dgvOrderRequested.Columns[1].HeaderText = "بيان";
            dgvOrderRequested.Columns[1].Width = 240;

            dgvOrderRequested.Columns[2].HeaderText = "اجمالي السعر";
            dgvOrderRequested.Columns[2].Width = 170;

            dgvOrderRequested.Columns[3].HeaderText = "تاريخ الطلب";
            dgvOrderRequested.Columns[3].Width = 155;

            dgvOrderRequested.Columns[4].HeaderText = "تاريخ الوصول ";
            dgvOrderRequested.Columns[4].Width = 155;

            dgvOrderRequested.Columns[5].HeaderText = "المورد";
            dgvOrderRequested.Columns[5].Width = 175;

            dgvOrderRequested.Columns[6].HeaderText = "المخزن";
            dgvOrderRequested.Columns[6].Width = 175;


            dgvOrderRequested.Columns[7].HeaderText = "المستلم";
            dgvOrderRequested.Columns[7].Width = 120;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
            btnPrevious.Visible = true;
            btnNext.Visible = true;
            txtPageNumber.Visible = true;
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

        private void ToolViewInvoice_Click(object sender, EventArgs e)
        {
            if (dgvOrderRequested.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvOrderRequested.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }
        short _PageNumber = 1;
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
              Task task1 =  _RefreshOrderRequestedListByPage();

            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvOrderRequested.Rows.Count >= 15)
            {
                _PageNumber++;

                Task task1 = _RefreshOrderRequestedListByPage();
            }
        }
    }
}
