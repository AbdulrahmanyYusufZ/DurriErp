using BDMM_Buisness;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace BDMM_System
{
    public partial class frmGetNamePerson : BaseForm
    {
        public frmGetNamePerson(enMode Who,enMode DefualtSelect = enMode.Client)
        {
            InitializeComponent();
            Mode = Who;
            _DefualtSelect = (byte)DefualtSelect;
        }
        DataTable _dtPerson;
        public enum enMode { Employees = 1 , Client = 2 , Supplier =3, All =4};
       public enMode Mode = enMode.Client;
        byte _DefualtSelect = 0;
        // Declare a delegate
        public delegate void DataBackEventHandler(object sender, string PersonType,string Name,int PersonID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtPerson.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
        }

        private void frmGetNamePerson_Load(object sender, EventArgs e)
        {
            cbSection.Visible = Mode == enMode.All;


            switch (Mode)
            {
                case enMode.Employees:

                    cbSection.SelectedIndex = 0;
                    break;
                case enMode.Client:
                    cbSection.SelectedIndex = 1;
                    break;
                case enMode.Supplier:
                    cbSection.SelectedIndex = 2;
                    break;
                case enMode.All:
                    cbSection.SelectedIndex = _DefualtSelect -1;
                    break;
                default:
                    cbSection.SelectedIndex = 0;
                    break;
            }
        }
        private async Task _RefreshEmployeesName()
        {

            _dtPerson   = clsEmployee.GetAllEmployeeNameAndIDOnly();
            dgvPersons.DataSource = _dtPerson;


            dgvPersons.Columns[0].HeaderText = "ID";
            dgvPersons.Columns[0].Width = 70;

            dgvPersons.Columns[1].HeaderText = "الاسم";
            dgvPersons.Columns[1].Width = 200;


            cbSection.SelectedIndex = 0;
        }
        private void _RefreshClientName()
        {
            _dtPerson = clsClient.GetAllClientBNameAndIDOnly();
            dgvPersons.DataSource = _dtPerson;


            dgvPersons.Columns[0].HeaderText = "ID";
            dgvPersons.Columns[0].Width = 70;

            dgvPersons.Columns[1].HeaderText = "الاسم";
            dgvPersons.Columns[1].Width = 200;

        }
        private void _RefreashSupplierName()
        {
            _dtPerson = clsSupplier.GetAllSupplierBNameAndIDOnly();
            dgvPersons.DataSource = _dtPerson;


            dgvPersons.Columns[0].HeaderText = "ID";
            dgvPersons.Columns[0].Width = 70;

            dgvPersons.Columns[1].HeaderText = "الاسم";
            dgvPersons.Columns[1].Width = 200;
        }
        private void cbSection_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbSection.SelectedIndex == 0)
            {
                _RefreshEmployeesName();
                return;
            }
            else if (cbSection.SelectedIndex == 1)
            {
                       _RefreshClientName();
            }
            else
            {
                  _RefreashSupplierName();
            }
        }

        private void dgvPersons_DoubleClick(object sender, EventArgs e)
        {
            if (dgvPersons.Rows.Count > 0)
            {
                DataBack?.Invoke(this, cbSection.Text, (string)dgvPersons.CurrentRow.Cells[1].Value, Convert.ToInt32( dgvPersons.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }

        private void dgvPersons_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;
                if (dgvPersons.Rows.Count > 0)
                {
                    DataBack?.Invoke(this, cbSection.Text, (string)dgvPersons.CurrentRow.Cells[1].Value, Convert.ToInt32(dgvPersons.CurrentRow.Cells[0].Value));
                    this.Close();
                }
            }
        }
    }
}