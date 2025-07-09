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
    public partial class frmSmallerListofBanks : Form
    {
        public frmSmallerListofBanks()
        {
            InitializeComponent();
        }
        DataTable _dtBanks;

        public delegate void DataBackEventHandler(object sender, string BankName, byte BankID);

        // Declare an event using the delegate
        public event DataBackEventHandler DataBack;

        private void frmSmallerListofBanks_Load(object sender, EventArgs e)
        {
            _dtBanks = clsBankAccount.GetAllNameBanksWithID();
            dgvBanks.DataSource = _dtBanks;


            dgvBanks.Columns[0].HeaderText = "ID";
            dgvBanks.Columns[0].Width = 90;

            dgvBanks.Columns[1].HeaderText = "الاسم";
            dgvBanks.Columns[1].Width = 270;
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvBanks.CurrentRow.Cells[1].Value, Convert.ToByte(dgvBanks.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }

        private void dgvPersons_DoubleClick(object sender, EventArgs e)
        {
            if (dgvBanks.Rows.Count > 0)
            {
                DataBack?.Invoke(this, (string)dgvBanks.CurrentRow.Cells[1].Value, Convert.ToByte(dgvBanks.CurrentRow.Cells[0].Value));
                this.Close();
            }
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            _dtBanks.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", "Name", txtFilterValue.Text.Trim());
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxCharactersOnly(e);
        }

        private void dgvBanks_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {

                e.Handled = true;

                if (dgvBanks.Rows.Count > 0)
                {
                    DataBack?.Invoke(this, (string)dgvBanks.CurrentRow.Cells[1].Value, Convert.ToByte(dgvBanks.CurrentRow.Cells[0].Value));
                    this.Close();
                }
            }
        }
    }
}
