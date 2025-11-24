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
using DeviceId;
using System.IO;
using System.Security.Cryptography;
using DocumentFormat.OpenXml.Spreadsheet;
using System.Data.SqlClient;



namespace BDMM_System
{
    public partial class frmLogin : BaseForm
    {
        public frmLogin()
        {
            InitializeComponent();
             this.KeyPreview = true;
        } 
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void OpenMainForm()
        {
            FormMainMenu mainMenu = new FormMainMenu();
            this.Hide();
            mainMenu.ShowDialog();
            this.Close();
        }


        private bool _Valadition()
        {
            if (txtUserName.Text.Trim() == "" || txtPassword.Text.Trim() == "")
            {
                MessageBox.Show("يرجى ملء البيانات", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
            return true;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!_Valadition())
                return;

            clsGlobal.CurrentUser = clsUser.Find(txtUserName.Text.Trim());

            if (clsGlobal.CurrentUser == null)
            {
                MessageBox.Show("يرجى التاكد من البيانات ,هناك خطا ما", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool isValid = false;
            string ActivationCode = clsTrialManager.GetActivationCode();
            if (ActivationCode != null)
            {
                isValid = ActivationValidator.ValidateActivationCode(clsTrialManager.GetMacAddress(), ActivationCode);
            }
            if (!isValid)
            {
                if (!CheckActivation())
                    return;
            }
           

            if (clsGlobal.CurrentUser.Password == txtPassword.Text.Trim())
            {
                if (!clsGlobal.CurrentUser.IsActive)
                {
                    MessageBox.Show("الحساب مقفل, يرجى الاتصال بالمسؤول ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (clsGlobal.CurrentUser.Permission == 0)
                {
                    MessageBox.Show("لا يوجد صلاحيات دخول لهذا الحساب, يرجى الاتصال بالمسؤول ", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                OpenMainForm();
            }
            else
            {
                MessageBox.Show("يرجى التاكد من البيانات ,هناك خطا ما", "", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void OpenLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Title = "اختر النسخة الاحتياطية",
                Filter = "Backup Files (*.bak)|*.bak",
                DefaultExt = "bak"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string RestorePath = saveFileDialog.FileName;

                if (MessageBox.Show("هل أنت متأكد من أنك تريد تنزيل هذه النسخة؟ **ملاحظة:** هذا الاجراء يعمل فقط في حالة عدم وجود قاعدة البيانات.", "",
                     MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    if (MessageBox.Show(" هل انت متأكد من ان اسم قاعدة البيانات باسم. [BDMM] ?", "",
                         MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        if (MessageBox.Show(" هل انت متأكد من ان اسم قاعدة البيانات باسم. [BDMM] ?", "",
                       MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                        {
                            string Error = "";
                            if (clsUser.RestoreDatabase("BDMM", RestorePath, ref Error))
                                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            else
                                MessageBox.Show($"{Error}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }  
            }
        }

        private bool CheckActivation()
        {
           string Message = "";
            if (!clsTrialManager.IsTodayValid(ref Message))
            {
                MessageBox.Show($"  {Message} ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ActivationForm frm = new ActivationForm();
                frm.ShowDialog();
                return false;
            }
             if(Message.Trim() != "")
            MessageBox.Show($"  {Message} ", "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Information);


            return true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            bool isValid = false;
            string ActivationCode = clsTrialManager.GetActivationCode();

            if (ActivationCode == null)
            {
                ActivationForm frm = new ActivationForm(); frm.ShowDialog();
            }

        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btnLogin.PerformClick();
            }
        }
    }


    public static class DynamicConnection
    {
        private static string[] possibleServers = new string[]
        {
        @".",
        @".\SQLEXPRESS",
        @"(localdb)\MSSQLLocalDB"
        };

        private static string GetWorkingServerName()
        {
            foreach (string server in possibleServers)
            {
                try
                {
                    using (var conn = new SqlConnection($"Server={server};Database=master;Integrated Security=True;Connection Timeout=1"))
                    {
                        conn.Open();
                        return server; // ✅ السيرفر يشتغل
                    }
                }
                catch { }
            }
            return null; // ❌ لا يوجد أي سيرفر شغال
        }

        public static string GetConnectionString(string databaseName)
        {
            string server = GetWorkingServerName();

            if (server == null)
                throw new Exception("⚠️ لا يوجد SQL Server مثبت أو يعمل على الجهاز.");

            return $"Server={server};Database={databaseName};Integrated Security=True;";
        }

        public static string GetMasterConnectionString()
        {
            string server = GetWorkingServerName();

            if (server == null)
                throw new Exception("⚠️ لا يوجد SQL Server مثبت أو يعمل على الجهاز.");

            return $"Server={server};Database=master;User Id=sa;Password=sa123456;";
        }
    }


}