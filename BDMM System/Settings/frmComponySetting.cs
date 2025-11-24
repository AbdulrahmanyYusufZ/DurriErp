using BDMM_Buisness;
using BDMM_System.Properties;
using BDMMSystem;
using BDMMSystem.Global_Classes;
using FastReport;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BDMM_Buisness.clsSale;

namespace BDMM_System
{
    public partial class frmComponySetting : BaseForm
    {
        public frmComponySetting()
        {
            InitializeComponent();
        }
        short DefaultSaleReturnDuration = 0;
        short Tax = 0;
        string CompanyName = "";
        string CompanyPhoneNumber = "";
        string Email = "";
        string MainTitle = "";
        string Fax = "";
        string CommercialRegistrationNumber = "";
        string TaxNumber = "";
        string backupPath = "";
        string LogoImagePath = "";
        string LogoTextPath = ""; 
        string language = "";

        private void _VisibleButtont()
        {
            txtCompanyName.Visible = true;
            lbHeaderNameCompany.Visible = true;

            txtPercentTax.Visible = true;
            lbTaxNumber.Visible = true;

            txtMaximumTmeToReturnTheGoods.Visible = true;
            lbMaximumTimeToReturnTheGoods.Visible = true;
            lblbMaximumTimeToReturnTheGoodsDay.Visible = true;

            txtCompanyPhoneNumber.Visible = true;
            lbCommercialRegistrationNumber.Visible = true;

            txtEmail.Visible = true;
            lbEmail.Visible = true;

            txtMainTitle.Visible = true;

            txtFax.Visible = true;
            lbNumFax.Visible = true;

            txtCommercialRegistrationNumber.Visible = true;

            txtTaxNumber.Visible = true;
            lbTaxNumber.Visible = true;
            lbMessageTax.Visible = true;

            lbTitle.Visible = true;

 
            lbPhoneNumber.Visible = true;
            lbMessageSale.Visible = true;
            lbMainAddress.Visible = true;
            lbPercent.Visible = true;
            lbPercentTax.Visible = true;

     
            btnSave.Visible = true;

            lbBackupPath.Visible = true;
            txtBackupPath.Visible = true;
            btnGetBackupPath.Visible = true;


            //llEditLogoText.Visible = true;
             llEditLogoImage.Visible = true;
          //  pbLogoText.Visible = true;
           // lbLogoText.Visible = true;
            pbLogoImage.Visible = true;
            lbLogoImage.Visible = true;
        }


        private async void frmComponySetting_Load(object sender, EventArgs e)
        {
            
            if ( clsMainSettings.FindAllSettings(
            ref DefaultSaleReturnDuration,
            ref Tax,
            ref CompanyName,
            ref CompanyPhoneNumber,
            ref Email,
            ref MainTitle,
            ref Fax,
            ref CommercialRegistrationNumber,
            ref TaxNumber,
            ref LogoImagePath,
            ref LogoTextPath,
            ref backupPath,
            ref language))
            {
                txtCompanyName.Text = CompanyName;
                txtPercentTax.Text = Tax.ToString();
                txtMaximumTmeToReturnTheGoods.Text = DefaultSaleReturnDuration.ToString();
                txtCompanyPhoneNumber.Text = CompanyPhoneNumber;
                txtEmail.Text = Email;
                txtMainTitle.Text = MainTitle;
                txtFax.Text = Fax;
                txtCommercialRegistrationNumber.Text = CommercialRegistrationNumber;
                txtTaxNumber.Text = TaxNumber;

                if (language == "en-US") 
                    cmlanguage.SelectedIndex = 0;                 
                else 
                    cmlanguage.SelectedIndex = 1;

                 

                if (clsValidatoin.IsValidPath(LogoImagePath) && clsValidatoin.CheckPathExists(LogoImagePath))
                {
                    pbLogoImage.Load(LogoImagePath);
                }
                if (clsValidatoin.IsValidPath(LogoTextPath) && clsValidatoin.CheckPathExists(LogoTextPath))
                {
                    pbLogoText.Load(LogoTextPath);
                }

                txtBackupPath.Text = backupPath;


            }
            await Task.Delay(40);
            _VisibleButtont();

        } 

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtPercentTax.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء وضع نسبة ضريبة , ان لم يكن هناك ضريبة ضع 0","خطأ");
                return;
            }
            if (txtMaximumTmeToReturnTheGoods.Text.Trim() == "")
            {
                MessageBox.Show("الرجاء وضع اقصى مدة لارجاع البضاعة للمبيعات!", "خطأ");
                return;
            }

            DefaultSaleReturnDuration = Convert.ToInt16(txtMaximumTmeToReturnTheGoods.Text.Trim());
            Tax = Convert.ToInt16(txtPercentTax.Text.Trim());
            CompanyName = txtCompanyName.Text.Trim();
            CompanyPhoneNumber = txtCompanyPhoneNumber.Text.Trim();

            Email = txtEmail.Text.Trim();
            MainTitle = txtMainTitle.Text.Trim();
            Fax = txtFax.Text.Trim();
            CommercialRegistrationNumber = txtCommercialRegistrationNumber.Text.Trim();
            TaxNumber = txtTaxNumber.Text.Trim();
            backupPath = txtBackupPath.Text.Trim();

            if (pbLogoImage.ImageLocation != null)
                LogoImagePath = pbLogoImage.ImageLocation;
            else
                LogoImagePath = "";

            if (pbLogoText.ImageLocation != null)
                LogoTextPath = pbLogoText.ImageLocation;
            else
                LogoTextPath = "";

            language = cmlanguage.SelectedIndex == 0 ? "en-US" : "ar-eg";

            if (clsMainSettings.UpdateMainSettings(DefaultSaleReturnDuration, Tax, CompanyName, CompanyPhoneNumber, Email, MainTitle, Fax, CommercialRegistrationNumber, TaxNumber, LogoImagePath, backupPath, LogoTextPath, language))
            { 
                MessageBox.Show("تمت العملية بنجاح", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


        }

        private void txtMaximumTmeToReturnTheGoods_KeyPress(object sender, KeyPressEventArgs e)
        {
            clsValidatoin.TextBoxNumberOnly(e);
        }

        private void btnGetBackupPath_Click(object sender, EventArgs e)
        {
            System.Windows.Forms.SaveFileDialog saveFileDialog = new System.Windows.Forms.SaveFileDialog
            {
                Title = "اختر مكان تخزين النسخة الاحتياطية",
                Filter = "Backup Files (*.bak)|*.bak",
                DefaultExt = "bak"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                string backupPath = saveFileDialog.FileName;
                txtBackupPath.Text = backupPath;
            }
        } 
        private void llEditLogoImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbLogoImage.Load(selectedFilePath);
 
 
            }
        } 
        private void llEditLogoText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            openFileDialog1.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";
            openFileDialog1.FilterIndex = 1;
            openFileDialog1.RestoreDirectory = true;

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                // Process the selected file
                string selectedFilePath = openFileDialog1.FileName;
                pbLogoText.Load(selectedFilePath);
                 
            }
        }

        private void llRemoveLogoText_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbLogoText.ImageLocation = null;
        }

        private void llRemoveLogoImage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pbLogoImage.ImageLocation = null;
        }
    }
}