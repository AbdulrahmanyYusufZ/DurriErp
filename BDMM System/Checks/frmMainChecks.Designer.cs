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
            this.panelDesktop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelDesktop.Location = new System.Drawing.Point(0, 81);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1094, 547);
            this.panelDesktop.TabIndex = 7;
            // 
            // btnReceiveAcheck
            // 
            this.btnReceiveAcheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReceiveAcheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReceiveAcheck.FlatAppearance.BorderSize = 0;
            this.btnReceiveAcheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiveAcheck.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnReceiveAcheck.ForeColor = System.Drawing.Color.White;
            this.btnReceiveAcheck.IconChar = FontAwesome.Sharp.IconChar.FileInvoice;
            this.btnReceiveAcheck.IconColor = System.Drawing.Color.White;
            this.btnReceiveAcheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReceiveAcheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReceiveAcheck.Location = new System.Drawing.Point(48, 3);
            this.btnReceiveAcheck.Name = "btnReceiveAcheck";
            this.btnReceiveAcheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnReceiveAcheck.Size = new System.Drawing.Size(151, 49);
            this.btnReceiveAcheck.TabIndex = 12;
            this.btnReceiveAcheck.Text = "استلام شيك";
            this.btnReceiveAcheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReceiveAcheck.UseVisualStyleBackColor = false;
            this.btnReceiveAcheck.Click += new System.EventHandler(this.btnReceiveAcheck_Click);
            // 
            // btnAddNewCheckToClient
            // 
            this.btnAddNewCheckToClient.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddNewCheckToClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnAddNewCheckToClient.FlatAppearance.BorderSize = 0;
            this.btnAddNewCheckToClient.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewCheckToClient.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnAddNewCheckToClient.ForeColor = System.Drawing.Color.White;
            this.btnAddNewCheckToClient.IconChar = FontAwesome.Sharp.IconChar.FileCirclePlus;
            this.btnAddNewCheckToClient.IconColor = System.Drawing.Color.White;
            this.btnAddNewCheckToClient.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddNewCheckToClient.IconSize = 42;
            this.btnAddNewCheckToClient.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddNewCheckToClient.Location = new System.Drawing.Point(912, 3);
            this.btnAddNewCheckToClient.Name = "btnAddNewCheckToClient";
            this.btnAddNewCheckToClient.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddNewCheckToClient.Size = new System.Drawing.Size(151, 49);
            this.btnAddNewCheckToClient.TabIndex = 11;
            this.btnAddNewCheckToClient.Text = "اصدار شيك";
            this.btnAddNewCheckToClient.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddNewCheckToClient.UseVisualStyleBackColor = false;
            this.btnAddNewCheckToClient.Click += new System.EventHandler(this.btnAddNewCheckToClient_Click);
            // 
            // btnListCancledCheck
            // 
            this.btnListCancledCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListCancledCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCancledCheck.FlatAppearance.BorderSize = 0;
            this.btnListCancledCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListCancledCheck.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnListCancledCheck.ForeColor = System.Drawing.Color.White;
            this.btnListCancledCheck.IconChar = FontAwesome.Sharp.IconChar.FileCircleXmark;
            this.btnListCancledCheck.IconColor = System.Drawing.Color.White;
            this.btnListCancledCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCancledCheck.IconSize = 42;
            this.btnListCancledCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListCancledCheck.Location = new System.Drawing.Point(480, 3);
            this.btnListCancledCheck.Name = "btnListCancledCheck";
            this.btnListCancledCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListCancledCheck.Size = new System.Drawing.Size(151, 49);
            this.btnListCancledCheck.TabIndex = 10;
            this.btnListCancledCheck.Text = "     الشيكات الملغاه";
            this.btnListCancledCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListCancledCheck.UseVisualStyleBackColor = false;
            this.btnListCancledCheck.Click += new System.EventHandler(this.btnListCancledCheck_Click);
            // 
            // btnListCompletedCheck
            // 
            this.btnListCompletedCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListCompletedCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCompletedCheck.FlatAppearance.BorderSize = 0;
            this.btnListCompletedCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListCompletedCheck.Font = new System.Drawing.Font("Microsoft Uighur", 15F, System.Drawing.FontStyle.Bold);
            this.btnListCompletedCheck.ForeColor = System.Drawing.Color.White;
            this.btnListCompletedCheck.IconChar = FontAwesome.Sharp.IconChar.FileCircleCheck;
            this.btnListCompletedCheck.IconColor = System.Drawing.Color.White;
            this.btnListCompletedCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCompletedCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListCompletedCheck.Location = new System.Drawing.Point(264, 3);
            this.btnListCompletedCheck.Name = "btnListCompletedCheck";
            this.btnListCompletedCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListCompletedCheck.Size = new System.Drawing.Size(151, 49);
            this.btnListCompletedCheck.TabIndex = 8;
            this.btnListCompletedCheck.Text = "     الشيكات المصروفة";
            this.btnListCompletedCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListCompletedCheck.UseVisualStyleBackColor = false;
            this.btnListCompletedCheck.Click += new System.EventHandler(this.btnListCompletedCheck_Click);
            // 
            // btnListCheckActive
            // 
            this.btnListCheckActive.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListCheckActive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCheckActive.FlatAppearance.BorderSize = 0;
            this.btnListCheckActive.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListCheckActive.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnListCheckActive.ForeColor = System.Drawing.Color.White;
            this.btnListCheckActive.IconChar = FontAwesome.Sharp.IconChar.FileShield;
            this.btnListCheckActive.IconColor = System.Drawing.Color.White;
            this.btnListCheckActive.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCheckActive.IconSize = 40;
            this.btnListCheckActive.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListCheckActive.Location = new System.Drawing.Point(696, 3);
            this.btnListCheckActive.Name = "btnListCheckActive";
            this.btnListCheckActive.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListCheckActive.Size = new System.Drawing.Size(151, 49);
            this.btnListCheckActive.TabIndex = 9;
            this.btnListCheckActive.Text = "الشيكات السارية";
            this.btnListCheckActive.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListCheckActive.UseVisualStyleBackColor = false;
            this.btnListCheckActive.Click += new System.EventHandler(this.btnListCheckActive_Click);
            // 
            // frmMainChecks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1094, 635);
            this.Controls.Add(this.btnReceiveAcheck);
            this.Controls.Add(this.btnAddNewCheckToClient);
            this.Controls.Add(this.btnListCancledCheck);
            this.Controls.Add(this.btnListCompletedCheck);
            this.Controls.Add(this.btnListCheckActive);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainChecks";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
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