namespace BDMM_System
{
    partial class frmAddEditCheckIncoming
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
            this.lbSaleID = new System.Windows.Forms.Label();
            this.lbErrorMessageDontAlterAmount2 = new System.Windows.Forms.Label();
            this.lbErrorMessageDontAlterAmount = new System.Windows.Forms.Label();
            this.txtFromPersonName = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.lbUserName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbNameBank = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbCheckCashingDate = new System.Windows.Forms.Label();
            this.dtCheckCashingDate = new System.Windows.Forms.DateTimePicker();
            this.gbCheckStatus = new System.Windows.Forms.GroupBox();
            this.rbCheckIsLater = new System.Windows.Forms.RadioButton();
            this.rbCheckIsDone = new System.Windows.Forms.RadioButton();
            this.label27 = new System.Windows.Forms.Label();
            this.txtCheckNumber = new System.Windows.Forms.TextBox();
            this.txtFromBankCheck = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmountCheck = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.btnDelete = new FontAwesome.Sharp.IconButton();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnGetBanks = new FontAwesome.Sharp.IconButton();
            this.gbTransferBalance = new System.Windows.Forms.GroupBox();
            this.gbCash = new System.Windows.Forms.GroupBox();
            this.lbAmountTreasury = new System.Windows.Forms.Label();
            this.cmTreasurys = new System.Windows.Forms.ComboBox();
            this.lbAmountCashHardText = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAmountCash = new System.Windows.Forms.TextBox();
            this.gbBanks = new System.Windows.Forms.GroupBox();
            this.txtToBank = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtAmountBank = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.btnGetMyPersonalAccountTransfer = new FontAwesome.Sharp.IconButton();
            this.lbRemainingAmount = new System.Windows.Forms.Label();
            this.lbErrorMessageIfAmountMoreThanReq = new System.Windows.Forms.Label();
            this.lbChecckIsCancle = new System.Windows.Forms.Label();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.gbCheckStatus.SuspendLayout();
            this.gbTransferBalance.SuspendLayout();
            this.gbCash.SuspendLayout();
            this.gbBanks.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbSaleID
            // 
            this.lbSaleID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbSaleID.AutoSize = true;
            this.lbSaleID.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.lbSaleID.ForeColor = System.Drawing.Color.DarkRed;
            this.lbSaleID.Location = new System.Drawing.Point(66, 250);
            this.lbSaleID.Name = "lbSaleID";
            this.lbSaleID.Size = new System.Drawing.Size(50, 22);
            this.lbSaleID.TabIndex = 383;
            this.lbSaleID.Text = "4545";
            this.lbSaleID.Visible = false;
            // 
            // lbErrorMessageDontAlterAmount2
            // 
            this.lbErrorMessageDontAlterAmount2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageDontAlterAmount2.AutoSize = true;
            this.lbErrorMessageDontAlterAmount2.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageDontAlterAmount2.ForeColor = System.Drawing.Color.Blue;
            this.lbErrorMessageDontAlterAmount2.Location = new System.Drawing.Point(144, 248);
            this.lbErrorMessageDontAlterAmount2.Name = "lbErrorMessageDontAlterAmount2";
            this.lbErrorMessageDontAlterAmount2.Size = new System.Drawing.Size(168, 24);
            this.lbErrorMessageDontAlterAmount2.TabIndex = 382;
            this.lbErrorMessageDontAlterAmount2.Text = "لأن الشيك مرتبط بعملية البيع رقم ";
            this.lbErrorMessageDontAlterAmount2.Visible = false;
            // 
            // lbErrorMessageDontAlterAmount
            // 
            this.lbErrorMessageDontAlterAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageDontAlterAmount.AutoSize = true;
            this.lbErrorMessageDontAlterAmount.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageDontAlterAmount.ForeColor = System.Drawing.Color.Blue;
            this.lbErrorMessageDontAlterAmount.Location = new System.Drawing.Point(180, 225);
            this.lbErrorMessageDontAlterAmount.Name = "lbErrorMessageDontAlterAmount";
            this.lbErrorMessageDontAlterAmount.Size = new System.Drawing.Size(132, 24);
            this.lbErrorMessageDontAlterAmount.TabIndex = 381;
            this.lbErrorMessageDontAlterAmount.Text = "غير مسموح بتعديل المبلغ ";
            this.lbErrorMessageDontAlterAmount.Visible = false;
            // 
            // txtFromPersonName
            // 
            this.txtFromPersonName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromPersonName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromPersonName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromPersonName.Enabled = false;
            this.txtFromPersonName.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromPersonName.Location = new System.Drawing.Point(443, 70);
            this.txtFromPersonName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromPersonName.Multiline = true;
            this.txtFromPersonName.Name = "txtFromPersonName";
            this.txtFromPersonName.ReadOnly = true;
            this.txtFromPersonName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromPersonName.Size = new System.Drawing.Size(287, 28);
            this.txtFromPersonName.TabIndex = 379;
            this.txtFromPersonName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(734, 65);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(88, 34);
            this.label3.TabIndex = 378;
            this.label3.Text = "من العميل";
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(19, 5);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(112, 32);
            this.lbReleaseDate.TabIndex = 376;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // lbUserName
            // 
            this.lbUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbUserName.ForeColor = System.Drawing.Color.Maroon;
            this.lbUserName.Location = new System.Drawing.Point(589, 336);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(89, 32);
            this.lbUserName.TabIndex = 375;
            this.lbUserName.Text = "محمد صلاح";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(711, 336);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(96, 31);
            this.label2.TabIndex = 374;
            this.label2.Text = "مستلم الشيك";
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNameBank.ForeColor = System.Drawing.Color.Red;
            this.lbNameBank.Location = new System.Drawing.Point(315, -4);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(211, 45);
            this.lbNameBank.TabIndex = 373;
            this.lbNameBank.Text = "البنك الاهلي المصري";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(142, 6);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(84, 31);
            this.label1.TabIndex = 372;
            this.label1.Text = "تاريخ كتابته";
            // 
            // lbCheckCashingDate
            // 
            this.lbCheckCashingDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCheckCashingDate.AutoSize = true;
            this.lbCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbCheckCashingDate.ForeColor = System.Drawing.Color.DimGray;
            this.lbCheckCashingDate.Location = new System.Drawing.Point(691, 289);
            this.lbCheckCashingDate.Name = "lbCheckCashingDate";
            this.lbCheckCashingDate.Size = new System.Drawing.Size(139, 34);
            this.lbCheckCashingDate.TabIndex = 371;
            this.lbCheckCashingDate.Text = "موعد صرف الشيك";
            // 
            // dtCheckCashingDate
            // 
            this.dtCheckCashingDate.Checked = false;
            this.dtCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.dtCheckCashingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtCheckCashingDate.Location = new System.Drawing.Point(488, 288);
            this.dtCheckCashingDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtCheckCashingDate.Name = "dtCheckCashingDate";
            this.dtCheckCashingDate.Size = new System.Drawing.Size(190, 30);
            this.dtCheckCashingDate.TabIndex = 5;
            this.dtCheckCashingDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            // 
            // gbCheckStatus
            // 
            this.gbCheckStatus.Controls.Add(this.rbCheckIsLater);
            this.gbCheckStatus.Controls.Add(this.rbCheckIsDone);
            this.gbCheckStatus.Location = new System.Drawing.Point(14, 281);
            this.gbCheckStatus.Name = "gbCheckStatus";
            this.gbCheckStatus.Size = new System.Drawing.Size(288, 43);
            this.gbCheckStatus.TabIndex = 365;
            this.gbCheckStatus.TabStop = false;
            // 
            // rbCheckIsLater
            // 
            this.rbCheckIsLater.AutoSize = true;
            this.rbCheckIsLater.Checked = true;
            this.rbCheckIsLater.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCheckIsLater.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsLater.Location = new System.Drawing.Point(19, 8);
            this.rbCheckIsLater.Name = "rbCheckIsLater";
            this.rbCheckIsLater.Size = new System.Drawing.Size(100, 31);
            this.rbCheckIsLater.TabIndex = 1;
            this.rbCheckIsLater.TabStop = true;
            this.rbCheckIsLater.Text = "لم يصرف بعد";
            this.rbCheckIsLater.UseVisualStyleBackColor = true;
            this.rbCheckIsLater.CheckedChanged += new System.EventHandler(this.rbCheckIsLater_CheckedChanged);
            // 
            // rbCheckIsDone
            // 
            this.rbCheckIsDone.AutoSize = true;
            this.rbCheckIsDone.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCheckIsDone.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsDone.Location = new System.Drawing.Point(191, 8);
            this.rbCheckIsDone.Name = "rbCheckIsDone";
            this.rbCheckIsDone.Size = new System.Drawing.Size(74, 31);
            this.rbCheckIsDone.TabIndex = 0;
            this.rbCheckIsDone.Text = "تم صرفه";
            this.rbCheckIsDone.UseVisualStyleBackColor = true;
            this.rbCheckIsDone.CheckedChanged += new System.EventHandler(this.rbCheckIsDone_CheckedChanged);
            // 
            // label27
            // 
            this.label27.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.DimGray;
            this.label27.Location = new System.Drawing.Point(316, 288);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(95, 34);
            this.label27.TabIndex = 369;
            this.label27.Text = "حالة الشيك";
            // 
            // txtCheckNumber
            // 
            this.txtCheckNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCheckNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCheckNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCheckNumber.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtCheckNumber.Location = new System.Drawing.Point(20, 133);
            this.txtCheckNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCheckNumber.MaxLength = 20;
            this.txtCheckNumber.Multiline = true;
            this.txtCheckNumber.Name = "txtCheckNumber";
            this.txtCheckNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCheckNumber.Size = new System.Drawing.Size(289, 28);
            this.txtCheckNumber.TabIndex = 2;
            this.txtCheckNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCheckNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCheckNumber_KeyPress);
            // 
            // txtFromBankCheck
            // 
            this.txtFromBankCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBankCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBankCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBankCheck.Enabled = false;
            this.txtFromBankCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBankCheck.Location = new System.Drawing.Point(443, 132);
            this.txtFromBankCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFromBankCheck.Multiline = true;
            this.txtFromBankCheck.Name = "txtFromBankCheck";
            this.txtFromBankCheck.ReadOnly = true;
            this.txtFromBankCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBankCheck.Size = new System.Drawing.Size(287, 28);
            this.txtFromBankCheck.TabIndex = 362;
            this.txtFromBankCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(439, 249);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(45, 23);
            this.label26.TabIndex = 360;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(736, 192);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(80, 34);
            this.label14.TabIndex = 361;
            this.label14.Text = "ملاحظات";
            // 
            // txtNoteCheak
            // 
            this.txtNoteCheak.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteCheak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteCheak.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteCheak.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteCheak.Location = new System.Drawing.Point(443, 194);
            this.txtNoteCheak.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNoteCheak.MaxLength = 200;
            this.txtNoteCheak.Multiline = true;
            this.txtNoteCheak.Name = "txtNoteCheak";
            this.txtNoteCheak.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteCheak.Size = new System.Drawing.Size(286, 55);
            this.txtNoteCheak.TabIndex = 4;
            this.txtNoteCheak.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(746, 130);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(53, 34);
            this.label11.TabIndex = 358;
            this.label11.Text = "البنك";
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.DimGray;
            this.label25.Location = new System.Drawing.Point(317, 191);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(56, 34);
            this.label25.TabIndex = 357;
            this.label25.Text = "المبلغ";
            // 
            // txtAmountCheck
            // 
            this.txtAmountCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCheck.Enabled = false;
            this.txtAmountCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountCheck.Location = new System.Drawing.Point(18, 194);
            this.txtAmountCheck.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmountCheck.MaxLength = 13;
            this.txtAmountCheck.Multiline = true;
            this.txtAmountCheck.Name = "txtAmountCheck";
            this.txtAmountCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCheck.Size = new System.Drawing.Size(290, 28);
            this.txtAmountCheck.TabIndex = 3;
            this.txtAmountCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCheck.TextChanged += new System.EventHandler(this.txtAmountCheck_TextChanged);
            this.txtAmountCheck.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCheckNumber_KeyPress);
            // 
            // label28
            // 
            this.label28.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.DimGray;
            this.label28.Location = new System.Drawing.Point(316, 130);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(86, 34);
            this.label28.TabIndex = 355;
            this.label28.Text = "رقم الشيك";
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.IconChar = FontAwesome.Sharp.IconChar.Trash;
            this.btnDelete.IconColor = System.Drawing.Color.White;
            this.btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDelete.IconSize = 30;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(375, 568);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(109, 35);
            this.btnDelete.TabIndex = 384;
            this.btnDelete.Text = "حذف";
            this.btnDelete.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDelete.UseVisualStyleBackColor = false;
            this.btnDelete.Visible = false;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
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
            this.btnSearchName.Location = new System.Drawing.Point(406, 70);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(30, 28);
            this.btnSearchName.TabIndex = 0;
            this.btnSearchName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchName.UseVisualStyleBackColor = false;
            this.btnSearchName.Click += new System.EventHandler(this.btnSearchName_Click);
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
            this.btnSave.Location = new System.Drawing.Point(360, 568);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 35);
            this.btnSave.TabIndex = 377;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.btnGetBanks.Location = new System.Drawing.Point(410, 135);
            this.btnGetBanks.Name = "btnGetBanks";
            this.btnGetBanks.Size = new System.Drawing.Size(28, 23);
            this.btnGetBanks.TabIndex = 1;
            this.btnGetBanks.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetBanks.UseVisualStyleBackColor = false;
            this.btnGetBanks.Click += new System.EventHandler(this.btnGetMyPersonalAccountCheck_Click);
            // 
            // gbTransferBalance
            // 
            this.gbTransferBalance.Controls.Add(this.gbCash);
            this.gbTransferBalance.Controls.Add(this.gbBanks);
            this.gbTransferBalance.Enabled = false;
            this.gbTransferBalance.Location = new System.Drawing.Point(4, 378);
            this.gbTransferBalance.Name = "gbTransferBalance";
            this.gbTransferBalance.Size = new System.Drawing.Size(825, 181);
            this.gbTransferBalance.TabIndex = 385;
            this.gbTransferBalance.TabStop = false;
            // 
            // gbCash
            // 
            this.gbCash.Controls.Add(this.lbAmountTreasury);
            this.gbCash.Controls.Add(this.cmTreasurys);
            this.gbCash.Controls.Add(this.lbAmountCashHardText);
            this.gbCash.Controls.Add(this.label15);
            this.gbCash.Controls.Add(this.label13);
            this.gbCash.Controls.Add(this.txtAmountCash);
            this.gbCash.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbCash.Location = new System.Drawing.Point(10, 10);
            this.gbCash.Name = "gbCash";
            this.gbCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.gbCash.Size = new System.Drawing.Size(389, 158);
            this.gbCash.TabIndex = 386;
            this.gbCash.TabStop = false;
            this.gbCash.Text = "نقدي";
            // 
            // lbAmountTreasury
            // 
            this.lbAmountTreasury.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountTreasury.AutoSize = true;
            this.lbAmountTreasury.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasury.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasury.Location = new System.Drawing.Point(106, 20);
            this.lbAmountTreasury.Name = "lbAmountTreasury";
            this.lbAmountTreasury.Size = new System.Drawing.Size(19, 31);
            this.lbAmountTreasury.TabIndex = 303;
            this.lbAmountTreasury.Text = "-";
            // 
            // cmTreasurys
            // 
            this.cmTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmTreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmTreasurys.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.cmTreasurys.FormattingEnabled = true;
            this.cmTreasurys.Location = new System.Drawing.Point(26, 52);
            this.cmTreasurys.Name = "cmTreasurys";
            this.cmTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmTreasurys.Size = new System.Drawing.Size(290, 29);
            this.cmTreasurys.TabIndex = 300;
            // 
            // lbAmountCashHardText
            // 
            this.lbAmountCashHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashHardText.AutoSize = true;
            this.lbAmountCashHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashHardText.Location = new System.Drawing.Point(23, 21);
            this.lbAmountCashHardText.Name = "lbAmountCashHardText";
            this.lbAmountCashHardText.Size = new System.Drawing.Size(74, 29);
            this.lbAmountCashHardText.TabIndex = 302;
            this.lbAmountCashHardText.Text = ": Balance";
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.DimGray;
            this.label15.Location = new System.Drawing.Point(331, 49);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(56, 31);
            this.label15.TabIndex = 299;
            this.label15.Text = "الخزينة";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.Location = new System.Drawing.Point(330, 109);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(51, 31);
            this.label13.TabIndex = 298;
            this.label13.Text = "المبلغ";
            // 
            // txtAmountCash
            // 
            this.txtAmountCash.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCash.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountCash.Location = new System.Drawing.Point(29, 113);
            this.txtAmountCash.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmountCash.MaxLength = 13;
            this.txtAmountCash.Multiline = true;
            this.txtAmountCash.Name = "txtAmountCash";
            this.txtAmountCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCash.Size = new System.Drawing.Size(290, 28);
            this.txtAmountCash.TabIndex = 297;
            this.txtAmountCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCash.TextChanged += new System.EventHandler(this.txtAmountCash_TextChanged);
            this.txtAmountCash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCash_KeyPress);
            // 
            // gbBanks
            // 
            this.gbBanks.Controls.Add(this.txtToBank);
            this.gbBanks.Controls.Add(this.label19);
            this.gbBanks.Controls.Add(this.txtAmountBank);
            this.gbBanks.Controls.Add(this.label23);
            this.gbBanks.Controls.Add(this.btnGetMyPersonalAccountTransfer);
            this.gbBanks.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbBanks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbBanks.Location = new System.Drawing.Point(409, 10);
            this.gbBanks.Name = "gbBanks";
            this.gbBanks.Size = new System.Drawing.Size(397, 158);
            this.gbBanks.TabIndex = 303;
            this.gbBanks.TabStop = false;
            this.gbBanks.Text = "تحويل مصرفي";
            // 
            // txtToBank
            // 
            this.txtToBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToBank.Enabled = false;
            this.txtToBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToBank.Location = new System.Drawing.Point(30, 52);
            this.txtToBank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtToBank.Multiline = true;
            this.txtToBank.Name = "txtToBank";
            this.txtToBank.ReadOnly = true;
            this.txtToBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToBank.Size = new System.Drawing.Size(290, 28);
            this.txtToBank.TabIndex = 312;
            this.txtToBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label19
            // 
            this.label19.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.DimGray;
            this.label19.Location = new System.Drawing.Point(331, 109);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(51, 31);
            this.label19.TabIndex = 305;
            this.label19.Text = "المبلغ";
            // 
            // txtAmountBank
            // 
            this.txtAmountBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountBank.Enabled = false;
            this.txtAmountBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountBank.Location = new System.Drawing.Point(31, 113);
            this.txtAmountBank.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmountBank.MaxLength = 13;
            this.txtAmountBank.Multiline = true;
            this.txtAmountBank.Name = "txtAmountBank";
            this.txtAmountBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountBank.Size = new System.Drawing.Size(289, 28);
            this.txtAmountBank.TabIndex = 304;
            this.txtAmountBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountBank.TextChanged += new System.EventHandler(this.txtAmountBank_TextChanged);
            this.txtAmountBank.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCash_KeyPress);
            // 
            // label23
            // 
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.DimGray;
            this.label23.Location = new System.Drawing.Point(318, 52);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(77, 31);
            this.label23.TabIndex = 299;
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
            this.btnGetMyPersonalAccountTransfer.Location = new System.Drawing.Point(2, 53);
            this.btnGetMyPersonalAccountTransfer.Name = "btnGetMyPersonalAccountTransfer";
            this.btnGetMyPersonalAccountTransfer.Size = new System.Drawing.Size(23, 26);
            this.btnGetMyPersonalAccountTransfer.TabIndex = 309;
            this.btnGetMyPersonalAccountTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountTransfer.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountTransfer.Click += new System.EventHandler(this.btnGetMyPersonalAccountTransfer_Click);
            // 
            // lbRemainingAmount
            // 
            this.lbRemainingAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbRemainingAmount.AutoSize = true;
            this.lbRemainingAmount.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRemainingAmount.ForeColor = System.Drawing.Color.Red;
            this.lbRemainingAmount.Location = new System.Drawing.Point(34, 346);
            this.lbRemainingAmount.Name = "lbRemainingAmount";
            this.lbRemainingAmount.Size = new System.Drawing.Size(26, 35);
            this.lbRemainingAmount.TabIndex = 386;
            this.lbRemainingAmount.Text = "0";
            // 
            // lbErrorMessageIfAmountMoreThanReq
            // 
            this.lbErrorMessageIfAmountMoreThanReq.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountMoreThanReq.AutoSize = true;
            this.lbErrorMessageIfAmountMoreThanReq.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountMoreThanReq.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountMoreThanReq.Location = new System.Drawing.Point(329, 355);
            this.lbErrorMessageIfAmountMoreThanReq.Name = "lbErrorMessageIfAmountMoreThanReq";
            this.lbErrorMessageIfAmountMoreThanReq.Size = new System.Drawing.Size(159, 29);
            this.lbErrorMessageIfAmountMoreThanReq.TabIndex = 387;
            this.lbErrorMessageIfAmountMoreThanReq.Text = "المبلغ اكثر من مبلغ الشيك";
            this.lbErrorMessageIfAmountMoreThanReq.Visible = false;
            // 
            // lbChecckIsCancle
            // 
            this.lbChecckIsCancle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbChecckIsCancle.AutoSize = true;
            this.lbChecckIsCancle.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold);
            this.lbChecckIsCancle.ForeColor = System.Drawing.Color.Red;
            this.lbChecckIsCancle.Location = new System.Drawing.Point(98, 83);
            this.lbChecckIsCancle.Name = "lbChecckIsCancle";
            this.lbChecckIsCancle.Size = new System.Drawing.Size(159, 45);
            this.lbChecckIsCancle.TabIndex = 388;
            this.lbChecckIsCancle.Text = "تم الغاء الشيك";
            this.lbChecckIsCancle.Visible = false;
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
            this.iconButton1.Location = new System.Drawing.Point(784, 5);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(40, 34);
            this.iconButton1.TabIndex = 389;
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // frmAddEditCheckIncoming
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(836, 611);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.lbChecckIsCancle);
            this.Controls.Add(this.lbErrorMessageIfAmountMoreThanReq);
            this.Controls.Add(this.lbRemainingAmount);
            this.Controls.Add(this.gbTransferBalance);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lbSaleID);
            this.Controls.Add(this.lbErrorMessageDontAlterAmount2);
            this.Controls.Add(this.lbErrorMessageDontAlterAmount);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.txtFromPersonName);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.lbUserName);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbNameBank);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbCheckCashingDate);
            this.Controls.Add(this.dtCheckCashingDate);
            this.Controls.Add(this.gbCheckStatus);
            this.Controls.Add(this.label27);
            this.Controls.Add(this.txtCheckNumber);
            this.Controls.Add(this.txtFromBankCheck);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNoteCheak);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmountCheck);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.btnGetBanks);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditCheckIncoming";
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditCheckIncoming_Load);
            this.gbCheckStatus.ResumeLayout(false);
            this.gbCheckStatus.PerformLayout();
            this.gbTransferBalance.ResumeLayout(false);
            this.gbCash.ResumeLayout(false);
            this.gbCash.PerformLayout();
            this.gbBanks.ResumeLayout(false);
            this.gbBanks.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnDelete;
        private System.Windows.Forms.Label lbSaleID;
        private System.Windows.Forms.Label lbErrorMessageDontAlterAmount2;
        private System.Windows.Forms.Label lbErrorMessageDontAlterAmount;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.TextBox txtFromPersonName;
        private System.Windows.Forms.Label label3;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbNameBank;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbCheckCashingDate;
        private System.Windows.Forms.DateTimePicker dtCheckCashingDate;
        private System.Windows.Forms.GroupBox gbCheckStatus;
        private System.Windows.Forms.RadioButton rbCheckIsLater;
        private System.Windows.Forms.RadioButton rbCheckIsDone;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.TextBox txtCheckNumber;
        private System.Windows.Forms.TextBox txtFromBankCheck;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmountCheck;
        private System.Windows.Forms.Label label28;
        private FontAwesome.Sharp.IconButton btnGetBanks;
        private System.Windows.Forms.GroupBox gbTransferBalance;
        private System.Windows.Forms.GroupBox gbCash;
        private System.Windows.Forms.Label lbAmountTreasury;
        private System.Windows.Forms.ComboBox cmTreasurys;
        private System.Windows.Forms.Label lbAmountCashHardText;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtAmountCash;
        private System.Windows.Forms.GroupBox gbBanks;
        private System.Windows.Forms.TextBox txtToBank;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAmountBank;
        private System.Windows.Forms.Label label23;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountTransfer;
        private System.Windows.Forms.Label lbRemainingAmount;
        private System.Windows.Forms.Label lbErrorMessageIfAmountMoreThanReq;
        private System.Windows.Forms.Label lbChecckIsCancle;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}