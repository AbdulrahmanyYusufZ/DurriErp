namespace BDMM_System
{
    partial class frmMainSections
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainSections));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnProductStatistics = new FontAwesome.Sharp.IconButton();
            this.btnComprehensiveFinancialStatistics = new FontAwesome.Sharp.IconButton();
            this.btnItemStatistics = new FontAwesome.Sharp.IconButton();
            this.btnListEmployee = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnProductStatistics
            // 
            resources.ApplyResources(this.btnProductStatistics, "btnProductStatistics");
            this.btnProductStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnProductStatistics.FlatAppearance.BorderSize = 0;
            this.btnProductStatistics.ForeColor = System.Drawing.Color.Transparent;
            this.btnProductStatistics.IconChar = FontAwesome.Sharp.IconChar.BoxOpen;
            this.btnProductStatistics.IconColor = System.Drawing.Color.White;
            this.btnProductStatistics.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnProductStatistics.IconSize = 42;
            this.btnProductStatistics.Name = "btnProductStatistics";
            this.btnProductStatistics.Tag = "131072";
            this.btnProductStatistics.UseVisualStyleBackColor = false;
            this.btnProductStatistics.Click += new System.EventHandler(this.btnProductStatistics_Click);
            // 
            // btnComprehensiveFinancialStatistics
            // 
            resources.ApplyResources(this.btnComprehensiveFinancialStatistics, "btnComprehensiveFinancialStatistics");
            this.btnComprehensiveFinancialStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnComprehensiveFinancialStatistics.FlatAppearance.BorderSize = 0;
            this.btnComprehensiveFinancialStatistics.ForeColor = System.Drawing.Color.Transparent;
            this.btnComprehensiveFinancialStatistics.IconChar = FontAwesome.Sharp.IconChar.SquarePollVertical;
            this.btnComprehensiveFinancialStatistics.IconColor = System.Drawing.Color.White;
            this.btnComprehensiveFinancialStatistics.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnComprehensiveFinancialStatistics.IconSize = 42;
            this.btnComprehensiveFinancialStatistics.Name = "btnComprehensiveFinancialStatistics";
            this.btnComprehensiveFinancialStatistics.Tag = "8192";
            this.btnComprehensiveFinancialStatistics.UseVisualStyleBackColor = false;
            this.btnComprehensiveFinancialStatistics.Click += new System.EventHandler(this.btnComprehensiveFinancialStatistics_Click);
            // 
            // btnItemStatistics
            // 
            resources.ApplyResources(this.btnItemStatistics, "btnItemStatistics");
            this.btnItemStatistics.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnItemStatistics.FlatAppearance.BorderSize = 0;
            this.btnItemStatistics.ForeColor = System.Drawing.Color.Transparent;
            this.btnItemStatistics.IconChar = FontAwesome.Sharp.IconChar.Sellsy;
            this.btnItemStatistics.IconColor = System.Drawing.Color.White;
            this.btnItemStatistics.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnItemStatistics.IconSize = 42;
            this.btnItemStatistics.Name = "btnItemStatistics";
            this.btnItemStatistics.Tag = "2048";
            this.btnItemStatistics.UseVisualStyleBackColor = false;
            this.btnItemStatistics.Click += new System.EventHandler(this.btnItemStatistics_Click);
            // 
            // btnListEmployee
            // 
            resources.ApplyResources(this.btnListEmployee, "btnListEmployee");
            this.btnListEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListEmployee.FlatAppearance.BorderSize = 0;
            this.btnListEmployee.ForeColor = System.Drawing.Color.Transparent;
            this.btnListEmployee.IconChar = FontAwesome.Sharp.IconChar.Section;
            this.btnListEmployee.IconColor = System.Drawing.Color.White;
            this.btnListEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListEmployee.IconSize = 42;
            this.btnListEmployee.Name = "btnListEmployee";
            this.btnListEmployee.Tag = "4096";
            this.btnListEmployee.UseVisualStyleBackColor = false;
            this.btnListEmployee.Click += new System.EventHandler(this.btnListEmployee_Click);
            // 
            // frmMainSections
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnProductStatistics);
            this.Controls.Add(this.btnComprehensiveFinancialStatistics);
            this.Controls.Add(this.btnItemStatistics);
            this.Controls.Add(this.btnListEmployee);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainSections";
            this.Load += new System.EventHandler(this.frmMainSections_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListEmployee;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnItemStatistics;
        private FontAwesome.Sharp.IconButton btnComprehensiveFinancialStatistics;
        private FontAwesome.Sharp.IconButton btnProductStatistics;
    }
}