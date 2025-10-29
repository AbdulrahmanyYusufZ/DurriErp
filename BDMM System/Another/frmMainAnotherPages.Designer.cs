namespace BDMM_System
{
    partial class frmMainAnotherPages
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainAnotherPages));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnPerished = new FontAwesome.Sharp.IconButton();
            this.btnListFinancialCustody = new FontAwesome.Sharp.IconButton();
            this.btnListExpenses = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnPerished
            // 
            resources.ApplyResources(this.btnPerished, "btnPerished");
            this.btnPerished.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPerished.FlatAppearance.BorderSize = 0;
            this.btnPerished.ForeColor = System.Drawing.Color.White;
            this.btnPerished.IconChar = FontAwesome.Sharp.IconChar.DropletSlash;
            this.btnPerished.IconColor = System.Drawing.Color.White;
            this.btnPerished.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPerished.IconSize = 46;
            this.btnPerished.Name = "btnPerished";
            this.btnPerished.UseVisualStyleBackColor = false;
            this.btnPerished.Click += new System.EventHandler(this.btnPerished_Click);
            // 
            // btnListFinancialCustody
            // 
            resources.ApplyResources(this.btnListFinancialCustody, "btnListFinancialCustody");
            this.btnListFinancialCustody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListFinancialCustody.FlatAppearance.BorderSize = 0;
            this.btnListFinancialCustody.ForeColor = System.Drawing.Color.White;
            this.btnListFinancialCustody.IconChar = FontAwesome.Sharp.IconChar.HandHoldingUsd;
            this.btnListFinancialCustody.IconColor = System.Drawing.Color.White;
            this.btnListFinancialCustody.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListFinancialCustody.IconSize = 42;
            this.btnListFinancialCustody.Name = "btnListFinancialCustody";
            this.btnListFinancialCustody.UseVisualStyleBackColor = false;
            this.btnListFinancialCustody.Click += new System.EventHandler(this.btnListFinancialCustody_Click);
            // 
            // btnListExpenses
            // 
            resources.ApplyResources(this.btnListExpenses, "btnListExpenses");
            this.btnListExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListExpenses.FlatAppearance.BorderSize = 0;
            this.btnListExpenses.ForeColor = System.Drawing.Color.White;
            this.btnListExpenses.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.btnListExpenses.IconColor = System.Drawing.Color.White;
            this.btnListExpenses.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListExpenses.IconSize = 42;
            this.btnListExpenses.Name = "btnListExpenses";
            this.btnListExpenses.UseVisualStyleBackColor = false;
            this.btnListExpenses.Click += new System.EventHandler(this.btnListExpenses_Click);
            // 
            // frmMainAnotherPages
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPerished);
            this.Controls.Add(this.btnListFinancialCustody);
            this.Controls.Add(this.btnListExpenses);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainAnotherPages";
            this.Load += new System.EventHandler(this.frmMainAnotherPages_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private FontAwesome.Sharp.IconButton btnListExpenses;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnListFinancialCustody;
        private FontAwesome.Sharp.IconButton btnPerished;
    }
}