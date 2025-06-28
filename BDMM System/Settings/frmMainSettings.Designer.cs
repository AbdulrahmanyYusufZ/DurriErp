namespace BDMM_System
{
    partial class frmMainSettings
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
            this.btnListUsers = new FontAwesome.Sharp.IconButton();
            this.btnAddNewUser = new FontAwesome.Sharp.IconButton();
            this.btnListExpenses = new FontAwesome.Sharp.IconButton();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnBackup = new FontAwesome.Sharp.IconButton();
            this.btnImportFromExcel = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // btnListUsers
            // 
            this.btnListUsers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListUsers.FlatAppearance.BorderSize = 0;
            this.btnListUsers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListUsers.Font = new System.Drawing.Font("Microsoft Uighur", 19F, System.Drawing.FontStyle.Bold);
            this.btnListUsers.ForeColor = System.Drawing.Color.White;
            this.btnListUsers.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.btnListUsers.IconColor = System.Drawing.Color.White;
            this.btnListUsers.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListUsers.IconSize = 42;
            this.btnListUsers.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListUsers.Location = new System.Drawing.Point(464, 1);
            this.btnListUsers.Name = "btnListUsers";
            this.btnListUsers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListUsers.Size = new System.Drawing.Size(144, 49);
            this.btnListUsers.TabIndex = 23;
            this.btnListUsers.Text = "المستخدمين";
            this.btnListUsers.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListUsers.UseVisualStyleBackColor = false;
            this.btnListUsers.Click += new System.EventHandler(this.btnListUsers_Click);
            // 
            // btnAddNewUser
            // 
            this.btnAddNewUser.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddNewUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnAddNewUser.FlatAppearance.BorderSize = 0;
            this.btnAddNewUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddNewUser.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnAddNewUser.ForeColor = System.Drawing.Color.White;
            this.btnAddNewUser.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.btnAddNewUser.IconColor = System.Drawing.Color.White;
            this.btnAddNewUser.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddNewUser.IconSize = 40;
            this.btnAddNewUser.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddNewUser.Location = new System.Drawing.Point(699, 1);
            this.btnAddNewUser.Name = "btnAddNewUser";
            this.btnAddNewUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddNewUser.Size = new System.Drawing.Size(144, 49);
            this.btnAddNewUser.TabIndex = 22;
            this.btnAddNewUser.Text = "اضافة مستخدم";
            this.btnAddNewUser.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddNewUser.UseVisualStyleBackColor = false;
            this.btnAddNewUser.Click += new System.EventHandler(this.btnAddNewUser_Click);
            // 
            // btnListExpenses
            // 
            this.btnListExpenses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListExpenses.FlatAppearance.BorderSize = 0;
            this.btnListExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListExpenses.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.btnListExpenses.ForeColor = System.Drawing.Color.White;
            this.btnListExpenses.IconChar = FontAwesome.Sharp.IconChar.Gear;
            this.btnListExpenses.IconColor = System.Drawing.Color.White;
            this.btnListExpenses.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListExpenses.IconSize = 38;
            this.btnListExpenses.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListExpenses.Location = new System.Drawing.Point(934, 1);
            this.btnListExpenses.Name = "btnListExpenses";
            this.btnListExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListExpenses.Size = new System.Drawing.Size(150, 49);
            this.btnListExpenses.TabIndex = 21;
            this.btnListExpenses.Text = "الاعدادات الرئيسية";
            this.btnListExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListExpenses.UseVisualStyleBackColor = false;
            this.btnListExpenses.Click += new System.EventHandler(this.btnListExpenses_Click);
            // 
            // panelDesktop
            // 
            this.panelDesktop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelDesktop.Location = new System.Drawing.Point(1, 80);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1181, 547);
            this.panelDesktop.TabIndex = 20;
            // 
            // btnBackup
            // 
            this.btnBackup.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnBackup.FlatAppearance.BorderSize = 0;
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.IconChar = FontAwesome.Sharp.IconChar.CloudUploadAlt;
            this.btnBackup.IconColor = System.Drawing.Color.White;
            this.btnBackup.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBackup.IconSize = 42;
            this.btnBackup.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnBackup.Location = new System.Drawing.Point(224, 1);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnBackup.Size = new System.Drawing.Size(149, 49);
            this.btnBackup.TabIndex = 24;
            this.btnBackup.Text = "النسخ الاحتياطي";
            this.btnBackup.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnImportFromExcel
            // 
            this.btnImportFromExcel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnImportFromExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnImportFromExcel.FlatAppearance.BorderSize = 0;
            this.btnImportFromExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportFromExcel.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.btnImportFromExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportFromExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            this.btnImportFromExcel.IconColor = System.Drawing.Color.White;
            this.btnImportFromExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnImportFromExcel.IconSize = 42;
            this.btnImportFromExcel.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnImportFromExcel.Location = new System.Drawing.Point(24, 1);
            this.btnImportFromExcel.Name = "btnImportFromExcel";
            this.btnImportFromExcel.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnImportFromExcel.Size = new System.Drawing.Size(149, 49);
            this.btnImportFromExcel.TabIndex = 25;
            this.btnImportFromExcel.Text = "استيراد من Excel";
            this.btnImportFromExcel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnImportFromExcel.UseVisualStyleBackColor = false;
            this.btnImportFromExcel.Click += new System.EventHandler(this.btnImportFromExcel_Click);
            // 
            // frmMainSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1182, 635);
            this.Controls.Add(this.btnImportFromExcel);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.btnListUsers);
            this.Controls.Add(this.btnAddNewUser);
            this.Controls.Add(this.btnListExpenses);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainSettings";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmMainSettings_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListUsers;
        private FontAwesome.Sharp.IconButton btnAddNewUser;
        private FontAwesome.Sharp.IconButton btnListExpenses;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnBackup;
        private FontAwesome.Sharp.IconButton btnImportFromExcel;
    }
}