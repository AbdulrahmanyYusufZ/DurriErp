namespace BDMM_System
{
    partial class frmStatisticsPerUsersForOrders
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
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.cmSales = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmListOrders = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.rbInThisMonth = new System.Windows.Forms.RadioButton();
            this.rbInThisDay = new System.Windows.Forms.RadioButton();
            this.rbInThisYear = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbIAllTime = new System.Windows.Forms.RadioButton();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cmSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(315, 20);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(245, 29);
            this.txtFilterValue.TabIndex = 348;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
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
            "اسم الموظف",
            "منصب الموظف"});
            this.cbFilterBy.Location = new System.Drawing.Point(462, 2);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(176, 33);
            this.cbFilterBy.TabIndex = 355;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // cmSales
            // 
            this.cmSales.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmSales.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmListOrders,
            this.toolStripSeparator1,
            this.ToolUserInfo});
            this.cmSales.Name = "cmEmployee";
            this.cmSales.Size = new System.Drawing.Size(217, 70);
            // 
            // ToolcmListOrders
            // 
            this.ToolcmListOrders.Image = global::BDMM_System.Properties.Resources.Supplier_supplies;
            this.ToolcmListOrders.Name = "ToolcmListOrders";
            this.ToolcmListOrders.Size = new System.Drawing.Size(216, 30);
            this.ToolcmListOrders.Text = "عمليات التوريد التي قام بها ";
            this.ToolcmListOrders.Click += new System.EventHandler(this.ToolcmListOrders_Click);
            // 
            // ToolUserInfo
            // 
            this.ToolUserInfo.Image = global::BDMM_System.Properties.Resources.user__8_;
            this.ToolUserInfo.Name = "ToolUserInfo";
            this.ToolUserInfo.Size = new System.Drawing.Size(216, 30);
            this.ToolUserInfo.Text = "معلومات الموظف";
            this.ToolUserInfo.Click += new System.EventHandler(this.ToolUserInfo_Click);
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToOrderColumns = true;
            this.dgvProducts.AllowUserToResizeColumns = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.ColumnHeadersHeight = 33;
            this.dgvProducts.ContextMenuStrip = this.cmSales;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProducts.Location = new System.Drawing.Point(78, 104);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProducts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProducts.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProducts.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(881, 363);
            this.dgvProducts.TabIndex = 354;
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(184, 484);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 353;
            this.lblRecordsCount.Text = "??";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(83, 479);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 352;
            this.label2.Text = "# Records:";
            // 
            // rbInThisMonth
            // 
            this.rbInThisMonth.AutoSize = true;
            this.rbInThisMonth.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbInThisMonth.ForeColor = System.Drawing.Color.DimGray;
            this.rbInThisMonth.Location = new System.Drawing.Point(155, 18);
            this.rbInThisMonth.Name = "rbInThisMonth";
            this.rbInThisMonth.Size = new System.Drawing.Size(121, 31);
            this.rbInThisMonth.TabIndex = 352;
            this.rbInThisMonth.Text = "خلال هذا الشهر  ";
            this.rbInThisMonth.UseVisualStyleBackColor = true;
            this.rbInThisMonth.CheckedChanged += new System.EventHandler(this.rbInThisMonth_CheckedChanged);
            // 
            // rbInThisDay
            // 
            this.rbInThisDay.AutoSize = true;
            this.rbInThisDay.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbInThisDay.ForeColor = System.Drawing.Color.DimGray;
            this.rbInThisDay.Location = new System.Drawing.Point(32, 18);
            this.rbInThisDay.Name = "rbInThisDay";
            this.rbInThisDay.Size = new System.Drawing.Size(117, 31);
            this.rbInThisDay.TabIndex = 353;
            this.rbInThisDay.Text = "خلال هذا اليوم  ";
            this.rbInThisDay.UseVisualStyleBackColor = true;
            this.rbInThisDay.CheckedChanged += new System.EventHandler(this.rbInThisDay_CheckedChanged);
            // 
            // rbInThisYear
            // 
            this.rbInThisYear.AutoSize = true;
            this.rbInThisYear.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbInThisYear.ForeColor = System.Drawing.Color.DimGray;
            this.rbInThisYear.Location = new System.Drawing.Point(601, 18);
            this.rbInThisYear.Name = "rbInThisYear";
            this.rbInThisYear.Size = new System.Drawing.Size(112, 31);
            this.rbInThisYear.TabIndex = 351;
            this.rbInThisYear.Text = "خلال هذا العام";
            this.rbInThisYear.UseVisualStyleBackColor = true;
            this.rbInThisYear.CheckedChanged += new System.EventHandler(this.rbInThisYear_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.groupBox2.Controls.Add(this.rbInThisMonth);
            this.groupBox2.Controls.Add(this.rbInThisDay);
            this.groupBox2.Controls.Add(this.rbIAllTime);
            this.groupBox2.Controls.Add(this.rbInThisYear);
            this.groupBox2.Controls.Add(this.txtFilterValue);
            this.groupBox2.Location = new System.Drawing.Point(102, 36);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(856, 63);
            this.groupBox2.TabIndex = 356;
            this.groupBox2.TabStop = false;
            // 
            // rbIAllTime
            // 
            this.rbIAllTime.AutoSize = true;
            this.rbIAllTime.Checked = true;
            this.rbIAllTime.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.rbIAllTime.ForeColor = System.Drawing.Color.DimGray;
            this.rbIAllTime.Location = new System.Drawing.Point(775, 18);
            this.rbIAllTime.Name = "rbIAllTime";
            this.rbIAllTime.Size = new System.Drawing.Size(75, 31);
            this.rbIAllTime.TabIndex = 353;
            this.rbIAllTime.TabStop = true;
            this.rbIAllTime.Text = "الاجمالي";
            this.rbIAllTime.UseVisualStyleBackColor = true;
            this.rbIAllTime.CheckedChanged += new System.EventHandler(this.rbIAllTime_CheckedChanged);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(213, 6);
            // 
            // frmStatisticsPerUsersForOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 508);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.dgvProducts);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmStatisticsPerUsersForOrders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmStatisticsPerUsersForOrders_Load);
            this.cmSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.ContextMenuStrip cmSales;
        private System.Windows.Forms.ToolStripMenuItem ToolcmListOrders;
        private System.Windows.Forms.ToolStripMenuItem ToolUserInfo;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton rbInThisMonth;
        private System.Windows.Forms.RadioButton rbInThisDay;
        private System.Windows.Forms.RadioButton rbInThisYear;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbIAllTime;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}