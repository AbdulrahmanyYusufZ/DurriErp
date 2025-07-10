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
    public partial class frmAddEditItem : Form
    {
        public frmAddEditItem()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }
        public frmAddEditItem(short EmployeeID)
        {
            InitializeComponent();
            Mode = enMode.Update;
            _ItemID = EmployeeID;
        }

        short _ItemID = -1;
        clsItem _Item;
        enum enMode { AddNew = 0, Update = 1 };

        enMode Mode = enMode.AddNew;

        // Section (reception)
        public event Action<string> OnSectionSelected;
        protected virtual void SectionSelected(string SectionS)
        {
            Action<string> handler = OnSectionSelected;
            if (handler != null)
            {
                handler(SectionS);
            }
        }

       /////////////////////////////////


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string Unit,string Section);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;



        private void _FillSectionInComoboBox()
        {
            DataTable dtPosition = clsSection.GetAllSection();

            foreach (DataRow row in dtPosition.Rows)
            {
                cmSection.Items.Add(row["Name"]);
            }
            if (cmSection.Items.Count > 0)
                cmSection.SelectedIndex = 0;
        }


        private void _ResetDefualtValues()
        {
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            txtName.Text = "";

            txtNote.Text = "";
            lbName.Text = "اضافة صنف جديد";

            _FillSectionInComoboBox();

            if (Mode == enMode.AddNew)
                _Item = new clsItem();
            else
                _Item = clsItem.Find(_ItemID);

        }

        private void _LoadData()
        {
            lbName.Text = "تعديل بيانات  الصنف";

            txtName.Text = _Item.Name;
            txtNote.Text = _Item.Note;
            cmSection.SelectedItem = _Item.SectionInfo.Name;
        }

        private void frmAddEditItem_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (Mode == enMode.Update)
                _LoadData();
        }

        private void txtName_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }
        private bool _IsSkipValidation()
        {
            if (txtName.Text == "")
            {
                MessageBox.Show(" يرجى كتابة اسم الصنف", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }


            if (clsItem.ISExistsItemByName(txtName.Text.Trim()) && Mode == enMode.AddNew)
            {
                MessageBox.Show("اسم الصنف موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_IsSkipValidation())
                return;

            _Item.Name = txtName.Text.Trim();
            _Item.SectionID = clsSection.GetSectionIDByName(cmSection.Text.Trim());
            if (txtNote.Text == "")
                _Item.Note = null;
            else
                _Item.Note = txtNote.Text.Trim();


            if (_Item.Save())
            {
                this.Close();
                lbName.Text = "تعديل بيانات  الصنف";
                Mode = enMode.Update;
                DataBack?.Invoke(this, txtName.Text.Trim(),cmSection.Text.Trim());
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnAddSection_Click(object sender, EventArgs e)
        {
            frmAddEditSection AddSection = new frmAddEditSection();
            AddSection.DataBack += DataBackEventForItems;
            AddSection.ShowDialog();
        }
        private void DataBackEventForItems(object sender, string Section)
        {
            // Handle the data received
            _FillSectionInComoboBox();
           cmSection.SelectedItem = Section;

        }
    }
}
