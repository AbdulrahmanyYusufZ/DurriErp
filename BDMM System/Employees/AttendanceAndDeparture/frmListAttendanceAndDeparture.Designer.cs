namespace BDMM_System
{
    partial class frmListAttendanceAndDeparture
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.dgvEmployee = new System.Windows.Forms.DataGridView();
            this.cmEmployee = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolEditLoginAndLogoutData = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbDismissedStaff = new System.Windows.Forms.RadioButton();
            this.rbAbsentStaff = new System.Windows.Forms.RadioButton();
            this.rbIAllTime = new System.Windows.Forms.RadioButton();
            this.rbStaffPresentNow = new System.Windows.Forms.RadioButton();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.rbIsWorkingDay = new System.Windows.Forms.RadioButton();
            this.rbADayOff = new System.Windows.Forms.RadioButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployee)).BeginInit();
            this.cmEmployee.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(245, 596);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 162;
            this.lblRecordsCount.Text = "??";
            this.lblRecordsCount.Visible = false;
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFilterBy.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "الكل",
            "ID",
            "الاسم",
            "الوظيفة",
            "القسم"});
            this.cbFilterBy.Location = new System.Drawing.Point(585, 1);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 160;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // dgvEmployee
            // 
            this.dgvEmployee.AllowUserToAddRows = false;
            this.dgvEmployee.AllowUserToDeleteRows = false;
            this.dgvEmployee.AllowUserToOrderColumns = true;
            this.dgvEmployee.AllowUserToResizeColumns = false;
            this.dgvEmployee.AllowUserToResizeRows = false;
            this.dgvEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvEmployee.BackgroundColor = System.Drawing.Color.White;
            this.dgvEmployee.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvEmployee.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployee.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvEmployee.ColumnHeadersHeight = 33;
            this.dgvEmployee.ContextMenuStrip = this.cmEmployee;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvEmployee.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvEmployee.EnableHeadersVisualStyles = false;
            this.dgvEmployee.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvEmployee.Location = new System.Drawing.Point(65, 129);
            this.dgvEmployee.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvEmployee.Name = "dgvEmployee";
            this.dgvEmployee.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvEmployee.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvEmployee.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvEmployee.RowHeadersVisible = false;
            this.dgvEmployee.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvEmployee.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvEmployee.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvEmployee.Size = new System.Drawing.Size(1303, 447);
            this.dgvEmployee.TabIndex = 158;
            // 
            // cmEmployee
            // 
            this.cmEmployee.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmEmployee.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolEditLoginAndLogoutData,
            this.toolStripSeparator1,
            this.ToolStripMenuItem});
            this.cmEmployee.Name = "cmEmployee";
            this.cmEmployee.Size = new System.Drawing.Size(266, 70);
            // 
            // ToolEditLoginAndLogoutData
            // 
            this.ToolEditLoginAndLogoutData.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolEditLoginAndLogoutData.Name = "ToolEditLoginAndLogoutData";
            this.ToolEditLoginAndLogoutData.Size = new System.Drawing.Size(265, 30);
            this.ToolEditLoginAndLogoutData.Text = "تعديل بيانات الدخول والخروج";
            this.ToolEditLoginAndLogoutData.Visible = false;
            this.ToolEditLoginAndLogoutData.Click += new System.EventHandler(this.ToolEditLoginAndLogoutData_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(262, 6);
            // 
            // ToolStripMenuItem
            // 
            this.ToolStripMenuItem.Image = global::BDMM_System.Properties.Resources.user__8_;
            this.ToolStripMenuItem.Name = "ToolStripMenuItem";
            this.ToolStripMenuItem.Size = new System.Drawing.Size(265, 30);
            this.ToolStripMenuItem.Text = "معلومات الموظف";
            this.ToolStripMenuItem.Click += new System.EventHandler(this.ToolStripMenuItem_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(111, 590);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
            this.label2.TabIndex = 161;
            this.label2.Text = "# Records:";
            this.label2.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.CheckSquare;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(652, 587);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 46);
            this.btnSave.TabIndex = 337;
            this.btnSave.Text = "تأكيد";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox2.Controls.Add(this.rbDismissedStaff);
            this.groupBox2.Controls.Add(this.rbAbsentStaff);
            this.groupBox2.Controls.Add(this.rbIAllTime);
            this.groupBox2.Controls.Add(this.rbStaffPresentNow);
            this.groupBox2.Controls.Add(this.txtFilterValue);
            this.groupBox2.Location = new System.Drawing.Point(187, 47);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox2.Size = new System.Drawing.Size(1031, 78);
            this.groupBox2.TabIndex = 357;
            this.groupBox2.TabStop = false;
            // 
            // rbDismissedStaff
            // 
            this.rbDismissedStaff.AutoSize = true;
            this.rbDismissedStaff.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbDismissedStaff.ForeColor = System.Drawing.Color.DimGray;
            this.rbDismissedStaff.Location = new System.Drawing.Point(149, 23);
            this.rbDismissedStaff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbDismissedStaff.Name = "rbDismissedStaff";
            this.rbDismissedStaff.Size = new System.Drawing.Size(108, 38);
            this.rbDismissedStaff.TabIndex = 352;
            this.rbDismissedStaff.Text = "المنصرفين";
            this.rbDismissedStaff.UseVisualStyleBackColor = true;
            this.rbDismissedStaff.CheckedChanged += new System.EventHandler(this.rbDismissedStaff_CheckedChanged);
            // 
            // rbAbsentStaff
            // 
            this.rbAbsentStaff.AutoSize = true;
            this.rbAbsentStaff.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbAbsentStaff.ForeColor = System.Drawing.Color.DimGray;
            this.rbAbsentStaff.Location = new System.Drawing.Point(24, 23);
            this.rbAbsentStaff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbAbsentStaff.Name = "rbAbsentStaff";
            this.rbAbsentStaff.Size = new System.Drawing.Size(91, 38);
            this.rbAbsentStaff.TabIndex = 353;
            this.rbAbsentStaff.Text = "الغائبين";
            this.rbAbsentStaff.UseVisualStyleBackColor = true;
            this.rbAbsentStaff.CheckedChanged += new System.EventHandler(this.rbAbsentStaff_CheckedChanged);
            // 
            // rbIAllTime
            // 
            this.rbIAllTime.AutoSize = true;
            this.rbIAllTime.Checked = true;
            this.rbIAllTime.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbIAllTime.ForeColor = System.Drawing.Color.DimGray;
            this.rbIAllTime.Location = new System.Drawing.Point(833, 21);
            this.rbIAllTime.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbIAllTime.Name = "rbIAllTime";
            this.rbIAllTime.Size = new System.Drawing.Size(180, 38);
            this.rbIAllTime.TabIndex = 353;
            this.rbIAllTime.TabStop = true;
            this.rbIAllTime.Text = "جدول الحضور اليومي";
            this.rbIAllTime.UseVisualStyleBackColor = true;
            this.rbIAllTime.CheckedChanged += new System.EventHandler(this.rbIAllTime_CheckedChanged);
            // 
            // rbStaffPresentNow
            // 
            this.rbStaffPresentNow.AutoSize = true;
            this.rbStaffPresentNow.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbStaffPresentNow.ForeColor = System.Drawing.Color.DimGray;
            this.rbStaffPresentNow.Location = new System.Drawing.Point(681, 21);
            this.rbStaffPresentNow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbStaffPresentNow.Name = "rbStaffPresentNow";
            this.rbStaffPresentNow.Size = new System.Drawing.Size(133, 38);
            this.rbStaffPresentNow.TabIndex = 351;
            this.rbStaffPresentNow.Text = "الحاضرين الان";
            this.rbStaffPresentNow.UseVisualStyleBackColor = true;
            this.rbStaffPresentNow.CheckedChanged += new System.EventHandler(this.rbStaffPresentNow_CheckedChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(341, 23);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 348;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox1.Controls.Add(this.rbIsWorkingDay);
            this.groupBox1.Controls.Add(this.rbADayOff);
            this.groupBox1.Location = new System.Drawing.Point(1225, 15);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.groupBox1.Size = new System.Drawing.Size(143, 110);
            this.groupBox1.TabIndex = 358;
            this.groupBox1.TabStop = false;
            // 
            // rbIsWorkingDay
            // 
            this.rbIsWorkingDay.AutoSize = true;
            this.rbIsWorkingDay.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.rbIsWorkingDay.ForeColor = System.Drawing.Color.ForestGreen;
            this.rbIsWorkingDay.Location = new System.Drawing.Point(15, 18);
            this.rbIsWorkingDay.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbIsWorkingDay.Name = "rbIsWorkingDay";
            this.rbIsWorkingDay.Size = new System.Drawing.Size(106, 42);
            this.rbIsWorkingDay.TabIndex = 353;
            this.rbIsWorkingDay.Text = "يوم عمل";
            this.rbIsWorkingDay.UseVisualStyleBackColor = true;
            this.rbIsWorkingDay.CheckedChanged += new System.EventHandler(this.rbIsWorkingDay_CheckedChanged);
            // 
            // rbADayOff
            // 
            this.rbADayOff.AutoSize = true;
            this.rbADayOff.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.rbADayOff.ForeColor = System.Drawing.Color.Crimson;
            this.rbADayOff.Location = new System.Drawing.Point(15, 63);
            this.rbADayOff.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbADayOff.Name = "rbADayOff";
            this.rbADayOff.Size = new System.Drawing.Size(111, 42);
            this.rbADayOff.TabIndex = 351;
            this.rbADayOff.Text = "يوم اجازة";
            this.rbADayOff.UseVisualStyleBackColor = true;
            this.rbADayOff.CheckedChanged += new System.EventHandler(this.rbADayOff_CheckedChanged);
            // 
            // frmListAttendanceAndDeparture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1437, 625);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.dgvEmployee);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmListAttendanceAndDeparture";
            this.Load += new System.EventHandler(this.frmListAttendanceAndDeparture_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvEmployee)).EndInit();
            this.cmEmployee.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.DataGridView dgvEmployee;
        private System.Windows.Forms.ContextMenuStrip cmEmployee;
        private System.Windows.Forms.ToolStripMenuItem ToolEditLoginAndLogoutData;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItem;
        private System.Windows.Forms.Label label2;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbDismissedStaff;
        private System.Windows.Forms.RadioButton rbAbsentStaff;
        private System.Windows.Forms.RadioButton rbIAllTime;
        private System.Windows.Forms.RadioButton rbStaffPresentNow;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton rbIsWorkingDay;
        private System.Windows.Forms.RadioButton rbADayOff;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}