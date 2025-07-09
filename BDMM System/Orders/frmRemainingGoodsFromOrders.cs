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
    public partial class frmRemainingGoodsFromOrders : Form
    {
        public frmRemainingGoodsFromOrders(short? SupplierID)
        {
            InitializeComponent();
            _SupplierID = SupplierID;
        }
        short ? _SupplierID = null;
        private DataTable _dtAllOrderRequested;
        private async Task _RefreshOrderRequestedListForSupplier(short? SupplierID)
        {
            _dtAllOrderRequested = clsOrder.GetAllOrderWithStockReminingForSupplier(SupplierID?? null);
            dgvProductList.DataSource = _dtAllOrderRequested;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvProductList.Rows.Count.ToString();
        }
        private async Task _RefreshOrderRequestedList()
        {
            _dtAllOrderRequested = clsOrder.GetAllOrderWithStockRemining();
            dgvProductList.DataSource = _dtAllOrderRequested;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvProductList.Rows.Count.ToString();
        }

        private void _VisibleToolForReturningMode()
        {
            btnSave.Visible = true;
            lbNoteForReturnGoods.Visible = true; lbReturnValues.Visible = true; txtReturnPrice.Visible = true;
            ToolChangeMeasuringUnit.Visible = true;
            dgvProductList.Columns[0].ReadOnly = true; dgvProductList.Columns[1].ReadOnly = true;
            dgvProductList.Columns[2].ReadOnly = true; dgvProductList.Columns[3].ReadOnly = true;
            dgvProductList.Columns[4].ReadOnly = true; dgvProductList.Columns[5].ReadOnly = true;
            dgvProductList.Columns[8].ReadOnly = true; dgvProductList.Columns[7].ReadOnly = true;
            dgvProductList.Columns[10].ReadOnly = true; dgvProductList.Columns[9].ReadOnly = true;
            dgvProductList.Columns[11].ReadOnly = true;


        }

        private void frmRemainingGoodsFromOrders_Load(object sender, EventArgs e)
        {
            if (_SupplierID != null) 
            {
                Task Task1 = _RefreshOrderRequestedListForSupplier(_SupplierID);

                dgvProductList.Columns[0].HeaderText = "رقم الطلب";
                dgvProductList.Columns[0].Width = 90;

                dgvProductList.Columns[1].HeaderText = "المورد";
                dgvProductList.Columns[1].Width = 200;

                dgvProductList.Columns[2].HeaderText = "المنتج";
                dgvProductList.Columns[2].Width = 200;

                dgvProductList.Columns[3].HeaderText = "الكمية المشتراه";
                dgvProductList.Columns[3].Width = 145;

                dgvProductList.Columns[4].HeaderText = "وحدة القياس";
                dgvProductList.Columns[4].Width = 145;

                dgvProductList.Columns[5].HeaderText = "الكمية المتبقية";
                dgvProductList.Columns[5].Width = 135;

                dgvProductList.Columns[6].HeaderText = "كمية المرتجع";
                dgvProductList.Columns[6].Width = 135;

                dgvProductList.Columns[7].HeaderText = "تاريخ الوصول";
                dgvProductList.Columns[7].Width = 160;

                dgvProductList.Columns[8].HeaderText = "تاريخ الانتاج";
                dgvProductList.Columns[8].Width = 160;

                dgvProductList.Columns[9].HeaderText = "تاريخ الانتهاء";
                dgvProductList.Columns[9].Width = 160;


                dgvProductList.Columns[10].HeaderText = "المخزن";
                dgvProductList.Columns[10].Width = 140;

                dgvProductList.Columns[11].HeaderText = "purchasesInvoiceID";
                dgvProductList.Columns[11].Width = 0;

                dgvProductList.Columns[12].HeaderText = "سعر الوحدة";
                dgvProductList.Columns[12].Width = 130;


                Parallel.Invoke(
            () => _VisibleToolForReturningMode());


            }
            else
            {
                Task Task1 = _RefreshOrderRequestedList();

                dgvProductList.Columns[0].HeaderText = "رقم الطلب";
                dgvProductList.Columns[0].Width = 90;

                dgvProductList.Columns[1].HeaderText = "المورد";
                dgvProductList.Columns[1].Width = 200;

                dgvProductList.Columns[2].HeaderText = "المنتج";
                dgvProductList.Columns[2].Width = 200;

                dgvProductList.Columns[3].HeaderText = "الكمية المشتراه";
                dgvProductList.Columns[3].Width = 145;

                dgvProductList.Columns[4].HeaderText = "وحدة القياس";
                dgvProductList.Columns[4].Width = 145;

                dgvProductList.Columns[5].HeaderText = "الكمية المتبقية";
                dgvProductList.Columns[5].Width = 135;

                dgvProductList.Columns[6].HeaderText = "تاريخ الوصول";
                dgvProductList.Columns[6].Width = 160;

                dgvProductList.Columns[7].HeaderText = "تاريخ الانتاج";
                dgvProductList.Columns[7].Width = 160;

                dgvProductList.Columns[8].HeaderText = "تاريخ الانتهاء";
                dgvProductList.Columns[8].Width = 160;


                dgvProductList.Columns[9].HeaderText = "المخزن";
                dgvProductList.Columns[9].Width = 140;

              

                dgvProductList.Columns[10].HeaderText = "سعر الوحدة";
                dgvProductList.Columns[10].Width = 130;

                dgvProductList.ReadOnly = true;
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;
        }

        private void ToolViewInvoice_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count <= 0)
                return;

            frmViewInvoice frm = new frmViewInvoice((int)dgvProductList.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
        }

        //private void ToolReturnOrder_Click(object sender, EventArgs e)
        //{
        //    if (dgvProductList.Rows.Count > 0)
        //    {
        //        short Index = (short)dgvProductList.CurrentRow.Index;
        //        frmAddEditOrder addEditOrder = new frmAddEditOrder((int)dgvProductList.CurrentRow.Cells[0].Value, true, false);
        //        addEditOrder.ShowDialog();
        //        _RefreshOrderRequestedList();
        //        dgvProductList.Rows[0].Selected = false;
        //        dgvProductList.Rows[Index].Selected = true;
        //    }
        //}

        //private void ToolCancleOrder_Click(object sender, EventArgs e)
        //{
        //    //if (dgvOrderRequested.Rows.Count <= 0)
        //    //    return;

        //    //if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية ", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
        //    //{
        //    //    if (MessageBox.Show("هل أنت متأكد أنك تريد الغاء الطلبية", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
        //    //    {
        //    //        if (clsOrder.CancleOrder((int)dgvOrderRequested.CurrentRow.Cells[0].Value, true)) 
        //    //        {
        //    //            MessageBox.Show("تم الغاء الطلبية بنجاح", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //    //            _RefreshOrderRequestedList();
        //    //        }
        //    //        else
        //    //        {
        //    //            MessageBox.Show("Something is wrong !", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //    //        }
        //    //    }
        //    //}

        //    if (dgvProductList.Rows.Count == 0)
        //        return;

        //    frmAddEditOrder frm = new frmAddEditOrder((int)dgvProductList.CurrentRow.Cells[0].Value, false, true);
        //    frm.ShowDialog();
        //    _RefreshOrderRequestedList();

        //}

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvProductList.Rows.Count.ToString();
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
                    FilterColumn.Append("SupplierName");
                    break;

                case "المخزن":
                    FilterColumn.Clear();
                    FilterColumn.Append("WareHouse");
                    break;

                case "المنتج":
                    FilterColumn.Clear();
                    FilterColumn.Append("ProductName");
                    break;


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllOrderRequested.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvProductList.Rows.Count.ToString();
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
            lblRecordsCount.Text = dgvProductList.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.IsTextBoxNumberOnly(e);
        }
        public bool _ValadationInvoiceAmount()
        {

            if (dgvProductList.Rows.Count == 0)
            {
                MessageBox.Show("لا يوجد بضاعة متبقية من هذا المورد !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (row.Cells[6].Value != DBNull.Value && !decimal.TryParse(row.Cells[6].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[6];
                    return false;
                }

                if (row.Cells[6].Value != null && row.Cells[6].Value != DBNull.Value)
                {
                    if ((decimal.TryParse(row.Cells[6].Value.ToString(), out decimal value2) && value2 <= 0))
                    {
                        MessageBox.Show($"هناك خطأ في الرقم {row.Cells[0].Value} الرجاء تعديله لاستكمال العملية", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                        return false;
                    }
                }

                if (row.Cells[6].Value != DBNull.Value && (Convert.ToDecimal( row.Cells[6].Value) > (Convert.ToDecimal(row.Cells[5].Value))))
                {
                    MessageBox.Show($" هذه الكمية اكبر من الموجودة بالمخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[6];
                    return false;
                }
            }

            if (MessageBox.Show(" هل أنت متأكد من عملية الارجاع ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;
        }

        private void _GetTheEntireInvoice(ref string purchasesInvoiceIDString, ref short RowsCount, byte Index)
        {
            StringBuilder sb = new StringBuilder();

            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (!row.IsNewRow)
                {
                    if (row.Cells[Index].Value != DBNull.Value)
                    {
                        sb.Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("//") // ProdutName
                          .Append(row.Cells[4].Value?.ToString() ?? string.Empty).Append("//") // MeasuringUnit
                          .Append(row.Cells[6].Value?.ToString() ?? string.Empty).Append("//") // Return quantity
                          .Append(row.Cells[10].Value?.ToString() ?? string.Empty).Append("//") // WareHouse
                          .Append(row.Cells[11].Value?.ToString() ?? string.Empty) // purchasesInvoiceID
                          .Append("@@");
                        RowsCount++;
                    }
                }
            }
            purchasesInvoiceIDString = sb.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValadationInvoiceAmount())
                return;

            string purchasesInvoiceIDString = "";
            short RowsCount = 0;

            _GetTheEntireInvoice(ref purchasesInvoiceIDString, ref RowsCount, 6);

            if (RowsCount == 0)
            {
                MessageBox.Show($"لم يتم تحديد اي بضاعة", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            decimal ReturnPrice = 0;
            if (txtReturnPrice.Text.Trim() != "")
            {
                ReturnPrice = Convert.ToDecimal(txtReturnPrice.Text.Trim());
            }
            Convert.ToDecimal(txtReturnPrice.Text.Trim());

            if (clsOrder.ReturnGoodsToTheSupplier(purchasesInvoiceIDString, RowsCount, ReturnPrice, _SupplierID ?? -1, clsGlobal.CurrentUser.UserID))
            {
                Task Task1 = _RefreshOrderRequestedListForSupplier(_SupplierID);
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtReturnPrice.Text = "";
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void DataBackEventGetMeasuringUnit(object sender, string MeasuringUnit)
        {
            dgvProductList.CurrentRow.Cells[3].Value = clsProduct.GetDiffrenceBetwwenMeasuringUnit(
                dgvProductList.CurrentRow.Cells[2].Value.ToString(), dgvProductList.CurrentRow.Cells[10].Value.ToString(),
                dgvProductList.CurrentRow.Cells[4].Value.ToString()
                ,MeasuringUnit,Convert.ToDecimal( dgvProductList.CurrentRow.Cells[3].Value.ToString()));


            dgvProductList.CurrentRow.Cells[5].Value = clsProduct.GetDiffrenceBetwwenMeasuringUnit(
    dgvProductList.CurrentRow.Cells[2].Value.ToString(), dgvProductList.CurrentRow.Cells[10].Value.ToString(),
    dgvProductList.CurrentRow.Cells[4].Value.ToString()
  , MeasuringUnit, Convert.ToDecimal(dgvProductList.CurrentRow.Cells[5].Value.ToString()));

            dgvProductList.CurrentRow.Cells[4].Value = MeasuringUnit;
            dgvProductList.CurrentRow.Cells[6].Value = 0;



        }
        private void ToolChangeMeasuringUnit_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count == 0)
                return;

            if (clsProduct.IsProductNotExistsInWareHouse(dgvProductList.CurrentRow.Cells[2].Value.ToString(), dgvProductList.CurrentRow.Cells[10].Value.ToString()))
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[2].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
            else
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[2].Value.ToString(), dgvProductList.CurrentRow.Cells[10].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
        }

        private void txtReturnPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
        public decimal CalculateColumnSum(DataGridView dgv, int columnIndex)
        {
            decimal sum = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Cells[columnIndex].Value != null && row.Cells[columnIndex].Value != DBNull.Value)
                {
                    if (decimal.TryParse(row.Cells[columnIndex].Value.ToString(), out decimal value)&&
                    decimal.TryParse(row.Cells[12].Value?.ToString(), out decimal value2))
                    {
                        sum += value * value2;
                    }
                }
            }
            return sum;
        }

        private void FormatTotalPrice()
        {
            txtReturnPrice.Text = clsFormat.FormatNumberWithCommas(CalculateColumnSum(dgvProductList, 6)).ToString();
        }
        private void dgvProductList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
                FormatTotalPrice();
        }

      
         
    }
}
