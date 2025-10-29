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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainSettings));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnImportFromExcel = new FontAwesome.Sharp.IconButton();
            this.btnBackup = new FontAwesome.Sharp.IconButton();
            this.btnListUsers = new FontAwesome.Sharp.IconButton();
            this.btnAddNewUser = new FontAwesome.Sharp.IconButton();
            this.btnListExpenses = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnImportFromExcel
            // 
            resources.ApplyResources(this.btnImportFromExcel, "btnImportFromExcel");
            this.btnImportFromExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnImportFromExcel.FlatAppearance.BorderSize = 0;
            this.btnImportFromExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportFromExcel.IconChar = FontAwesome.Sharp.IconChar.FileExcel;
            this.btnImportFromExcel.IconColor = System.Drawing.Color.White;
            this.btnImportFromExcel.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnImportFromExcel.IconSize = 42;
            this.btnImportFromExcel.Name = "btnImportFromExcel";
            this.btnImportFromExcel.UseVisualStyleBackColor = false;
            this.btnImportFromExcel.Click += new System.EventHandler(this.btnImportFromExcel_Click);
            // 
            // btnBackup
            // 
            resources.ApplyResources(this.btnBackup, "btnBackup");
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnBackup.FlatAppearance.BorderSize = 0;
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.IconChar = FontAwesome.Sharp.IconChar.CloudUploadAlt;
            this.btnBackup.IconColor = System.Drawing.Color.White;
            this.btnBackup.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnBackup.IconSize = 42;
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // btnListUsers
            // 
            resources.ApplyResources(this.btnListUsers, "btnListUsers");
            this.btnListUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListUsers.FlatAppearance.BorderSize = 0;
            this.btnListUsers.ForeColor = System.Drawing.Color.White;
            this.btnListUsers.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.btnListUsers.IconColor = System.Drawing.Color.White;
            this.btnListUsers.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListUsers.IconSize = 42;
            this.btnListUsers.Name = "btnListUsers";
            this.btnListUsers.UseVisualStyleBackColor = false;
            this.btnListUsers.Click += new System.EventHandler(this.btnListUsers_Click);
            // 
            // btnAddNewUser
            // 
            resources.ApplyResources(this.btnAddNewUser, "btnAddNewUser");
            this.btnAddNewUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnAddNewUser.FlatAppearance.BorderSize = 0;
            this.btnAddNewUser.ForeColor = System.Drawing.Color.White;
            this.btnAddNewUser.IconChar = FontAwesome.Sharp.IconChar.UserPlus;
            this.btnAddNewUser.IconColor = System.Drawing.Color.White;
            this.btnAddNewUser.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAddNewUser.IconSize = 40;
            this.btnAddNewUser.Name = "btnAddNewUser";
            this.btnAddNewUser.UseVisualStyleBackColor = false;
            this.btnAddNewUser.Click += new System.EventHandler(this.btnAddNewUser_Click);
            // 
            // btnListExpenses
            // 
            resources.ApplyResources(this.btnListExpenses, "btnListExpenses");
            this.btnListExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListExpenses.FlatAppearance.BorderSize = 0;
            this.btnListExpenses.ForeColor = System.Drawing.Color.White;
            this.btnListExpenses.IconChar = FontAwesome.Sharp.IconChar.Gear;
            this.btnListExpenses.IconColor = System.Drawing.Color.White;
            this.btnListExpenses.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListExpenses.IconSize = 38;
            this.btnListExpenses.Name = "btnListExpenses";
            this.btnListExpenses.UseVisualStyleBackColor = false;
            this.btnListExpenses.Click += new System.EventHandler(this.btnListExpenses_Click);
            // 
            // frmMainSettings
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnImportFromExcel);
            this.Controls.Add(this.btnBackup);
            this.Controls.Add(this.btnListUsers);
            this.Controls.Add(this.btnAddNewUser);
            this.Controls.Add(this.btnListExpenses);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainSettings";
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