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
    public partial class frmListItems : Form
    {
        public frmListItems()
        {
            InitializeComponent();
        }

        private DataTable _dtAllItems;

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

        }

        private async Task _RefreshItems()
        {
            _dtAllItems = clsItem.GetAllItem();
            dgvItems.DataSource = _dtAllItems;
            lblRecordsCount.Text = dgvItems.Rows.Count.ToString();

            _FillSectionInComboBox();

            cbFilterBy.SelectedIndex = 0;
        }

        private void frmListItems_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefreshItemsByPage();

            dgvItems.Columns[0].HeaderText = "ID";
            dgvItems.Columns[0].Width = 70;

            dgvItems.Columns[1].HeaderText = "الاسم";
            dgvItems.Columns[1].Width = 280;

            dgvItems.Columns[2].HeaderText = "عدد المنتجات";
            dgvItems.Columns[2].Width = 170;

            dgvItems.Columns[3].HeaderText = "القسم";
            dgvItems.Columns[3].Width = 150;

            dgvItems.Columns[4].HeaderText = "ملاحظات";
            dgvItems.Columns[4].Width = 300;

            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbPageOrAll.SelectedIndex = 0;
            cbFilterBy.Visible = true;
            cbPageOrAll.Visible = true;
            btnPrevious.Visible = true;
            txtPageNumber.Visible = true;
            btnNext.Visible = true;
            lblRecordsCount.Visible = true;
            label2.Visible = true;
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

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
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

        private void ToolAddClient_Click(object sender, EventArgs e)
        {
            frmAddEditItem AddEditItem = new frmAddEditItem();
            AddEditItem.ShowDialog();
            Task task1 = _RefreshItems();
        }

        private void ToolcmEditItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count <= 0)
                return;

            if (clsItem.ISExistsItemByName((string)dgvItems.CurrentRow.Cells[1].Value))
            {
                frmAddEditItem AddEditItem = new frmAddEditItem(((Int16)dgvItems.CurrentRow.Cells[0].Value));
                AddEditItem.ShowDialog();

                //refresh
                frmListItems_Load(null, null);
            }

        }

        private void ToolDeleteItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.Rows.Count <= 0)
                return;

            if ((short)dgvItems.CurrentRow.Cells[2].Value <= 0)
            {
                MessageBox.Show("لم ولن يتم حذف الصنف ,هناك عمليات ومنجات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }



            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الصنف [" + dgvItems.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف الصنف [" + dgvItems.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsItem.DeleteItem((Int16)dgvItems.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف الصنف بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task Task1 = _RefreshItems();
                    }
                    else
                        MessageBox.Show("لم ولن يتم حذف الصنف ,هناك عمليات ومنجات مربوطة به", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
        }

    }
}
    