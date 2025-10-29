namespace BDMM_System
{
    partial class frmListSections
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
            this.dgvSection = new System.Windows.Forms.DataGridView();
            this.cmSections = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmAddEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolEditEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmDeleteEmployee = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolSectionOrders = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolGetAllSectionSales = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolListExpensesCustodyBySection = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.chInThisYear = new System.Windows.Forms.CheckBox();
            this.txtAmountForAllExpenses = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSection)).BeginInit();
            this.cmSections.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(167, 605);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 162;
            this.lblRecordsCount.Text = "??";
            // 
            // dgvSection
            // 
            this.dgvSection.AllowUserToAddRows = false;
            this.dgvSection.AllowUserToDeleteRows = false;
            this.dgvSection.AllowUserToResizeColumns = false;
            this.dgvSection.AllowUserToResizeRows = false;
            this.dgvSection.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvSection.BackgroundColor = System.Drawing.Color.White;
            this.dgvSection.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvSection.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSection.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSection.ColumnHeadersHeight = 33;
            this.dgvSection.ContextMenuStrip = this.cmSections;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvSection.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvSection.EnableHeadersVisualStyles = false;
            this.dgvSection.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvSection.Location = new System.Drawing.Point(2, 132);
            this.dgvSection.Margin = new System.Windows.Forms.Padding(4);
            this.dgvSection.Name = "dgvSection";
            this.dgvSection.ReadOnly = true;
            this.dgvSection.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvSection.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSection.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvSection.RowHeadersVisible = false;
            this.dgvSection.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvSection.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSection.Size = new System.Drawing.Size(1441, 447);
            this.dgvSection.TabIndex = 158;
            // 
            // cmSections
            // 
            this.cmSections.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmSections.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmAddEmployee,
            this.ToolEditEmployee,
            this.ToolcmDeleteEmployee,
            this.toolStripSeparator2,
            this.ToolSectionOrders,
            this.toolStripSeparator3,
            this.ToolGetAllSectionSales,
            this.toolStripSeparator1,
            this.ToolListExpensesCustodyBySection});
            this.cmSections.Name = "cmEmployee";
            this.cmSections.Size = new System.Drawing.Size(197, 202);
            // 
            // ToolcmAddEmployee
            // 
            this.ToolcmAddEmployee.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolcmAddEmployee.Name = "ToolcmAddEmployee";
            this.ToolcmAddEmployee.Size = new System.Drawing.Size(196, 30);
            this.ToolcmAddEmployee.Text = "اضافة قسم جديد";
            this.ToolcmAddEmployee.Click += new System.EventHandler(this.ToolcmAddEmployee_Click);
            // 
            // ToolEditEmployee
            // 
            this.ToolEditEmployee.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolEditEmployee.Name = "ToolEditEmployee";
            this.ToolEditEmployee.Size = new System.Drawing.Size(196, 30);
            this.ToolEditEmployee.Text = "تعديل اسم القسم";
            this.ToolEditEmployee.Click += new System.EventHandler(this.ToolEditEmployee_Click);
            // 
            // ToolcmDeleteEmployee
            // 
            this.ToolcmDeleteEmployee.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolcmDeleteEmployee.Name = "ToolcmDeleteEmployee";
            this.ToolcmDeleteEmployee.Size = new System.Drawing.Size(196, 30);
            this.ToolcmDeleteEmployee.Text = "حذف القسم";
            this.ToolcmDeleteEmployee.Click += new System.EventHandler(this.ToolcmDeleteEmployee_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(193, 6);
            // 
            // ToolSectionOrders
            // 
            this.ToolSectionOrders.Image = global::BDMM_System.Properties.Resources.shopping_cart;
            this.ToolSectionOrders.Name = "ToolSectionOrders";
            this.ToolSectionOrders.Size = new System.Drawing.Size(196, 30);
            this.ToolSectionOrders.Text = "مشتريات القسم";
            this.ToolSectionOrders.Click += new System.EventHandler(this.ToolSectionOrders_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(193, 6);
            // 
            // ToolGetAllSectionSales
            // 
            this.ToolGetAllSectionSales.Image = global::BDMM_System.Properties.Resources.Sales;
            this.ToolGetAllSectionSales.Name = "ToolGetAllSectionSales";
            this.ToolGetAllSectionSales.Size = new System.Drawing.Size(196, 30);
            this.ToolGetAllSectionSales.Text = "مبيعات القسم";
            this.ToolGetAllSectionSales.Click += new System.EventHandler(this.ToolGetAllSectionSales_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(193, 6);
            // 
            // ToolListExpensesCustodyBySection
            // 
            this.ToolListExpensesCustodyBySection.Image = global::BDMM_System.Properties.Resources.expenses;
            this.ToolListExpensesCustodyBySection.Name = "ToolListExpensesCustodyBySection";
            this.ToolListExpensesCustodyBySection.Size = new System.Drawing.Size(196, 30);
            this.ToolListExpensesCustodyBySection.Text = "النفقات";
            this.ToolListExpensesCustodyBySection.Click += new System.EventHandler(this.ToolListExpensesCustodyBySection_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(33, 599);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
            this.label2.TabIndex = 161;
            this.label2.Text = "# Records:";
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
            "القسم"});
            this.cbFilterBy.Location = new System.Drawing.Point(594, 12);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 164;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(555, 78);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 163;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // label28
            // 
            this.label28.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.DimGray;
            this.label28.Location = new System.Drawing.Point(899, 590);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(508, 37);
            this.label28.TabIndex = 300;
            this.label28.Text = " : ملاحظة : لم يتم احتساب المصروفات الخاصة بكل الأقسام وقدرها\r\n";
            // 
            // chInThisYear
            // 
            this.chInThisYear.AutoSize = true;
            this.chInThisYear.Checked = true;
            this.chInThisYear.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chInThisYear.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.chInThisYear.ForeColor = System.Drawing.Color.DimGray;
            this.chInThisYear.Location = new System.Drawing.Point(1303, 81);
            this.chInThisYear.Margin = new System.Windows.Forms.Padding(4);
            this.chInThisYear.Name = "chInThisYear";
            this.chInThisYear.Size = new System.Drawing.Size(160, 41);
            this.chInThisYear.TabIndex = 344;
            this.chInThisYear.Text = "خلال هذا العام  ";
            this.chInThisYear.UseVisualStyleBackColor = true;
            this.chInThisYear.CheckedChanged += new System.EventHandler(this.chInThisYear_CheckedChanged);
            // 
            // txtAmountForAllExpenses
            // 
            this.txtAmountForAllExpenses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountForAllExpenses.BackColor = System.Drawing.Color.White;
            this.txtAmountForAllExpenses.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountForAllExpenses.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.txtAmountForAllExpenses.ForeColor = System.Drawing.Color.Firebrick;
            this.txtAmountForAllExpenses.Location = new System.Drawing.Point(577, 590);
            this.txtAmountForAllExpenses.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountForAllExpenses.Multiline = true;
            this.txtAmountForAllExpenses.Name = "txtAmountForAllExpenses";
            this.txtAmountForAllExpenses.ReadOnly = true;
            this.txtAmountForAllExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountForAllExpenses.Size = new System.Drawing.Size(327, 36);
            this.txtAmountForAllExpenses.TabIndex = 346;
            this.txtAmountForAllExpenses.Text = "0";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(1067, 621);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(315, 37);
            this.label1.TabIndex = 355;
            this.label1.Text = "و لم يتم احتساب الضرائب والخصومات   \r\n";
            // 
            // iconButton1
            // 
            this.iconButton1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.iconButton1.BackColor = System.Drawing.Color.RoyalBlue;
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.iconButton1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold);
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 32;
            this.iconButton1.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.iconButton1.Location = new System.Drawing.Point(2, 83);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(53, 42);
            this.iconButton1.TabIndex = 358;
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // frmListSections
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSize = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1444, 661);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAmountForAllExpenses);
            this.Controls.Add(this.chInThisYear);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.dgvSection);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmListSections";
            this.Load += new System.EventHandler(this.frmListSections_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSection)).EndInit();
            this.cmSections.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.DataGridView dgvSection;
        private System.Windows.Forms.ContextMenuStrip cmSections;
        private System.Windows.Forms.ToolStripMenuItem ToolcmAddEmployee;
        private System.Windows.Forms.ToolStripMenuItem ToolEditEmployee;
        private System.Windows.Forms.ToolStripMenuItem ToolcmDeleteEmployee;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.CheckBox chInThisYear;
        private System.Windows.Forms.TextBox txtAmountForAllExpenses;
        private System.Windows.Forms.ToolStripMenuItem ToolSectionOrders;
        private System.Windows.Forms.ToolStripMenuItem ToolListExpensesCustodyBySection;
        private System.Windows.Forms.ToolStripMenuItem ToolGetAllSectionSales;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Label label1;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}