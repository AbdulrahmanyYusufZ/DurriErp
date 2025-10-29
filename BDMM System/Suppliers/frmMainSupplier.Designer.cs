namespace BDMM_System
{
    partial class frmMainSupplier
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainSupplier));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnPaymentReminders = new FontAwesome.Sharp.IconButton();
            this.btnClientsStatistics = new FontAwesome.Sharp.IconButton();
            this.btnSupplierType = new FontAwesome.Sharp.IconButton();
            this.btnListSuppliers = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnPaymentReminders
            // 
            resources.ApplyResources(this.btnPaymentReminders, "btnPaymentReminders");
            this.btnPaymentReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPaymentReminders.FlatAppearance.BorderSize = 0;
            this.btnPaymentReminders.ForeColor = System.Drawing.Color.White;
            this.btnPaymentReminders.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            this.btnPaymentReminders.IconColor = System.Drawing.Color.White;
            this.btnPaymentReminders.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPaymentReminders.IconSize = 42;
            this.btnPaymentReminders.Name = "btnPaymentReminders";
            this.btnPaymentReminders.Tag = "33554432";
            this.btnPaymentReminders.UseVisualStyleBackColor = false;
            this.btnPaymentReminders.Click += new System.EventHandler(this.btnPaymentReminders_Click);
            // 
            // btnClientsStatistics
            // 
            resources.ApplyResources(this.btnClientsStatistics, "btnClientsStatistics");
            this.btnClientsStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnClientsStatistics.FlatAppearance.BorderSize = 0;
            this.btnClientsStatistics.ForeColor = System.Drawing.Color.White;
            this.btnClientsStatistics.IconChar = FontAwesome.Sharp.IconChar.ChartSimple;
            this.btnClientsStatistics.IconColor = System.Drawing.Color.White;
            this.btnClientsStatistics.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClientsStatistics.IconSize = 42;
            this.btnClientsStatistics.Name = "btnClientsStatistics";
            this.btnClientsStatistics.Tag = "4";
            this.btnClientsStatistics.UseVisualStyleBackColor = false;
            this.btnClientsStatistics.Click += new System.EventHandler(this.btnClientsStatistics_Click);
            // 
            // btnSupplierType
            // 
            resources.ApplyResources(this.btnSupplierType, "btnSupplierType");
            this.btnSupplierType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnSupplierType.FlatAppearance.BorderSize = 0;
            this.btnSupplierType.ForeColor = System.Drawing.Color.White;
            this.btnSupplierType.IconChar = FontAwesome.Sharp.IconChar.PersonRays;
            this.btnSupplierType.IconColor = System.Drawing.Color.White;
            this.btnSupplierType.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSupplierType.IconSize = 42;
            this.btnSupplierType.Name = "btnSupplierType";
            this.btnSupplierType.UseVisualStyleBackColor = false;
            this.btnSupplierType.Click += new System.EventHandler(this.btnSupplierType_Click);
            // 
            // btnListSuppliers
            // 
            resources.ApplyResources(this.btnListSuppliers, "btnListSuppliers");
            this.btnListSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListSuppliers.FlatAppearance.BorderSize = 0;
            this.btnListSuppliers.ForeColor = System.Drawing.Color.White;
            this.btnListSuppliers.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.btnListSuppliers.IconColor = System.Drawing.Color.White;
            this.btnListSuppliers.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListSuppliers.Name = "btnListSuppliers";
            this.btnListSuppliers.UseVisualStyleBackColor = false;
            this.btnListSuppliers.Click += new System.EventHandler(this.btnListSuppliers_Click);
            // 
            // frmMainSupplier
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPaymentReminders);
            this.Controls.Add(this.btnClientsStatistics);
            this.Controls.Add(this.btnSupplierType);
            this.Controls.Add(this.btnListSuppliers);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainSupplier";
            this.Load += new System.EventHandler(this.frmMainSupplier_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListSuppliers;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnSupplierType;
        private FontAwesome.Sharp.IconButton btnClientsStatistics;
        private FontAwesome.Sharp.IconButton btnPaymentReminders;
    }
}