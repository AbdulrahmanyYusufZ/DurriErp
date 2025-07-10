using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BDMMSystem;

namespace BDMM_System
{
    public partial class frmShowErrorAccessDenied : Form
    {
        public frmShowErrorAccessDenied()
        {
            InitializeComponent();
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

      

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
