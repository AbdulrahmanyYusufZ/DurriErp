namespace BDMM_System
{
    partial class frmReceivingBankTransfers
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
            this.lbNameBank = new System.Windows.Forms.Label();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.txtFromPersonName = new System.Windows.Forms.TextBox();
            this.lbFromPersonName = new System.Windows.Forms.Label();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtFromBankCheck = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.btnGetBanks = new FontAwesome.Sharp.IconButton();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lbUserName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.txtToBank = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.btnGetMyPersonalAccountTransfer = new FontAwesome.Sharp.IconButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbFromSupplier = new System.Windows.Forms.RadioButton();
            this.rbPersonalTransfer = new System.Windows.Forms.RadioButton();
            this.rbFromClient = new System.Windows.Forms.RadioButton();
            this.lbAmountOnSupplier = new System.Windows.Forms.Label();
            this.lbBalance = new System.Windows.Forms.Label();
            this.lbFromSupplier = new System.Windows.Forms.Label();
            this.txtFromSupplier = new System.Windows.Forms.TextBox();
            this.btnGetSupplierName = new FontAwesome.Sharp.IconButton();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbNameBank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbNameBank.Location = new System.Drawing.Point(290, 9);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(236, 37);
            this.lbNameBank.TabIndex = 374;
            this.lbNameBank.Text = "استقبال تحويل بنكي";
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
            this.btnSearchName.Location = new System.Drawing.Point(395, 138);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(30, 28);
            this.btnSearchName.TabIndex = 385;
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
            this.txtFromPersonName.Location = new System.Drawing.Point(430, 138);
            this.txtFromPersonName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromPersonName.Multiline = true;
            this.txtFromPersonName.Name = "txtFromPersonName";
            this.txtFromPersonName.ReadOnly = true;
            this.txtFromPersonName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromPersonName.Size = new System.Drawing.Size(287, 28);
            this.txtFromPersonName.TabIndex = 384;
            this.txtFromPersonName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbFromPersonName
            // 
            this.lbFromPersonName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbFromPersonName.AutoSize = true;
            this.lbFromPersonName.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFromPersonName.ForeColor = System.Drawing.Color.Blue;
            this.lbFromPersonName.Location = new System.Drawing.Point(714, 133);
            this.lbFromPersonName.Name = "lbFromPersonName";
            this.lbFromPersonName.Size = new System.Drawing.Size(88, 34);
            this.lbFromPersonName.TabIndex = 383;
            this.lbFromPersonName.Text = "من العميل";
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(32, 9);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(112, 32);
            this.lbReleaseDate.TabIndex = 382;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(155, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 31);
            this.label1.TabIndex = 381;
            this.label1.Text = "التاريخ";
            // 
            // txtFromBankCheck
            // 
            this.txtFromBankCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBankCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBankCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBankCheck.Enabled = false;
            this.txtFromBankCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBankCheck.Location = new System.Drawing.Point(427, 213);
            this.txtFromBankCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromBankCheck.Multiline = true;
            this.txtFromBankCheck.Name = "txtFromBankCheck";
            this.txtFromBankCheck.ReadOnly = true;
            this.txtFromBankCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBankCheck.Size = new System.Drawing.Size(287, 28);
            this.txtFromBankCheck.TabIndex = 387;
            this.txtFromBankCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(718, 212);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(75, 31);
            this.label11.TabIndex = 386;
            this.label11.Text = " من البنك";
            // 
            // btnGetBanks
            // 
            this.btnGetBanks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetBanks.BackColor = System.Drawing.Color.White;
            this.btnGetBanks.FlatAppearance.BorderSize = 0;
            this.btnGetBanks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetBanks.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetBanks.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetBanks.IconColor = System.Drawing.Color.DimGray;
            this.btnGetBanks.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetBanks.IconSize = 20;
            this.btnGetBanks.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetBanks.Location = new System.Drawing.Point(395, 216);
            this.btnGetBanks.Name = "btnGetBanks";
            this.btnGetBanks.Size = new System.Drawing.Size(28, 23);
            this.btnGetBanks.TabIndex = 388;
            this.btnGetBanks.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetBanks.UseVisualStyleBackColor = false;
            this.btnGetBanks.Click += new System.EventHandler(this.btnGetBanks_Click);
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(20, 257);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(45, 23);
            this.label26.TabIndex = 392;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(309, 210);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 31);
            this.label14.TabIndex = 393;
            this.label14.Text = "ملاحظات";
            // 
            // txtNoteCheak
            // 
            this.txtNoteCheak.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteCheak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteCheak.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteCheak.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteCheak.Location = new System.Drawing.Point(23, 201);
            this.txtNoteCheak.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNoteCheak.MaxLength = 200;
            this.txtNoteCheak.Multiline = true;
            this.txtNoteCheak.Name = "txtNoteCheak";
            this.txtNoteCheak.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteCheak.Size = new System.Drawing.Size(286, 55);
            this.txtNoteCheak.TabIndex = 391;
            this.txtNoteCheak.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.Green;
            this.label25.Location = new System.Drawing.Point(323, 136);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 31);
            this.label25.TabIndex = 390;
            this.label25.Text = "المبلغ";
            // 
            // txtAmount
            // 
            this.txtAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmount.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmount.Location = new System.Drawing.Point(24, 138);
            this.txtAmount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmount.MaxLength = 13;
            this.txtAmount.Multiline = true;
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmount.Size = new System.Drawing.Size(286, 28);
            this.txtAmount.TabIndex = 389;
            this.txtAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmount.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // lbUserName
            // 
            this.lbUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbUserName.ForeColor = System.Drawing.Color.Maroon;
            this.lbUserName.Location = new System.Drawing.Point(95, 283);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(89, 32);
            this.lbUserName.TabIndex = 395;
            this.lbUserName.Text = "محمد صلاح";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(214, 284);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(116, 31);
            this.label2.TabIndex = 394;
            this.label2.Text = "الموظف المستلم";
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
            this.btnSave.Location = new System.Drawing.Point(329, 356);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 35);
            this.btnSave.TabIndex = 396;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // txtToBank
            // 
            this.txtToBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToBank.Enabled = false;
            this.txtToBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToBank.Location = new System.Drawing.Point(424, 288);
            this.txtToBank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtToBank.Multiline = true;
            this.txtToBank.Name = "txtToBank";
            this.txtToBank.ReadOnly = true;
            this.txtToBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToBank.Size = new System.Drawing.Size(290, 28);
            this.txtToBank.TabIndex = 399;
            this.txtToBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label23
            // 
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.DimGray;
            this.label23.Location = new System.Drawing.Point(718, 288);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(77, 31);
            this.label23.TabIndex = 397;
            this.label23.Text = "الى حساب";
            // 
            // btnGetMyPersonalAccountTransfer
            // 
            this.btnGetMyPersonalAccountTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetMyPersonalAccountTransfer.BackColor = System.Drawing.Color.White;
            this.btnGetMyPersonalAccountTransfer.FlatAppearance.BorderSize = 0;
            this.btnGetMyPersonalAccountTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetMyPersonalAccountTransfer.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetMyPersonalAccountTransfer.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetMyPersonalAccountTransfer.IconColor = System.Drawing.Color.DimGray;
            this.btnGetMyPersonalAccountTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetMyPersonalAccountTransfer.IconSize = 20;
            this.btnGetMyPersonalAccountTransfer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetMyPersonalAccountTransfer.Location = new System.Drawing.Point(395, 289);
            this.btnGetMyPersonalAccountTransfer.Name = "btnGetMyPersonalAccountTransfer";
            this.btnGetMyPersonalAccountTransfer.Size = new System.Drawing.Size(23, 26);
            this.btnGetMyPersonalAccountTransfer.TabIndex = 398;
            this.btnGetMyPersonalAccountTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountTransfer.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountTransfer.Click += new System.EventHandler(this.btnGetMyPersonalAccountTransfer_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbFromSupplier);
            this.groupBox2.Controls.Add(this.rbPersonalTransfer);
            this.groupBox2.Controls.Add(this.rbFromClient);
            this.groupBox2.Location = new System.Drawing.Point(121, 62);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(528, 52);
            this.groupBox2.TabIndex = 423;
            this.groupBox2.TabStop = false;
            // 
            // rbFromSupplier
            // 
            this.rbFromSupplier.AutoSize = true;
            this.rbFromSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbFromSupplier.ForeColor = System.Drawing.Color.Brown;
            this.rbFromSupplier.Location = new System.Drawing.Point(6, 12);
            this.rbFromSupplier.Name = "rbFromSupplier";
            this.rbFromSupplier.Size = new System.Drawing.Size(230, 33);
            this.rbFromSupplier.TabIndex = 3;
            this.rbFromSupplier.Text = "استقبال من مورد ( مصاريف النقل )";
            this.rbFromSupplier.UseVisualStyleBackColor = true;
            this.rbFromSupplier.CheckedChanged += new System.EventHandler(this.rbFromSupplier_CheckedChanged);
            // 
            // rbPersonalTransfer
            // 
            this.rbPersonalTransfer.AutoSize = true;
            this.rbPersonalTransfer.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbPersonalTransfer.ForeColor = System.Drawing.Color.Green;
            this.rbPersonalTransfer.Location = new System.Drawing.Point(280, 12);
            this.rbPersonalTransfer.Name = "rbPersonalTransfer";
            this.rbPersonalTransfer.Size = new System.Drawing.Size(115, 33);
            this.rbPersonalTransfer.TabIndex = 1;
            this.rbPersonalTransfer.Text = "تحويل شخصي";
            this.rbPersonalTransfer.UseVisualStyleBackColor = true;
            this.rbPersonalTransfer.CheckedChanged += new System.EventHandler(this.rbPersonalTransfer_CheckedChanged);
            // 
            // rbFromClient
            // 
            this.rbFromClient.AutoSize = true;
            this.rbFromClient.Checked = true;
            this.rbFromClient.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbFromClient.ForeColor = System.Drawing.Color.Blue;
            this.rbFromClient.Location = new System.Drawing.Point(439, 12);
            this.rbFromClient.Name = "rbFromClient";
            this.rbFromClient.Size = new System.Drawing.Size(83, 33);
            this.rbFromClient.TabIndex = 0;
            this.rbFromClient.TabStop = true;
            this.rbFromClient.Text = "من عميل";
            this.rbFromClient.UseVisualStyleBackColor = true;
            this.rbFromClient.CheckedChanged += new System.EventHandler(this.rbFromClient_CheckedChanged);
            // 
            // lbAmountOnSupplier
            // 
            this.lbAmountOnSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountOnSupplier.AutoSize = true;
            this.lbAmountOnSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountOnSupplier.ForeColor = System.Drawing.Color.Brown;
            this.lbAmountOnSupplier.Location = new System.Drawing.Point(507, 169);
            this.lbAmountOnSupplier.Name = "lbAmountOnSupplier";
            this.lbAmountOnSupplier.Size = new System.Drawing.Size(19, 31);
            this.lbAmountOnSupplier.TabIndex = 464;
            this.lbAmountOnSupplier.Text = "-";
            this.lbAmountOnSupplier.Visible = false;
            // 
            // lbBalance
            // 
            this.lbBalance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbBalance.AutoSize = true;
            this.lbBalance.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbBalance.ForeColor = System.Drawing.Color.Brown;
            this.lbBalance.Location = new System.Drawing.Point(427, 169);
            this.lbBalance.Name = "lbBalance";
            this.lbBalance.Size = new System.Drawing.Size(74, 29);
            this.lbBalance.TabIndex = 463;
            this.lbBalance.Text = "Balance :";
            this.lbBalance.Visible = false;
            // 
            // lbFromSupplier
            // 
            this.lbFromSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbFromSupplier.AutoSize = true;
            this.lbFromSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbFromSupplier.ForeColor = System.Drawing.Color.Brown;
            this.lbFromSupplier.Location = new System.Drawing.Point(714, 133);
            this.lbFromSupplier.Name = "lbFromSupplier";
            this.lbFromSupplier.Size = new System.Drawing.Size(80, 34);
            this.lbFromSupplier.TabIndex = 462;
            this.lbFromSupplier.Text = "من المورد";
            this.lbFromSupplier.Visible = false;
            // 
            // txtFromSupplier
            // 
            this.txtFromSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromSupplier.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromSupplier.Enabled = false;
            this.txtFromSupplier.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromSupplier.Location = new System.Drawing.Point(430, 138);
            this.txtFromSupplier.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromSupplier.Multiline = true;
            this.txtFromSupplier.Name = "txtFromSupplier";
            this.txtFromSupplier.ReadOnly = true;
            this.txtFromSupplier.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromSupplier.Size = new System.Drawing.Size(287, 28);
            this.txtFromSupplier.TabIndex = 461;
            this.txtFromSupplier.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFromSupplier.Visible = false;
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
            this.btnGetSupplierName.Location = new System.Drawing.Point(395, 138);
            this.btnGetSupplierName.Name = "btnGetSupplierName";
            this.btnGetSupplierName.Size = new System.Drawing.Size(30, 28);
            this.btnGetSupplierName.TabIndex = 460;
            this.btnGetSupplierName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetSupplierName.UseVisualStyleBackColor = false;
            this.btnGetSupplierName.Visible = false;
            this.btnGetSupplierName.Click += new System.EventHandler(this.btnGetSupplierName_Click);
            // 
            // frmReceivingBankTransfers
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 408);
            this.Controls.Add(this.lbAmountOnSupplier);
            this.Controls.Add(this.lbBalance);
            this.Controls.Add(this.lbFromSupplier);
            this.Controls.Add(this.txtFromSupplier);
            this.Controls.Add(this.btnGetSupplierName);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.txtToBank);
            this.Controls.Add(this.label23);
            this.Controls.Add(this.btnGetMyPersonalAccountTransfer);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lbUserName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNoteCheak);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmount);
            this.Controls.Add(this.txtFromBankCheck);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnGetBanks);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.txtFromPersonName);
            this.Controls.Add(this.lbFromPersonName);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbNameBank);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmReceivingBankTransfers";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmReceivingBankTransfers_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbNameBank;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.TextBox txtFromPersonName;
        private System.Windows.Forms.Label lbFromPersonName;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFromBankCheck;
        private System.Windows.Forms.Label label11;
        private FontAwesome.Sharp.IconButton btnGetBanks;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label label2;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.TextBox txtToBank;
        private System.Windows.Forms.Label label23;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountTransfer;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbPersonalTransfer;
        private System.Windows.Forms.RadioButton rbFromClient;
        private System.Windows.Forms.RadioButton rbFromSupplier;
        private System.Windows.Forms.Label lbAmountOnSupplier;
        private System.Windows.Forms.Label lbBalance;
        private System.Windows.Forms.Label lbFromSupplier;
        private System.Windows.Forms.TextBox txtFromSupplier;
        private FontAwesome.Sharp.IconButton btnGetSupplierName;
    }
}