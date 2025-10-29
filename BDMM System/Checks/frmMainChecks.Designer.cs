namespace BDMM_System
{
    partial class frmMainChecks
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainChecks));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnReceiveAcheck = new FontAwesome.Sharp.IconButton();
            this.btnAddNewCheckToClient = new FontAwesome.Sharp.IconButton();
            this.btnListCancledCheck = new FontAwesome.Sharp.IconButton();
            this.btnListCompletedCheck = new FontAwesome.Sharp.IconButton();
            this.btnListCheckActive = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnReceiveAcheck
            // 
            resources.ApplyResources(this.btnReceiveAcheck, "btnReceiveAcheck");
            this.btnReceiveAcheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReceiveAcheck.FlatAppearance.BorderSize = 0;
            this.btnReceiveAcheck.ForeColor = System.Drawing.Color.White;
            this.btnReceiveAcheck.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            this.btnReceiveAcheck.IconColor = System.Drawing.Color.White;
            this.btnReceiveAcheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReceiveAcheck.Name = "btnReceiveAcheck";
            this.btnReceiveAcheck.UseVisualStyleBackColor = false;
            this.btnReceiveAcheck.Click += new System.EventHandler(this.btnReceiveAcheck_Click);
            // 
            // btnAddNewCheckToClient
            // 
            resources.ApplyResources(this.btnAddNewCheckToClient, "btnAddNewCheckToClient");
            this.btnAddNewCheckToClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnAddNewCheckToClient.FlatAppearance.BorderSize = 0;
            this.btnAddNewCheckToClient.ForeColor = System.Drawing.Color.White;
            this.btnAddNewCheckToClient.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            this.btnAddNewCheckToClient.IconColor = System.Drawing.Color.White;
            this.btnAddNewCheckToClient.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddNewCheckToClient.IconSize = 42;
            this.btnAddNewCheckToClient.Name = "btnAddNewCheckToClient";
            this.btnAddNewCheckToClient.UseVisualStyleBackColor = false;
            this.btnAddNewCheckToClient.Click += new System.EventHandler(this.btnAddNewCheckToClient_Click);
            // 
            // btnListCancledCheck
            // 
            resources.ApplyResources(this.btnListCancledCheck, "btnListCancledCheck");
            this.btnListCancledCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCancledCheck.FlatAppearance.BorderSize = 0;
            this.btnListCancledCheck.ForeColor = System.Drawing.Color.White;
            this.btnListCancledCheck.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;
            this.btnListCancledCheck.IconColor = System.Drawing.Color.White;
            this.btnListCancledCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCancledCheck.IconSize = 42;
            this.btnListCancledCheck.Name = "btnListCancledCheck";
            this.btnListCancledCheck.UseVisualStyleBackColor = false;
            this.btnListCancledCheck.Click += new System.EventHandler(this.btnListCancledCheck_Click);
            // 
            // btnListCompletedCheck
            // 
            resources.ApplyResources(this.btnListCompletedCheck, "btnListCompletedCheck");
            this.btnListCompletedCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCompletedCheck.FlatAppearance.BorderSize = 0;
            this.btnListCompletedCheck.ForeColor = System.Drawing.Color.White;
            this.btnListCompletedCheck.IconChar = FontAwesome.Sharp.IconChar.FileCircleCheck;
            this.btnListCompletedCheck.IconColor = System.Drawing.Color.White;
            this.btnListCompletedCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCompletedCheck.Name = "btnListCompletedCheck";
            this.btnListCompletedCheck.UseVisualStyleBackColor = false;
            this.btnListCompletedCheck.Click += new System.EventHandler(this.btnListCompletedCheck_Click);
            // 
            // btnListCheckActive
            // 
            resources.ApplyResources(this.btnListCheckActive, "btnListCheckActive");
            this.btnListCheckActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCheckActive.FlatAppearance.BorderSize = 0;
            this.btnListCheckActive.ForeColor = System.Drawing.Color.White;
            this.btnListCheckActive.IconChar = FontAwesome.Sharp.IconChar.FileShield;
            this.btnListCheckActive.IconColor = System.Drawing.Color.White;
            this.btnListCheckActive.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCheckActive.IconSize = 40;
            this.btnListCheckActive.Name = "btnListCheckActive";
            this.btnListCheckActive.UseVisualStyleBackColor = false;
            this.btnListCheckActive.Click += new System.EventHandler(this.btnListCheckActive_Click);
            // 
            // frmMainChecks
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnReceiveAcheck);
            this.Controls.Add(this.btnAddNewCheckToClient);
            this.Controls.Add(this.btnListCancledCheck);
            this.Controls.Add(this.btnListCompletedCheck);
            this.Controls.Add(this.btnListCheckActive);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainChecks";
            this.Load += new System.EventHandler(this.frmMainChecks_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListCheckActive;
        private FontAwesome.Sharp.IconButton btnListCompletedCheck;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnListCancledCheck;
        private FontAwesome.Sharp.IconButton btnAddNewCheckToClient;
        private FontAwesome.Sharp.IconButton btnReceiveAcheck;
    }
}