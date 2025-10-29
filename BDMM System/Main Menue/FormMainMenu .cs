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
using FontAwesome.Sharp;
using System.Runtime.InteropServices;
using System.Xml;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using FastReport;

namespace BDMM_System
{
    public partial class FormMainMenu : BaseForm
    {
        //Fields
        private IconButton currentBtn;
        private Panel leftBorderBtn;
        private Form currentChildForm;

        //Constructor
        public FormMainMenu()
        {
            InitializeComponent();

            leftBorderBtn = new Panel();
            leftBorderBtn.Size = new Size(7, 60);
            panelMenu.Controls.Add(leftBorderBtn);
            //Form
            this.Text = string.Empty;
            this.ControlBox = false;
            this.DoubleBuffered = true;
            this.MaximizedBounds = Screen.FromHandle(this.Handle).WorkingArea;
        }

       
       // Design

        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            ReleaseCapture();
            SendMessage(this.Handle, 0x112, 0xf012, 0);
        }
        
        private struct RGBColors
        {
            // Gold
            public static Color color1 = Color.FromArgb(198, 167, 43);

            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
        }
        //Methods
        private async Task ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(54, 64, 82);
                currentBtn.ForeColor = color;
                currentBtn.TextAlign = ContentAlignment.MiddleCenter;
                currentBtn.IconColor = color;
                currentBtn.TextImageRelation = TextImageRelation.TextBeforeImage;
                currentBtn.ImageAlign = ContentAlignment.MiddleRight;
                //Left border button
                leftBorderBtn.BackColor = color;
                leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                leftBorderBtn.Visible = true;
                leftBorderBtn.BringToFront();
                //Current Child Form Icon
                iconCurrentChildForm.IconChar = currentBtn.IconChar;
                iconCurrentChildForm.IconColor = color;
            }
        }
       
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(19, 30, 51);
                currentBtn.ForeColor = Color.Gainsboro;
                currentBtn.TextAlign = ContentAlignment.MiddleLeft;
                currentBtn.IconColor = Color.Gainsboro;
                currentBtn.TextImageRelation = TextImageRelation.ImageBeforeText;
                currentBtn.ImageAlign = ContentAlignment.MiddleLeft;
            }
        }
        private async Task OpenChildForm(Form childForm,string NameForm)
        {
            //open only form
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;
            //End
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            lblTitleChildForm.Text = NameForm;
            clsFormat.FormStyler.ApplyStandardStyle(this);

        }
      
        private void Reset()
        {
            DisableButton();
            leftBorderBtn.Visible = false;
            iconCurrentChildForm.IconChar = IconChar.Home;
            iconCurrentChildForm.IconColor = RGBColors.color1; 
            lblTitleChildForm.Text = "Home";
        }
  
        //Events
        //Reset

        //Menu Button_Clicks
        private void btnHome_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainFacade(), "الواجهة الرئيسية");
            iconCurrentChildForm.IconChar = IconChar.House;
        }
       
        //Drag Form
        [DllImport("user32.DLL", EntryPoint = "ReleaseCapture")]
        private extern static void ReleaseCapture();
        [DllImport("user32.DLL", EntryPoint = "SendMessage")]
        private extern static void SendMessage(System.IntPtr hWnd, int wMsg, int wParam, int lParam);

        //Close-Maximize-Minimize
        private async void btnExit_Click(object sender, EventArgs e)
        {
            //string Path = clsUser.GetDefaultPathForBackup();

            //if (clsValidatoin.IsValidPath(Path))
            //{
 
            //    progressBar1.Visible = true;
            //    progressBar1.Value = 0;

 
            //    Task task1 = BackupDatabaseAsync();

            //    if (clsUser.BackupDatabase(Path))
            //    {
            //        MessageBox.Show("تم تحديث النسخة الاحتياطية بنجاح.", "نجاح", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //    }
            //    else
            //    {
            //        MessageBox.Show($"حدث خطأ أثناء إنشاء النسخة الاحتياطية", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    }
            //}
            //else
            //{
            //    MessageBox.Show($"The path '{Path}' is invalid.", "error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

            Application.Exit();
        }

        private async Task<bool> BackupDatabaseAsync()
        {
            try
            { 
                int totalSteps = 10;

                for (int i = 0; i < totalSteps; i++)
                {
        
                    await Task.Delay(30);  
                     
                    progressBar1.Invoke(new Action(() =>
                    {
                        progressBar1.Value = (int)((i + 1) / (double)totalSteps * 100);
                    }));
                }

                return true;
            }
            catch
            {
                return false;
            }
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Normal)
                WindowState = FormWindowState.Maximized;
            else
                WindowState = FormWindowState.Normal;
        }
        private void btnMinimize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        //Remove transparent border in maximized state
        private void FormMainMenu_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Maximized)
                FormBorderStyle = FormBorderStyle.None;
            else
                FormBorderStyle = FormBorderStyle.Sizable;
        }

        /// /////////////////////////////////


        private void ScaleControls(Control parent, float scaleX, float scaleY)
        {
            foreach (Control ctrl in parent.Controls)
            {
                ctrl.Left = (int)(ctrl.Left * scaleX);
                ctrl.Top = (int)(ctrl.Top * scaleY);
                ctrl.Width = (int)(ctrl.Width * scaleX);
                ctrl.Height = (int)(ctrl.Height * scaleY);

                ctrl.Font = new Font(ctrl.Font.FontFamily,
                                     ctrl.Font.Size * ((scaleX + scaleY) / 2),
                                     ctrl.Font.Style);

                if (ctrl.HasChildren)
                    ScaleControls(ctrl, scaleX, scaleY);
            }
        }


        private async Task SetLanguageFormat()
        {

            if (clsGlobal.CurrentLanguage == clsGlobal.enDefaultLanguage.English)
            {
                panelMenu.Dock = DockStyle.Left;
                lblTitleChildForm.Text   = "Home";
                btnClient.Text           = "Clients";
                btnSuppiler.Text         = "Suppilers";
                btnUsers.Text            = "Employees";
                btnSections.Text         = "Sections";
                btnWareHouse.Text        = "Warehouses";
                btnSales.Text            = "Sales";
                btnOrder.Text            = "Orders";
                btnTreasurysList.Text    = "Treasurys";
                btnBanks.Text            = "Banks";
                btnChecks.Text           = "Checks";
                btnCars.Text             = "Transfer";
                btnAnother.Text          = "Expenses";
                btnSettings.Text         = "Settings";
                btnAccountSetting.Text   = "My Account";

                 

                /*btnClient.ImageAlign = ContentAlignment.MiddleRight;
                btnSuppiler.ImageAlign = ContentAlignment.MiddleRight;
                btnUsers.ImageAlign = ContentAlignment.MiddleRight;
                btnSections.ImageAlign = ContentAlignment.MiddleRight;
                btnWareHouse.ImageAlign = ContentAlignment.MiddleRight;
                btnSales.ImageAlign = ContentAlignment.MiddleRight;
                btnOrder.ImageAlign = ContentAlignment.MiddleRight;
                btnTreasurysList.ImageAlign = ContentAlignment.MiddleRight;
                btnBanks.ImageAlign = ContentAlignment.MiddleRight;
                btnChecks.ImageAlign = ContentAlignment.MiddleRight;
                btnCars.ImageAlign = ContentAlignment.MiddleRight;
                btnAnother.ImageAlign = ContentAlignment.MiddleRight;
                btnSettings.ImageAlign = ContentAlignment.MiddleRight;
                btnAccountSetting.ImageAlign = ContentAlignment.MiddleRight;
                */
            } 
        }

        private void FormMainMenu_Load(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Maximized;
            this.AutoScaleMode = AutoScaleMode.Dpi;

            panelDesktop.Dock = DockStyle.Fill;
            panelDesktop.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            // مقياس بناءً على دقة شاشة المطور
            float scaleX = (float)Screen.PrimaryScreen.Bounds.Width / 1920f;
            float scaleY = (float)Screen.PrimaryScreen.Bounds.Height / 1080f;

            ScaleControls(this, scaleX, scaleY);

            btnHome_Click(null, null);
            SetLanguageFormat();
        }
       
        private void btnClient_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
             OpenChildForm(new frmMainClient(),btnClient.Text);
        }
      

        private void btnSuppiler_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainSupplier(), btnSuppiler.Text);
        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainEmployees(), btnUsers.Text);
        }

        private void btnSections_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainSections(), btnSections.Text);
        }

        private void btnWareHouse_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainWareHouse(),  btnWareHouse.Text);
        }


        private void btnBanks_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainBanks(), btnBanks.Text);
        }

        private void btnOrder_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainOrders(), btnOrder.Text);
        }

        private void btnChecks_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainChecks(), btnChecks.Text);
        }

        private void btnTreasurysList_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainTreasurys(), btnTreasurysList.Text);        
        }

        private void btnCars_Click_1(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainCars(), btnCars.Text);
        }

        private void btnSales_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainSales(), btnSales.Text);
        }

        private void btnAnother_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainAnotherPages(), btnAnother.Text);
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmMainSettings(), btnSettings.Text);

        }

        private void btnAccountSetting_Click(object sender, EventArgs e)
        {
            frmAddEditUser frm = new frmAddEditUser(clsGlobal.CurrentUser.UserID,true);
            frm.ShowDialog();
        }
    }
}