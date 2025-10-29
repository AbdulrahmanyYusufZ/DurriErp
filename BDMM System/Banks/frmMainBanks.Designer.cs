namespace BDMM_System
{
    partial class frmMainBanks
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainBanks));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnBankTransfer = new FontAwesome.Sharp.IconButton();
            this.btnReceivingBankTransfers = new FontAwesome.Sharp.IconButton();
            this.btnPrevioustransactionsForBanks = new FontAwesome.Sharp.IconButton();
            this.btnListBanksAccounts = new FontAwesome.Sharp.IconButton();
            this.btnListEmployee = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnBankTransfer
            // 
            resources.ApplyResources(this.btnBankTransfer, "btnBankTransfer");
            this.btnBankTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnBankTransfer.FlatAppearance.BorderSize = 0;
            this.btnBankTransfer.ForeColor = System.Drawing.Color.White;
            this.btnBankTransfer.IconChar = FontAwesome.Sharp.IconChar.HandHoldingUsd;
            this.btnBankTransfer.IconColor = System.Drawing.Color.White;
            this.btnBankTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBankTransfer.Name = "btnBankTransfer";
            this.btnBankTransfer.Tag = "134217728";
            this.btnBankTransfer.UseVisualStyleBackColor = false;
            this.btnBankTransfer.Click += new System.EventHandler(this.btnBankTransfer_Click);
            // 
            // btnReceivingBankTransfers
            // 
            resources.ApplyResources(this.btnReceivingBankTransfers, "btnReceivingBankTransfers");
            this.btnReceivingBankTransfers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReceivingBankTransfers.FlatAppearance.BorderSize = 0;
            this.btnReceivingBankTransfers.ForeColor = System.Drawing.Color.White;
            this.btnReceivingBankTransfers.IconChar = FontAwesome.Sharp.IconChar.Donate;
            this.btnReceivingBankTransfers.IconColor = System.Drawing.Color.White;
            this.btnReceivingBankTransfers.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReceivingBankTransfers.Name = "btnReceivingBankTransfers";
            this.btnReceivingBankTransfers.Tag = "67108864";
            this.btnReceivingBankTransfers.UseVisualStyleBackColor = false;
            this.btnReceivingBankTransfers.Click += new System.EventHandler(this.btnReceivingBankTransfers_Click);
            // 
            // btnPrevioustransactionsForBanks
            // 
            resources.ApplyResources(this.btnPrevioustransactionsForBanks, "btnPrevioustransactionsForBanks");
            this.btnPrevioustransactionsForBanks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPrevioustransactionsForBanks.FlatAppearance.BorderSize = 0;
            this.btnPrevioustransactionsForBanks.ForeColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsForBanks.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.btnPrevioustransactionsForBanks.IconColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsForBanks.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevioustransactionsForBanks.IconSize = 38;
            this.btnPrevioustransactionsForBanks.Name = "btnPrevioustransactionsForBanks";
            this.btnPrevioustransactionsForBanks.UseVisualStyleBackColor = false;
            this.btnPrevioustransactionsForBanks.Click += new System.EventHandler(this.btnPrevioustransactionsForBanks_Click);
            // 
            // btnListBanksAccounts
            // 
            resources.ApplyResources(this.btnListBanksAccounts, "btnListBanksAccounts");
            this.btnListBanksAccounts.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListBanksAccounts.FlatAppearance.BorderSize = 0;
            this.btnListBanksAccounts.ForeColor = System.Drawing.Color.White;
            this.btnListBanksAccounts.IconChar = FontAwesome.Sharp.IconChar.AlignCenter;
            this.btnListBanksAccounts.IconColor = System.Drawing.Color.White;
            this.btnListBanksAccounts.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListBanksAccounts.IconSize = 38;
            this.btnListBanksAccounts.Name = "btnListBanksAccounts";
            this.btnListBanksAccounts.UseVisualStyleBackColor = false;
            this.btnListBanksAccounts.Click += new System.EventHandler(this.btnListBanksAccounts_Click);
            // 
            // btnListEmployee
            // 
            resources.ApplyResources(this.btnListEmployee, "btnListEmployee");
            this.btnListEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListEmployee.FlatAppearance.BorderSize = 0;
            this.btnListEmployee.ForeColor = System.Drawing.Color.White;
            this.btnListEmployee.IconChar = FontAwesome.Sharp.IconChar.University;
            this.btnListEmployee.IconColor = System.Drawing.Color.White;
            this.btnListEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListEmployee.Name = "btnListEmployee";
            this.btnListEmployee.UseVisualStyleBackColor = false;
            this.btnListEmployee.Click += new System.EventHandler(this.btnListEmployee_Click);
            // 
            // frmMainBanks
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnBankTransfer);
            this.Controls.Add(this.btnReceivingBankTransfers);
            this.Controls.Add(this.btnPrevioustransactionsForBanks);
            this.Controls.Add(this.btnListBanksAccounts);
            this.Controls.Add(this.btnListEmployee);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainBanks";
            this.Load += new System.EventHandler(this.frmMainBanks_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListBanksAccounts;
        private FontAwesome.Sharp.IconButton btnListEmployee;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnPrevioustransactionsForBanks;
        private FontAwesome.Sharp.IconButton btnReceivingBankTransfers;
        private FontAwesome.Sharp.IconButton btnBankTransfer;
    }
}