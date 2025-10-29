namespace BDMM_System
{
    partial class frmMainEmployees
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainEmployees));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnStatisticsForEmployeeAttendance = new FontAwesome.Sharp.IconButton();
            this.btnAttendanceAndDeparture = new FontAwesome.Sharp.IconButton();
            this.btnUserStatisticsForOrders = new FontAwesome.Sharp.IconButton();
            this.btnUserStatisticsForSales = new FontAwesome.Sharp.IconButton();
            this.btnListPosition = new FontAwesome.Sharp.IconButton();
            this.btnVacationsHistory = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.btnListEmployee = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnStatisticsForEmployeeAttendance
            // 
            resources.ApplyResources(this.btnStatisticsForEmployeeAttendance, "btnStatisticsForEmployeeAttendance");
            this.btnStatisticsForEmployeeAttendance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnStatisticsForEmployeeAttendance.FlatAppearance.BorderSize = 0;
            this.btnStatisticsForEmployeeAttendance.ForeColor = System.Drawing.Color.Transparent;
            this.btnStatisticsForEmployeeAttendance.IconChar = FontAwesome.Sharp.IconChar.ChartSimple;
            this.btnStatisticsForEmployeeAttendance.IconColor = System.Drawing.Color.White;
            this.btnStatisticsForEmployeeAttendance.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnStatisticsForEmployeeAttendance.IconSize = 34;
            this.btnStatisticsForEmployeeAttendance.Name = "btnStatisticsForEmployeeAttendance";
            this.btnStatisticsForEmployeeAttendance.Tag = "512";
            this.btnStatisticsForEmployeeAttendance.UseVisualStyleBackColor = false;
            this.btnStatisticsForEmployeeAttendance.Click += new System.EventHandler(this.btnStatisticsForEmployeeAttendance_Click);
            // 
            // btnAttendanceAndDeparture
            // 
            resources.ApplyResources(this.btnAttendanceAndDeparture, "btnAttendanceAndDeparture");
            this.btnAttendanceAndDeparture.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnAttendanceAndDeparture.FlatAppearance.BorderSize = 0;
            this.btnAttendanceAndDeparture.ForeColor = System.Drawing.Color.Transparent;
            this.btnAttendanceAndDeparture.IconChar = FontAwesome.Sharp.IconChar.FileSignature;
            this.btnAttendanceAndDeparture.IconColor = System.Drawing.Color.White;
            this.btnAttendanceAndDeparture.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnAttendanceAndDeparture.IconSize = 38;
            this.btnAttendanceAndDeparture.Name = "btnAttendanceAndDeparture";
            this.btnAttendanceAndDeparture.Tag = "256";
            this.btnAttendanceAndDeparture.UseVisualStyleBackColor = false;
            this.btnAttendanceAndDeparture.Click += new System.EventHandler(this.btnAttendanceAndDeparture_Click);
            // 
            // btnUserStatisticsForOrders
            // 
            resources.ApplyResources(this.btnUserStatisticsForOrders, "btnUserStatisticsForOrders");
            this.btnUserStatisticsForOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnUserStatisticsForOrders.FlatAppearance.BorderSize = 0;
            this.btnUserStatisticsForOrders.ForeColor = System.Drawing.Color.White;
            this.btnUserStatisticsForOrders.IconChar = FontAwesome.Sharp.IconChar.ChartSimple;
            this.btnUserStatisticsForOrders.IconColor = System.Drawing.Color.White;
            this.btnUserStatisticsForOrders.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnUserStatisticsForOrders.IconSize = 30;
            this.btnUserStatisticsForOrders.Name = "btnUserStatisticsForOrders";
            this.btnUserStatisticsForOrders.Tag = "1024";
            this.btnUserStatisticsForOrders.UseVisualStyleBackColor = false;
            this.btnUserStatisticsForOrders.Click += new System.EventHandler(this.btnUserStatisticsForOrders_Click);
            // 
            // btnUserStatisticsForSales
            // 
            resources.ApplyResources(this.btnUserStatisticsForSales, "btnUserStatisticsForSales");
            this.btnUserStatisticsForSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnUserStatisticsForSales.FlatAppearance.BorderSize = 0;
            this.btnUserStatisticsForSales.ForeColor = System.Drawing.Color.White;
            this.btnUserStatisticsForSales.IconChar = FontAwesome.Sharp.IconChar.ChartSimple;
            this.btnUserStatisticsForSales.IconColor = System.Drawing.Color.White;
            this.btnUserStatisticsForSales.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnUserStatisticsForSales.IconSize = 30;
            this.btnUserStatisticsForSales.Name = "btnUserStatisticsForSales";
            this.btnUserStatisticsForSales.Tag = "16";
            this.btnUserStatisticsForSales.UseVisualStyleBackColor = false;
            this.btnUserStatisticsForSales.Click += new System.EventHandler(this.btnClientsStatistics_Click);
            // 
            // btnListPosition
            // 
            resources.ApplyResources(this.btnListPosition, "btnListPosition");
            this.btnListPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListPosition.FlatAppearance.BorderSize = 0;
            this.btnListPosition.ForeColor = System.Drawing.Color.Transparent;
            this.btnListPosition.IconChar = FontAwesome.Sharp.IconChar.UsersViewfinder;
            this.btnListPosition.IconColor = System.Drawing.Color.White;
            this.btnListPosition.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListPosition.IconSize = 42;
            this.btnListPosition.Name = "btnListPosition";
            this.btnListPosition.Tag = "128";
            this.btnListPosition.UseVisualStyleBackColor = false;
            this.btnListPosition.Click += new System.EventHandler(this.btnListPosition_Click);
            // 
            // btnVacationsHistory
            // 
            resources.ApplyResources(this.btnVacationsHistory, "btnVacationsHistory");
            this.btnVacationsHistory.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnVacationsHistory.FlatAppearance.BorderSize = 0;
            this.btnVacationsHistory.ForeColor = System.Drawing.Color.Transparent;
            this.btnVacationsHistory.IconChar = FontAwesome.Sharp.IconChar.ClockRotateLeft;
            this.btnVacationsHistory.IconColor = System.Drawing.Color.White;
            this.btnVacationsHistory.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnVacationsHistory.IconSize = 40;
            this.btnVacationsHistory.Name = "btnVacationsHistory";
            this.btnVacationsHistory.Tag = "64";
            this.btnVacationsHistory.UseVisualStyleBackColor = false;
            this.btnVacationsHistory.Click += new System.EventHandler(this.btnVacationsHistory_Click);
            // 
            // iconButton1
            // 
            resources.ApplyResources(this.iconButton1, "iconButton1");
            this.iconButton1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.ForeColor = System.Drawing.Color.Transparent;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.PeoplePulling;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 42;
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Tag = "32";
            this.iconButton1.UseVisualStyleBackColor = false;
            this.iconButton1.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnListEmployee
            // 
            resources.ApplyResources(this.btnListEmployee, "btnListEmployee");
            this.btnListEmployee.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListEmployee.FlatAppearance.BorderSize = 0;
            this.btnListEmployee.ForeColor = System.Drawing.Color.Transparent;
            this.btnListEmployee.IconChar = FontAwesome.Sharp.IconChar.PeopleGroup;
            this.btnListEmployee.IconColor = System.Drawing.Color.White;
            this.btnListEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListEmployee.IconSize = 42;
            this.btnListEmployee.Name = "btnListEmployee";
            this.btnListEmployee.UseVisualStyleBackColor = false;
            this.btnListEmployee.Click += new System.EventHandler(this.btnListEmployee_Click);
            // 
            // frmMainEmployees
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnStatisticsForEmployeeAttendance);
            this.Controls.Add(this.btnAttendanceAndDeparture);
            this.Controls.Add(this.btnUserStatisticsForOrders);
            this.Controls.Add(this.btnUserStatisticsForSales);
            this.Controls.Add(this.btnListPosition);
            this.Controls.Add(this.btnVacationsHistory);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.btnListEmployee);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainEmployees";
            this.Load += new System.EventHandler(this.frmEmployees_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnListEmployee;
        private FontAwesome.Sharp.IconButton iconButton1;
        private FontAwesome.Sharp.IconButton btnVacationsHistory;
        private FontAwesome.Sharp.IconButton btnListPosition;
        private FontAwesome.Sharp.IconButton btnUserStatisticsForSales;
        private FontAwesome.Sharp.IconButton btnUserStatisticsForOrders;
        private FontAwesome.Sharp.IconButton btnAttendanceAndDeparture;
        private FontAwesome.Sharp.IconButton btnStatisticsForEmployeeAttendance;
    }
}