namespace BDMM_System
{
    partial class frmGetAllSectionSales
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
            this.cmSales = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmCustomerAccountStatement = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolShowUserInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.chInThisYear = new System.Windows.Forms.CheckBox();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSection)).BeginInit();
            this.cmSales.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(103, 478);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 357;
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
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvSection.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvSection.ColumnHeadersHeight = 33;
            this.dgvSection.ContextMenuStrip = this.cmSales;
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
            this.dgvSection.Location = new System.Drawing.Point(12, 98);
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvSection.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvSection.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSection.Size = new System.Drawing.Size(889, 363);
            this.dgvSection.TabIndex = 355;
            // 
            // cmSales
            // 
            this.cmSales.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmSales.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmCustomerAccountStatement,
            this.toolStripSeparator1,
            this.ToolShowUserInfo,
            this.ToolShowClientInfo});
            this.cmSales.Name = "cmEmployee";
            this.cmSales.Size = new System.Drawing.Size(157, 100);
            // 
            // ToolcmCustomerAccountStatement
            // 
            this.ToolcmCustomerAccountStatement.Image = global::BDMM_System.Properties.Resources.invoice;
            this.ToolcmCustomerAccountStatement.Name = "ToolcmCustomerAccountStatement";
            this.ToolcmCustomerAccountStatement.Size = new System.Drawing.Size(156, 30);
            this.ToolcmCustomerAccountStatement.Text = "الفاتورة";
            this.ToolcmCustomerAccountStatement.Click += new System.EventHandler(this.ToolcmCustomerAccountStatement_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(153, 6);
            // 
            // ToolShowUserInfo
            // 
            this.ToolShowUserInfo.Image = global::BDMM_System.Properties.Resources.user__8_;
            this.ToolShowUserInfo.Name = "ToolShowUserInfo";
            this.ToolShowUserInfo.Size = new System.Drawing.Size(156, 30);
            this.ToolShowUserInfo.Text = "بيانات الموظف";
            this.ToolShowUserInfo.Click += new System.EventHandler(this.ToolShowUserInfo_Click);
            // 
            // ToolShowClientInfo
            // 
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.Client;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Size = new System.Drawing.Size(156, 30);
            this.ToolShowClientInfo.Text = "بيانات العميل";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // chInThisYear
            // 
            this.chInThisYear.AutoSize = true;
            this.chInThisYear.Checked = true;
            this.chInThisYear.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chInThisYear.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.chInThisYear.ForeColor = System.Drawing.Color.DimGray;
            this.chInThisYear.Location = new System.Drawing.Point(794, 57);
            this.chInThisYear.Name = "chInThisYear";
            this.chInThisYear.Size = new System.Drawing.Size(132, 35);
            this.chInThisYear.TabIndex = 360;
            this.chInThisYear.Text = "خلال هذا العام  ";
            this.chInThisYear.UseVisualStyleBackColor = true;
            this.chInThisYear.CheckedChanged += new System.EventHandler(this.chInThisYear_CheckedChanged);
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFilterBy.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "الكل",
            "ID",
            "العميل",
            "المخزن",
            "الموظف"});
            this.cbFilterBy.Location = new System.Drawing.Point(391, 3);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(176, 29);
            this.cbFilterBy.TabIndex = 359;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(360, 47);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(245, 29);
            this.txtFilterValue.TabIndex = 358;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(2, 473);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 356;
            this.label2.Text = "# Records:";
            // 
            // frmGetAllSectionSales
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(913, 531);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.dgvSection);
            this.Controls.Add(this.chInThisYear);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmGetAllSectionSales";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmGetAllSectionSales_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSection)).EndInit();
            this.cmSales.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.DataGridView dgvSection;
        private System.Windows.Forms.CheckBox chInThisYear;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ContextMenuStrip cmSales;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatement;
        private System.Windows.Forms.ToolStripMenuItem ToolShowUserInfo;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}