namespace BDMM_System
{
    partial class frmListOfCurrentTransportationsExpenses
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
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.cbOutGoingOrIncoming = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.toolOrderInformation = new System.Windows.Forms.ToolStripMenuItem();
            this.cmChecks = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolSalesInformation = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolShowDriverInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolShowSupplierInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvActivedChecks = new System.Windows.Forms.DataGridView();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.cmChecks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivedChecks)).BeginInit();
            this.SuspendLayout();
            // 
            // txtPageNumber
            // 
            this.txtPageNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.Enabled = false;
            this.txtPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Location = new System.Drawing.Point(674, 619);
            this.txtPageNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtPageNumber.Multiline = true;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            this.txtPageNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPageNumber.Size = new System.Drawing.Size(103, 36);
            this.txtPageNumber.TabIndex = 218;
            this.txtPageNumber.Text = "1";
            this.txtPageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.cbPageOrAll.Location = new System.Drawing.Point(56, 75);
            this.cbPageOrAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPageOrAll.Size = new System.Drawing.Size(103, 38);
            this.cbPageOrAll.TabIndex = 215;
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged);
            // 
            // cbOutGoingOrIncoming
            // 
            this.cbOutGoingOrIncoming.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbOutGoingOrIncoming.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbOutGoingOrIncoming.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbOutGoingOrIncoming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbOutGoingOrIncoming.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbOutGoingOrIncoming.FormattingEnabled = true;
            this.cbOutGoingOrIncoming.Items.AddRange(new object[] {
            "عمليات بيع",
            "عمليات شراء"});
            this.cbOutGoingOrIncoming.Location = new System.Drawing.Point(1193, 73);
            this.cbOutGoingOrIncoming.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbOutGoingOrIncoming.Name = "cbOutGoingOrIncoming";
            this.cbOutGoingOrIncoming.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbOutGoingOrIncoming.Size = new System.Drawing.Size(136, 38);
            this.cbOutGoingOrIncoming.TabIndex = 214;
            this.cbOutGoingOrIncoming.SelectedIndexChanged += new System.EventHandler(this.cbOutGoingOrIncoming_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(50, 627);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
            this.label2.TabIndex = 211;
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
            "المورد",
            "السيارة",
            "السائق"});
            this.cbFilterBy.Location = new System.Drawing.Point(602, 16);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 210;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(557, 73);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 209;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(185, 633);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 212;
            this.lblRecordsCount.Text = "??";
            // 
            // toolOrderInformation
            // 
            this.toolOrderInformation.Image = global::BDMM_System.Properties.Resources.payment;
            this.toolOrderInformation.Name = "toolOrderInformation";
            this.toolOrderInformation.Size = new System.Drawing.Size(190, 30);
            this.toolOrderInformation.Text = "فاتورة الشراء";
            this.toolOrderInformation.Click += new System.EventHandler(this.toolOrderInformation_Click);
            // 
            // cmChecks
            // 
            this.cmChecks.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmChecks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolOrderInformation,
            this.toolSalesInformation,
            this.ToolShowDriverInfo,
            this.toolStripSeparator1,
            this.ToolShowSupplierInfo,
            this.toolStripSeparator2,
            this.ToolShowClientInfo});
            this.cmChecks.Name = "cmEmployee";
            this.cmChecks.Size = new System.Drawing.Size(191, 166);
            // 
            // toolSalesInformation
            // 
            this.toolSalesInformation.Image = global::BDMM_System.Properties.Resources.payment;
            this.toolSalesInformation.Name = "toolSalesInformation";
            this.toolSalesInformation.Size = new System.Drawing.Size(190, 30);
            this.toolSalesInformation.Text = "فاتورة البيع";
            this.toolSalesInformation.Click += new System.EventHandler(this.toolSalesInformation_Click);
            // 
            // ToolShowDriverInfo
            // 
            this.ToolShowDriverInfo.Image = global::BDMM_System.Properties.Resources.user__8_;
            this.ToolShowDriverInfo.Name = "ToolShowDriverInfo";
            this.ToolShowDriverInfo.Size = new System.Drawing.Size(190, 30);
            this.ToolShowDriverInfo.Text = "معلومات السائق";
            this.ToolShowDriverInfo.Click += new System.EventHandler(this.ToolShowDriverInfo_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(187, 6);
            // 
            // ToolShowSupplierInfo
            // 
            this.ToolShowSupplierInfo.Image = global::BDMM_System.Properties.Resources.Supplier;
            this.ToolShowSupplierInfo.Name = "ToolShowSupplierInfo";
            this.ToolShowSupplierInfo.Size = new System.Drawing.Size(190, 30);
            this.ToolShowSupplierInfo.Text = "معلومات المورد";
            this.ToolShowSupplierInfo.Click += new System.EventHandler(this.ToolShowSupplierInfo_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(187, 6);
            // 
            // ToolShowClientInfo
            // 
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.Client;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Size = new System.Drawing.Size(190, 30);
            this.ToolShowClientInfo.Text = "معلومات العميل";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // dgvActivedChecks
            // 
            this.dgvActivedChecks.AllowUserToAddRows = false;
            this.dgvActivedChecks.AllowUserToDeleteRows = false;
            this.dgvActivedChecks.AllowUserToResizeColumns = false;
            this.dgvActivedChecks.AllowUserToResizeRows = false;
            this.dgvActivedChecks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvActivedChecks.BackgroundColor = System.Drawing.Color.White;
            this.dgvActivedChecks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvActivedChecks.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActivedChecks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvActivedChecks.ColumnHeadersHeight = 33;
            this.dgvActivedChecks.ContextMenuStrip = this.cmChecks;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvActivedChecks.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvActivedChecks.EnableHeadersVisualStyles = false;
            this.dgvActivedChecks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvActivedChecks.Location = new System.Drawing.Point(56, 141);
            this.dgvActivedChecks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvActivedChecks.Name = "dgvActivedChecks";
            this.dgvActivedChecks.ReadOnly = true;
            this.dgvActivedChecks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvActivedChecks.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvActivedChecks.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvActivedChecks.RowHeadersVisible = false;
            this.dgvActivedChecks.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvActivedChecks.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvActivedChecks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivedChecks.Size = new System.Drawing.Size(1275, 447);
            this.dgvActivedChecks.TabIndex = 213;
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
            this.btnPrevious.Location = new System.Drawing.Point(786, 617);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevious.Size = new System.Drawing.Size(103, 36);
            this.btnPrevious.TabIndex = 216;
            this.btnPrevious.Text = "السابق";
            this.btnPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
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
            this.btnNext.Location = new System.Drawing.Point(562, 615);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNext.Size = new System.Drawing.Size(103, 36);
            this.btnNext.TabIndex = 217;
            this.btnNext.Text = "التالي";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // frmListOfCurrentTransportationsExpenses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1437, 692);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.cbOutGoingOrIncoming);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.dgvActivedChecks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmListOfCurrentTransportationsExpenses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmListOfCurrentTransportationsExpenses_Load);
            this.cmChecks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivedChecks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.ComboBox cbOutGoingOrIncoming;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ToolStripMenuItem ToolShowSupplierInfo;
        private FontAwesome.Sharp.IconButton btnNext;
        private System.Windows.Forms.ToolStripMenuItem toolSalesInformation;
        private System.Windows.Forms.ToolStripMenuItem toolOrderInformation;
        private System.Windows.Forms.ContextMenuStrip cmChecks;
        private System.Windows.Forms.DataGridView dgvActivedChecks;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ToolStripMenuItem ToolShowDriverInfo;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
    }
}