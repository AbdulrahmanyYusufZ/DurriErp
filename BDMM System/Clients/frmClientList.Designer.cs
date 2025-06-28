namespace BDMM_System
{
    partial class frmClientList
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
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cmClient = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmCustomerAccountStatementByDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolcmCustomerAccountStatement = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolClientPurchases = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolAddClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolClientListDeleted = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.cbClientType = new System.Windows.Forms.ComboBox();
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.cmClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(228, 593);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 141;
            this.lblRecordsCount.Text = "??";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(88, 587);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(131, 30);
            this.label2.TabIndex = 140;
            this.label2.Text = "# Records:";
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFilterBy.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbFilterBy.ForeColor = System.Drawing.Color.Black;
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "الكل",
            "ID",
            "الاسم",
            "تصنيف العميل",
            "رقم التليفون"});
            this.cbFilterBy.Location = new System.Drawing.Point(616, 2);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 139;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(577, 68);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 138;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cmClient
            // 
            this.cmClient.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmClient.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmCustomerAccountStatementByDetails,
            this.toolStripSeparator4,
            this.ToolcmCustomerAccountStatement,
            this.toolStripSeparator3,
            this.ToolClientPurchases,
            this.toolStripSeparator2,
            this.ToolAddClient,
            this.ToolcmEditClient,
            this.ToolDeleteClient,
            this.ToolShowClientInfo,
            this.toolStripSeparator1,
            this.ToolClientListDeleted});
            this.cmClient.Name = "cmEmployee";
            this.cmClient.Size = new System.Drawing.Size(259, 268);
            // 
            // ToolcmCustomerAccountStatementByDetails
            // 
            this.ToolcmCustomerAccountStatementByDetails.Image = global::BDMM_System.Properties.Resources.AccountStatement;
            this.ToolcmCustomerAccountStatementByDetails.Name = "ToolcmCustomerAccountStatementByDetails";
            this.ToolcmCustomerAccountStatementByDetails.Size = new System.Drawing.Size(258, 30);
            this.ToolcmCustomerAccountStatementByDetails.Tag = "2";
            this.ToolcmCustomerAccountStatementByDetails.Text = "كشف حساب العميل مفصل";
            this.ToolcmCustomerAccountStatementByDetails.Click += new System.EventHandler(this.ToolcmCustomerAccountStatementByDetails_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(255, 6);
            // 
            // ToolcmCustomerAccountStatement
            // 
            this.ToolcmCustomerAccountStatement.Image = global::BDMM_System.Properties.Resources.AccountStatement;
            this.ToolcmCustomerAccountStatement.Name = "ToolcmCustomerAccountStatement";
            this.ToolcmCustomerAccountStatement.Size = new System.Drawing.Size(258, 30);
            this.ToolcmCustomerAccountStatement.Tag = "2";
            this.ToolcmCustomerAccountStatement.Text = "كشف حساب العميل";
            this.ToolcmCustomerAccountStatement.Click += new System.EventHandler(this.ToolcmCustomerAccountStatement_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(255, 6);
            // 
            // ToolClientPurchases
            // 
            this.ToolClientPurchases.Image = global::BDMM_System.Properties.Resources.ClientPurchases;
            this.ToolClientPurchases.Name = "ToolClientPurchases";
            this.ToolClientPurchases.Size = new System.Drawing.Size(258, 30);
            this.ToolClientPurchases.Tag = "2";
            this.ToolClientPurchases.Text = "مشتريات العميل";
            this.ToolClientPurchases.Click += new System.EventHandler(this.ToolClientPurchases_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(255, 6);
            // 
            // ToolAddClient
            // 
            this.ToolAddClient.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolAddClient.Name = "ToolAddClient";
            this.ToolAddClient.Size = new System.Drawing.Size(258, 30);
            this.ToolAddClient.Text = "اضافة عميل جديد";
            this.ToolAddClient.Click += new System.EventHandler(this.ToolAddClient_Click);
            // 
            // ToolcmEditClient
            // 
            this.ToolcmEditClient.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditClient.Name = "ToolcmEditClient";
            this.ToolcmEditClient.Size = new System.Drawing.Size(258, 30);
            this.ToolcmEditClient.Text = "تعديل بيانات العميل";
            this.ToolcmEditClient.Click += new System.EventHandler(this.ToolcmEditClient_Click);
            // 
            // ToolDeleteClient
            // 
            this.ToolDeleteClient.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteClient.Name = "ToolDeleteClient";
            this.ToolDeleteClient.Size = new System.Drawing.Size(258, 30);
            this.ToolDeleteClient.Text = "حذف العميل";
            this.ToolDeleteClient.Click += new System.EventHandler(this.ToolDeleteClient_Click);
            // 
            // ToolShowClientInfo
            // 
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.Client;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Size = new System.Drawing.Size(258, 30);
            this.ToolShowClientInfo.Text = "معلومات العميل";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(255, 6);
            // 
            // ToolClientListDeleted
            // 
            this.ToolClientListDeleted.Image = global::BDMM_System.Properties.Resources.delete;
            this.ToolClientListDeleted.Name = "ToolClientListDeleted";
            this.ToolClientListDeleted.Size = new System.Drawing.Size(258, 30);
            this.ToolClientListDeleted.Text = "قائمة العملاء المحذوفين";
            this.ToolClientListDeleted.Click += new System.EventHandler(this.ToolClientListDeleted_Click);
            // 
            // dgvClients
            // 
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.AllowUserToDeleteRows = false;
            this.dgvClients.AllowUserToResizeColumns = false;
            this.dgvClients.AllowUserToResizeRows = false;
            this.dgvClients.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvClients.BackgroundColor = System.Drawing.Color.White;
            this.dgvClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClients.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvClients.ColumnHeadersHeight = 33;
            this.dgvClients.ContextMenuStrip = this.cmClient;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvClients.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvClients.EnableHeadersVisualStyles = false;
            this.dgvClients.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvClients.Location = new System.Drawing.Point(67, 122);
            this.dgvClients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.ReadOnly = true;
            this.dgvClients.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvClients.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClients.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvClients.RowHeadersVisible = false;
            this.dgvClients.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvClients.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClients.Size = new System.Drawing.Size(1331, 447);
            this.dgvClients.TabIndex = 142;
            this.dgvClients.DoubleClick += new System.EventHandler(this.dgvClients_DoubleClick);
            this.dgvClients.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvClients_KeyDown);
            // 
            // cbClientType
            // 
            this.cbClientType.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbClientType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbClientType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClientType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbClientType.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbClientType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbClientType.FormattingEnabled = true;
            this.cbClientType.Items.AddRange(new object[] {
            "الكل"});
            this.cbClientType.Location = new System.Drawing.Point(664, 65);
            this.cbClientType.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbClientType.Name = "cbClientType";
            this.cbClientType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbClientType.Size = new System.Drawing.Size(155, 38);
            this.cbClientType.TabIndex = 143;
            this.cbClientType.Visible = false;
            this.cbClientType.SelectedIndexChanged += new System.EventHandler(this.cbClientType_SelectedIndexChanged);
            // 
            // txtPageNumber
            // 
            this.txtPageNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.Enabled = false;
            this.txtPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Location = new System.Drawing.Point(664, 587);
            this.txtPageNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtPageNumber.Multiline = true;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            this.txtPageNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPageNumber.Size = new System.Drawing.Size(103, 36);
            this.txtPageNumber.TabIndex = 156;
            this.txtPageNumber.Text = "1";
            this.txtPageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPageNumber.Visible = false;
            // 
            // cbPageOrAll
            // 
            this.cbPageOrAll.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbPageOrAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPageOrAll.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageOrAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPageOrAll.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbPageOrAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbPageOrAll.FormattingEnabled = true;
            this.cbPageOrAll.Items.AddRange(new object[] {
            "افتراضي",
            "الكل"});
            this.cbPageOrAll.Location = new System.Drawing.Point(93, 66);
            this.cbPageOrAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPageOrAll.Size = new System.Drawing.Size(103, 38);
            this.cbPageOrAll.TabIndex = 157;
            this.cbPageOrAll.Visible = false;
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged);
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
            this.btnNext.Location = new System.Drawing.Point(552, 583);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNext.Size = new System.Drawing.Size(103, 36);
            this.btnNext.TabIndex = 155;
            this.btnNext.Text = "التالي";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Visible = false;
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
            this.btnPrevious.Location = new System.Drawing.Point(776, 583);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevious.Size = new System.Drawing.Size(103, 36);
            this.btnPrevious.TabIndex = 154;
            this.btnPrevious.Text = "السابق";
            this.btnPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Visible = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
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
            this.iconButton1.Location = new System.Drawing.Point(1344, 73);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(53, 42);
            this.iconButton1.TabIndex = 357;
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // frmClientList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1437, 625);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cbClientType);
            this.Controls.Add(this.dgvClients);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmClientList";
            this.Text = "Client List";
            this.Load += new System.EventHandler(this.frmClientList_Load);
            this.cmClient.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ContextMenuStrip cmClient;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatement;
        private System.Windows.Forms.ToolStripMenuItem ToolAddClient;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditClient;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteClient;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ComboBox cbClientType;
        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnNext;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.ToolStripMenuItem ToolClientListDeleted;
        private System.Windows.Forms.ToolStripMenuItem ToolClientPurchases;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatementByDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}