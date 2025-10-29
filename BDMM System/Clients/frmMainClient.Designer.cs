namespace BDMM_System
{
    partial class frmMainClient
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainClient));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnPaymentReminders = new FontAwesome.Sharp.IconButton();
            this.btnClientsStatistics = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.btnListEmployee = new FontAwesome.Sharp.IconButton();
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
            this.btnClientsStatistics.Tag = "1";
            this.btnClientsStatistics.UseVisualStyleBackColor = false;
            this.btnClientsStatistics.Click += new System.EventHandler(this.btnClientsStatistics_Click);
            // 
            // iconButton1
            // 
            resources.ApplyResources(this.iconButton1, "iconButton1");
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.PersonRays;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 42;
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnListEmployee
            // 
            resources.ApplyResources(this.btnListEmployee, "btnListEmployee");
            this.btnListEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListEmployee.FlatAppearance.BorderSize = 0;
            this.btnListEmployee.ForeColor = System.Drawing.Color.White;
            this.btnListEmployee.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.btnListEmployee.IconColor = System.Drawing.Color.White;
            this.btnListEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListEmployee.Name = "btnListEmployee";
            this.btnListEmployee.UseVisualStyleBackColor = false;
            this.btnListEmployee.Click += new System.EventHandler(this.btnListEmployee_Click);
            // 
            // frmMainClient
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnPaymentReminders);
            this.Controls.Add(this.btnClientsStatistics);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.btnListEmployee);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainClient";
            this.Load += new System.EventHandler(this.frmMainClient_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnListEmployee;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton btnClientsStatistics;
        private FontAwesome.Sharp.IconButton btnPaymentReminders;
    }
}