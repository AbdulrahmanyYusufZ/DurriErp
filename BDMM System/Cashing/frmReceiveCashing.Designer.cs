namespace BDMM_System
{
    partial class frmReceiveCashing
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
            this.rbFromClient = new System.Windows.Forms.RadioButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbFromSupplier = new System.Windows.Forms.RadioButton();
            this.rbPersonalTransfer = new System.Windows.Forms.RadioButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.lbUserName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.txtFromPersonName = new System.Windows.Forms.TextBox();
            this.lbFromPersonName = new System.Windows.Forms.Label();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbNameBank = new System.Windows.Forms.Label();
            this.lbAmountTreasuryTo = new System.Windows.Forms.Label();
            this.cmToTreasurys = new System.Windows.Forms.ComboBox();
            this.lbToTreasurys = new System.Windows.Forms.Label();
            this.lbAmountCashFromHardText = new System.Windows.Forms.Label();
            this.btnGetSupplierName = new FontAwesome.Sharp.IconButton();
            this.txtFromSupplier = new System.Windows.Forms.TextBox();
            this.lbFromSupplier = new System.Windows.Forms.Label();
            this.lbAmountOnSupplier = new System.Windows.Forms.Label();
            this.lbBalance = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // rbFromClient
            // 
            this.rbFromClient.AutoSize = true;
            this.rbFromClient.Checked = true;
            this.rbFromClient.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbFromClient.ForeColor = System.Drawing.Color.Blue;
            this.rbFromClient.Location = new System.Drawing.Point(451, 13);
            this.rbFromClient.Name = "rbFromClient";
            this.rbFromClient.Size = new System.Drawing.Size(83, 33);
            this.rbFromClient.TabIndex = 0;
            this.rbFromClient.TabStop = true;
            this.rbFromClient.Text = "من عميل";
            this.rbFromClient.UseVisualStyleBackColor = true;
            this.rbFromClient.CheckedChanged += new System.EventHandler(this.rbFromClient_CheckedChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbFromSupplier);
            this.groupBox2.Controls.Add(this.rbPersonalTransfer);
            this.groupBox2.Controls.Add(this.rbFromClient);
            this.groupBox2.Location = new System.Drawing.Point(98, 69);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(544, 52);
            this.groupBox2.TabIndex = 444;
            this.groupBox2.TabStop = false;
            // 
            // rbFromSupplier
            // 
            this.rbFromSupplier.AutoSize = true;
            this.rbFromSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbFromSupplier.ForeColor = System.Drawing.Color.Brown;
            this.rbFromSupplier.Location = new System.Drawing.Point(14, 13);
            this.rbFromSupplier.Name = "rbFromSupplier";
            this.rbFromSupplier.Size = new System.Drawing.Size(230, 33);
            this.rbFromSupplier.TabIndex = 2;
            this.rbFromSupplier.Text = "استقبال من مورد ( مصاريف النقل )";
            this.rbFromSupplier.UseVisualStyleBackColor = true;
            this.rbFromSupplier.CheckedChanged += new System.EventHandler(this.rbFromSupplier_CheckedChanged);
            // 
            // rbPersonalTransfer
            // 
            this.rbPersonalTransfer.AutoSize = true;
            this.rbPersonalTransfer.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbPersonalTransfer.ForeColor = System.Drawing.Color.Green;
            this.rbPersonalTransfer.Location = new System.Drawing.Point(290, 13);
            this.rbPersonalTransfer.Name = "rbPersonalTransfer";
            this.rbPersonalTransfer.Size = new System.Drawing.Size(115, 33);
            this.rbPersonalTransfer.TabIndex = 1;
            this.rbPersonalTransfer.Text = "تحويل شخصي";
            this.rbPersonalTransfer.UseVisualStyleBackColor = true;
            this.rbPersonalTransfer.CheckedChanged += new System.EventHandler(this.rbPersonalTransfer_CheckedChanged);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(318, 350);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 35);
            this.btnSave.TabIndex = 440;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbUserName
            // 
            this.lbUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbUserName.ForeColor = System.Drawing.Color.Maroon;
            this.lbUserName.Location = new System.Drawing.Point(553, 279);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(89, 32);
            this.lbUserName.TabIndex = 439;
            this.lbUserName.Text = "محمد صلاح";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(672, 280);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 31);
            this.label2.TabIndex = 438;
            this.label2.Text = "الموظف المستلم";
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(9, 267);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(45, 23);
            this.label26.TabIndex = 436;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(298, 220);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 31);
            this.label14.TabIndex = 437;
            this.label14.Text = "ملاحظات";
            // 
            // txtNoteCheak
            // 
            this.txtNoteCheak.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteCheak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteCheak.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteCheak.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteCheak.Location = new System.Drawing.Point(12, 211);
            this.txtNoteCheak.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNoteCheak.MaxLength = 200;
            this.txtNoteCheak.Multiline = true;
            this.txtNoteCheak.Name = "txtNoteCheak";
            this.txtNoteCheak.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteCheak.Size = new System.Drawing.Size(286, 55);
            this.txtNoteCheak.TabIndex = 435;
            this.txtNoteCheak.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.Green;
            this.label25.Location = new System.Drawing.Point(312, 142);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 31);
            this.label25.TabIndex = 434;
            this.label25.Text = "المبلغ";
            // 
            // txtAmount
            // 
            this.txtAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmount.Location = new System.Drawing.Point(13, 144);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmount.MaxLength = 13;
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmount.Size = new System.Drawing.Size(286, 28);
            this.txtAmount.TabIndex = 433;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // btnSearchName
            // 
            this.btnSearchName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearchName.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnSearchName.FlatAppearance.BorderSize = 0;
            this.btnSearchName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchName.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnSearchName.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnSearchName.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnSearchName.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnSearchName.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSearchName.IconSize = 25;
            this.btnSearchName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchName.Location = new System.Drawing.Point(384, 144);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(30, 28);
            this.btnSearchName.TabIndex = 429;
            this.btnSearchName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchName.UseVisualStyleBackColor = false;
            this.btnSearchName.Click += new System.EventHandler(this.btnSearchName_Click);
            // 
            // txtFromPersonName
            // 
            this.txtFromPersonName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromPersonName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromPersonName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromPersonName.Enabled = false;
            this.txtFromPersonName.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromPersonName.Location = new System.Drawing.Point(419, 144);
            this.txtFromPersonName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromPersonName.Multiline = true;
            this.txtFromPersonName.Name = "txtFromPersonName";
            this.txtFromPersonName.ReadOnly = true;
            this.txtFromPersonName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromPersonName.Size = new System.Drawing.Size(287, 28);
            this.txtFromPersonName.TabIndex = 428;
            this.txtFromPersonName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFromPersonName.TextChanged += new System.EventHandler(this.txtFromPersonName_TextChanged);
            // 
            // lbFromPersonName
            // 
            this.lbFromPersonName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbFromPersonName.AutoSize = true;
            this.lbFromPersonName.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFromPersonName.ForeColor = System.Drawing.Color.Blue;
            this.lbFromPersonName.Location = new System.Drawing.Point(705, 140);
            this.lbFromPersonName.Name = "lbFromPersonName";
            this.lbFromPersonName.Size = new System.Drawing.Size(88, 34);
            this.lbFromPersonName.TabIndex = 427;
            this.lbFromPersonName.Text = "من العميل";
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(23, 12);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(112, 32);
            this.lbReleaseDate.TabIndex = 426;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(146, 13);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 31);
            this.label1.TabIndex = 425;
            this.label1.Text = "التاريخ";
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbNameBank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbNameBank.Location = new System.Drawing.Point(272, 5);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(235, 37);
            this.lbNameBank.TabIndex = 424;
            this.lbNameBank.Text = "استقبال تحويل نقدي";
            // 
            // lbAmountTreasuryTo
            // 
            this.lbAmountTreasuryTo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountTreasuryTo.AutoSize = true;
            this.lbAmountTreasuryTo.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasuryTo.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasuryTo.Location = new System.Drawing.Point(494, 246);
            this.lbAmountTreasuryTo.Name = "lbAmountTreasuryTo";
            this.lbAmountTreasuryTo.Size = new System.Drawing.Size(19, 31);
            this.lbAmountTreasuryTo.TabIndex = 454;
            this.lbAmountTreasuryTo.Text = "-";
            // 
            // cmToTreasurys
            // 
            this.cmToTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmToTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmToTreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmToTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmToTreasurys.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmToTreasurys.FormattingEnabled = true;
            this.cmToTreasurys.Location = new System.Drawing.Point(416, 213);
            this.cmToTreasurys.Name = "cmToTreasurys";
            this.cmToTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmToTreasurys.Size = new System.Drawing.Size(287, 33);
            this.cmToTreasurys.TabIndex = 452;
            this.cmToTreasurys.SelectedIndexChanged += new System.EventHandler(this.cmToTreasurys_SelectedIndexChanged);
            // 
            // lbToTreasurys
            // 
            this.lbToTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbToTreasurys.AutoSize = true;
            this.lbToTreasurys.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbToTreasurys.ForeColor = System.Drawing.Color.Green;
            this.lbToTreasurys.Location = new System.Drawing.Point(710, 213);
            this.lbToTreasurys.Name = "lbToTreasurys";
            this.lbToTreasurys.Size = new System.Drawing.Size(79, 31);
            this.lbToTreasurys.TabIndex = 451;
            this.lbToTreasurys.Text = "الى الخزينة";
            // 
            // lbAmountCashFromHardText
            // 
            this.lbAmountCashFromHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashFromHardText.AutoSize = true;
            this.lbAmountCashFromHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashFromHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashFromHardText.Location = new System.Drawing.Point(414, 246);
            this.lbAmountCashFromHardText.Name = "lbAmountCashFromHardText";
            this.lbAmountCashFromHardText.Size = new System.Drawing.Size(74, 29);
            this.lbAmountCashFromHardText.TabIndex = 453;
            this.lbAmountCashFromHardText.Text = "Balance :";
            // 
            // btnGetSupplierName
            // 
            this.btnGetSupplierName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetSupplierName.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetSupplierName.FlatAppearance.BorderSize = 0;
            this.btnGetSupplierName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetSupplierName.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetSupplierName.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetSupplierName.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetSupplierName.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetSupplierName.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetSupplierName.IconSize = 25;
            this.btnGetSupplierName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetSupplierName.Location = new System.Drawing.Point(384, 144);
            this.btnGetSupplierName.Name = "btnGetSupplierName";
            this.btnGetSupplierName.Size = new System.Drawing.Size(30, 28);
            this.btnGetSupplierName.TabIndex = 455;
            this.btnGetSupplierName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetSupplierName.UseVisualStyleBackColor = false;
            this.btnGetSupplierName.Visible = false;
            this.btnGetSupplierName.Click += new System.EventHandler(this.btnGetSupplierName_Click);
            // 
            // txtFromSupplier
            // 
            this.txtFromSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromSupplier.Enabled = false;
            this.txtFromSupplier.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromSupplier.Location = new System.Drawing.Point(419, 144);
            this.txtFromSupplier.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromSupplier.Multiline = true;
            this.txtFromSupplier.Name = "txtFromSupplier";
            this.txtFromSupplier.ReadOnly = true;
            this.txtFromSupplier.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromSupplier.Size = new System.Drawing.Size(287, 28);
            this.txtFromSupplier.TabIndex = 456;
            this.txtFromSupplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFromSupplier.Visible = false;
            // 
            // lbFromSupplier
            // 
            this.lbFromSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbFromSupplier.AutoSize = true;
            this.lbFromSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFromSupplier.ForeColor = System.Drawing.Color.Brown;
            this.lbFromSupplier.Location = new System.Drawing.Point(705, 140);
            this.lbFromSupplier.Name = "lbFromSupplier";
            this.lbFromSupplier.Size = new System.Drawing.Size(80, 34);
            this.lbFromSupplier.TabIndex = 457;
            this.lbFromSupplier.Text = "من المورد";
            this.lbFromSupplier.Visible = false;
            // 
            // lbAmountOnSupplier
            // 
            this.lbAmountOnSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountOnSupplier.AutoSize = true;
            this.lbAmountOnSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountOnSupplier.ForeColor = System.Drawing.Color.Brown;
            this.lbAmountOnSupplier.Location = new System.Drawing.Point(494, 175);
            this.lbAmountOnSupplier.Name = "lbAmountOnSupplier";
            this.lbAmountOnSupplier.Size = new System.Drawing.Size(19, 31);
            this.lbAmountOnSupplier.TabIndex = 459;
            this.lbAmountOnSupplier.Text = "-";
            this.lbAmountOnSupplier.Visible = false;
            // 
            // lbBalance
            // 
            this.lbBalance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbBalance.AutoSize = true;
            this.lbBalance.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBalance.ForeColor = System.Drawing.Color.Brown;
            this.lbBalance.Location = new System.Drawing.Point(414, 175);
            this.lbBalance.Name = "lbBalance";
            this.lbBalance.Size = new System.Drawing.Size(74, 29);
            this.lbBalance.TabIndex = 458;
            this.lbBalance.Text = "Balance :";
            this.lbBalance.Visible = false;
            // 
            // frmReceiveCashing
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 393);
            this.Controls.Add(this.lbAmountOnSupplier);
            this.Controls.Add(this.lbBalance);
            this.Controls.Add(this.lbFromSupplier);
            this.Controls.Add(this.txtFromSupplier);
            this.Controls.Add(this.btnGetSupplierName);
            this.Controls.Add(this.lbAmountTreasuryTo);
            this.Controls.Add(this.cmToTreasurys);
            this.Controls.Add(this.lbToTreasurys);
            this.Controls.Add(this.lbAmountCashFromHardText);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lbUserName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNoteCheak);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.txtFromPersonName);
            this.Controls.Add(this.lbFromPersonName);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbNameBank);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmReceiveCashing";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmReceiveCashing_Load);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmReceiveCashing_KeyDown);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.RadioButton rbFromClient;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbPersonalTransfer;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmount;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.TextBox txtFromPersonName;
        private System.Windows.Forms.Label lbFromPersonName;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbNameBank;
        private System.Windows.Forms.Label lbAmountTreasuryTo;
        private System.Windows.Forms.ComboBox cmToTreasurys;
        private System.Windows.Forms.Label lbToTreasurys;
        private System.Windows.Forms.Label lbAmountCashFromHardText;
        private System.Windows.Forms.RadioButton rbFromSupplier;
        private FontAwesome.Sharp.IconButton btnGetSupplierName;
        private System.Windows.Forms.TextBox txtFromSupplier;
        private System.Windows.Forms.Label lbFromSupplier;
        private System.Windows.Forms.Label lbAmountOnSupplier;
        private System.Windows.Forms.Label lbBalance;
    }
}