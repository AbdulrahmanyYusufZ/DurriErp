 using BDMM_Buisness;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace BDMM_System
{

    public partial class frmAddEditProduct : Form
    {
        public frmAddEditProduct()
        {
            InitializeComponent();
            Mode = enMode.AddNew;

        }
        public frmAddEditProduct(int ProductID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _ProductID = ProductID;
        }
        public frmAddEditProduct(int ProductID , string S1)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _ProductID = ProductID;
            changePrice = true;

        }



        private void preparationChangePriceOfProduct()
        {
            tcProduct.SelectedIndex = 2;
            btnPreviousForTab3.Visible = false;
            btnNextForTab3.Visible = false;
            _DisablePages();
            tabPage3.Enabled = true;
            btnSave.Visible = false;
            btnSave2.Visible = true;
        }

        int _ProductID = -1;
        clsProduct _Product;
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;
        bool changePrice = false;



        private void _ReseteDefultValue()
        {

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            _RefreshMeasuringUnit(cmUnit1);
            if (cmUnit1.Items.Count != 0)
            {
                cmUnit1.Items.RemoveAt(0);
                cmUnit1.SelectedIndex = 0;
            }
            lbName.Text = "اضافة منتج جديد";
            _RefreshWaraHouseesSectionsAndItems();


            tcProduct.SelectedIndex = 0;
            tabPage2.Enabled = false;
            tabPage3.Enabled = false;
            tabPage4.Enabled = false;

            if (Mode == enMode.AddNew)
                _Product = new clsProduct();
            else
               _Product = clsProduct.Find(_ProductID);

        }


        private void _LoadData()
        {

            lbName.Text = "تعديل بيانات المنتح";
            cmWareHouse.Enabled = false;
            txtPurchasingPrice.Enabled = false;
            if (_Product == null)
            {
                MessageBox.Show("Somthing is wrong", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            txtName.Text = _Product.Name;
            cmSections.SelectedItem = _Product.ItemInfo.SectionInfo.Name;
            cmItems.SelectedItem = _Product.ItemInfo.Name;
            cmWareHouse.SelectedItem = _Product.WareHouse;
            txtBarcode.Text = _Product.Barcode == null ? "" : _Product.Barcode;
            cmUnit1.SelectedItem = _Product.MeasuringUnit1;
            cmUnit2.SelectedItem = _Product.MeasuringUnit2 == null ? "" : _Product.MeasuringUnit2;
            cmUnit3.SelectedItem = _Product.MeasuringUnit3 == null ? "" : _Product.MeasuringUnit3;
            cmUnit4.SelectedItem = _Product.MeasuringUnit4 == null ? "" : _Product.MeasuringUnit4;

            if (rb1.Text == _Product.DefaultUnit)
                rb1.Checked = true;
            
            else if (rb2.Text == _Product.DefaultUnit)
                rb2.Checked = true;
            
            else if (rb3.Text == _Product.DefaultUnit)
                rb3.Checked = true;        
            else
                rb4.Checked = true;

            txtBet2.Text = _Product.Size2 == null ? "" : _Product.Size2.ToString();
            txtBet3.Text = _Product.Size3 == null ? "" : _Product.Size3.ToString();
            txtBet4.Text = _Product.Size4 == null ? "" : _Product.Size4.ToString();

            txtPurchasingPrice.Text = _Product.PurchasingPrice.ToString();

            txtSellingPrice1.Text = _Product.MeasuringUnitPrice1.ToString();

            txtSellingPrice2.Text = _Product.MeasuringUnitPrice2 == null ? "" : _Product.MeasuringUnitPrice2.ToString();
            txtSellingPrice3.Text = _Product.MeasuringUnitPrice3 == null ? "" : _Product.MeasuringUnitPrice3.ToString();
            txtSellingPrice4.Text = _Product.MeasuringUnitPrice4 == null ? "" : _Product.MeasuringUnitPrice4.ToString();

            txtLowestPrice1.Text = _Product.LowestPrice1.ToString();
            txtLowestPrice2.Text = _Product.LowestPrice2 == null ? "" : _Product.LowestPrice2.ToString();
            txtLowestPrice3.Text = _Product.LowestPrice3 == null ? "" : _Product.LowestPrice3.ToString(); 
            txtLowestPrice4.Text = _Product.LowestPrice4 == null ? "" : _Product.LowestPrice4.ToString();

            txtMinimumAmount.Text = _Product.MinimumAmount.ToString();

            txtNote.Text = _Product.Note == null ? "" : _Product.Note;

            if (_Product.ShelfLifeUnit == 1)
                txtExpiryDateDay.Text = _Product.ExipryDate.ToString();
          
            else if (_Product.ShelfLifeUnit == 2)
                txtExpiryDateMounth.Text = _Product.ExipryDate.ToString();

            else if(_Product.ShelfLifeUnit == 3)
                txtExpiryDateYear.Text = _Product.ExipryDate.ToString();



            if (changePrice)
                preparationChangePriceOfProduct();

            cmUnit1.Enabled = false; cmUnit2.Enabled= false; cmUnit3.Enabled = false; cmUnit4.Enabled = false;
            txtBet2.Enabled = false; txtBet3.Enabled = false; txtBet4.Enabled = false;
        }

        //// Basic information -- Tab 1

        /// ///////////////////////////////////////////  MeasuringUnits -- Tab 2

        //  Delegate
        // Units
        // Define a custom event handler delegate with parameters
        public event Action<string> OnUnitSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void UnitnSelected(string Unit)
        {
            Action<string> handler = OnUnitSelected;
            if (handler != null)
            {
                handler(Unit); // Raise the event with the parameter
            }
        }

        private void DataBackEventItem(object sender, string item, string Section)
        {
            cmSections.SelectedItem = Section;
            cmItems.SelectedItem = item;
        }


        DataTable _dtItems;
        DataTable _dtUnits = clsProduct.GetAllMeasuringUnits();
        // Items

        public event Action<string> OnItemSelected;

        protected virtual void ItemSelected(string Item)
        {
            Action<string> handler = OnItemSelected;
            if (handler != null)
            {
                handler(Item);
            }
        }

        private void DataBackEventForItems(object sender, string Items, string Section)
        {
            // Handle the data received
            _RefreshWaraHouseesSectionsAndItems();
            cmSections.SelectedItem = Section;
            cmItems.SelectedItem = Items;

        }

        private void btnSearchItem_Click(object sender, EventArgs e)
        {
            frmShowListItemShorts ShowListItemShorts = new frmShowListItemShorts();
            ShowListItemShorts.DataBack += DataBackEventItem;
            ShowListItemShorts.ShowDialog();
        }
        //
        private void frmListMeasuringUnits_Click(object sender, EventArgs e)
        {
            frmListMeasuringUnits ListMeasuringUnits = new frmListMeasuringUnits();
            ListMeasuringUnits.DataBack += DataBackEventForUnits;
            ListMeasuringUnits.ShowDialog();
        }

        private void DataBackEventForUnits(object sender, string Unit)
        {
            cmUnit1.SelectedItem = Unit;
        }
        //

        bool _ValadationSameName(ComboBox comboBox1, ComboBox comboBox2)
        {
            if ((comboBox1.Text.Trim() != "" && comboBox2.Text.Trim() != "") && (comboBox1.Text.Trim() == comboBox2.Text.Trim()))
            {
                MessageBox.Show($"وحدة القياس {comboBox1.Text} تم تكرارها", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        bool _ValadationSize()
        {
            if (cmUnit2.Text.Trim() != "" && txtBet2.Text.Trim() == "")
            {
                MessageBox.Show($"{cmUnit1.Text} يحتوي على كم {cmUnit2.Text} ؟", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtBet2.Focus();
                return false;
            }
            if (cmUnit3.Text.Trim() != "" && txtBet3.Text.Trim() == "")
            {
                MessageBox.Show($"{cmUnit2.Text} يحتوي على كم {cmUnit3.Text} ؟", "", MessageBoxButtons.OK, MessageBoxIcon.Error); txtBet3.Focus();
                return false;
            }
            if (cmUnit4.Text.Trim() != "" && txtBet4.Text.Trim() == "")
            {
                MessageBox.Show($"{cmUnit3.Text} يحتوي على كم {cmUnit4.Text} ؟", "", MessageBoxButtons.OK, MessageBoxIcon.Error); txtBet4.Focus();
                return false;
            }

            return true;
        }


        private async Task _RefreshMeasuringUnit(ComboBox comboBox)
        {
            comboBox.Items.Clear();
            if (_dtUnits.Rows.Count != 0)
            {
                comboBox.Items.Add("");

                foreach (DataRow row in _dtUnits.Rows)
                    comboBox.Items.Add(row["MeasuringUnit"]);
            }

        }

        private async Task _RefreshWaraHouseesSectionsAndItems()
        {

            cmWareHouse.Items.Clear();

            cmWareHouse.Items.Add("جميع المخازن");
            cmItems.Items.Clear();
            cmSections.Items.Clear();

            DataTable _dtWareHousees = clsWareHouse.GetAllWareHouses();
            foreach (DataRow row in _dtWareHousees.Rows)
                cmWareHouse.Items.Add(row["Name"]);

            if (cmWareHouse.Items.Count > 0)
                cmWareHouse.SelectedIndex = 0;
            //

            DataTable _dtSections = clsSection.GetAllSection();
            foreach (DataRow row in _dtSections.Rows)
                cmSections.Items.Add(row["Name"]);

            if (cmSections.Items.Count > 0)
                cmSections.SelectedIndex = 0;

        }


        private void frmAddEditProduct_Load(object sender, EventArgs e)
        {
            _ReseteDefultValue();

            if (Mode == enMode.Update)
                _LoadData();
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }
        private bool _ValadationUnits()
        {
            if ((cmUnit2.Text == "" && (cmUnit3.Text != "" || cmUnit4.Text != "")) || (cmUnit3.Text == "" && cmUnit4.Text != ""))
            {
                MessageBox.Show("من فضلك ضع ترتيب المقاسات بشكل صحيح", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (!(_ValadationSameName(cmUnit1, cmUnit2) && _ValadationSameName(cmUnit1, cmUnit3) && _ValadationSameName(cmUnit1, cmUnit4) &&
                 _ValadationSameName(cmUnit2, cmUnit3) && _ValadationSameName(cmUnit2, cmUnit4) &&
                 _ValadationSameName(cmUnit3, cmUnit4)))
                return false;


            return _ValadationSize();
        }


        private void _HandleUnitsRankingForUnit1()
        {
            if (cmUnit1.Items.Count == 0)
            {
                cmUnit2.Items.Clear();
                cmUnit3.Items.Clear();
                cmUnit4.Items.Clear();
                return;
            }
            else if (cmUnit1.Items.Count != 0 && cmUnit2.Text == "")
            {
                _RefreshMeasuringUnit(cmUnit2);
            }
            txtDiff1.Text = cmUnit2.Text == "" ? "" : $"{cmUnit1.Text} يحتوي على كم {cmUnit2.Text} ؟";

            lbSellingPrice1.Text = $"سعر بيع {cmUnit1.Text + " " + txtName.Text.Trim()}";
        }
        private void _HandleUnitsRankingForUnit2()
        {
            txtBet2.Enabled = cmUnit2.Text != "";
            if (cmUnit3.Items.Count == 0)
            {
                _RefreshMeasuringUnit(cmUnit3);
            }
            if (cmUnit2.Text == "")
            {

                cmUnit3.Items.Clear();
                cmUnit4.Items.Clear();
                txtBet2.Text = "";
                txtBet3.Text = "";
                txtBet4.Text = "";
                txtSellingPrice2.Text = ""; txtLowestPrice2.Text = "";

                txtName.Focus();
                rb1.Checked = true;
                _VisibleTextBox(false, lbSellingPrice2, txtSellingPrice2, ProfitRatio2, txtLowestPrice2);
                _VisibleTextBox(false, lbSellingPrice3, txtSellingPrice3, ProfitRatio3, txtLowestPrice3);
                _VisibleTextBox(false, lbSellingPrice4, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);

                txtDiff2.Text = ""; txtDiff3.Text = "";
            }
            else
            {
                _VisibleTextBox(true, lbSellingPrice2, txtSellingPrice2, ProfitRatio2, txtLowestPrice2);

                rb2.Text = cmUnit2.Text.Trim();
                rb1.Visible = true;
                rb2.Visible = true;
                txtBet2.Focus();
                lbSellingPrice2.Text = $"سعر بيع {cmUnit2.Text + " " + txtName.Text.Trim()}";
            }
            txtDiff1.Text = cmUnit2.Text == "" ? "" : $"{cmUnit1.Text} يحتوي على كم {cmUnit2.Text} ؟";
            gbDefultUnit.Visible = cmUnit2.Text != "";
        }
        private void _HandleUnitsRankingForUnit3()
        {
            txtBet3.Enabled = cmUnit3.Text != "";
            if (cmUnit4.Items.Count == 0)
            {
                _RefreshMeasuringUnit(cmUnit4);
            }
            if (cmUnit3.Text == "")
            {
                cmUnit4.Items.Clear();
                rb2.Checked = true;
                rb3.Visible = false;
                rb4.Visible = false;
                txtDiff3.Text = "";
                txtBet3.Text = "";
                txtBet4.Text = "";
                _VisibleTextBox(false, lbSellingPrice3, txtSellingPrice3, ProfitRatio3, txtLowestPrice3);
                _VisibleTextBox(false, lbSellingPrice4, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);
                txtSellingPrice3.Text = ""; txtLowestPrice3.Text = "";
            }
            else
            {
                _VisibleTextBox(true, lbSellingPrice3, txtSellingPrice3, ProfitRatio3, txtLowestPrice3);

                rb3.Text = cmUnit3.Text.Trim();
                rb3.Visible = true;
                txtBet3.Focus();
                lbSellingPrice3.Text = $"سعر بيع {cmUnit3.Text + " " + txtName.Text.Trim()}";

            }

            txtDiff2.Text = cmUnit3.Text == "" ? "" : $"{cmUnit2.Text} يحتوي على كم {cmUnit3.Text} ؟";

        }

        private void cmUnit1_SelectedIndexChanged(object sender, EventArgs e)
        {

            _HandleUnitsRankingForUnit1();
            rb1.Text = cmUnit1.Text; rb1.Checked = true;
            lbPriceBuy.Text = $"سعر شراء {rb1.Text + " " + txtName.Text.Trim()}";

        }
        private void cmUnit2_SelectedIndexChanged(object sender, EventArgs e)
        {
            _HandleUnitsRankingForUnit2();
        }
        private void cmUnit3_SelectedIndexChanged(object sender, EventArgs e)
        {
            _HandleUnitsRankingForUnit3();
        }
        private void cmUnit4_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmUnit4.Text.Trim() == "")
            {
                txtDiff3.Text = "";
                txtBet4.Text = "";
                rb3.Checked = true;
                rb4.Visible = false;
                txtBet4.Text = "";
                _VisibleTextBox(false, lbSellingPrice4, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);
                txtSellingPrice4.Text = ""; txtLowestPrice4.Text = "";
            }
            else
            {

                rb4.Text = cmUnit4.Text.Trim(); rb3.Visible = true;
                _VisibleTextBox(true, lbSellingPrice4, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);
                rb4.Visible = true;
                lbSellingPrice4.Text = $"سعر بيع {cmUnit4.Text + " " + txtName.Text.Trim()}";
                txtBet4.Focus();
            }
            txtDiff3.Text = cmUnit4.Text == "" ? "" : $"{cmUnit3.Text} يحتوي على كم {cmUnit4.Text}  ؟";
            txtBet4.Enabled = cmUnit4.Text != "";
        }


        private void txtBet1_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
        private void txtBet2_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }
        private void txtBet3_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }



        private void DataBackEvent1(object sender, string Unit)
        {
            if (!cmUnit1.Items.Contains(Unit))
            {
                cmUnit1.Items.Add(Unit);
            }
            cmUnit1.SelectedItem = Unit;
        }
        private void DataBackEvent2(object sender, string Unit)
        {
            if (!cmUnit2.Items.Contains(Unit))
            {
                cmUnit2.Items.Add(Unit);
            }
            cmUnit2.SelectedItem = Unit;
 

        }
        private void DataBackEvent3(object sender, string Unit)
        {
            if (!cmUnit3.Items.Contains(Unit))
            {
                cmUnit3.Items.Add(Unit);
            }
            cmUnit3.SelectedItem = Unit;
  
        }
        private void DataBackEvent4(object sender, string Unit)
        {
            if (!cmUnit4.Items.Contains(Unit))
            {
                cmUnit4.Items.Add(Unit);
            }
            cmUnit4.SelectedItem = Unit;
        }

        private void btnSearch1_Click(object sender, EventArgs e)
        {
            frmListMeasuringUnits ListMeasuringUnits = new frmListMeasuringUnits();
            ListMeasuringUnits.DataBack += DataBackEvent1;
            ListMeasuringUnits.ShowDialog();
        }
        private void btnSearch2_Click(object sender, EventArgs e)
        {
            frmListMeasuringUnits ListMeasuringUnits = new frmListMeasuringUnits();
            ListMeasuringUnits.DataBack += DataBackEvent2;
            ListMeasuringUnits.ShowDialog(); txtBet2.Focus();
        }
        private void btnSearch3_Click(object sender, EventArgs e)
        {
            frmListMeasuringUnits ListMeasuringUnits = new frmListMeasuringUnits();
            ListMeasuringUnits.DataBack += DataBackEvent3;
            ListMeasuringUnits.ShowDialog(); txtBet3.Focus();
        }
        private void btnSearch4_Click(object sender, EventArgs e)
        {
            frmListMeasuringUnits ListMeasuringUnits = new frmListMeasuringUnits();
            ListMeasuringUnits.DataBack += DataBackEvent4;
            ListMeasuringUnits.ShowDialog(); txtBet4.Focus();
        }

        private void cmSections_SelectedIndexChanged(object sender, EventArgs e)
        {
            _dtItems = clsItem.GetAllItemNameBySections(cmSections.Text.Trim());
            cmItems.Items.Clear();
            foreach (DataRow row in _dtItems.Rows)
                cmItems.Items.Add(row["Name"]);

            if (cmItems.Items.Count > 0)
                cmItems.SelectedIndex = 0;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            frmAddEditItem AddEditItems = new frmAddEditItem();
            AddEditItems.DataBack += DataBackEventForItems;
            AddEditItems.ShowDialog();
        }

        /// ///////////////////////////////////////////  


        private bool _ValaditonBaseInformationForTab1()
        {
            if (txtName.Text.Trim() == "" || cmItems.Text.Trim() == "" || cmSections.Text == "" || cmWareHouse.Text == "")
            {
                MessageBox.Show(" !! من فضلك اكمل البيانات", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (clsProduct.IsProductExistsByName(txtName.Text.Trim()) && Mode == enMode.AddNew)
            {
                MessageBox.Show(" !! اسم المنتج موجود بالفعل", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (txtBarcode.Text.Trim() == "")
                return true;

            
            if (clsProduct.IsBarcodeExists(txtBarcode.Text.Trim()) && Mode == enMode.AddNew)
            {
                MessageBox.Show("رقم الباركود موجود بالفعل !! من فضلك تاكد من الرقم ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (clsProduct.IsBarcodeExists(txtBarcode.Text.Trim()) && Mode == enMode.Update && _Product.Barcode != txtBarcode.Text.Trim())
            {
                MessageBox.Show("رقم الباركود موجود بالفعل !! من فضلك تاكد من الرقم ", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            return true;
        }


        private  void _DisablePages()
        {
            tabPage1.Enabled = false;
            tabPage2.Enabled = false;
            tabPage3.Enabled = false;
            tabPage4.Enabled = false;
        }


        private void btnNextForTab1_Click(object sender, EventArgs e)
        {
       
            if (_ValaditonBaseInformationForTab1())
            {
                tcProduct.SelectedIndex = 1;
                _DisablePages();
                tabPage2.Enabled = true;
                lbPriceBuy.Text = $"سعر شراء {rb1.Text + " " + txtName.Text.Trim()}";
                lbSellingPrice1.Text = $"سعر بيع {cmUnit1.Text + " " + txtName.Text.Trim()}";
            }
        }
        private void btnNextForTab2_Click(object sender, EventArgs e)
        {
            if (!_ValadationUnits())
                return;

            if (cmUnit1.Text != "")
            {
                tcProduct.SelectedIndex = 2;
                _DisablePages();
                tabPage3.Enabled = true;
                txtPurchasingPrice.Focus();
            }
            else
                MessageBox.Show(" !! لا يوجد وحدة قياس", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private bool _ValadationPriceTab()
        {
            if (txtPurchasingPrice.Text.Trim() == "")
            {
                MessageBox.Show("من فضلك وضع سعر الشراء من المورد", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if ((txtSellingPrice1.Text.Trim() == "" && txtSellingPrice1.Visible == true) || (txtSellingPrice2.Text.Trim() == "" && txtSellingPrice2.Visible == true) || (txtSellingPrice3.Text.Trim() == "" && txtSellingPrice3.Visible == true)
                            || (txtSellingPrice4.Text.Trim() == "" && txtSellingPrice4.Visible == true))
            {
                MessageBox.Show("من فضلك اكمل وضع اسعار الييع", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if ((txtLowestPrice1.Text.Trim() == "" && txtLowestPrice1.Visible == true) || (txtLowestPrice2.Text.Trim() == "" && txtLowestPrice2.Visible == true) || (txtLowestPrice3.Text.Trim() == "" && txtLowestPrice3.Visible == true)
                            || (txtLowestPrice4.Text.Trim() == "" && txtLowestPrice4.Visible == true))
            {
                MessageBox.Show("من فضلك اكمل وضع اسعار الييع", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }



            return true;
        }
        private void btnNextForTab3_Click(object sender, EventArgs e)
        {
            if (!_ValadationPriceTab())
                return;

            tcProduct.SelectedIndex = 3;
            _DisablePages();

            tabPage4.Enabled = true;
            btnSave.Enabled = true;
        }


        private void btnPreviousForTab2_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 0;
            _DisablePages();
            tabPage1.Enabled = true;


        }
        private void btnPreviousForTab3_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 1;
            _DisablePages();
            tabPage2.Enabled = true;


        }

        private void btnPreviousForTab4_Click(object sender, EventArgs e)
        {
            tcProduct.SelectedIndex = 2;
            _DisablePages();
            tabPage3.Enabled = true;


        }

        private void txtBarcode_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }


        // 
        private void rb1_CheckedChanged(object sender, EventArgs e)
        {
            lbMinimumAmount.Text = $"الحد الادنى بال{rb1.Text}";
        }
        private void rb2_CheckedChanged(object sender, EventArgs e)
        {
          
        }
        private void rb3_CheckedChanged(object sender, EventArgs e)
        {

        }


        private void rb4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void _VisibleTextBox(bool Mark, TextBox txt1, TextBox txt2, TextBox txt3, TextBox txt4)
        {
            txt1.Visible = Mark;
            txt2.Visible = Mark;
            txt3.Visible = Mark;
            txt4.Visible = Mark;
        }
        private void _EnabledTextBox(bool Mark, TextBox txt1, TextBox txt2, TextBox txt3)
        {
            txt1.Enabled = Mark;
            txt2.Enabled = Mark;
            txt3.Enabled = Mark;
        }
        private void _AddInformationInTextBox(string Text, TextBox txt2, TextBox txt3, TextBox txt4)
        {
            txt2.Text = Text;
            txt3.Text = Text;
            txt4.Text = Text;
        }

        private void txtPurchasingPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void _RefrachPrices()
        {
            if (txtSellingPrice1.Text.Trim() != "")
                txtSellingPrice1_TextChanged(null, null);

            if (txtSellingPrice2.Text.Trim() != "")
                txtSellingPrice2_TextChanged(null, null);

            if (txtSellingPrice3.Text.Trim() != "")
                txtSellingPrice3_TextChanged(null, null);

            if (txtSellingPrice4.Text.Trim() != "")
                txtSellingPrice4_TextChanged(null, null);

        }

        private void txtPurchasingPrice_TextChanged(object sender, EventArgs e)
        {
            if (txtPurchasingPrice.Text.Trim() == "")
            {
                _EnabledTextBox(false, txtSellingPrice1, ProfitRatio1, txtLowestPrice1);
                _EnabledTextBox(false, txtSellingPrice2, ProfitRatio2, txtLowestPrice2);
                _EnabledTextBox(false, txtSellingPrice3, ProfitRatio3, txtLowestPrice3);
                _EnabledTextBox(false, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);

                _AddInformationInTextBox("", txtSellingPrice1, ProfitRatio1, txtLowestPrice1);
                _AddInformationInTextBox("", txtSellingPrice2, ProfitRatio2, txtLowestPrice2);
                _AddInformationInTextBox("", txtSellingPrice3, ProfitRatio3, txtLowestPrice3);
                _AddInformationInTextBox("", txtSellingPrice4, ProfitRatio4, txtLowestPrice4);
            }
            else
            {
                _RefrachPrices();
                _EnabledTextBox(true, txtSellingPrice1, ProfitRatio1, txtLowestPrice1);
                _EnabledTextBox(true, txtSellingPrice2, ProfitRatio2, txtLowestPrice2);
                _EnabledTextBox(true, txtSellingPrice3, ProfitRatio3, txtLowestPrice3);
                _EnabledTextBox(true, txtSellingPrice4, ProfitRatio4, txtLowestPrice4);
                _RefrachPrices();

            }
            if (txtPurchasingPrice.Text.Length > 15)
                txtPurchasingPrice.Font = new Font(txtSellingPrice1.Font.FontFamily, 8.25f, txtSellingPrice1.Font.Style);

            else
                txtPurchasingPrice.Font = new Font(txtSellingPrice1.Font.FontFamily, 13.25f, txtSellingPrice1.Font.Style);
        }

        private void txtSellingPrice2_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }


        decimal _GetPriceOfUnit(short DiffrenceMeasuringUnit1, short DiffrenceMeasuringUnit2 = 1, short DiffrenceMeasuringUnit3 = 1, short DiffrenceMeasuringUnit4 = 1)
        {
            return (clsValidatoin.GetOnlyNumberFromTextDecimal(txtPurchasingPrice.Text.Trim()) / DiffrenceMeasuringUnit1 / DiffrenceMeasuringUnit2 / DiffrenceMeasuringUnit3 / DiffrenceMeasuringUnit4);
        }
        private void _CalculateDeffrincePrice(TextBox Price, TextBox ProfitRatio, Label lbDiffrencePrice, decimal PriceOfUnit)
        {
            decimal PriceNow = clsValidatoin.GetOnlyNumberFromTextDecimal(Price.Text);
            if (PriceNow == PriceOfUnit)
            {
                lbDiffrencePrice.ForeColor = Color.DimGray;
                ProfitRatio.ForeColor = Color.DimGray;
                lbDiffrencePrice.Text = "0";
            }
            else if (PriceNow > PriceOfUnit)
            {
                lbDiffrencePrice.ForeColor = Color.LimeGreen;
                ProfitRatio.ForeColor = Color.LimeGreen;
                lbDiffrencePrice.Text = (PriceNow - PriceOfUnit).ToString("F2");
            }
            else
            {
                lbDiffrencePrice.ForeColor = Color.Crimson;
                ProfitRatio.ForeColor = Color.Crimson;
                lbDiffrencePrice.Text = (PriceNow - PriceOfUnit).ToString("F2");
                lbDiffrencePrice.Text.Insert(1, " ");
            }
        }


        private void _CalculateProfitRate(Label lbDiffrencePrice, TextBox ProfitRatio, decimal PriceOfUnit)
        {
            decimal Diffrence = clsValidatoin.GetOnlyNumberFromTextDecimal(lbDiffrencePrice.Text);

            if (Diffrence == 0)
                ProfitRatio.Text = "0 %";
            else
            {

                decimal profitRatio = (Diffrence / PriceOfUnit) * 100;
                profitRatio = Math.Round(profitRatio, 2);
                if (lbDiffrencePrice.ForeColor == Color.LimeGreen)
                    ProfitRatio.Text = profitRatio.ToString() + " %";
                else
                    ProfitRatio.Text = profitRatio.ToString() + " %";

            }
        }

        private void txtSellingPrice1_TextChanged(object sender, EventArgs e)
        {
            if (txtSellingPrice1.Text.Trim() != "")
            {
                decimal PriceOfUnit = _GetPriceOfUnit(1);
                _CalculateDeffrincePrice(txtSellingPrice1, ProfitRatio1, lbDiffrencePrice1, PriceOfUnit);
                _CalculateProfitRate(lbDiffrencePrice1, ProfitRatio1, PriceOfUnit);
            }
            else
                ProfitRatio1.Text = "";

            lbDiffrencePrice1.Visible = ProfitRatio1.Text.Trim() != "";
            txtLowestPrice1.Text = txtSellingPrice1.Text.Trim();

            //  clsValidatoin.AdjustFontSize(txtSellingPrice1);
        }


        private void txtSellingPrice2_TextChanged(object sender, EventArgs e)
        {
            if (txtSellingPrice2.Text.Trim() != "")
            {
                decimal PriceOfUnit = _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text));
                _CalculateDeffrincePrice(txtSellingPrice2, ProfitRatio2, lbDiffrencePrice2, PriceOfUnit);
                _CalculateProfitRate(lbDiffrencePrice2, ProfitRatio2, PriceOfUnit);
            }
            else
                ProfitRatio2.Text = "";

            lbDiffrencePrice2.Visible = ProfitRatio2.Text.Trim() != "";
            txtLowestPrice2.Text = txtSellingPrice2.Text.Trim();
        }


        private void txtSellingPrice3_TextChanged(object sender, EventArgs e)
        {
            if (txtSellingPrice3.Text != "")
            {
                decimal PriceOfUnit = _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text), Convert.ToInt16(txtBet3.Text));
                _CalculateDeffrincePrice(txtSellingPrice3, ProfitRatio3, lbDiffrencePrice3, PriceOfUnit);
                _CalculateProfitRate(lbDiffrencePrice3, ProfitRatio3, PriceOfUnit);
            }
            else
                ProfitRatio3.Text = "";

            lbDiffrencePrice3.Visible = ProfitRatio3.Text.Trim() != "";
            txtLowestPrice3.Text = txtSellingPrice3.Text.Trim();
        }

        private void txtSellingPrice4_TextChanged(object sender, EventArgs e)
        {
            if (txtSellingPrice4.Text != "")
            {
                decimal PriceOfUnit = _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text), Convert.ToInt16(txtBet3.Text), Convert.ToInt16(txtBet4.Text));
                _CalculateDeffrincePrice(txtSellingPrice4, ProfitRatio4, lbDiffrencePrice4, PriceOfUnit);
                _CalculateProfitRate(lbDiffrencePrice4, ProfitRatio4, PriceOfUnit);
            }
            else
                ProfitRatio4.Text = "";

            lbDiffrencePrice4.Visible = ProfitRatio4.Text.Trim() != "";
            txtLowestPrice4.Text = txtSellingPrice4.Text.Trim();
        }

        private void ProfitRatio1_TextChanged(object sender, EventArgs e)
        {
            if (!ProfitRatio1.Focused)
                return;

            txtSellingPrice1.Text = clsValidatoin.CalculateNewPriceByPercentage(clsValidatoin.GetOnlyNumberFromTextDecimal(ProfitRatio1.Text), _GetPriceOfUnit(1)).ToString();

        }

        private void ProfitRatio2_TextChanged(object sender, EventArgs e)
        {
            if (!ProfitRatio2.Focused)
                return;

            txtSellingPrice2.Text = clsValidatoin.CalculateNewPriceByPercentage(clsValidatoin.GetOnlyNumberFromTextDecimal(ProfitRatio2.Text), _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text))).ToString();
        }

        private void ProfitRatio3_TextChanged(object sender, EventArgs e)
        {
            if (!ProfitRatio3.Focused)
                return;

            txtSellingPrice3.Text = clsValidatoin.CalculateNewPriceByPercentage(clsValidatoin.GetOnlyNumberFromTextDecimal(ProfitRatio3.Text), _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text), Convert.ToInt16(txtBet3.Text))).ToString();
        }

        private void ProfitRatio4_TextChanged(object sender, EventArgs e)
        {
            if (!ProfitRatio4.Focused)
                return;

            txtSellingPrice4.Text = clsValidatoin.CalculateNewPriceByPercentage(clsValidatoin.GetOnlyNumberFromTextDecimal(ProfitRatio4.Text), _GetPriceOfUnit(1, Convert.ToInt16(txtBet2.Text), Convert.ToInt16(txtBet3.Text), Convert.ToInt16(txtBet4.Text))).ToString();
        }
        private bool _ValadationLastTab()
        {
            if (txtMinimumAmount.Text.Trim() == "")
            {
                MessageBox.Show("من فضلك ضع الحد الادنى تواجده في المخزن", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtMinimumAmount.Focus();
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_ValadationLastTab())
                return;

            _Product.Name = txtName.Text.Trim();
            _Product.ItemName = cmItems.Text.Trim();
            _Product.WareHouse = cmWareHouse.Text.Trim();
            _Product.Barcode = txtBarcode.Text.Trim();
            _Product.PurchasingPrice = clsValidatoin.GetOnlyNumberFromTextDecimal( txtPurchasingPrice.Text.Trim());
            _Product.MeasuringUnit1 = cmUnit1.Text.Trim();
            _Product.MeasuringUnit2 = cmUnit2.Text.Trim();
            _Product.MeasuringUnit3 = cmUnit3.Text.Trim();
            _Product.MeasuringUnit4 = cmUnit4.Text.Trim();
            _Product.DefaultUnit = rb1.Checked ? rb1.Text : rb2.Checked ? rb2.Text : rb3.Checked ? rb3.Text : rb4.Text ;
            if (txtBet2.Text.Trim() == "")
                _Product.Size2 = null;
            else
                _Product.Size2 = clsValidatoin.GetOnlyNumberFromTextInt(txtBet2.Text.Trim());

            if (txtBet3.Text.Trim() == "")
                _Product.Size3 = null;
            else
                _Product.Size3 = clsValidatoin.GetOnlyNumberFromTextInt(txtBet3.Text.Trim());

            if (txtBet4.Text.Trim() == "")
                _Product.Size4 = null;
            else
                _Product.Size4 = clsValidatoin.GetOnlyNumberFromTextInt(txtBet4.Text.Trim());

            _Product.MeasuringUnitPrice1 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtSellingPrice1.Text.Trim());

            if (txtSellingPrice2.Text.Trim() == "")
                _Product.MeasuringUnitPrice2 = null;
            else
                _Product.MeasuringUnitPrice2 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtSellingPrice2.Text.Trim());

            if (txtSellingPrice3.Text.Trim() == "")
                _Product.MeasuringUnitPrice3 = null;
            else
                _Product.MeasuringUnitPrice3 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtSellingPrice3.Text.Trim());

            if (txtSellingPrice4.Text.Trim() == "")
                _Product.MeasuringUnitPrice4 = null;
            else
                _Product.MeasuringUnitPrice4 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtSellingPrice4.Text.Trim());


            _Product.LowestPrice1 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtLowestPrice1.Text.Trim());

            if (txtLowestPrice2.Text.Trim() == "")
                _Product.LowestPrice2 = null;
            else
                _Product.LowestPrice2 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtLowestPrice2.Text.Trim());

            if (txtLowestPrice3.Text.Trim() == "")
                _Product.LowestPrice3 = null;
            else
                _Product.LowestPrice3 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtLowestPrice3.Text.Trim());

            if (txtLowestPrice4.Text.Trim() == "")
                _Product.LowestPrice4 = null;
            else
                _Product.LowestPrice4 = clsValidatoin.GetOnlyNumberFromTextDecimal(txtLowestPrice4.Text.Trim());


            _Product.MinimumAmount = clsValidatoin.GetOnlyNumberFromTextInt(txtMinimumAmount.Text.Trim());
            _Product.Note = txtNote.Text.Trim();
            _Product.UserID = clsGlobal.CurrentUser.UserID;

            if (txtExpiryDateDay.Text.Trim() != "")
            {
                _Product.ExipryDate = Convert.ToInt16(txtExpiryDateDay.Text.Trim());
                _Product.ShelfLifeUnit = 1; // Day
            }
            else if (txtExpiryDateMounth.Text.Trim() != "")
            { 
                _Product.ExipryDate = Convert.ToInt16(txtExpiryDateMounth.Text.Trim());
                _Product.ShelfLifeUnit = 2; // Mounth
            }

            else if  (txtExpiryDateYear.Text.Trim() != "")
             {
                 _Product.ExipryDate = Convert.ToInt16(txtExpiryDateYear.Text.Trim());
                _Product.ShelfLifeUnit = 3; // Year
            }

            if (_Product.Save())
            {
                MessageBox.Show("تمت العملية بنجاح","",MessageBoxButtons.OK,MessageBoxIcon.Information);
                Mode = enMode.Update;
                lbName.Text = "تعديل بيانات المنتح";
            }
            else
            {
                MessageBox.Show("Somthing is wrong", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave2_Click(object sender, EventArgs e)
        {
            if (!_ValadationPriceTab())
                return;

            btnSave_Click(null, null);
        }

        private void txtExpiryDateMounth_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnlyWithOutDecimalPoint(e); 
        }


        private void txtExpiryDateYear_TextChanged(object sender, EventArgs e)
        {
            if (txtExpiryDateMounth.Text.Trim() != "")
            {
                txtExpiryDateMounth.Text = "";
            }
            if (txtExpiryDateDay.Text.Trim() != "")
            {
                txtExpiryDateDay.Text = "";
            }

        }

        private void txtExpiryDateMounth_TextChanged(object sender, EventArgs e)
        {
            if (txtExpiryDateYear.Text.Trim() != "")
            {
                txtExpiryDateYear.Text = "";
            }
            if (txtExpiryDateDay.Text.Trim() != "")
            {
                txtExpiryDateDay.Text = "";
            }
        }

        private void txtExpiryDateDay_TextChanged(object sender, EventArgs e)
        {
            if (txtExpiryDateMounth.Text.Trim() != "")
            {
                txtExpiryDateMounth.Text = "";
            }
            if (txtExpiryDateYear.Text.Trim() != "")
            {
                txtExpiryDateYear.Text = "";
            }
        }
    }
}