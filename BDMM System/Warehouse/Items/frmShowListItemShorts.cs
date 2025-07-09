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
    public partial class frmShowListItemShorts : Form
    {
        public frmShowListItemShorts()
        {
            InitializeComponent();
        }
        private DataTable _dtAllItems;


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string Item, string Section);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;


        private void _FillSectionInComboBox()
        {
            DataTable dtSection = clsSection.GetAllSection();
            cbSectionName.Items.Clear();
            cbSectionName.Items.Add("الكل");
            foreach (DataRow row in dtSection.Rows)
            {
                cbSectionName.Items.Add(row["Name"]);
            }
            if (cbSectionName.Items.Count > 0)
                cbSectionName.SelectedIndex = 0;
        }
        private async Task _RefreshItemsByPage()
        {
            _dtAllItems = clsItem.GetAllItemsByPage(_PageNumber);
            dgvItems.DataSource = _dtAllItems;
            lblRecordsCount.Text = dgvItems.Rows.Count.ToString();
            txtPageNumber.Text = _PageNumber.ToString();


            _FillSectionInComboBox();
            cbFilterBy.SelectedIndex = 0;

            for (byte i = 2; i < _dtAllItems.Rows.Count; i++)
                _dtAllItems.Columns.RemoveAt(i);
            
         }

        private async Task _RefreshItems()
        {
            _dtAllItems = clsItem.GetAllItem();
            dgvItems.DataSource = _dtAllItems;
            lblRecordsCount.Text = dgvItems.Rows.Count.ToString();

            _FillSectionInComboBox();

            cbFilterBy.SelectedIndex = 0; 
            
            for (byte i = 2; i < _dtAllItems.Rows.Count; i++)
                _dtAllItems.Columns.RemoveAt(i);
        }

        private void frmShowListItemShorts_Load(object sender, EventArgs e)
        {

            Task Task1 = _RefreshItemsByPage();

            dgvItems.Columns[0].HeaderText = "ID";
            dgvItems.Columns[0].Width = 70;

            dgvItems.Columns[1].HeaderText = "الاسم";
            dgvItems.Columns[1].Width = 180;
            
            dgvItems.Columns[2].HeaderText = "القسم";
            dgvItems.Columns[2].Width = 150;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.SelectedIndex = 0;
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "القسم")
            {
                txtFilterValue.Visible = false;
                cbSectionName.Visible = true;
                return;
            }
            cbSectionName.Visible = false;
            cbSectionName.SelectedIndex = 0;
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = cbFilterBy.Text;
            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn = "ItemID";
                    break;

                case "الاسم":
                    FilterColumn = "Name";
                    break;


                default:
                    FilterColumn = "None";
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllItems.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvItems.Rows.Count.ToString();
                return;
            }

            if (FilterColumn == "ItemID")
            {
                _dtAllItems.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllItems.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvItems.Rows.Count.ToString();
        }

        short _PageNumber = 1;
        private void _Disable_EnablePage(bool Value)
        {
            btnNext.Visible = Value;
            btnPrevious.Visible = Value;
            txtPageNumber.Visible = Value;

        }

        private void cbPageOrAll_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbPageOrAll.SelectedIndex == 0)
            {
                _Disable_EnablePage(true);
                _PageNumber = 1;
                _RefreshItemsByPage();
            }
            else
            {
                Task Task1 = _RefreshItems();
                _Disable_EnablePage(false);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count > 15)
            {
                _PageNumber++;

                _RefreshItemsByPage();
            }
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (_PageNumber >= 2)
            {
                _PageNumber--;
                _RefreshItemsByPage();

            }
        }

        private void dgvItems_DoubleClick(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count == 0)
                return;

            

            DataBack?.Invoke(this, (string)dgvItems.CurrentRow.Cells[1].Value, (string)dgvItems.CurrentRow.Cells[2].Value);
            this.Close();
        }

        private void cbSectionName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSectionName.Text == "الكل")
            {
                _dtAllItems.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvItems.Rows.Count.ToString();
            }
            else
            {
                _dtAllItems.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "SectionName", cbSectionName.Text.Trim());
                lblRecordsCount.Text = dgvItems.Rows.Count.ToString();
            }
        }
    }
    
}
