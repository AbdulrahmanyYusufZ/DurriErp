namespace BDMM_System
{
    partial class frmShowListActivedChecks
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
            this.dgvActivedChecks = new System.Windows.Forms.DataGridView();
            this.cmChecks = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolCheckInformation = new System.Windows.Forms.ToolStripMenuItem();
            this.toolIncomingCheckInformation = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolAddNewCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolReceiveAcheck = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditCheckIncoming = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolExcutePaymentCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolExcutePaymentCheckIncoming = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolDeleteCheck = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteCheckIncoming = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolShowSupplierInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.cbOutGoingOrIncoming = new System.Windows.Forms.ComboBox();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivedChecks)).BeginInit();
            this.cmChecks.SuspendLayout();
            this.SuspendLayout();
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
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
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
            this.dgvActivedChecks.Location = new System.Drawing.Point(12, 128);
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
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvActivedChecks.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvActivedChecks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvActivedChecks.Size = new System.Drawing.Size(1054, 363);
            this.dgvActivedChecks.TabIndex = 162;
            this.dgvActivedChecks.DoubleClick += new System.EventHandler(this.dgvActivedChecks_DoubleClick);
            // 
            // cmChecks
            // 
            this.cmChecks.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmChecks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolCheckInformation,
            this.toolIncomingCheckInformation,
            this.toolStripSeparator1,
            this.toolAddNewCheck,
            this.ToolReceiveAcheck,
            this.ToolcmEditCheck,
            this.ToolcmEditCheckIncoming,
            this.toolStripSeparator2,
            this.ToolExcutePaymentCheck,
            this.ToolExcutePaymentCheckIncoming,
            this.toolStripSeparator3,
            this.ToolDeleteCheck,
            this.ToolDeleteCheckIncoming,
            this.toolStripSeparator4,
            this.ToolShowSupplierInfo,
            this.ToolShowClientInfo});
            this.cmChecks.Name = "cmEmployee";
            this.cmChecks.Size = new System.Drawing.Size(178, 388);
            // 
            // toolCheckInformation
            // 
            this.toolCheckInformation.Image = global::BDMM_System.Properties.Resources.document_Paper;
            this.toolCheckInformation.Name = "toolCheckInformation";
            this.toolCheckInformation.Size = new System.Drawing.Size(177, 30);
            this.toolCheckInformation.Text = "معلومات الشيك";
            this.toolCheckInformation.Click += new System.EventHandler(this.toolCheckInformation_Click);
            // 
            // toolIncomingCheckInformation
            // 
            this.toolIncomingCheckInformation.Image = global::BDMM_System.Properties.Resources.document_Paper;
            this.toolIncomingCheckInformation.Name = "toolIncomingCheckInformation";
            this.toolIncomingCheckInformation.Size = new System.Drawing.Size(177, 30);
            this.toolIncomingCheckInformation.Text = "معلومات الشيك";
            this.toolIncomingCheckInformation.Click += new System.EventHandler(this.toolIncomingCheckInformation_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(174, 6);
            // 
            // toolAddNewCheck
            // 
            this.toolAddNewCheck.Image = global::BDMM_System.Properties.Resources.add;
            this.toolAddNewCheck.Name = "toolAddNewCheck";
            this.toolAddNewCheck.Size = new System.Drawing.Size(177, 30);
            this.toolAddNewCheck.Text = "اصدار شيك جديد";
            this.toolAddNewCheck.Click += new System.EventHandler(this.toolAddNewCheck_Click);
            // 
            // ToolReceiveAcheck
            // 
            this.ToolReceiveAcheck.Image = global::BDMM_System.Properties.Resources.received;
            this.ToolReceiveAcheck.Name = "ToolReceiveAcheck";
            this.ToolReceiveAcheck.Size = new System.Drawing.Size(177, 30);
            this.ToolReceiveAcheck.Text = "استلام شيك";
            this.ToolReceiveAcheck.Click += new System.EventHandler(this.ToolReceiveAcheck_Click);
            // 
            // ToolcmEditCheck
            // 
            this.ToolcmEditCheck.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditCheck.Name = "ToolcmEditCheck";
            this.ToolcmEditCheck.Size = new System.Drawing.Size(177, 30);
            this.ToolcmEditCheck.Text = "تعديل بيانات الشيك";
            this.ToolcmEditCheck.Click += new System.EventHandler(this.ToolcmEditCheck_Click);
            // 
            // ToolcmEditCheckIncoming
            // 
            this.ToolcmEditCheckIncoming.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditCheckIncoming.Name = "ToolcmEditCheckIncoming";
            this.ToolcmEditCheckIncoming.Size = new System.Drawing.Size(177, 30);
            this.ToolcmEditCheckIncoming.Text = "تعديل بيانات الشيك";
            this.ToolcmEditCheckIncoming.Click += new System.EventHandler(this.ToolcmEditCheckIncoming_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(174, 6);
            // 
            // ToolExcutePaymentCheck
            // 
            this.ToolExcutePaymentCheck.Image = global::BDMM_System.Properties.Resources.money__3_;
            this.ToolExcutePaymentCheck.Name = "ToolExcutePaymentCheck";
            this.ToolExcutePaymentCheck.Size = new System.Drawing.Size(177, 30);
            this.ToolExcutePaymentCheck.Text = "صرف الشيك";
            this.ToolExcutePaymentCheck.Click += new System.EventHandler(this.ToolExcutePaymentCheck_Click);
            // 
            // ToolExcutePaymentCheckIncoming
            // 
            this.ToolExcutePaymentCheckIncoming.Image = global::BDMM_System.Properties.Resources.money__3_;
            this.ToolExcutePaymentCheckIncoming.Name = "ToolExcutePaymentCheckIncoming";
            this.ToolExcutePaymentCheckIncoming.Size = new System.Drawing.Size(177, 30);
            this.ToolExcutePaymentCheckIncoming.Text = "صرف الشيك";
            this.ToolExcutePaymentCheckIncoming.Click += new System.EventHandler(this.ToolExcutePaymentCheckIncoming_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(174, 6);
            // 
            // ToolDeleteCheck
            // 
            this.ToolDeleteCheck.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteCheck.Name = "ToolDeleteCheck";
            this.ToolDeleteCheck.Size = new System.Drawing.Size(177, 30);
            this.ToolDeleteCheck.Text = "حذف الشيك";
            this.ToolDeleteCheck.Click += new System.EventHandler(this.ToolDeleteCheck_Click);
            // 
            // ToolDeleteCheckIncoming
            // 
            this.ToolDeleteCheckIncoming.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteCheckIncoming.Name = "ToolDeleteCheckIncoming";
            this.ToolDeleteCheckIncoming.Size = new System.Drawing.Size(177, 30);
            this.ToolDeleteCheckIncoming.Text = "حذف الشيك";
            this.ToolDeleteCheckIncoming.Click += new System.EventHandler(this.ToolDeleteCheckIncoming_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(174, 6);
            // 
            // ToolShowSupplierInfo
            // 
            this.ToolShowSupplierInfo.Image = global::BDMM_System.Properties.Resources.Supplier;
            this.ToolShowSupplierInfo.Name = "ToolShowSupplierInfo";
            this.ToolShowSupplierInfo.Size = new System.Drawing.Size(177, 30);
            this.ToolShowSupplierInfo.Text = "معلومات المورد";
            this.ToolShowSupplierInfo.Click += new System.EventHandler(this.ToolShowSupplierInfo_Click);
            // 
            // ToolShowClientInfo
            // 
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.Client;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Size = new System.Drawing.Size(177, 30);
            this.ToolShowClientInfo.Text = "معلومات العميل";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(43, 523);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 160;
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
            "رقم الشيك",
            "البنك",
            "المورد",
            "الموظف"});
            this.cbFilterBy.Location = new System.Drawing.Point(494, 26);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(176, 33);
            this.cbFilterBy.TabIndex = 159;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(460, 73);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(245, 29);
            this.txtFilterValue.TabIndex = 158;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(144, 528);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 161;
            this.lblRecordsCount.Text = "??";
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
            "شيكات واردة",
            "شيكات صادرة"});
            this.cbOutGoingOrIncoming.Location = new System.Drawing.Point(940, 74);
            this.cbOutGoingOrIncoming.Name = "cbOutGoingOrIncoming";
            this.cbOutGoingOrIncoming.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbOutGoingOrIncoming.Size = new System.Drawing.Size(103, 33);
            this.cbOutGoingOrIncoming.TabIndex = 168;
            this.cbOutGoingOrIncoming.SelectedIndexChanged += new System.EventHandler(this.cbCheckType_SelectedIndexChanged);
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
            this.cbPageOrAll.Location = new System.Drawing.Point(47, 74);
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPageOrAll.Size = new System.Drawing.Size(78, 33);
            this.cbPageOrAll.TabIndex = 195;
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged_1);
            // 
            // txtPageNumber
            // 
            this.txtPageNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.Enabled = false;
            this.txtPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Location = new System.Drawing.Point(544, 516);
            this.txtPageNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPageNumber.Multiline = true;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            this.txtPageNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPageNumber.Size = new System.Drawing.Size(77, 29);
            this.txtPageNumber.TabIndex = 198;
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
            this.btnNext.Location = new System.Drawing.Point(460, 513);
            this.btnNext.Name = "btnNext";
            this.btnNext.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNext.Size = new System.Drawing.Size(77, 29);
            this.btnNext.TabIndex = 197;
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
            this.btnPrevious.Location = new System.Drawing.Point(628, 515);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevious.Size = new System.Drawing.Size(77, 29);
            this.btnPrevious.TabIndex = 196;
            this.btnPrevious.Text = "السابق";
            this.btnPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // frmShowListActivedChecks
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 559);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.cbOutGoingOrIncoming);
            this.Controls.Add(this.dgvActivedChecks);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblRecordsCount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmShowListActivedChecks";
            this.Load += new System.EventHandler(this.frmShowListActivedChecks_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivedChecks)).EndInit();
            this.cmChecks.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvActivedChecks;
        private System.Windows.Forms.ContextMenuStrip cmChecks;
        private System.Windows.Forms.ToolStripMenuItem toolAddNewCheck;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditCheck;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteCheck;
        private System.Windows.Forms.ToolStripMenuItem ToolShowSupplierInfo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ToolStripMenuItem toolCheckInformation;
        private System.Windows.Forms.ComboBox cbOutGoingOrIncoming;
        private System.Windows.Forms.ToolStripMenuItem ToolExcutePaymentCheck;
        private System.Windows.Forms.ToolStripMenuItem ToolReceiveAcheck;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ToolStripMenuItem ToolExcutePaymentCheckIncoming;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditCheckIncoming;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteCheckIncoming;
        private System.Windows.Forms.ToolStripMenuItem toolIncomingCheckInformation;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnNext;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
    }
}