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
    public partial class frmListPerished : Form
    {
        public frmListPerished()
        {
            InitializeComponent();
        }

        private DataTable _dtAllHistorySales;

        private async Task _RefreshOrdersForRetuenGoods()
        {
            _dtAllHistorySales =  clsDamagedGood.GetAllStatisticsPerDamagedGoods();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshOrdersForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsDamagedGood.GetAllStatisticsPerDamagedGoodsInThisYear();
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private void frmListPerished_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();

                dgvProducts.Columns[0].HeaderText = "ID";
                dgvProducts.Columns[0].Width = 80;

                dgvProducts.Columns[1].HeaderText = "المنتج";
                dgvProducts.Columns[1].Width = 168;

                dgvProducts.Columns[2].HeaderText = "وحدة القياس";
                dgvProducts.Columns[2].Width = 144;

                dgvProducts.Columns[3].HeaderText = "كمية الهالك";
                dgvProducts.Columns[3].Width = 160;

                dgvProducts.Columns[4].HeaderText = "تكلفة الهالك";
                dgvProducts.Columns[4].Width = 170;

                dgvProducts.Columns[5].HeaderText = "نسبته من الوارد";
                dgvProducts.Columns[5].Width = 146;

                dgvProducts.Columns[6].HeaderText = "الوارد";
                dgvProducts.Columns[6].Width = 153;

                dgvProducts.Columns[7].HeaderText = "الصنف";
                dgvProducts.Columns[7].Width = 104;

                dgvProducts.Columns[8].HeaderText = "القسم";
                dgvProducts.Columns[8].Width = 136;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.SelectedIndex = 0;
            cbFilterBy.Visible = true;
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
                    FilterColumn.Append("ProductID");
                    break;



                case "المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("Name");
                    break;

                case "الصنف":
                    FilterColumn.Clear();
                    FilterColumn.Append("Item");
                    break;

                case "القسم":
                    FilterColumn.Clear();
                    FilterColumn.Append("Section");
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

            if (FilterColumn.ToString() == "ProductID")
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllHistorySales.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolNewPerished_Click (object sender, EventArgs e)
        {
            frmAddDamagedGoods frm = new frmAddDamagedGoods();
            frm.ShowDialog();
            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
            }
            else
            {
                Task task1 = _RefreshOrdersForRetuenGoods();
            }
            cbFilterBy.SelectedIndex = 0;  
        }

        private void chInThisYear_CheckedChanged(object sender, EventArgs e)
        {
            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
            }
            else
            {
                Task task1 = _RefreshOrdersForRetuenGoods();
            }
            cbFilterBy.SelectedIndex = 0;

        }

        private void ToolHistoryDamagedGoods_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            frmHistoryDamagedGoodsForProducts frm = new frmHistoryDamagedGoodsForProducts(Convert.ToInt32(dgvProducts.CurrentRow.Cells[0].Value)
                , chInThisYear.Checked == true ? true : false);
            frm.ShowDialog();


        }

        private void dgvProducts_KeyDown(object sender, KeyEventArgs e)
        {
            //frmAddDamagedGoods frm = new frmAddDamagedGoods();
            //frm.ShowDialog();
            //if (chInThisYear.Checked)
            //{
            //    Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
            //}
            //else
            //{
            //    Task task1 = _RefreshOrdersForRetuenGoods();
            //}
            //cbFilterBy.SelectedIndex = 0;
        }

        private void dgvProducts_DoubleClick(object sender, EventArgs e)
        {
            frmAddDamagedGoods frm = new frmAddDamagedGoods();
            frm.ShowDialog();
            if (chInThisYear.Checked)
            {
                Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
            }
            else
            {
                Task task1 = _RefreshOrdersForRetuenGoods();
            }
            cbFilterBy.SelectedIndex = 0;
        }
    }
}
