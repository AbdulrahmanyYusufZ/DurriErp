namespace BDMM_System
{
    partial class frmBanksAccountsList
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.cmBanks = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmCustomerAccountStatement = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolAddClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteAccount = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolShowIBAN = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToollistDeletedAccounts = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolSelect = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.cbAccountType = new System.Windows.Forms.ComboBox();
            this.dgvBanks = new System.Windows.Forms.DataGridView();
            this.btnSelect = new FontAwesome.Sharp.IconButton();
            this.cmBanks.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanks)).BeginInit();
            this.SuspendLayout();
            // 
            // cmBanks
            // 
            this.cmBanks.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmBanks.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmCustomerAccountStatement,
            this.toolStripSeparator1,
            this.ToolAddClient,
            this.ToolcmEditClient,
            this.ToolDeleteAccount,
            this.toolStripSeparator2,
            this.ToolShowIBAN,
            this.toolStripSeparator3,
            this.ToollistDeletedAccounts,
            this.ToolSelect});
            this.cmBanks.Name = "cmEmployee";
            this.cmBanks.Size = new System.Drawing.Size(246, 232);
            // 
            // ToolcmCustomerAccountStatement
            // 
            this.ToolcmCustomerAccountStatement.Image = global::BDMM_System.Properties.Resources.clipboard;
            this.ToolcmCustomerAccountStatement.Name = "ToolcmCustomerAccountStatement";
            this.ToolcmCustomerAccountStatement.Size = new System.Drawing.Size(245, 30);
            this.ToolcmCustomerAccountStatement.Text = "عرض المعاملات السابقة";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(242, 6);
            // 
            // ToolAddClient
            // 
            this.ToolAddClient.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolAddClient.Name = "ToolAddClient";
            this.ToolAddClient.Size = new System.Drawing.Size(245, 30);
            this.ToolAddClient.Text = "اضافة حساب بنكي جديد";
            this.ToolAddClient.Click += new System.EventHandler(this.ToolAddClient_Click);
            // 
            // ToolcmEditClient
            // 
            this.ToolcmEditClient.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditClient.Name = "ToolcmEditClient";
            this.ToolcmEditClient.Size = new System.Drawing.Size(245, 30);
            this.ToolcmEditClient.Text = "تعديل بيانات الحساب";
            this.ToolcmEditClient.Click += new System.EventHandler(this.ToolcmEditClient_Click);
            // 
            // ToolDeleteAccount
            // 
            this.ToolDeleteAccount.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteAccount.Name = "ToolDeleteAccount";
            this.ToolDeleteAccount.Size = new System.Drawing.Size(245, 30);
            this.ToolDeleteAccount.Text = "حذف الحساب";
            this.ToolDeleteAccount.Click += new System.EventHandler(this.ToolDeleteClient_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(242, 6);
            // 
            // ToolShowIBAN
            // 
            this.ToolShowIBAN.Image = global::BDMM_System.Properties.Resources.Bank;
            this.ToolShowIBAN.Name = "ToolShowIBAN";
            this.ToolShowIBAN.Size = new System.Drawing.Size(245, 30);
            this.ToolShowIBAN.Text = "عرض IBAN";
            this.ToolShowIBAN.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(242, 6);
            // 
            // ToollistDeletedAccounts
            // 
            this.ToollistDeletedAccounts.Image = global::BDMM_System.Properties.Resources.delete;
            this.ToollistDeletedAccounts.Name = "ToollistDeletedAccounts";
            this.ToollistDeletedAccounts.Size = new System.Drawing.Size(245, 30);
            this.ToollistDeletedAccounts.Text = "قائمة الحسابات المحذوفة";
            this.ToollistDeletedAccounts.Click += new System.EventHandler(this.ToollistDeletedAccounts_Click);
            // 
            // ToolSelect
            // 
            this.ToolSelect.Image = global::BDMM_System.Properties.Resources.cursor;
            this.ToolSelect.Name = "ToolSelect";
            this.ToolSelect.Size = new System.Drawing.Size(245, 30);
            this.ToolSelect.Text = "اختيار";
            this.ToolSelect.Click += new System.EventHandler(this.ToolSelect_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(11, 583);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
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
            "الاسم",
            "رقم الحساب",
            "اسم البنك"});
            this.cbFilterBy.Location = new System.Drawing.Point(476, 15);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 159;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(437, 76);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 158;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(151, 590);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 161;
            this.lblRecordsCount.Text = "??";
            // 
            // cbAccountType
            // 
            this.cbAccountType.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbAccountType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbAccountType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbAccountType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbAccountType.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbAccountType.FormattingEnabled = true;
            this.cbAccountType.Items.AddRange(new object[] {
            "حسابات المنشأة",
            "حسابات الموظفين",
            "حسابات المودين",
            "حسابات العملاء"});
            this.cbAccountType.Location = new System.Drawing.Point(73, 74);
            this.cbAccountType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbAccountType.Name = "cbAccountType";
            this.cbAccountType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbAccountType.Size = new System.Drawing.Size(161, 38);
            this.cbAccountType.TabIndex = 164;
            this.cbAccountType.Visible = false;
            this.cbAccountType.SelectedIndexChanged += new System.EventHandler(this.cbAccountType_SelectedIndexChanged);
            // 
            // dgvBanks
            // 
            this.dgvBanks.AllowUserToAddRows = false;
            this.dgvBanks.AllowUserToDeleteRows = false;
            this.dgvBanks.AllowUserToResizeColumns = false;
            this.dgvBanks.AllowUserToResizeRows = false;
            this.dgvBanks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvBanks.BackgroundColor = System.Drawing.Color.White;
            this.dgvBanks.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBanks.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBanks.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvBanks.ColumnHeadersHeight = 33;
            this.dgvBanks.ContextMenuStrip = this.cmBanks;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBanks.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvBanks.EnableHeadersVisualStyles = false;
            this.dgvBanks.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvBanks.Location = new System.Drawing.Point(8, 123);
            this.dgvBanks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvBanks.Name = "dgvBanks";
            this.dgvBanks.ReadOnly = true;
            this.dgvBanks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvBanks.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBanks.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvBanks.RowHeadersVisible = false;
            this.dgvBanks.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvBanks.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvBanks.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBanks.Size = new System.Drawing.Size(1181, 443);
            this.dgvBanks.TabIndex = 0;
            this.dgvBanks.DoubleClick += new System.EventHandler(this.dgvBanks_DoubleClick);
            this.dgvBanks.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvBanks_KeyDown);
            // 
            // btnSelect
            // 
            this.btnSelect.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSelect.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSelect.FlatAppearance.BorderSize = 0;
            this.btnSelect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelect.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnSelect.ForeColor = System.Drawing.Color.White;
            this.btnSelect.IconChar = FontAwesome.Sharp.IconChar.CheckSquare;
            this.btnSelect.IconColor = System.Drawing.Color.White;
            this.btnSelect.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSelect.IconSize = 30;
            this.btnSelect.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSelect.Location = new System.Drawing.Point(539, 569);
            this.btnSelect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnSelect.Size = new System.Drawing.Size(112, 50);
            this.btnSelect.TabIndex = 1;
            this.btnSelect.Text = "اختيار";
            this.btnSelect.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSelect.UseVisualStyleBackColor = false;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // frmBanksAccountsList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1203, 625);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.dgvBanks);
            this.Controls.Add(this.cbAccountType);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblRecordsCount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmBanksAccountsList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmBanksList_Load);
            this.cmBanks.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBanks)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip cmBanks;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatement;
        private System.Windows.Forms.ToolStripMenuItem ToolAddClient;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditClient;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteAccount;
        private System.Windows.Forms.ToolStripMenuItem ToolShowIBAN;
        private System.Windows.Forms.ToolStripMenuItem ToollistDeletedAccounts;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ComboBox cbAccountType;
        private System.Windows.Forms.DataGridView dgvBanks;
        private System.Windows.Forms.ToolStripMenuItem ToolSelect;
        private FontAwesome.Sharp.IconButton btnSelect;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
    }
}