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

namespace BDMM_System
{
    public partial class frmBackup : BaseForm
    {
        public frmBackup()
        {
            InitializeComponent();
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            try
            {
                // اختيار مسار النسخة الاحتياطية
                SaveFileDialog saveFileDialog = new SaveFileDialog
                {
                    Title = "اختر مكان تخزين النسخة الاحتياطية",
                    Filter = "Backup Files (*.bak)|*.bak",
                    DefaultExt = "bak"
                };

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string backupPath = saveFileDialog.FileName;

                    if (clsUser.BackupDatabase(backupPath))
                    { 
                        MessageBox.Show("تم إنشاء النسخة الاحتياطية بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show($"حدث خطأ أثناء إنشاء النسخة الاحتياطية  ", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
     
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"حدث خطأ أثناء إنشاء النسخة الاحتياطية: {ex.Message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmBackup_Load(object sender, EventArgs e)
        {

        }
    }
}
