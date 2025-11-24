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
    public partial class frmShowEmployeeInfo : BaseForm
    {
        public frmShowEmployeeInfo(Int16 EmployeeID)
        {
            InitializeComponent();
            ctrlPersonInfo1.LoadEmployeeInfo(EmployeeID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
