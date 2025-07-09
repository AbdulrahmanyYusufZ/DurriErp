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
using System.Windows;
using System.Windows.Forms;

namespace BDMM_System
{
    public partial class frmHistoryDamagedGoodsForProducts : Form
    {
        public frmHistoryDamagedGoodsForProducts(int ProductID, bool InThisYear)
        {
            InitializeComponent();
            _ProductID = ProductID;
            _InThisYear = InThisYear;
        }
        int _ProductID = -1;
        bool _InThisYear = true;

        private DataTable _dtAllHistorySales;

        private async Task _RefreshOrdersForRetuenGoods()
        {
            _dtAllHistorySales = clsDamagedGood.GetAllHistoryDamagedGoodsForProducts(_ProductID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }
        private async Task _RefreshOrdersForRetuenGoodsInThisYear()
        {
            _dtAllHistorySales = clsDamagedGood.GetAllHistoryDamagedGoodsForProductsInThisYear(_ProductID);
            dgvProducts.DataSource = _dtAllHistorySales;
            lblRecordsCount.Text = dgvProducts.Rows.Count.ToString();
        }

        private void frmHistoryDamagedGoodsForProducts_Load(object sender, EventArgs e)
        {
            if (_InThisYear)
            {
                Task task1 = _RefreshOrdersForRetuenGoodsInThisYear();
                chInThisYear.Checked = true;
            }
            else
            {
                Task task1 = _RefreshOrdersForRetuenGoods();
                chInThisYear.Checked = false;
            }

            
                dgvProducts.Columns[0].HeaderText = "كمية الهالك";
                dgvProducts.Columns[0].Width = 160;

                dgvProducts.Columns[1].HeaderText = "وحدة القياس";
                dgvProducts.Columns[1].Width = 165;

                dgvProducts.Columns[2].HeaderText = "سبب التلف";
                dgvProducts.Columns[2].Width = 160;

                dgvProducts.Columns[3].HeaderText = "التاريخ";
                dgvProducts.Columns[3].Width = 135;

                dgvProducts.Columns[4].HeaderText = "تم التسجيل بواسطة";
                dgvProducts.Columns[4].Width = 160;

                dgvProducts.Columns[5].HeaderText = "ملاحظات";
                dgvProducts.Columns[5].Width = 165;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);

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
        }
    }
}
