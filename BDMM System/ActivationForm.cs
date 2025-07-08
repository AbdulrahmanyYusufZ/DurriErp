using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows.Forms;
using BDMM_Buisness;
using DeviceId;
using DocumentFormat.OpenXml.Wordprocessing;

namespace BDMM_System
{
    partial class ActivationForm : Form
    {
        public ActivationForm()
        {
            InitializeComponent(); 
        }

        private void btnActivation_Click(object sender, EventArgs e)
        {

        
            string mac = clsTrialManager.GetMacAddress();
            string userInputCode = txtActivationCode.Text.Trim();

            bool isValid = ActivationValidator.ValidateActivationCode(mac, userInputCode);

            if (isValid)
            {
                if (clsTrialManager.AddNewActivation(mac, userInputCode))
                {
                    MessageBox.Show("  🎉 شكرًا لاشتراكك في النسخة المدفوعة!\r\n\r\nتم تفعيل البرنامج بنجاح.\r\n\r\nنقدر ثقتك بنا، ونتمنى أن نقدم لك دائمًا أفضل أداء وتجربة استخدام.\r\n\r\n📞 في حال وجود أي استفسار أو دعم فني، لا تتردد في التواصل معنا.", "تم التفعيل",MessageBoxButtons.OK,MessageBoxIcon.Information);

                    MessageBox.Show("🎉 تم تفعيل النسخة الكاملة بنجاح\r\n\r\nالرجاء إغلاق البرنامج الآن ثم فتحه من جديد لتطبيق التفعيل. "," ",MessageBoxButtons.OK,MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("❌ كود التفعيل غير صالح لهذا الجهاز.");
            }
        }

        private void ActivationForm_Load(object sender, EventArgs e)
        {
            txtMacAddress.Text = clsTrialManager.GetMacAddress();
        }

        private void btnCopy_Click(object sender, EventArgs e)
        {
            
         if (!string.IsNullOrEmpty(txtMacAddress.Text))
            {
                Clipboard.SetText(txtMacAddress.Text);
                MessageBox.Show("✅ تم نسخ النص إلى الحافظة.");
            }
            else
            {
                MessageBox.Show("⚠️ لا يوجد نص لنسخه.");
            }
        }
    }
}
