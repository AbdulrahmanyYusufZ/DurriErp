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
    public partial class frmReportAsLength : BaseForm
    {
        public frmReportAsLength(string Path)
        {
            InitializeComponent();
            _Path = Path;

        }
        string _Path = ""; 
        
        public string ReportName { get; set; }

        private void frmReportAsLength_Load(object sender, EventArgs e)
        {
            reportViewer1.LocalReport.ReportPath = _Path;
 
            this.reportViewer1.RefreshReport();
        }

       
    }
}
