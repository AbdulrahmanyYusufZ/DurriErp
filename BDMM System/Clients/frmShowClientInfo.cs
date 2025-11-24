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
    public partial class frmShowClientInfo : BaseForm
    {
        public frmShowClientInfo(int ClientID)
        {
            InitializeComponent();
            ctrlClientInfo1.LoadClientInfo(ClientID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
