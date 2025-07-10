using BDMMSystem;
using FontAwesome.Sharp;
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
    public partial class frmMainTreasurys : Form
    {
        public frmMainTreasurys()
        {
            InitializeComponent();
            frmMainClientGlobal = this;
        }

        public static frmMainTreasurys frmMainClientGlobal;
        private Form currentChildForm;

        public void OpenChildForm(Form childForm)
        {
            if (currentChildForm != null)
            {
                currentChildForm.Close();
            }
            currentChildForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(childForm);
            panelDesktop.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
            clsFormat.DataGridViewHelper.ApplyStandardStyle(this);
        }

        private void frmMainTreasurys_Load(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(btnListTreasurys, RGBColors.color1);
            OpenChildForm(new frmTreasurysList());
        }

        private void btnListTreasurys_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmTreasurysList());
        }

        private void btnPrevioustransactionsCashing_Click(object sender, EventArgs e)
        {
            Task Task1 = ActivateButton(sender, RGBColors.color1);
            OpenChildForm(new frmListOfPrevioustransactionsCashing()); 
        }

        private void btnCashPayment_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            frmAddCashPayment frm = new frmAddCashPayment(frmAddCashPayment.enMode.All);
            frm.ShowDialog();
        }

        private void btnReceiveCash_Click(object sender, EventArgs e)
        {
            if (!clsGlobal.CheckAccessRight((Button)sender))
            {
                return;
            }
            frmReceiveCashing frm = new frmReceiveCashing(frmReceiveCashing.enMode.FromClient);
            frm.ShowDialog();

        }
        private IconButton currentBtn;
        private Panel leftBorderBtn;

        private struct RGBColors
        {

            public static Color color1 = Color.FromArgb(173, 4, 7);

            public static Color color2 = Color.FromArgb(249, 118, 176);
            public static Color color3 = Color.FromArgb(253, 138, 114);
            public static Color color4 = Color.FromArgb(95, 77, 221);
            public static Color color5 = Color.FromArgb(249, 88, 155);
            public static Color color6 = Color.FromArgb(24, 161, 251);
        }
        private async Task ActivateButton(object senderBtn, Color color)
        {
            if (senderBtn != null)
            {
                DisableButton();
                //Button
                currentBtn = (IconButton)senderBtn;
                currentBtn.BackColor = Color.FromArgb(128, 128, 128);
                currentBtn.IconColor = color;
                //Left border button
                if (leftBorderBtn != null)
                {
                    leftBorderBtn.BackColor = color;
                    leftBorderBtn.Location = new Point(0, currentBtn.Location.Y);
                    leftBorderBtn.Visible = true;
                    leftBorderBtn.BringToFront();
                }
            }
        }
        private void DisableButton()
        {
            if (currentBtn != null)
            {
                currentBtn.BackColor = Color.FromArgb(86, 86, 92);
                currentBtn.ForeColor = Color.White;
                currentBtn.IconColor = Color.White;
            }
        }
    }
}