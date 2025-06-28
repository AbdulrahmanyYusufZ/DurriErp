namespace BDMM_System
{
    partial class frmVacationsHistory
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
            this.dgvVacationsRecord = new System.Windows.Forms.DataGridView();
            this.cmVacationsHistory = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cbPositionType = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacationsRecord)).BeginInit();
            this.cmVacationsHistory.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvVacationsRecord
            // 
            this.dgvVacationsRecord.AllowUserToAddRows = false;
            this.dgvVacationsRecord.AllowUserToDeleteRows = false;
            this.dgvVacationsRecord.AllowUserToResizeColumns = false;
            this.dgvVacationsRecord.AllowUserToResizeRows = false;
            this.dgvVacationsRecord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvVacationsRecord.BackgroundColor = System.Drawing.Color.White;
            this.dgvVacationsRecord.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvVacationsRecord.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVacationsRecord.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvVacationsRecord.ColumnHeadersHeight = 33;
            this.dgvVacationsRecord.ContextMenuStrip = this.cmVacationsHistory;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvVacationsRecord.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvVacationsRecord.EnableHeadersVisualStyles = false;
            this.dgvVacationsRecord.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvVacationsRecord.Location = new System.Drawing.Point(44, 99);
            this.dgvVacationsRecord.Name = "dgvVacationsRecord";
            this.dgvVacationsRecord.ReadOnly = true;
            this.dgvVacationsRecord.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvVacationsRecord.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvVacationsRecord.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvVacationsRecord.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvVacationsRecord.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvVacationsRecord.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvVacationsRecord.Size = new System.Drawing.Size(990, 363);
            this.dgvVacationsRecord.TabIndex = 159;
            this.dgvVacationsRecord.DoubleClick += new System.EventHandler(this.dgvVacationsRecord_DoubleClick);
            // 
            // cmVacationsHistory
            // 
            this.cmVacationsHistory.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmVacationsHistory.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolShowClientInfo});
            this.cmVacationsHistory.Name = "cmEmployee";
            this.cmVacationsHistory.Size = new System.Drawing.Size(173, 34);
            // 
            // ToolShowClientInfo
            // 
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.user__8_;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Size = new System.Drawing.Size(172, 30);
            this.ToolShowClientInfo.Text = "معلومات الموظف";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // cbPageOrAll
            // 
            this.cbPageOrAll.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbPageOrAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPageOrAll.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageOrAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPageOrAll.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbPageOrAll.FormattingEnabled = true;
            this.cbPageOrAll.Items.AddRange(new object[] {
            "افتراضي",
            "الكل"});
            this.cbPageOrAll.Location = new System.Drawing.Point(151, 53);
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPageOrAll.Size = new System.Drawing.Size(78, 33);
            this.cbPageOrAll.TabIndex = 166;
            this.cbPageOrAll.Visible = false;
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(208, 483);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 165;
            this.lblRecordsCount.Text = "??";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(107, 478);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 164;
            this.label2.Text = "# Records:";
            // 
            // txtPageNumber
            // 
            this.txtPageNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.Enabled = false;
            this.txtPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Location = new System.Drawing.Point(505, 477);
            this.txtPageNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPageNumber.Multiline = true;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            this.txtPageNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPageNumber.Size = new System.Drawing.Size(77, 29);
            this.txtPageNumber.TabIndex = 163;
            this.txtPageNumber.Text = "1";
            this.txtPageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNext.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnNext.IconColor = System.Drawing.Color.White;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNext.IconSize = 25;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.Location = new System.Drawing.Point(414, 474);
            this.btnNext.Name = "btnNext";
            this.btnNext.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNext.Size = new System.Drawing.Size(77, 29);
            this.btnNext.TabIndex = 162;
            this.btnNext.Text = "التالي";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrevious.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnPrevious.IconColor = System.Drawing.Color.White;
            this.btnPrevious.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevious.IconSize = 25;
            this.btnPrevious.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrevious.Location = new System.Drawing.Point(582, 474);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevious.Size = new System.Drawing.Size(77, 29);
            this.btnPrevious.TabIndex = 161;
            this.btnPrevious.Text = "السابق";
            this.btnPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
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
            "الوظيفة"});
            this.cbFilterBy.Location = new System.Drawing.Point(462, 2);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(176, 33);
            this.cbFilterBy.TabIndex = 158;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(433, 55);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(245, 29);
            this.txtFilterValue.TabIndex = 157;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cbPositionType
            // 
            this.cbPositionType.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbPositionType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPositionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPositionType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPositionType.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbPositionType.FormattingEnabled = true;
            this.cbPositionType.Items.AddRange(new object[] {
            "الكل"});
            this.cbPositionType.Location = new System.Drawing.Point(498, 52);
            this.cbPositionType.Name = "cbPositionType";
            this.cbPositionType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPositionType.Size = new System.Drawing.Size(117, 33);
            this.cbPositionType.TabIndex = 160;
            this.cbPositionType.Visible = false;
            this.cbPositionType.SelectedIndexChanged += new System.EventHandler(this.cbPositionType_SelectedIndexChanged);
            // 
            // frmVacationsHistory
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 508);
            this.Controls.Add(this.dgvVacationsRecord);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbPositionType);
            this.Name = "frmVacationsHistory";
            this.Text = "frmVacationsHistory";
            this.Load += new System.EventHandler(this.frmVacationsHistory_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvVacationsRecord)).EndInit();
            this.cmVacationsHistory.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvVacationsRecord;
        private System.Windows.Forms.ContextMenuStrip cmVacationsHistory;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnNext;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ComboBox cbPositionType;
    }
}