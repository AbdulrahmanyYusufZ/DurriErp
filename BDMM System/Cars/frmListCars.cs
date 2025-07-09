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
using System.Windows.Markup;

namespace BDMM_System
{
    public partial class frmListCars : Form
    {
        public frmListCars()
        {
            InitializeComponent();
            ToolSelect.Visible = false;
            btnSelect.Visible = false;

        }
        public frmListCars(byte GetCarID)
        {
            InitializeComponent(); 

        }


        // Declare a delegate
        public delegate void DataBackEventHandler(object sender,short CarID, string VehicleData);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;


        private DataTable _dtAllCars;

        private async Task _RefreshCarsList()
        {
            _dtAllCars = clsCar.GetAllCars();
            dgvCars.DataSource = _dtAllCars;

            cbFilterBy.SelectedIndex = 0;
            lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
        }


        private void frmListCars_Load(object sender, EventArgs e)
        {

            Task Task1 = _RefreshCarsList();



            dgvCars.Columns[0].HeaderText = "ID";
            dgvCars.Columns[0].Width = 110;

            dgvCars.Columns[1].HeaderText = "نوع السيارة";
            dgvCars.Columns[1].Width = 190;


            dgvCars.Columns[2].HeaderText = "السائق";
            dgvCars.Columns[2].Width = 230;

            dgvCars.Columns[3].HeaderText = "رقم التليفون";
            dgvCars.Columns[3].Width = 220;

            dgvCars.Columns[4].HeaderText = "تاريخ الاصدار";
            dgvCars.Columns[4].Width = 130;

            dgvCars.Columns[5].HeaderText = "ملاحظات";
            dgvCars.Columns[5].Width = 280;


            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
            cbFilterBy.Visible = true;


        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Visible = (cbFilterBy.Text != "الكل");
            txtFilterValue.Text = "";
            lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
            txtFilterValue.Focus();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            StringBuilder FilterColumn = new StringBuilder();

            switch (cbFilterBy.Text)
            {
                case "ID":
                    FilterColumn.Clear();
                    FilterColumn.Append("CarID");
                    break;

                case "نوع السيارة":
                    FilterColumn.Clear();
                    FilterColumn.Append("Brand");
                    break;


                default:
                    FilterColumn.Clear();
                    FilterColumn.Append("None");
                    break;

            }
            if (txtFilterValue.Text.Trim() == "" || FilterColumn.ToString() == "None")
            {
                _dtAllCars.DefaultView.RowFilter = "";
                lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
                return;
            }

            if (FilterColumn.ToString() == "CarID")
            {
                _dtAllCars.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
            }
            else
            {
                _dtAllCars.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim());
            }
            lblRecordsCount.Text = dgvCars.Rows.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "ID")
                clsValidatoin.TextBoxNumberOnly(e);
        }

        private void ToolcmAddCar_Click(object sender, EventArgs e)
        {
            frmAddEditCar frm = new frmAddEditCar();
            frm.ShowDialog();
            //refresh
            frmListCars_Load(null, null);
        }

        private void ToolEditCar_Click(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count <= 0)
                return;
            frmAddEditCar frm = new frmAddEditCar((short)dgvCars.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            //refresh
            frmListCars_Load(null, null);

        }

        private void ToolcmDeleteCar_Click(object sender, EventArgs e)
        {
              if (dgvCars.Rows.Count <= 0)
                return;

            if (MessageBox.Show("هل أنت متأكد أنك تريد حذف السيارة [" + dgvCars.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
            {
                if (MessageBox.Show("هل أنت متأكد أنك تريد حذف السيارة [" + dgvCars.CurrentRow.Cells[1].Value + "]", "تأكيد الحذف", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    if (clsCar.DeleteCar((short)dgvCars.CurrentRow.Cells[0].Value))
                    {
                      
                            Task Task1 = _RefreshCarsList();
                 
                        MessageBox.Show("تم حذف السيارة بنجاح", "تم بنجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    }
                    else
                        MessageBox.Show("لم يتم حذف السيارة", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
               
            }
        }

        private void ToolSelect_Click(object sender, EventArgs e)
        {
            string S1 = "نوع السيارة : " + dgvCars.CurrentRow.Cells[1].Value.ToString() + "\n  " + "السائق : " + dgvCars.CurrentRow.Cells[2].Value.ToString();

            DataBack?.Invoke(this, Convert.ToInt16(dgvCars.CurrentRow.Cells[0].Value), S1);
            this.Close();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count <= 0)
                return;

            string S1 = "نوع السيارة : " + dgvCars.CurrentRow.Cells[1].Value.ToString() + "\n  " + "السائق : " + dgvCars.CurrentRow.Cells[2].Value.ToString();

            DataBack?.Invoke(this, Convert.ToInt16(dgvCars.CurrentRow.Cells[0].Value), S1);
            this.Close();

        }

        private void dgvCars_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvCars.Rows.Count <= 0)
                    return;

                string S1 = "نوع السيارة : " + dgvCars.CurrentRow.Cells[1].Value.ToString() + "\n  " + "السائق : " + dgvCars.CurrentRow.Cells[2].Value.ToString();

                DataBack?.Invoke(this, Convert.ToInt16(dgvCars.CurrentRow.Cells[0].Value), S1);
                this.Close();
            }
        }

        private void frmListCars_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvCars.Rows.Count <= 0)
                    return;

                string S1 = "نوع السيارة : " + dgvCars.CurrentRow.Cells[1].Value.ToString() + "\n  " + "السائق : " + dgvCars.CurrentRow.Cells[2].Value.ToString();

                DataBack?.Invoke(this, Convert.ToInt16(dgvCars.CurrentRow.Cells[0].Value), S1);
                this.Close();
            }
        }

        private void dgvCars_DoubleClick(object sender, EventArgs e)
        {
            if (dgvCars.Rows.Count <= 0)
                return;

            string S1 = "نوع السيارة : " + dgvCars.CurrentRow.Cells[1].Value.ToString() + "\n  " + "السائق : " + dgvCars.CurrentRow.Cells[2].Value.ToString();

            DataBack?.Invoke(this, Convert.ToInt16(dgvCars.CurrentRow.Cells[0].Value), S1);
            this.Close();
        }
    }
}