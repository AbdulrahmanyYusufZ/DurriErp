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
    public partial class frmListOfProductDetailsExpiryDate : Form
    {

        public frmListOfProductDetailsExpiryDate(string ProductName,string WareHouse,string MeasuringUnit)
        {
            InitializeComponent();
            _ProductName = ProductName;
            _WareHouse = WareHouse;
            _MeasuringUnit = MeasuringUnit;
            Mode = enMode.WillSelect;


        }

        public frmListOfProductDetailsExpiryDate(int SaleID ,string ProductName, string WareHouse, string MeasuringUnit ,DataTable dtFromAnyInvoice, short SaleIndex)
        {
            InitializeComponent();
            _ProductName = ProductName;
            _WareHouse = WareHouse;
            _MeasuringUnit = MeasuringUnit;
            _dtFromAnyInvoice = dtFromAnyInvoice;
            Mode = enMode.IsSelected;
            _SaleIndex = SaleIndex;
      //      _dtOldGoodsFromAnyInvoice = dtOldGoodsFromAnyInvoice;
            _SaleID = SaleID;
            dgvOldMovementsOfGoods.Visible = true;
        }
        enum enMode {WillSelect = 0 , IsSelected = 1}
        enMode Mode = enMode.WillSelect;

        public delegate void DataBackEventHandler(object sender, int PurchaseInvoiceID, decimal Amount, string MeasuringUnit, decimal AmountForAll, short SaleIndex,byte OldOrNew);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        short _SaleIndex = -1;
        private int _SaleID = -1;
        private DataTable _dtAllProducts;
        string _ProductName = "";
        string _WareHouse = "";
        string _MeasuringUnit = "";
        DataTable _dtFromAnyInvoice;



        private async Task _RefreshProudct()
        {
            _dtAllProducts = clsProduct.GetAllListOfProductDetailsExpiryDate(_ProductName, _WareHouse);
            dgvProducts.DataSource = _dtAllProducts;
        }
        private async Task _RefreshOldMovementsOfGoods()
        {
            DataTable dtFromAnyInvoice = clsSale.GetMovementsOfGoodsSoldBySaleID(_SaleID, _ProductName);
            dgvOldMovementsOfGoods.DataSource = dtFromAnyInvoice;

            if (dgvOldMovementsOfGoods.Rows.Count == 0)
            {
                dgvOldMovementsOfGoods.Visible = false;
                return;
            }
        }


        private void HandleOldGoods()
        {
         Task task1 =    _RefreshOldMovementsOfGoods();


            dgvOldMovementsOfGoods.Columns[0].HeaderText = "ID";
            dgvOldMovementsOfGoods.Columns[0].Width = 0;

            dgvOldMovementsOfGoods.Columns[1].HeaderText = "المنتج";
            dgvOldMovementsOfGoods.Columns[1].Width = 150;

            dgvOldMovementsOfGoods.Columns[2].HeaderText = "الكمية ";
            dgvOldMovementsOfGoods.Columns[2].Width = 80;

            dgvOldMovementsOfGoods.Columns[3].HeaderText = "وحدة القياس";
            dgvOldMovementsOfGoods.Columns[3].Width = 90;

            dgvOldMovementsOfGoods.Columns[4].HeaderText = "تاريخ الوصول ";
            dgvOldMovementsOfGoods.Columns[4].Width = 130;

            dgvOldMovementsOfGoods.Columns[5].HeaderText = "تاريخ الإنتاج";
            dgvOldMovementsOfGoods.Columns[5].Width = 130;
            
            dgvOldMovementsOfGoods.Columns[6].HeaderText = "تاريخ الانتهاء";
            dgvOldMovementsOfGoods.Columns[6].Width = 130;

            dgvOldMovementsOfGoods.Columns[7].HeaderText = "الكمية ";
            dgvOldMovementsOfGoods.Columns[7].Width = 80;


            dgvOldMovementsOfGoods.Columns[0].ReadOnly = true; dgvOldMovementsOfGoods.Columns[1].ReadOnly = true; dgvOldMovementsOfGoods.Columns[2].ReadOnly = true; dgvOldMovementsOfGoods.Columns[3].ReadOnly = true; dgvOldMovementsOfGoods.Columns[4].ReadOnly = true; dgvOldMovementsOfGoods.Columns[5].ReadOnly = true; dgvOldMovementsOfGoods.Columns[6].ReadOnly = true;



        }
        private void FillThePreviousGoods()
        {
            byte Counter = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                for (byte i = Counter; i < _dtFromAnyInvoice.Rows.Count; i++)
                {
                    if (row.Cells[0].Value.ToString() == _dtFromAnyInvoice.Rows[i]["PurchaseInvoiceID"].ToString() && _dtFromAnyInvoice.Rows[i]["OldOrNew"].ToString() != "0")
                    {
                        if (row.Cells[3].Value.ToString() != _dtFromAnyInvoice.Rows[i]["MeasuringUnit"].ToString())
                        {
                            //         row.Cells[8].Value = _dtFromAnyInvoice.Rows[i]["MeasuringUnit"].ToString();
                            row.Cells[8].Value = clsProduct.GetDiffrenceBetwwenMeasuringUnit(_ProductName, _WareHouse, _dtFromAnyInvoice.Rows[i]["MeasuringUnit"].ToString(),row.Cells[3].Value.ToString(),
                                Convert.ToDecimal(_dtFromAnyInvoice.Rows[i]["Amount"]));

                        }
                        else
                        {
                            row.Cells[8].Value = _dtFromAnyInvoice.Rows[i]["Amount"].ToString();
                        }
                        Counter++;
                        break;
                    }
                }
            }
        }

        private void frmListOfProductDetailsExpiryDate_Load(object sender, EventArgs e)
        {
            Task task1 = _RefreshProudct();

            dgvProducts.Columns[0].HeaderText = "ID";
            dgvProducts.Columns[0].Width = 0;

            dgvProducts.Columns[1].HeaderText = "المنتج";
            dgvProducts.Columns[1].Width = 190;

            dgvProducts.Columns[2].HeaderText = "الكمية";
            dgvProducts.Columns[2].Width = 150;

            dgvProducts.Columns[3].HeaderText = "وحدة القياس";
            dgvProducts.Columns[3].Width = 150;

            dgvProducts.Columns[4].HeaderText = "تاريخ الوصول ";
            dgvProducts.Columns[4].Width = 150;
            
            dgvProducts.Columns[5].HeaderText = "تاريخ الإنتاج";
            dgvProducts.Columns[5].Width = 150;

            dgvProducts.Columns[6].HeaderText = "تاريخ الانتهاء";
            dgvProducts.Columns[6].Width = 150;

            dgvProducts.Columns[7].HeaderText = "المدة المتبقية";
            dgvProducts.Columns[7].Width = 100;


            DataGridViewTextBoxColumn quantityColumn = new DataGridViewTextBoxColumn();
            quantityColumn.HeaderText = "الكمية"; 
            quantityColumn.Width = 80;
            quantityColumn.Name = "QuantityColumn";
            quantityColumn.HeaderCell.Style.BackColor = Color.DarkSeaGreen;
            dgvProducts.Columns.Add(quantityColumn);


            dgvProducts.Columns[0].ReadOnly = true;
            dgvProducts.Columns[1].ReadOnly = true;
            dgvProducts.Columns[2].ReadOnly = true;
            dgvProducts.Columns[3].ReadOnly = true;
            dgvProducts.Columns[4].ReadOnly = true;
            dgvProducts.Columns[5].ReadOnly = true;
            dgvProducts.Columns[6].ReadOnly = true;
            dgvProducts.Columns[7].ReadOnly = true;


            if (Mode == enMode.IsSelected && _SaleID != -1)
            {
                HandleOldGoods();  FillThePreviousGoods();
            }

            if (Mode == enMode.IsSelected && _SaleID == -1)
            {
                FillThePreviousGoods();
            }
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void txtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e);
        }

        private void ToolChangeMeasuringUnit_Click(object sender, EventArgs e)
        {
            if (dgvProducts.Rows.Count == 0)
                return;

            if (clsProduct.IsProductNotExistsInWareHouse(dgvProducts.CurrentRow.Cells[1].Value.ToString(), _WareHouse))
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProducts.CurrentRow.Cells[1].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
              //  dgvProducts.CurrentRow.Cells[]
            }
            else
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvProducts.CurrentRow.Cells[1].Value.ToString(), _WareHouse);
                frm1.DataBack += DataBackEventGetMeasuringUnit;
                frm1.ShowDialog();
            }
        }
        private void DataBackEventGetMeasuringUnit(object sender, string MeasuringUnit)
        { 
            dgvProducts.CurrentRow.Cells[2].Value = clsProduct.GetDiffrenceBetwwenMeasuringUnit(_ProductName, _WareHouse, dgvProducts.CurrentRow.Cells[3].Value.ToString(), MeasuringUnit,Convert.ToDecimal(dgvProducts.CurrentRow.Cells[2].Value));
            dgvProducts.CurrentRow.Cells[3].Value = MeasuringUnit;
        }
    
        private decimal GetRemainingQuantity(string ProductName, string ToMeasuringUnit, bool CalculateAll)
        {
            decimal RemainingQuantity = 0;

            string WareHouse = _WareHouse;

            short NumberSelect = (short)dgvProducts.CurrentRow.Index;

            string MeasuringUnit1 = "";
            decimal? AmountForMeasuringUnit1 = 0;
            string MeasuringUnit2 = "";
            decimal? AmountForMeasuringUnit2 = 0;
            string MeasuringUnit3 = "";
            decimal? AmountForMeasuringUnit3 = 0;
            string MeasuringUnit4 = "";
            decimal? AmountForMeasuringUnit4 = 0;

            short Counter = 0;
            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if (row.Cells[1].Value.ToString() == ProductName)
                {

                    string currentMeasuringUnit = row.Cells[3].Value.ToString();

                    if ((row.Cells[8].Value != null && row.Cells[8].Value.ToString() != "") && (MeasuringUnit1 == currentMeasuringUnit || MeasuringUnit1 == ""))
                    {
                        MeasuringUnit1 = currentMeasuringUnit;
                        AmountForMeasuringUnit1 += Convert.ToDecimal(row.Cells[8].Value);
                    }
                    else if ((row.Cells[8].Value != null && row.Cells[3].Value.ToString() != "") && (MeasuringUnit2 == currentMeasuringUnit || MeasuringUnit2 == ""))
                    {
                        MeasuringUnit2 = currentMeasuringUnit;
                        AmountForMeasuringUnit2 += Convert.ToDecimal(row.Cells[8].Value);
                    }
                    else if ((row.Cells[8].Value != null && row.Cells[8].Value.ToString() != "") && (MeasuringUnit3 == currentMeasuringUnit || MeasuringUnit3 == ""))
                    {
                        MeasuringUnit3 = currentMeasuringUnit;
                        AmountForMeasuringUnit3 += Convert.ToDecimal(row.Cells[8].Value);
                    }
                    else if ((row.Cells[8].Value != null && row.Cells[8].Value.ToString() != "") && (MeasuringUnit4 == currentMeasuringUnit || MeasuringUnit4 == ""))
                    {
                        MeasuringUnit4 = currentMeasuringUnit;
                        AmountForMeasuringUnit4 += Convert.ToDecimal(row.Cells[8].Value);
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

            if (dgvProducts.Rows.Count == 0 && Mode == enMode.WillSelect)
            {
                MessageBox.Show("القائمة فارغة !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            if (dgvProducts.Rows.Count == 0 && Mode == enMode.IsSelected && dgvOldMovementsOfGoods.Rows.Count == 0)
            {
                MessageBox.Show("القائمة فارغة !", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {
                if ((!string.IsNullOrEmpty(row.Cells[8].Value?.ToString())) && !decimal.TryParse(row.Cells[8].Value?.ToString(), out _))
                {
                    MessageBox.Show($"الرجاء وضع أرقام فقط", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dgvProducts.CurrentCell = dgvProducts.Rows[row.Index].Cells[3];

                    return false;
                }
               
                if ((!string.IsNullOrEmpty(row.Cells[8].Value?.ToString())) && row.Cells[8].Value != null && Convert.ToDecimal( row.Cells[8].Value) > Convert.ToDecimal(row.Cells[2].Value))
                {
                    MessageBox.Show($"! هذه الكمية اكبر من الموجودة بالمخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                    dgvProducts.CurrentCell = dgvProducts.Rows[row.Index].Cells[3];
                    return false;
                }

            }

            if (dgvOldMovementsOfGoods.Rows.Count != 0)
            {
                foreach (DataGridViewRow row in dgvOldMovementsOfGoods.Rows)
                {
                    if ((!string.IsNullOrEmpty(row.Cells[7].Value?.ToString())) && !decimal.TryParse(row.Cells[7].Value?.ToString(), out _))
                    {
                        MessageBox.Show($"الرجاء وضع أرقام فقط", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgvOldMovementsOfGoods.CurrentCell = dgvOldMovementsOfGoods.Rows[row.Index].Cells[3];

                        return false;
                    }

                    if ((!string.IsNullOrEmpty(row.Cells[7].Value?.ToString())) && row.Cells[7].Value != null && Convert.ToDecimal(row.Cells[7].Value) > Convert.ToDecimal(row.Cells[2].Value))
                    {
                        MessageBox.Show($"! هذه الكمية اكبر من الكمية المأخوذة سلفا", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dgvOldMovementsOfGoods.CurrentCell = dgvOldMovementsOfGoods.Rows[row.Index].Cells[3];
                        return false;
                    }
                }
            }
            return true;
        }

        private decimal GetRemainingQuantityForOldMovementsOfGoods()
        {
            decimal RemainingQuantity = 0;
            
            foreach (DataGridViewRow row in dgvOldMovementsOfGoods.Rows)
            {
                if(!string.IsNullOrEmpty(row.Cells[7].Value.ToString().Trim()))
                RemainingQuantity += clsProduct.GetDiffrenceBetwwenMeasuringUnit(_ProductName,_WareHouse, row.Cells[3].Value.ToString(), _MeasuringUnit,Convert.ToDecimal( row.Cells[7].Value.ToString()));
            }

            return RemainingQuantity;
        }


        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (!_ValadationInvoiceAmount())
                return;

            decimal AmountForAll = 0;

            foreach (DataGridViewRow row in dgvProducts.Rows)
            {

                if (row.Cells[8].Value != null && row.Cells[8].Value.ToString().Trim() != "")
                {
                    if (AmountForAll == 0)
                    {
                        AmountForAll = (clsProduct.GetAmountOfProduct(_ProductName, (row.Cells[3].Value.ToString()), _WareHouse) - GetRemainingQuantity(_ProductName, (row.Cells[3].Value.ToString()), true));
                        AmountForAll = clsProduct.GetDiffrenceBetwwenMeasuringUnit(_ProductName, _WareHouse, row.Cells[3].Value.ToString(), _MeasuringUnit, AmountForAll);
                    }
                    DataBack?.Invoke(this, Convert.ToInt32(row.Cells[0].Value), Convert.ToDecimal(row.Cells[8].Value), (row.Cells[3].Value.ToString()), AmountForAll, _SaleIndex,1);
                    _SaleIndex = -20; // So that he doesn't come back again
                }
            }
          

            if (Mode == enMode.IsSelected && _SaleID != -1)
            {
                decimal AmountForAllForOldMovementsOfGoods = 0;




                if (dgvOldMovementsOfGoods.Rows.Count != 0) 
                {
                    foreach (DataGridViewRow row in dgvOldMovementsOfGoods.Rows)
                    {
                        if (row.Cells[7].Value != null && row.Cells[7].Value.ToString().Trim() != "")
                        {
                            if (AmountForAllForOldMovementsOfGoods == 0) 
                             AmountForAllForOldMovementsOfGoods = GetRemainingQuantityForOldMovementsOfGoods();

                            DataBack?.Invoke(this, Convert.ToInt32(row.Cells[0].Value), Convert.ToDecimal(row.Cells[7].Value), (row.Cells[3].Value.ToString()), AmountForAll + AmountForAllForOldMovementsOfGoods, _SaleIndex,0);
                            _SaleIndex = -1;
                            //  _SaleIndex = -20; // So that he doesn't come back again 
                        }
                    }
                }
            }
            this.Close();
        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (dgvOldMovementsOfGoods.Rows.Count == 0)
            {
                return;
            }



            if (clsProduct.IsProductNotExistsInWareHouse(dgvOldMovementsOfGoods.CurrentRow.Cells[1].Value.ToString(), _WareHouse))
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvOldMovementsOfGoods.CurrentRow.Cells[1].Value.ToString());
                frm1.DataBack += DataBackEventGetMeasuringUnitForOldMovementsOfGoods;
                frm1.ShowDialog();
                //  dgvProducts.CurrentRow.Cells[]
            }
            else
            {
                frmshowAllMeasuringUnitForProduct frm1 = new frmshowAllMeasuringUnitForProduct(dgvOldMovementsOfGoods.CurrentRow.Cells[1].Value.ToString(), _WareHouse);
                frm1.DataBack += DataBackEventGetMeasuringUnitForOldMovementsOfGoods;
                frm1.ShowDialog();
            }
        }


        private void DataBackEventGetMeasuringUnitForOldMovementsOfGoods(object sender, string MeasuringUnit)
        {
            dgvOldMovementsOfGoods.CurrentRow.Cells[2].Value = clsProduct.GetDiffrenceBetwwenMeasuringUnit(_ProductName, _WareHouse, dgvOldMovementsOfGoods.CurrentRow.Cells[3].Value.ToString(),
                MeasuringUnit, Convert.ToDecimal(dgvOldMovementsOfGoods.CurrentRow.Cells[2].Value));
            dgvOldMovementsOfGoods.CurrentRow.Cells[3].Value = MeasuringUnit;

            dgvOldMovementsOfGoods.CurrentRow.Cells[7].Value = dgvOldMovementsOfGoods.CurrentRow.Cells[2].Value;
        }
    }
}