namespace BDMM_System
{
    partial class frmAddCashPayment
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
            this.lbAmountTreasuryFrom = new System.Windows.Forms.Label();
            this.cmFromTreasurys = new System.Windows.Forms.ComboBox();
            this.lbFromTreasurys = new System.Windows.Forms.Label();
            this.rbToExpense = new System.Windows.Forms.RadioButton();
            this.rbToAnotherTreasury = new System.Windows.Forms.RadioButton();
            this.rbToSupplier = new System.Windows.Forms.RadioButton();
            this.lbAmountCashFromHardText = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbCustody = new System.Windows.Forms.RadioButton();
            this.rbEmployeeSalaries = new System.Windows.Forms.RadioButton();
            this.rbToMyAcc = new System.Windows.Forms.RadioButton();
            this.lbAmountMyEstablishmentAccount = new System.Windows.Forms.Label();
            this.txtToBankAccount = new System.Windows.Forms.TextBox();
            this.lbToMyAccBank = new System.Windows.Forms.Label();
            this.btnGetMyPersonalAccountTransfer = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.lbUserName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmountTransfer = new System.Windows.Forms.TextBox();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbNameBank = new System.Windows.Forms.Label();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.txtToSupplierName = new System.Windows.Forms.TextBox();
            this.lbSupplier = new System.Windows.Forms.Label();
            this.lbAmountBanHardText = new System.Windows.Forms.Label();
            this.lbAmountTreasuryTo = new System.Windows.Forms.Label();
            this.cmToreasurys = new System.Windows.Forms.ComboBox();
            this.lbToTreasurys = new System.Windows.Forms.Label();
            this.lbAmountCashToHardText = new System.Windows.Forms.Label();
            this.lbToEmolyee = new System.Windows.Forms.Label();
            this.btnGetEmployee = new FontAwesome.Sharp.IconButton();
            this.txtToEmplyeeName = new System.Windows.Forms.TextBox();
            this.txtExpense = new System.Windows.Forms.TextBox();
            this.lbExpense = new System.Windows.Forms.Label();
            this.btnGetExpense = new FontAwesome.Sharp.IconButton();
            this.txtCustody = new System.Windows.Forms.TextBox();
            this.btnGetCustody = new FontAwesome.Sharp.IconButton();
            this.lbCustody = new System.Windows.Forms.Label();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbAmountTreasuryFrom
            // 
            this.lbAmountTreasuryFrom.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountTreasuryFrom.AutoSize = true;
            this.lbAmountTreasuryFrom.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasuryFrom.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasuryFrom.Location = new System.Drawing.Point(500, 207);
            this.lbAmountTreasuryFrom.Name = "lbAmountTreasuryFrom";
            this.lbAmountTreasuryFrom.Size = new System.Drawing.Size(19, 31);
            this.lbAmountTreasuryFrom.TabIndex = 450;
            this.lbAmountTreasuryFrom.Text = "-";
            // 
            // cmFromTreasurys
            // 
            this.cmFromTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmFromTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmFromTreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmFromTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmFromTreasurys.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmFromTreasurys.FormattingEnabled = true;
            this.cmFromTreasurys.Location = new System.Drawing.Point(422, 174);
            this.cmFromTreasurys.Name = "cmFromTreasurys";
            this.cmFromTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmFromTreasurys.Size = new System.Drawing.Size(287, 33);
            this.cmFromTreasurys.TabIndex = 448;
            this.cmFromTreasurys.SelectedIndexChanged += new System.EventHandler(this.cmFromTreasurys_SelectedIndexChanged);
            // 
            // lbFromTreasurys
            // 
            this.lbFromTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbFromTreasurys.AutoSize = true;
            this.lbFromTreasurys.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbFromTreasurys.ForeColor = System.Drawing.Color.Maroon;
            this.lbFromTreasurys.Location = new System.Drawing.Point(715, 174);
            this.lbFromTreasurys.Name = "lbFromTreasurys";
            this.lbFromTreasurys.Size = new System.Drawing.Size(78, 31);
            this.lbFromTreasurys.TabIndex = 447;
            this.lbFromTreasurys.Text = "من الخزينة";
            // 
            // rbToExpense
            // 
            this.rbToExpense.AutoSize = true;
            this.rbToExpense.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbToExpense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rbToExpense.Location = new System.Drawing.Point(13, 12);
            this.rbToExpense.Name = "rbToExpense";
            this.rbToExpense.Size = new System.Drawing.Size(81, 33);
            this.rbToExpense.TabIndex = 423;
            this.rbToExpense.Text = "لمصروف";
            this.rbToExpense.UseVisualStyleBackColor = true;
            this.rbToExpense.CheckedChanged += new System.EventHandler(this.rbToExpense_CheckedChanged);
            // 
            // rbToAnotherTreasury
            // 
            this.rbToAnotherTreasury.AutoSize = true;
            this.rbToAnotherTreasury.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbToAnotherTreasury.ForeColor = System.Drawing.Color.Green;
            this.rbToAnotherTreasury.Location = new System.Drawing.Point(274, 12);
            this.rbToAnotherTreasury.Name = "rbToAnotherTreasury";
            this.rbToAnotherTreasury.Size = new System.Drawing.Size(101, 33);
            this.rbToAnotherTreasury.TabIndex = 1;
            this.rbToAnotherTreasury.Text = "لخزينة أخرى";
            this.rbToAnotherTreasury.UseVisualStyleBackColor = true;
            this.rbToAnotherTreasury.CheckedChanged += new System.EventHandler(this.rbHandleMode_CheckedChanged);
            // 
            // rbToSupplier
            // 
            this.rbToSupplier.AutoSize = true;
            this.rbToSupplier.Checked = true;
            this.rbToSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbToSupplier.ForeColor = System.Drawing.Color.Blue;
            this.rbToSupplier.Location = new System.Drawing.Point(704, 12);
            this.rbToSupplier.Name = "rbToSupplier";
            this.rbToSupplier.Size = new System.Drawing.Size(62, 33);
            this.rbToSupplier.TabIndex = 0;
            this.rbToSupplier.TabStop = true;
            this.rbToSupplier.Text = "لمورد";
            this.rbToSupplier.UseVisualStyleBackColor = true;
            this.rbToSupplier.CheckedChanged += new System.EventHandler(this.rbHandleMode_CheckedChanged);
            // 
            // lbAmountCashFromHardText
            // 
            this.lbAmountCashFromHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashFromHardText.AutoSize = true;
            this.lbAmountCashFromHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashFromHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashFromHardText.Location = new System.Drawing.Point(417, 207);
            this.lbAmountCashFromHardText.Name = "lbAmountCashFromHardText";
            this.lbAmountCashFromHardText.Size = new System.Drawing.Size(74, 29);
            this.lbAmountCashFromHardText.TabIndex = 449;
            this.lbAmountCashFromHardText.Text = "Balance :";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbCustody);
            this.groupBox2.Controls.Add(this.rbEmployeeSalaries);
            this.groupBox2.Controls.Add(this.rbToMyAcc);
            this.groupBox2.Controls.Add(this.rbToExpense);
            this.groupBox2.Controls.Add(this.rbToAnotherTreasury);
            this.groupBox2.Controls.Add(this.rbToSupplier);
            this.groupBox2.Location = new System.Drawing.Point(12, 89);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(778, 52);
            this.groupBox2.TabIndex = 446;
            this.groupBox2.TabStop = false;
            // 
            // rbCustody
            // 
            this.rbCustody.AutoSize = true;
            this.rbCustody.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbCustody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.rbCustody.Location = new System.Drawing.Point(579, 12);
            this.rbCustody.Name = "rbCustody";
            this.rbCustody.Size = new System.Drawing.Size(91, 33);
            this.rbCustody.TabIndex = 426;
            this.rbCustody.Text = "عهدة مالية";
            this.rbCustody.UseVisualStyleBackColor = true;
            this.rbCustody.CheckedChanged += new System.EventHandler(this.rbCustody_CheckedChanged);
            // 
            // rbEmployeeSalaries
            // 
            this.rbEmployeeSalaries.AutoSize = true;
            this.rbEmployeeSalaries.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbEmployeeSalaries.ForeColor = System.Drawing.Color.Red;
            this.rbEmployeeSalaries.Location = new System.Drawing.Point(128, 12);
            this.rbEmployeeSalaries.Name = "rbEmployeeSalaries";
            this.rbEmployeeSalaries.Size = new System.Drawing.Size(112, 33);
            this.rbEmployeeSalaries.TabIndex = 425;
            this.rbEmployeeSalaries.Text = "مرتبات عاملين";
            this.rbEmployeeSalaries.UseVisualStyleBackColor = true;
            this.rbEmployeeSalaries.CheckedChanged += new System.EventHandler(this.rbHandleMode_CheckedChanged);
            // 
            // rbToMyAcc
            // 
            this.rbToMyAcc.AutoSize = true;
            this.rbToMyAcc.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.rbToMyAcc.ForeColor = System.Drawing.Color.LimeGreen;
            this.rbToMyAcc.Location = new System.Drawing.Point(409, 12);
            this.rbToMyAcc.Name = "rbToMyAcc";
            this.rbToMyAcc.Size = new System.Drawing.Size(136, 33);
            this.rbToMyAcc.TabIndex = 424;
            this.rbToMyAcc.Text = "توريد لحساب بنكي";
            this.rbToMyAcc.UseVisualStyleBackColor = true;
            this.rbToMyAcc.CheckedChanged += new System.EventHandler(this.rbHandleMode_CheckedChanged);
            // 
            // lbAmountMyEstablishmentAccount
            // 
            this.lbAmountMyEstablishmentAccount.AutoSize = true;
            this.lbAmountMyEstablishmentAccount.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountMyEstablishmentAccount.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountMyEstablishmentAccount.Location = new System.Drawing.Point(496, 279);
            this.lbAmountMyEstablishmentAccount.Name = "lbAmountMyEstablishmentAccount";
            this.lbAmountMyEstablishmentAccount.Size = new System.Drawing.Size(19, 31);
            this.lbAmountMyEstablishmentAccount.TabIndex = 445;
            this.lbAmountMyEstablishmentAccount.Text = "-";
            this.lbAmountMyEstablishmentAccount.Visible = false;
            // 
            // txtToBankAccount
            // 
            this.txtToBankAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToBankAccount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToBankAccount.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToBankAccount.Enabled = false;
            this.txtToBankAccount.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToBankAccount.Location = new System.Drawing.Point(422, 249);
            this.txtToBankAccount.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtToBankAccount.Multiline = true;
            this.txtToBankAccount.Name = "txtToBankAccount";
            this.txtToBankAccount.ReadOnly = true;
            this.txtToBankAccount.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToBankAccount.Size = new System.Drawing.Size(290, 28);
            this.txtToBankAccount.TabIndex = 443;
            this.txtToBankAccount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtToBankAccount.Visible = false;
            // 
            // lbToMyAccBank
            // 
            this.lbToMyAccBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbToMyAccBank.AutoSize = true;
            this.lbToMyAccBank.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbToMyAccBank.ForeColor = System.Drawing.Color.DimGray;
            this.lbToMyAccBank.Location = new System.Drawing.Point(712, 247);
            this.lbToMyAccBank.Name = "lbToMyAccBank";
            this.lbToMyAccBank.Size = new System.Drawing.Size(78, 31);
            this.lbToMyAccBank.TabIndex = 441;
            this.lbToMyAccBank.Text = "الى حسابي";
            this.lbToMyAccBank.Visible = false;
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
            this.btnGetMyPersonalAccountTransfer.Location = new System.Drawing.Point(390, 250);
            this.btnGetMyPersonalAccountTransfer.Name = "btnGetMyPersonalAccountTransfer";
            this.btnGetMyPersonalAccountTransfer.Size = new System.Drawing.Size(23, 26);
            this.btnGetMyPersonalAccountTransfer.TabIndex = 442;
            this.btnGetMyPersonalAccountTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountTransfer.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountTransfer.Visible = false;
            this.btnGetMyPersonalAccountTransfer.Click += new System.EventHandler(this.btnGetMyPersonalAccountTransfer_Click);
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
            this.btnSave.Location = new System.Drawing.Point(321, 345);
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
            this.lbUserName.Location = new System.Drawing.Point(553, 337);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(89, 32);
            this.lbUserName.TabIndex = 439;
            this.lbUserName.Text = "محمد صلاح";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(672, 338);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 31);
            this.label2.TabIndex = 438;
            this.label2.Text = "الموظف المسؤول";
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(12, 293);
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
            this.label14.Location = new System.Drawing.Point(301, 246);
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
            this.txtNoteCheak.Location = new System.Drawing.Point(15, 237);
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
            this.label25.Location = new System.Drawing.Point(315, 172);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 31);
            this.label25.TabIndex = 434;
            this.label25.Text = "المبلغ";
            // 
            // txtAmountTransfer
            // 
            this.txtAmountTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountTransfer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountTransfer.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountTransfer.Location = new System.Drawing.Point(15, 174);
            this.txtAmountTransfer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmountTransfer.MaxLength = 13;
            this.txtAmountTransfer.Multiline = true;
            this.txtAmountTransfer.Name = "txtAmountTransfer";
            this.txtAmountTransfer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountTransfer.Size = new System.Drawing.Size(286, 28);
            this.txtAmountTransfer.TabIndex = 433;
            this.txtAmountTransfer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountTransfer.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountTransfer_KeyPress);
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(37, 9);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(112, 32);
            this.lbReleaseDate.TabIndex = 429;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(160, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 31);
            this.label1.TabIndex = 428;
            this.label1.Text = "التاريخ";
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbNameBank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbNameBank.Location = new System.Drawing.Point(345, 10);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(116, 37);
            this.lbNameBank.TabIndex = 427;
            this.lbNameBank.Text = "دفع نقدية";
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
            this.btnSearchName.Location = new System.Drawing.Point(389, 250);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(30, 28);
            this.btnSearchName.TabIndex = 453;
            this.btnSearchName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchName.UseVisualStyleBackColor = false;
            this.btnSearchName.Click += new System.EventHandler(this.btnSearchName_Click);
            // 
            // txtToSupplierName
            // 
            this.txtToSupplierName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToSupplierName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToSupplierName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToSupplierName.Enabled = false;
            this.txtToSupplierName.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToSupplierName.Location = new System.Drawing.Point(422, 249);
            this.txtToSupplierName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtToSupplierName.Multiline = true;
            this.txtToSupplierName.Name = "txtToSupplierName";
            this.txtToSupplierName.ReadOnly = true;
            this.txtToSupplierName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToSupplierName.Size = new System.Drawing.Size(290, 28);
            this.txtToSupplierName.TabIndex = 452;
            this.txtToSupplierName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbSupplier
            // 
            this.lbSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbSupplier.AutoSize = true;
            this.lbSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbSupplier.ForeColor = System.Drawing.Color.Blue;
            this.lbSupplier.Location = new System.Drawing.Point(719, 245);
            this.lbSupplier.Name = "lbSupplier";
            this.lbSupplier.Size = new System.Drawing.Size(56, 34);
            this.lbSupplier.TabIndex = 451;
            this.lbSupplier.Text = "للمورد";
            // 
            // lbAmountBanHardText
            // 
            this.lbAmountBanHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountBanHardText.AutoSize = true;
            this.lbAmountBanHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountBanHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountBanHardText.Location = new System.Drawing.Point(416, 279);
            this.lbAmountBanHardText.Name = "lbAmountBanHardText";
            this.lbAmountBanHardText.Size = new System.Drawing.Size(77, 29);
            this.lbAmountBanHardText.TabIndex = 444;
            this.lbAmountBanHardText.Text = "Balance : ";
            this.lbAmountBanHardText.Visible = false;
            // 
            // lbAmountTreasuryTo
            // 
            this.lbAmountTreasuryTo.AutoSize = true;
            this.lbAmountTreasuryTo.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasuryTo.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasuryTo.Location = new System.Drawing.Point(496, 279);
            this.lbAmountTreasuryTo.Name = "lbAmountTreasuryTo";
            this.lbAmountTreasuryTo.Size = new System.Drawing.Size(19, 31);
            this.lbAmountTreasuryTo.TabIndex = 457;
            this.lbAmountTreasuryTo.Text = "-";
            this.lbAmountTreasuryTo.Visible = false;
            // 
            // cmToreasurys
            // 
            this.cmToreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmToreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmToreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmToreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmToreasurys.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.cmToreasurys.FormattingEnabled = true;
            this.cmToreasurys.Location = new System.Drawing.Point(422, 249);
            this.cmToreasurys.Name = "cmToreasurys";
            this.cmToreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmToreasurys.Size = new System.Drawing.Size(290, 29);
            this.cmToreasurys.TabIndex = 455;
            this.cmToreasurys.Visible = false;
            this.cmToreasurys.SelectedIndexChanged += new System.EventHandler(this.cmToreasurys_SelectedIndexChanged);
            // 
            // lbToTreasurys
            // 
            this.lbToTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbToTreasurys.AutoSize = true;
            this.lbToTreasurys.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbToTreasurys.ForeColor = System.Drawing.Color.Green;
            this.lbToTreasurys.Location = new System.Drawing.Point(719, 248);
            this.lbToTreasurys.Name = "lbToTreasurys";
            this.lbToTreasurys.Size = new System.Drawing.Size(79, 31);
            this.lbToTreasurys.TabIndex = 454;
            this.lbToTreasurys.Text = "الى الخزينة";
            this.lbToTreasurys.Visible = false;
            // 
            // lbAmountCashToHardText
            // 
            this.lbAmountCashToHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashToHardText.AutoSize = true;
            this.lbAmountCashToHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashToHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashToHardText.Location = new System.Drawing.Point(416, 279);
            this.lbAmountCashToHardText.Name = "lbAmountCashToHardText";
            this.lbAmountCashToHardText.Size = new System.Drawing.Size(74, 29);
            this.lbAmountCashToHardText.TabIndex = 456;
            this.lbAmountCashToHardText.Text = "Balance :";
            this.lbAmountCashToHardText.Visible = false;
            // 
            // lbToEmolyee
            // 
            this.lbToEmolyee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbToEmolyee.AutoSize = true;
            this.lbToEmolyee.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbToEmolyee.ForeColor = System.Drawing.Color.Red;
            this.lbToEmolyee.Location = new System.Drawing.Point(715, 247);
            this.lbToEmolyee.Name = "lbToEmolyee";
            this.lbToEmolyee.Size = new System.Drawing.Size(87, 31);
            this.lbToEmolyee.TabIndex = 460;
            this.lbToEmolyee.Text = "الى الموظف";
            this.lbToEmolyee.Visible = false;
            // 
            // btnGetEmployee
            // 
            this.btnGetEmployee.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetEmployee.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetEmployee.FlatAppearance.BorderSize = 0;
            this.btnGetEmployee.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetEmployee.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetEmployee.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetEmployee.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetEmployee.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetEmployee.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetEmployee.IconSize = 25;
            this.btnGetEmployee.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetEmployee.Location = new System.Drawing.Point(389, 250);
            this.btnGetEmployee.Name = "btnGetEmployee";
            this.btnGetEmployee.Size = new System.Drawing.Size(30, 28);
            this.btnGetEmployee.TabIndex = 461;
            this.btnGetEmployee.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetEmployee.UseVisualStyleBackColor = false;
            this.btnGetEmployee.Visible = false;
            this.btnGetEmployee.Click += new System.EventHandler(this.btnGetEmployee_Click);
            // 
            // txtToEmplyeeName
            // 
            this.txtToEmplyeeName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToEmplyeeName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToEmplyeeName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToEmplyeeName.Enabled = false;
            this.txtToEmplyeeName.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToEmplyeeName.Location = new System.Drawing.Point(422, 249);
            this.txtToEmplyeeName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtToEmplyeeName.Multiline = true;
            this.txtToEmplyeeName.Name = "txtToEmplyeeName";
            this.txtToEmplyeeName.ReadOnly = true;
            this.txtToEmplyeeName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToEmplyeeName.Size = new System.Drawing.Size(290, 28);
            this.txtToEmplyeeName.TabIndex = 462;
            this.txtToEmplyeeName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtToEmplyeeName.Visible = false;
            // 
            // txtExpense
            // 
            this.txtExpense.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtExpense.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtExpense.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtExpense.Enabled = false;
            this.txtExpense.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtExpense.Location = new System.Drawing.Point(422, 249);
            this.txtExpense.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtExpense.Multiline = true;
            this.txtExpense.Name = "txtExpense";
            this.txtExpense.ReadOnly = true;
            this.txtExpense.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtExpense.Size = new System.Drawing.Size(290, 28);
            this.txtExpense.TabIndex = 463;
            this.txtExpense.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtExpense.Visible = false;
            // 
            // lbExpense
            // 
            this.lbExpense.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbExpense.AutoSize = true;
            this.lbExpense.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbExpense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbExpense.Location = new System.Drawing.Point(717, 250);
            this.lbExpense.Name = "lbExpense";
            this.lbExpense.Size = new System.Drawing.Size(71, 31);
            this.lbExpense.TabIndex = 464;
            this.lbExpense.Text = "المصروف";
            this.lbExpense.Visible = false;
            // 
            // btnGetExpense
            // 
            this.btnGetExpense.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetExpense.FlatAppearance.BorderSize = 0;
            this.btnGetExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetExpense.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetExpense.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetExpense.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetExpense.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetExpense.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetExpense.IconSize = 25;
            this.btnGetExpense.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetExpense.Location = new System.Drawing.Point(389, 250);
            this.btnGetExpense.Name = "btnGetExpense";
            this.btnGetExpense.Size = new System.Drawing.Size(30, 28);
            this.btnGetExpense.TabIndex = 465;
            this.btnGetExpense.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetExpense.UseVisualStyleBackColor = false;
            this.btnGetExpense.Visible = false;
            this.btnGetExpense.Click += new System.EventHandler(this.btnGetExpense_Click);
            // 
            // txtCustody
            // 
            this.txtCustody.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCustody.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCustody.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCustody.Enabled = false;
            this.txtCustody.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtCustody.Location = new System.Drawing.Point(422, 249);
            this.txtCustody.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCustody.Multiline = true;
            this.txtCustody.Name = "txtCustody";
            this.txtCustody.ReadOnly = true;
            this.txtCustody.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCustody.Size = new System.Drawing.Size(290, 28);
            this.txtCustody.TabIndex = 466;
            this.txtCustody.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCustody.Visible = false;
            // 
            // btnGetCustody
            // 
            this.btnGetCustody.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetCustody.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetCustody.FlatAppearance.BorderSize = 0;
            this.btnGetCustody.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetCustody.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetCustody.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetCustody.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetCustody.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetCustody.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetCustody.IconSize = 25;
            this.btnGetCustody.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetCustody.Location = new System.Drawing.Point(389, 250);
            this.btnGetCustody.Name = "btnGetCustody";
            this.btnGetCustody.Size = new System.Drawing.Size(30, 28);
            this.btnGetCustody.TabIndex = 467;
            this.btnGetCustody.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetCustody.UseVisualStyleBackColor = false;
            this.btnGetCustody.Visible = false;
            this.btnGetCustody.Click += new System.EventHandler(this.btnGetCustody_Click);
            // 
            // lbCustody
            // 
            this.lbCustody.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCustody.AutoSize = true;
            this.lbCustody.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbCustody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.lbCustody.Location = new System.Drawing.Point(717, 250);
            this.lbCustody.Name = "lbCustody";
            this.lbCustody.Size = new System.Drawing.Size(87, 31);
            this.lbCustody.TabIndex = 468;
            this.lbCustody.Text = "الى الموظف";
            this.lbCustody.Visible = false;
            // 
            // frmAddCashPayment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 394);
            this.Controls.Add(this.lbCustody);
            this.Controls.Add(this.btnGetCustody);
            this.Controls.Add(this.txtCustody);
            this.Controls.Add(this.btnGetExpense);
            this.Controls.Add(this.lbExpense);
            this.Controls.Add(this.txtExpense);
            this.Controls.Add(this.txtToEmplyeeName);
            this.Controls.Add(this.btnGetEmployee);
            this.Controls.Add(this.lbToEmolyee);
            this.Controls.Add(this.lbAmountTreasuryTo);
            this.Controls.Add(this.cmToreasurys);
            this.Controls.Add(this.lbToTreasurys);
            this.Controls.Add(this.lbAmountCashToHardText);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.txtToSupplierName);
            this.Controls.Add(this.lbSupplier);
            this.Controls.Add(this.lbAmountTreasuryFrom);
            this.Controls.Add(this.cmFromTreasurys);
            this.Controls.Add(this.lbFromTreasurys);
            this.Controls.Add(this.lbAmountCashFromHardText);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.lbAmountMyEstablishmentAccount);
            this.Controls.Add(this.lbAmountBanHardText);
            this.Controls.Add(this.txtToBankAccount);
            this.Controls.Add(this.lbToMyAccBank);
            this.Controls.Add(this.btnGetMyPersonalAccountTransfer);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lbUserName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNoteCheak);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmountTransfer);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbNameBank);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddCashPayment";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddCashPayment_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbAmountTreasuryFrom;
        private System.Windows.Forms.ComboBox cmFromTreasurys;
        private System.Windows.Forms.Label lbFromTreasurys;
        private System.Windows.Forms.RadioButton rbToExpense;
        private System.Windows.Forms.RadioButton rbToAnotherTreasury;
        private System.Windows.Forms.RadioButton rbToSupplier;
        private System.Windows.Forms.Label lbAmountCashFromHardText;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lbAmountMyEstablishmentAccount;
        private System.Windows.Forms.TextBox txtToBankAccount;
        private System.Windows.Forms.Label lbToMyAccBank;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountTransfer;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmountTransfer;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbNameBank;
        private System.Windows.Forms.RadioButton rbToMyAcc;
        private System.Windows.Forms.RadioButton rbEmployeeSalaries;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.TextBox txtToSupplierName;
        private System.Windows.Forms.Label lbSupplier;
        private System.Windows.Forms.Label lbAmountBanHardText;
        private System.Windows.Forms.Label lbAmountTreasuryTo;
        private System.Windows.Forms.ComboBox cmToreasurys;
        private System.Windows.Forms.Label lbToTreasurys;
        private System.Windows.Forms.Label lbAmountCashToHardText;
        private System.Windows.Forms.Label lbToEmolyee;
        private FontAwesome.Sharp.IconButton btnGetEmployee;
        private System.Windows.Forms.TextBox txtToEmplyeeName;
        private System.Windows.Forms.TextBox txtExpense;
        private System.Windows.Forms.Label lbExpense;
        private FontAwesome.Sharp.IconButton btnGetExpense;
        private System.Windows.Forms.RadioButton rbCustody;
        private System.Windows.Forms.TextBox txtCustody;
        private FontAwesome.Sharp.IconButton btnGetCustody;
        private System.Windows.Forms.Label lbCustody;
    }
}