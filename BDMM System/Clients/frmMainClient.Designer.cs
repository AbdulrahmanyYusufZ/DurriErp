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
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnListEmployee = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.btnClientsStatistics = new FontAwesome.Sharp.IconButton();
            this.btnPaymentReminders = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            this.panelDesktop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelDesktop.Location = new System.Drawing.Point(0, 100);
            this.panelDesktop.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1459, 673);
            this.panelDesktop.TabIndex = 4;
            // 
            // btnListEmployee
            // 
            this.btnListEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListEmployee.FlatAppearance.BorderSize = 0;
            this.btnListEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListEmployee.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnListEmployee.ForeColor = System.Drawing.Color.White;
            this.btnListEmployee.IconChar = FontAwesome.Sharp.IconChar.Users;
            this.btnListEmployee.IconColor = System.Drawing.Color.White;
            this.btnListEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListEmployee.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListEmployee.Location = new System.Drawing.Point(1191, 4);
            this.btnListEmployee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnListEmployee.Name = "btnListEmployee";
            this.btnListEmployee.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListEmployee.Size = new System.Drawing.Size(203, 60);
            this.btnListEmployee.TabIndex = 5;
            this.btnListEmployee.Text = "قائمة العملاء";
            this.btnListEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListEmployee.UseVisualStyleBackColor = false;
            this.btnListEmployee.Click += new System.EventHandler(this.btnListEmployee_Click);
            // 
            // iconButton1
            // 
            this.iconButton1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.PersonRays;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 42;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.iconButton1.Location = new System.Drawing.Point(829, 4);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.iconButton1.Size = new System.Drawing.Size(192, 60);
            this.iconButton1.TabIndex = 6;
            this.iconButton1.Text = "انواع العملاء";
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnClientsStatistics
            // 
            this.btnClientsStatistics.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnClientsStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnClientsStatistics.FlatAppearance.BorderSize = 0;
            this.btnClientsStatistics.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClientsStatistics.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnClientsStatistics.ForeColor = System.Drawing.Color.White;
            this.btnClientsStatistics.IconChar = FontAwesome.Sharp.IconChar.ChartSimple;
            this.btnClientsStatistics.IconColor = System.Drawing.Color.White;
            this.btnClientsStatistics.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnClientsStatistics.IconSize = 42;
            this.btnClientsStatistics.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnClientsStatistics.Location = new System.Drawing.Point(107, 4);
            this.btnClientsStatistics.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClientsStatistics.Name = "btnClientsStatistics";
            this.btnClientsStatistics.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnClientsStatistics.Size = new System.Drawing.Size(192, 60);
            this.btnClientsStatistics.TabIndex = 7;
            this.btnClientsStatistics.Tag = "1";
            this.btnClientsStatistics.Text = "الاحصائيات ";
            this.btnClientsStatistics.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnClientsStatistics.UseVisualStyleBackColor = false;
            this.btnClientsStatistics.Click += new System.EventHandler(this.btnClientsStatistics_Click);
            // 
            // btnPaymentReminders
            // 
            this.btnPaymentReminders.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPaymentReminders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPaymentReminders.FlatAppearance.BorderSize = 0;
            this.btnPaymentReminders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPaymentReminders.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold);
            this.btnPaymentReminders.ForeColor = System.Drawing.Color.White;
            this.btnPaymentReminders.IconChar = FontAwesome.Sharp.IconChar.CalendarCheck;
            this.btnPaymentReminders.IconColor = System.Drawing.Color.White;
            this.btnPaymentReminders.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPaymentReminders.IconSize = 42;
            this.btnPaymentReminders.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPaymentReminders.Location = new System.Drawing.Point(468, 4);
            this.btnPaymentReminders.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPaymentReminders.Name = "btnPaymentReminders";
            this.btnPaymentReminders.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPaymentReminders.Size = new System.Drawing.Size(192, 60);
            this.btnPaymentReminders.TabIndex = 8;
            this.btnPaymentReminders.Tag = "33554432";
            this.btnPaymentReminders.Text = "التذكيرات";
            this.btnPaymentReminders.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPaymentReminders.UseVisualStyleBackColor = false;
            this.btnPaymentReminders.Click += new System.EventHandler(this.btnPaymentReminders_Click);
            // 
            // frmMainClient
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1459, 782);
            this.Controls.Add(this.btnPaymentReminders);
            this.Controls.Add(this.btnClientsStatistics);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.btnListEmployee);
            this.Controls.Add(this.panelDesktop);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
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