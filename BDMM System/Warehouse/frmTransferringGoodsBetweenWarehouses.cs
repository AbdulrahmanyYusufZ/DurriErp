using BDMM_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Controls.Primitives;
using System.Windows.Forms;
using static BDMM_Buisness.clsSale;
using System.Xml.Linq;
using BDMMSystem.Global_Classes;
using BDMMSystem;

namespace BDMM_System
{
    public partial class frmTransferringGoodsBetweenWarehouses : BaseForm
    {
        public frmTransferringGoodsBetweenWarehouses(
            //int ProductID,string ProductName, string MeasuringUnit ,string WareHouse,decimal Quantity
            )
        {
            InitializeComponent();
           // _ProductID = ProductID;
           // _ProductName = ProductName;
           // _FromWareHouse = WareHouse;
           // _MeasuringUnit = MeasuringUnit;
           // _Quantity = Quantity;
        }
        //int _ProductID = -1;
        //string _ProductName = "";
        //string _FromWareHouse = "";
        //string _MeasuringUnit = "";
        //decimal _Quantity = 0;

        int _SaleID = -1;

        private async Task _FillWareHouseInComboBox(ComboBox comboBox)
        {
            DataTable dtClientType = clsWareHouse.GetAllWareHouses();

            foreach (DataRow row in dtClientType.Rows)
            {
                comboBox.Items.Add(row["Name"]);
            }
            if (comboBox.Items.Count > 0)
                comboBox.SelectedIndex = 0;
        }
      
        private void _ResetDefaultValue()
        {
            Task task1 = _FillWareHouseInComboBox(cmToWareHouse);
            Task task2 = _FillWareHouseInComboBox(cmFromWareHouse);
            lbReleaseDate.Text = DateTime.Now.Year.ToString() + " - " + DateTime.Now.Month.ToString() + " - " + DateTime.Now.Day.ToString();
        }

        private void frmTransferringGoodsBetweenWarehouses_Load(object sender, EventArgs e)
        {
            dgvProductList.Columns[0].ReadOnly = true; dgvProductList.Columns[1].ReadOnly = true;
            _ResetDefaultValue();
        }
        private decimal GetRemainingQuantity(string ProductName, string ToMeasuringUnit, bool CalculateAll)
        {
            decimal RemainingQuantity = 0;

            string WareHouse = cmFromWareHouse.Text.Trim();

            short NumberSelect = (short)dgvProductList.CurrentRow.Index;

            string MeasuringUnit1 = "";
            decimal? AmountForMeasuringUnit1 = 0;
            string MeasuringUnit2 = "";
            decimal? AmountForMeasuringUnit2 = 0;
            string MeasuringUnit3 = "";
            decimal? AmountForMeasuringUnit3 = 0;
            string MeasuringUnit4 = "";
            decimal? AmountForMeasuringUnit4 = 0;

            short Counter = 0;
            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (row.Cells[0].Value.ToString() == ProductName)
                {
                    if (decimal.TryParse(row.Cells[2].Value?.ToString(), out decimal value3))
                    {

                        string currentMeasuringUnit = row.Cells[1].Value.ToString();

                        if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit1 == currentMeasuringUnit || MeasuringUnit1 == ""))
                        {
                            MeasuringUnit1 = currentMeasuringUnit;
                            AmountForMeasuringUnit1 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit2 == currentMeasuringUnit || MeasuringUnit2 == ""))
                        {
                            MeasuringUnit2 = currentMeasuringUnit;
                            AmountForMeasuringUnit2 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit3 == currentMeasuringUnit || MeasuringUnit3 == ""))
                        {
                            MeasuringUnit3 = currentMeasuringUnit;
                            AmountForMeasuringUnit3 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                        else if ((row.Cells[2].Value != null && row.Cells[2].Value.ToString() != "") && (MeasuringUnit4 == currentMeasuringUnit || MeasuringUnit4 == ""))
                        {
                            MeasuringUnit4 = currentMeasuringUnit;
                            AmountForMeasuringUnit4 += Convert.ToDecimal(row.Cells[2].Value);
                        }
                    }
                }
                if (NumberSelect == Counter && CalculateAll == false)
                {
                    break;
                }
                Counter++;
            }

            RemainingQuantity = clsProduct.GetRemainingQuantity(ProductName, ToMeasuringUnit, WareHouse, MeasuringUnit1, AmountForMeasuringUnit1, MeasuringUnit2, AmountForMeasuringUnit2, MeasuringUnit3, AmountForMeasuringUnit3, MeasuringUnit4, AmountForMeasuringUnit4);



            return RemainingQuantity;
        }

        public bool _ValadationInvoiceAmount()
        {

            if (dgvProductList.Rows.Count == 0)
            {
                MessageBox.Show("الفاتورة فارغة !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmFromWareHouse.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء اضافة مخزن !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (cmToWareHouse.Text.Trim() == cmFromWareHouse.Text.Trim())
            {
                MessageBox.Show("لا يمكن التحويل لنفس المخزن", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            foreach (DataGridViewRow row in dgvProductList.Rows)
            {

                if (string.IsNullOrEmpty(row.Cells[2].Value?.ToString()))
                {
                    MessageBox.Show($"الرجاء اضافة كمية عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[3];
                    return false;
                }


                if (!decimal.TryParse(row.Cells[2].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط, الخطأ عند منتج {row.Cells[0].Value}", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[2];
                    return false;
                }

                if (row.Cells[2].Value != null && row.Cells[2].Value != DBNull.Value)
                {
                    if ((decimal.TryParse(row.Cells[2].Value.ToString(), out decimal value2) && value2 <= 0))
                    {
                        MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} الرجاء تعديله لاستكمال العملية", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgvProductList.CurrentCell = dgvProductList.Rows[row.Index].Cells[2];
                        return false;
                    }
                }


                if (GetRemainingQuantity(row.Cells[0].Value.ToString(), row.Cells[1].Value.ToString(), true) < 0)
                {
                    MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} هذه الكمية اكبر من الموجودة بالمخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }


                if (!clsProduct.IsTheTwoProductsHaveTheSameUnitOfMeasurement(row.Cells[0].Value.ToString(), cmToWareHouse.Text.Trim(), row.Cells[1].Value.ToString()))
                {
                    MessageBox.Show($"هناك خطأ عند منتج {row.Cells[0].Value} وحدة القياس غير موجودة في المخزن المحول له , اضف وحدة القياس اولا", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
              
            }




            if (MessageBox.Show(" هل أنت متأكد من البضاعة ? لن تستطيع التعديل مرة أخرى ", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                return true;
            else
                return false;
        }



        private bool _IsProductExsitsInWareHouse()
        {
            foreach (DataGridViewRow row in dgvProductList.Rows)
            {
                if (clsProduct.IsProductDeleted(row.Cells[0].Value.ToString(), cmToWareHouse.Text))
                {
                    clsProduct.RecoverProductByID(clsProduct.GetProductIDByName(row.Cells[0].Value.ToString(), cmToWareHouse.Text));
                }
                else if (clsProduct.IsProductNotExistsInWareHouse(row.Cells[0].Value.ToString(), cmToWareHouse.Text))
                {
                  clsProduct  _Product = clsProduct.Find(clsProduct.GetAnyProductIDByProductNameOnly(row.Cells[0].Value.ToString()));

                    if (_Product == null)
                    {
                        MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                    _Product.WareHouse = cmToWareHouse.Text;
                    if (!_Product.AddAnExistingProductInSpecifiedWareHouse())
                    {
                        MessageBox.Show("Somthing is wrong!", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        this.Close();
                    }
                }
            }
            return true;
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
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("//");
                    if (row.Cells[2].Style.BackColor == Color.Salmon)
                        sb.Append("1").Append("//");
                    else
                        sb.Append("0").Append("//");
                    sb.Append(row.Cells[3].Value?.ToString() ?? string.Empty).Append("@@");
                }
            }
            return sb.ToString();
        }
        private string _GetTheSourceOfTheGoodsString()
        {
            StringBuilder sb = new StringBuilder();
            foreach (DataGridViewRow row in dgvFromAnyInvoice.Rows)
            {
                if (!row.IsNewRow)
                {
                    sb.Append(row.Cells[0].Value?.ToString() ?? string.Empty).Append("//") // @purchasesInvoiceID as int
                      .Append(row.Cells[1].Value?.ToString() ?? string.Empty).Append("//") // @MeasuringUnitInInvoice as nvarchar(70)
                      .Append(row.Cells[2].Value?.ToString() ?? string.Empty).Append("@@"); // @DiffrenceQuantityInString as decimal(12,2)
                }
            }
            return sb.ToString();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValadationInvoiceAmount())
                return;


            if (!_IsProductExsitsInWareHouse())
                return;

            clsGoodsTransferBetweenWareHouse _GoodsTransferBetweenWareHouse = new clsGoodsTransferBetweenWareHouse();

            _GoodsTransferBetweenWareHouse.SourceWarehouseName = cmFromWareHouse.Text.Trim();
            _GoodsTransferBetweenWareHouse.ToWarehouseName = cmToWareHouse.Text.Trim();
            _GoodsTransferBetweenWareHouse.UserID = clsGlobal.CurrentUser.UserID;


            _GoodsTransferBetweenWareHouse.CountOfInvoiceRows = (short)dgvProductList.Rows.Count;
            _GoodsTransferBetweenWareHouse.InvoiceString = _GetTheEntireInvoice();

            _GoodsTransferBetweenWareHouse.SourceOfTheGoodsString = _GetTheSourceOfTheGoodsString();

            if (dgvFromAnyInvoice.Rows.Count != 0)
                _GoodsTransferBetweenWareHouse.RowsCountOfSourceOfTheGoods = (short)dgvFromAnyInvoice.Rows.Count;
            else
                _GoodsTransferBetweenWareHouse.RowsCountOfSourceOfTheGoods = null;

            if (_GoodsTransferBetweenWareHouse.Save())
            {
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvProductList.Enabled = false;
                btnSave.Enabled = false;
                btnAddProduct.Enabled = false;
                cmFromWareHouse.Enabled = false;
                cmToWareHouse.Enabled = false;
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);



        }

        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            frmShowAllProductsName showAllProductsName = new frmShowAllProductsName(cmFromWareHouse.Text.Trim());
            showAllProductsName.DataBack += DataBackEvent;
            showAllProductsName.ShowDialog();

        }
        private void DataBackEvent(object sender, string ProductName, string MeasuringUnit)
        {
            dgvProductList.Rows.Add(ProductName, MeasuringUnit, ""
              , "");
        }

        private void cmFromWareHouse_TextChanged(object sender, EventArgs e)
        {
            dgvFromAnyInvoice.Rows.Clear();
            dgvProductList.Rows.Clear();
        }

        private void ToolChangeMeasuringUnit_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count == 0)
                return;



            if (clsProduct.IsProductNotExistsInWareHouse(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmFromWareHouse.Text))
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[0].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
            else
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmFromWareHouse.Text);
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
        }
        private void _RemoveSalesFromdgvInvoice(short SaleIndex)
        {
            short RowsCount = Convert.ToInt16(dgvFromAnyInvoice.Rows.Count);
            RowsCount -= 1;
            for (short i = RowsCount; i >= 0; i--)
            {
                if (dgvFromAnyInvoice.Rows[i].Cells[3].Value != null &&
                    dgvFromAnyInvoice.Rows[i].Cells[3].Value.ToString() == SaleIndex.ToString())
                {
                    dgvFromAnyInvoice.Rows.RemoveAt(i);
                }
            }
        }

        private void _RemoveSalesFromdgvInvoicePart2(short SaleIndex)
        {
            for (short i = 0; i < (dgvFromAnyInvoice.Rows.Count); i++)
            {
                if (Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value) > SaleIndex)
                    dgvFromAnyInvoice.Rows[i].Cells[3].Value = Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value.ToString()) - 1;
            }
        }

        private void DataBackEventGetMeasuringUnit(object sender, string MeasuringUnit)
        {
            dgvProductList.CurrentRow.Cells[1].Value = MeasuringUnit;
            dgvProductList.CurrentRow.Cells[2].Value = 0;


            if (dgvProductList.CurrentRow.Cells[2].Style.BackColor == Color.Salmon)
            {

                _RemoveSalesFromdgvInvoice(Convert.ToInt16(dgvProductList.CurrentRow.Index));
                if ((Convert.ToInt16(dgvProductList.CurrentRow.Index) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1))
                {
                    _RemoveSalesFromdgvInvoicePart2(Convert.ToInt16(dgvProductList.CurrentRow.Index));
                }

            }

            dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.FromArgb(246, 230, 176);

        }

        private void ToolDeleteRow_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count != 0)
            {
                dgvProductList.Rows.Remove(dgvProductList.CurrentRow);

            }
        }

        private void dgvProductList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //   dgvProductList.Rows.Count;

            _RemoveSalesFromdgvInvoice(Convert.ToInt16(e.RowIndex));
            if ((Convert.ToInt16(e.RowIndex) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1))
            {
                _RemoveSalesFromdgvInvoicePart2(Convert.ToInt16(e.RowIndex));
            }
        }


        bool AlterCode = true;

        private void DataBackEventGetAmountSelected(object sender, int PurchaseInvoiceID, decimal Amount, string MeasuringUnit, decimal AmountForAll, short SaleIndex, byte OldOrNew)
        {
            AlterCode = false;

            if (SaleIndex != -1 && clsSale.IsProductsExistsInSaleInvoice(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString()))
            {

                dgvProductList.CurrentRow.Cells[2].Value = AmountForAll.ToString();


                dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.Salmon;
            }
            else
            {
                dgvProductList.CurrentRow.Cells[2].Value = AmountForAll.ToString();
                dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.Salmon;
            }

            if (SaleIndex != -1)         //  != New
            {
                _RemoveSalesFromdgvInvoice(SaleIndex);

            }
            dgvFromAnyInvoice.Rows.Add(PurchaseInvoiceID.ToString(), MeasuringUnit, Amount.ToString(), dgvProductList.CurrentRow.Index.ToString(), OldOrNew.ToString());
            AlterCode = true;
        }


        private void ToolSelectASpecificExpiryDate_Click(object sender, EventArgs e)
        {
            if (dgvProductList.Rows.Count <= 0)
                return;

            if (dgvProductList.CurrentRow.Cells[2].Style.BackColor != Color.Salmon)
            {
                frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(dgvProductList.CurrentRow.Cells[0].Value.ToString(),
                    cmFromWareHouse.Text.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString());
                frm.DataBack += DataBackEventGetAmountSelected;
                frm.ShowDialog();
            }
            else
            {
                frmListOfProductDetailsExpiryDate frm = new frmListOfProductDetailsExpiryDate(_SaleID, dgvProductList.CurrentRow.Cells[0].Value.ToString(), cmFromWareHouse.Text.ToString(), dgvProductList.CurrentRow.Cells[1].Value.ToString(), clsFormat.ConvertDataGridViewToDataTable(dgvFromAnyInvoice), Convert.ToInt16(dgvProductList.CurrentRow.Index));
                frm.DataBack += DataBackEventGetAmountSelected;
                frm.ShowDialog();
            }
        }
        private void _RemoveSalesFromdgvInvoiceForChange(short SaleIndex)
        {
            short RowsCount = Convert.ToInt16(dgvFromAnyInvoice.Rows.Count);
            RowsCount -= 1;

            for (short i = RowsCount; i >= 0; i--)
            {
                if (Convert.ToInt16(dgvFromAnyInvoice.Rows[i].Cells[3].Value) == SaleIndex)
                    dgvFromAnyInvoice.Rows.RemoveAt(i);
            }
        }

        private void dgvProductList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.RowIndex >= 0)
            {
                var currentRow = dgvProductList.Rows[e.RowIndex];


                if (dgvProductList.CurrentRow.Cells[2].Style.BackColor == Color.Salmon && AlterCode)
                {
                    dgvProductList.CurrentRow.Cells[2].Style.BackColor = Color.FromArgb(246, 230, 176);
                    if ((Convert.ToInt16(currentRow.Index) + 1) != Convert.ToInt16(dgvProductList.Rows.Count + 1))
                    {
                        _RemoveSalesFromdgvInvoiceForChange(Convert.ToInt16(e.RowIndex));
                    }
                }

                return;
            }
        }

      
    }
}
