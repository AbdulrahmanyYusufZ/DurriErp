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
    public partial class ctrlEmployeeInfoWithFilter : UserControl
    {
        public ctrlEmployeeInfoWithFilter()
        {
            InitializeComponent();
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            if (txtFilterValue.Text == "")
            {
                MessageBox.Show("البحث فارغ", "error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFilterValue.Focus();
                return;
            }
            FindNow();
        }
        // Define a custom event handler delegate with parameters
        public event Action<int> OnPersonSelected;
        // Create a protected method to raise the event with a parameter
        protected virtual void PersonSelected(int PersonID)
        {
            Action<int> handler = OnPersonSelected;
            if (handler != null)
            {
                handler(PersonID); // Raise the event with the parameter
            }
        }
        private bool _FilterEnabled = true;
        public bool FilterEnabled
        {
            get
            {
                return _FilterEnabled;
            }
            set
            {
                _FilterEnabled = value;
                gbFilters.Enabled = _FilterEnabled;
            }
        }

        public short EmployeeID
        {
            get { return ctrlPersonInfo1.EmployeeID; }
        }

        private void FindNow()
        {
            switch (cbFilterBy.SelectedIndex)
            {
                case 0:
                    ctrlPersonInfo1.LoadEmployeeInfo(short.Parse(txtFilterValue.Text));

                    break;

                case 1:
                    ctrlPersonInfo1.LoadEmployeeInfo(txtFilterValue.Text.Trim());
                    break;

                default:
                    break;
            }
            if (OnPersonSelected != null && FilterEnabled)
                // Raise the event with a parameter
                OnPersonSelected(ctrlPersonInfo1.EmployeeID);
        }
        public void LoadEmployeeInfo(short EmployeeID)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Text = EmployeeID.ToString();
            FindNow();

        }
        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.SelectedIndex == 0)
                clsValidatoin.TextBoxNumberOnly(e);
            else
                clsValidatoin.TextBoxCharactersOnly(e);
        }

        private void ctrlEmployeeInfoWithFilter_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            txtFilterValue.Focus();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterValue.Text = "";
        }
    }
}
