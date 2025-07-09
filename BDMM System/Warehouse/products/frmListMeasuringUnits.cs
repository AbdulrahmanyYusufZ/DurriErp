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
    public partial class frmListMeasuringUnits : Form
    {
        public frmListMeasuringUnits()
        {
            InitializeComponent();
            Mode = enMode.AddNew;
        }


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string Unit);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        StringBuilder _Unit = new StringBuilder();
        enum enMode { AddNew = 0, Update = 1 };
        enMode Mode = enMode.AddNew;


        private void _ResetDefualtValues()
        {
            txtNewUnit.Text = "";
            txtFilterValue.Text = "";
            txtFilterValue.Enabled = true; 
            Mode = enMode.AddNew;
        }

        private void _LoadData()
        {
            txtNewUnit.Text = _Unit.ToString();
            txtFilterValue.Text = _Unit.ToString();
            txtFilterValue.Enabled = false;
        }

        DataTable _dtAllMeasuringUnits;
        
        private async Task _RefresMeasuringUnits()
        {
            _dtAllMeasuringUnits = clsProduct.GetAllMeasuringUnits();
            dgvUnits.DataSource = _dtAllMeasuringUnits;
        }

        private void frmListMeasuringUnits_Load(object sender, EventArgs e)
        {
            Task Task1 = _RefresMeasuringUnits();

            dgvUnits.Columns[0].HeaderText = "وحدة القياس";
            dgvUnits.Columns[0].Width = 260;
             
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this); 
            _ResetDefualtValues();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }
        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtAllMeasuringUnits.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "MeasuringUnit", txtFilterValue.Text.Trim());
        }

        private void txtNewUnit_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtNewUnit.Text == "")
            {
                MessageBox.Show("من فضلك ضع الوحدة", "", MessageBoxButtons.OK, MessageBoxIcon.Error); 
                txtNewUnit.Focus();
                return;
            }

            if (Mode == enMode.AddNew)
            {
                if (clsProduct.IsMeasuringUnitExists(txtNewUnit.Text))
                {
                    MessageBox.Show("القياس موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if(clsProduct.AddNewMeasuringUnit(txtNewUnit.Text.Trim()))
                {
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information); 
                    Task Task1 = _RefresMeasuringUnits(); 
                    DataBack?.Invoke(this, txtNewUnit.Text);
                    _ResetDefualtValues(); 
                   
                    return;
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return;
            }
            else
            {
                if (clsProduct.IsMeasuringUnitExists(txtNewUnit.Text.Trim()) && txtNewUnit.Text != _Unit.ToString())
                {
                    MessageBox.Show("القياس موجود بالفعل", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (clsProduct.UpdateMeasuringUnit(clsProduct.GetMeasuringUnitIDByUnitName(_Unit.ToString()),txtNewUnit.Text))
                {
                  
                    MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Task Task1 = _RefresMeasuringUnits();
                    DataBack?.Invoke(this, txtNewUnit.Text);
                    _ResetDefualtValues();
                   
                    return;
                }
                else
                    MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ToolEditEmployee_Click(object sender, EventArgs e)
        {
            if (dgvUnits.Rows.Count <= 0)
                return;
            _Unit.Clear();
            _Unit.Append((string)dgvUnits.CurrentRow.Cells[0].Value);
            _LoadData();
            txtNewUnit.Focus();
            Mode = enMode.Update;
        }

        private void ToolcmDeleteEmployee_Click(object sender, EventArgs e)
        {
            if (dgvUnits.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف وحدة القياس [" + dgvUnits.CurrentRow.Cells[0].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف وحدة القياس [" + dgvUnits.CurrentRow.Cells[0].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsProduct.DeleteMeasuringUnit((string)dgvUnits.CurrentRow.Cells[0].Value))
                    {
                        MessageBox.Show("تم حذف وحدة القياس بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        Task Task1 = _RefresMeasuringUnits();
                    }
                    else
                        MessageBox.Show("لم ولن يتم وحدة القياس لان هناك منتحات تستخدم هذا القياس", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvUnits_DoubleClick(object sender, EventArgs e)
        {
            if (dgvUnits.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvUnits.CurrentRow.Cells[0].Value);
                this.Close();
            }
        }
    }
}