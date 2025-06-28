namespace BDMM_System
{
    partial class frmAddEditCheck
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
            this.lbCheckCashingDate = new System.Windows.Forms.Label();
            this.dtCheckCashingDate = new System.Windows.Forms.DateTimePicker();
            this.gbCheckStatus = new System.Windows.Forms.GroupBox();
            this.lbChecckIsCancle = new System.Windows.Forms.Label();
            this.rbCheckIsLater = new System.Windows.Forms.RadioButton();
            this.rbCheckIsDone = new System.Windows.Forms.RadioButton();
            this.label27 = new System.Windows.Forms.Label();
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount = new System.Windows.Forms.Label();
            this.lbAmountMyEstablishmentAccount2 = new System.Windows.Forms.Label();
            this.lbAmountBankCheckHardText = new System.Windows.Forms.Label();
            this.txtCheckNumber = new System.Windows.Forms.TextBox();
            this.txtFromBankCheck = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmountCheck = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbNameBank = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbUserName = new System.Windows.Forms.Label();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtToPersonName = new System.Windows.Forms.TextBox();
            this.lbErrorMessageDontAlterAmount = new System.Windows.Forms.Label();
            this.lbErrorMessageDontAlterAmount2 = new System.Windows.Forms.Label();
            this.lbOrderID = new System.Windows.Forms.Label();
            this.btnDelete = new FontAwesome.Sharp.IconButton();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnGetMyPersonalAccountCheck = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.gbCheckStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbCheckCashingDate
            // 
            this.lbCheckCashingDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCheckCashingDate.AutoSize = true;
            this.lbCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 16.75F, System.Drawing.FontStyle.Bold);
            this.lbCheckCashingDate.ForeColor = System.Drawing.Color.DimGray;
            this.lbCheckCashingDate.Location = new System.Drawing.Point(924, 420);
            this.lbCheckCashingDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCheckCashingDate.Name = "lbCheckCashingDate";
            this.lbCheckCashingDate.Size = new System.Drawing.Size(139, 34);
            this.lbCheckCashingDate.TabIndex = 341;
            this.lbCheckCashingDate.Text = "موعد صرف الشيك";
            this.lbCheckCashingDate.Visible = false;
            // 
            // dtCheckCashingDate
            // 
            this.dtCheckCashingDate.Checked = false;
            this.dtCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.dtCheckCashingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtCheckCashingDate.Location = new System.Drawing.Point(660, 421);
            this.dtCheckCashingDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtCheckCashingDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtCheckCashingDate.Name = "dtCheckCashingDate";
            this.dtCheckCashingDate.Size = new System.Drawing.Size(252, 36);
            this.dtCheckCashingDate.TabIndex = 340;
            this.dtCheckCashingDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            this.dtCheckCashingDate.Visible = false;
            // 
            // gbCheckStatus
            // 
            this.gbCheckStatus.Controls.Add(this.rbCheckIsLater);
            this.gbCheckStatus.Controls.Add(this.rbCheckIsDone);
            this.gbCheckStatus.Location = new System.Drawing.Point(25, 411);
            this.gbCheckStatus.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbCheckStatus.Name = "gbCheckStatus";
            this.gbCheckStatus.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.gbCheckStatus.Size = new System.Drawing.Size(384, 53);
            this.gbCheckStatus.TabIndex = 335;
            this.gbCheckStatus.TabStop = false;
            // 
            // lbChecckIsCancle
            // 
            this.lbChecckIsCancle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbChecckIsCancle.AutoSize = true;
            this.lbChecckIsCancle.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold);
            this.lbChecckIsCancle.ForeColor = System.Drawing.Color.Red;
            this.lbChecckIsCancle.Location = new System.Drawing.Point(122, 478);
            this.lbChecckIsCancle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbChecckIsCancle.Name = "lbChecckIsCancle";
            this.lbChecckIsCancle.Size = new System.Drawing.Size(200, 56);
            this.lbChecckIsCancle.TabIndex = 389;
            this.lbChecckIsCancle.Text = "تم الغاء الشيك";
            this.lbChecckIsCancle.Visible = false;
            // 
            // rbCheckIsLater
            // 
            this.rbCheckIsLater.AutoSize = true;
            this.rbCheckIsLater.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCheckIsLater.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsLater.Location = new System.Drawing.Point(24, 12);
            this.rbCheckIsLater.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbCheckIsLater.Name = "rbCheckIsLater";
            this.rbCheckIsLater.Size = new System.Drawing.Size(125, 38);
            this.rbCheckIsLater.TabIndex = 1;
            this.rbCheckIsLater.Text = "لم يصرف بعد";
            this.rbCheckIsLater.UseVisualStyleBackColor = true;
            this.rbCheckIsLater.CheckedChanged += new System.EventHandler(this.rbCheckIsLater_CheckedChanged);
            // 
            // rbCheckIsDone
            // 
            this.rbCheckIsDone.AutoSize = true;
            this.rbCheckIsDone.Checked = true;
            this.rbCheckIsDone.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbCheckIsDone.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsDone.Location = new System.Drawing.Point(255, 11);
            this.rbCheckIsDone.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.rbCheckIsDone.Name = "rbCheckIsDone";
            this.rbCheckIsDone.Size = new System.Drawing.Size(92, 38);
            this.rbCheckIsDone.TabIndex = 0;
            this.rbCheckIsDone.TabStop = true;
            this.rbCheckIsDone.Text = "تم صرفه";
            this.rbCheckIsDone.UseVisualStyleBackColor = true;
            this.rbCheckIsDone.CheckedChanged += new System.EventHandler(this.rbCheckIsDone_CheckedChanged);
            this.rbCheckIsDone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // label27
            // 
            this.label27.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.DimGray;
            this.label27.Location = new System.Drawing.Point(415, 422);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(105, 37);
            this.label27.TabIndex = 339;
            this.label27.Text = "حالة الشيك";
            // 
            // lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount
            // 
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.AutoSize = true;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Location = new System.Drawing.Point(175, 258);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Name = "lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount";
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Size = new System.Drawing.Size(214, 29);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.TabIndex = 338;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Text = "لا يوجد هذا المبلغ في حسابك البنكي ";
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            // 
            // lbAmountMyEstablishmentAccount2
            // 
            this.lbAmountMyEstablishmentAccount2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountMyEstablishmentAccount2.AutoSize = true;
            this.lbAmountMyEstablishmentAccount2.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountMyEstablishmentAccount2.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountMyEstablishmentAccount2.Location = new System.Drawing.Point(683, 231);
            this.lbAmountMyEstablishmentAccount2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountMyEstablishmentAccount2.Name = "lbAmountMyEstablishmentAccount2";
            this.lbAmountMyEstablishmentAccount2.Size = new System.Drawing.Size(24, 38);
            this.lbAmountMyEstablishmentAccount2.TabIndex = 337;
            this.lbAmountMyEstablishmentAccount2.Text = "-";
            // 
            // lbAmountBankCheckHardText
            // 
            this.lbAmountBankCheckHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountBankCheckHardText.AutoSize = true;
            this.lbAmountBankCheckHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountBankCheckHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountBankCheckHardText.Location = new System.Drawing.Point(577, 231);
            this.lbAmountBankCheckHardText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountBankCheckHardText.Name = "lbAmountBankCheckHardText";
            this.lbAmountBankCheckHardText.Size = new System.Drawing.Size(102, 35);
            this.lbAmountBankCheckHardText.TabIndex = 336;
            this.lbAmountBankCheckHardText.Text = "Amount : ";
            // 
            // txtCheckNumber
            // 
            this.txtCheckNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCheckNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCheckNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCheckNumber.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtCheckNumber.Location = new System.Drawing.Point(20, 194);
            this.txtCheckNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtCheckNumber.MaxLength = 20;
            this.txtCheckNumber.Multiline = true;
            this.txtCheckNumber.Name = "txtCheckNumber";
            this.txtCheckNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCheckNumber.Size = new System.Drawing.Size(385, 34);
            this.txtCheckNumber.TabIndex = 2;
            this.txtCheckNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCheckNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // txtFromBankCheck
            // 
            this.txtFromBankCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBankCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBankCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBankCheck.Enabled = false;
            this.txtFromBankCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBankCheck.Location = new System.Drawing.Point(583, 196);
            this.txtFromBankCheck.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFromBankCheck.Multiline = true;
            this.txtFromBankCheck.Name = "txtFromBankCheck";
            this.txtFromBankCheck.ReadOnly = true;
            this.txtFromBankCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBankCheck.Size = new System.Drawing.Size(383, 34);
            this.txtFromBankCheck.TabIndex = 332;
            this.txtFromBankCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(577, 359);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(56, 29);
            this.label26.TabIndex = 330;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(973, 288);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 37);
            this.label14.TabIndex = 331;
            this.label14.Text = "ملاحظات";
            // 
            // txtNoteCheak
            // 
            this.txtNoteCheak.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteCheak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteCheak.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteCheak.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteCheak.Location = new System.Drawing.Point(583, 292);
            this.txtNoteCheak.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNoteCheak.MaxLength = 200;
            this.txtNoteCheak.Multiline = true;
            this.txtNoteCheak.Name = "txtNoteCheak";
            this.txtNoteCheak.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteCheak.Size = new System.Drawing.Size(381, 68);
            this.txtNoteCheak.TabIndex = 4;
            this.txtNoteCheak.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(973, 191);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(95, 37);
            this.label11.TabIndex = 328;
            this.label11.Text = "من حساب";
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.DimGray;
            this.label25.Location = new System.Drawing.Point(424, 288);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(62, 37);
            this.label25.TabIndex = 327;
            this.label25.Text = "المبلغ";
            // 
            // txtAmountCheck
            // 
            this.txtAmountCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountCheck.Location = new System.Drawing.Point(25, 292);
            this.txtAmountCheck.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountCheck.MaxLength = 13;
            this.txtAmountCheck.Multiline = true;
            this.txtAmountCheck.Name = "txtAmountCheck";
            this.txtAmountCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCheck.Size = new System.Drawing.Size(387, 34);
            this.txtAmountCheck.TabIndex = 3;
            this.txtAmountCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCheck.TextChanged += new System.EventHandler(this.txtAmountCheck_TextChanged);
            this.txtAmountCheck.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // label28
            // 
            this.label28.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.DimGray;
            this.label28.Location = new System.Drawing.Point(415, 194);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(96, 37);
            this.label28.TabIndex = 325;
            this.label28.Text = "رقم الشيك";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(267, 92);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(103, 37);
            this.label1.TabIndex = 342;
            this.label1.Text = "تاريخ كتابته";
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNameBank.ForeColor = System.Drawing.Color.Red;
            this.lbNameBank.Location = new System.Drawing.Point(412, -4);
            this.lbNameBank.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(268, 56);
            this.lbNameBank.TabIndex = 343;
            this.lbNameBank.Text = "البنك الاهلي المصري";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.CadetBlue;
            this.label2.Location = new System.Drawing.Point(935, 495);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(125, 37);
            this.label2.TabIndex = 344;
            this.label2.Text = "صدر عن طريق";
            // 
            // lbUserName
            // 
            this.lbUserName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbUserName.AutoSize = true;
            this.lbUserName.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbUserName.ForeColor = System.Drawing.Color.Maroon;
            this.lbUserName.Location = new System.Drawing.Point(780, 495);
            this.lbUserName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbUserName.Name = "lbUserName";
            this.lbUserName.Size = new System.Drawing.Size(113, 39);
            this.lbUserName.TabIndex = 345;
            this.lbUserName.Text = "محمد صلاح";
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(103, 91);
            this.lbReleaseDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(135, 39);
            this.lbReleaseDate.TabIndex = 346;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(984, 92);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 41);
            this.label3.TabIndex = 348;
            this.label3.Text = "لأمر";
            // 
            // txtToPersonName
            // 
            this.txtToPersonName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToPersonName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToPersonName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToPersonName.Enabled = false;
            this.txtToPersonName.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToPersonName.Location = new System.Drawing.Point(581, 100);
            this.txtToPersonName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtToPersonName.Multiline = true;
            this.txtToPersonName.Name = "txtToPersonName";
            this.txtToPersonName.ReadOnly = true;
            this.txtToPersonName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToPersonName.Size = new System.Drawing.Size(383, 34);
            this.txtToPersonName.TabIndex = 349;
            this.txtToPersonName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbErrorMessageDontAlterAmount
            // 
            this.lbErrorMessageDontAlterAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageDontAlterAmount.AutoSize = true;
            this.lbErrorMessageDontAlterAmount.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageDontAlterAmount.ForeColor = System.Drawing.Color.Blue;
            this.lbErrorMessageDontAlterAmount.Location = new System.Drawing.Point(241, 332);
            this.lbErrorMessageDontAlterAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageDontAlterAmount.Name = "lbErrorMessageDontAlterAmount";
            this.lbErrorMessageDontAlterAmount.Size = new System.Drawing.Size(157, 29);
            this.lbErrorMessageDontAlterAmount.TabIndex = 351;
            this.lbErrorMessageDontAlterAmount.Text = "غير مسموح بتعديل المبلغ ";
            this.lbErrorMessageDontAlterAmount.Visible = false;
            // 
            // lbErrorMessageDontAlterAmount2
            // 
            this.lbErrorMessageDontAlterAmount2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageDontAlterAmount2.AutoSize = true;
            this.lbErrorMessageDontAlterAmount2.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageDontAlterAmount2.ForeColor = System.Drawing.Color.Blue;
            this.lbErrorMessageDontAlterAmount2.Location = new System.Drawing.Point(183, 358);
            this.lbErrorMessageDontAlterAmount2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageDontAlterAmount2.Name = "lbErrorMessageDontAlterAmount2";
            this.lbErrorMessageDontAlterAmount2.Size = new System.Drawing.Size(208, 29);
            this.lbErrorMessageDontAlterAmount2.TabIndex = 352;
            this.lbErrorMessageDontAlterAmount2.Text = "لأن الشيك مرتبط بعملية التوريد رقم ";
            this.lbErrorMessageDontAlterAmount2.Visible = false;
            // 
            // lbOrderID
            // 
            this.lbOrderID.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbOrderID.AutoSize = true;
            this.lbOrderID.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.lbOrderID.ForeColor = System.Drawing.Color.DarkRed;
            this.lbOrderID.Location = new System.Drawing.Point(79, 361);
            this.lbOrderID.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbOrderID.Name = "lbOrderID";
            this.lbOrderID.Size = new System.Drawing.Size(60, 27);
            this.lbOrderID.TabIndex = 353;
            this.lbOrderID.Text = "4545";
            this.lbOrderID.Visible = false;
            // 
            // btnDelete
            // 
            this.btnDelete.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDelete.BackColor = System.Drawing.Color.DarkRed;
            this.btnDelete.FlatAppearance.BorderSize = 0;
            this.btnDelete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDelete.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDelete.ForeColor = System.Drawing.Color.White;
            this.btnDelete.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnDelete.IconColor = System.Drawing.Color.White;
            this.btnDelete.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDelete.IconSize = 30;
            this.btnDelete.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDelete.Location = new System.Drawing.Point(463, 505);
            this.btnDelete.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(145, 43);
            this.btnDelete.TabIndex = 354;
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
            this.btnSearchName.Location = new System.Drawing.Point(532, 100);
            this.btnSearchName.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(40, 34);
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
            this.btnSave.Location = new System.Drawing.Point(463, 505);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 43);
            this.btnSave.TabIndex = 347;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnGetMyPersonalAccountCheck
            // 
            this.btnGetMyPersonalAccountCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetMyPersonalAccountCheck.BackColor = System.Drawing.Color.White;
            this.btnGetMyPersonalAccountCheck.FlatAppearance.BorderSize = 0;
            this.btnGetMyPersonalAccountCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetMyPersonalAccountCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetMyPersonalAccountCheck.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetMyPersonalAccountCheck.IconColor = System.Drawing.Color.DimGray;
            this.btnGetMyPersonalAccountCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetMyPersonalAccountCheck.IconSize = 20;
            this.btnGetMyPersonalAccountCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetMyPersonalAccountCheck.Location = new System.Drawing.Point(536, 198);
            this.btnGetMyPersonalAccountCheck.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGetMyPersonalAccountCheck.Name = "btnGetMyPersonalAccountCheck";
            this.btnGetMyPersonalAccountCheck.Size = new System.Drawing.Size(37, 28);
            this.btnGetMyPersonalAccountCheck.TabIndex = 1;
            this.btnGetMyPersonalAccountCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountCheck.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountCheck.Click += new System.EventHandler(this.btnGetMyPersonalAccountCheck_Click);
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
            this.iconButton1.Location = new System.Drawing.Point(1015, 5);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(53, 42);
            this.iconButton1.TabIndex = 358;
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // frmAddEditCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1085, 555);
            this.Controls.Add(this.lbChecckIsCancle);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.lbOrderID);
            this.Controls.Add(this.lbErrorMessageDontAlterAmount2);
            this.Controls.Add(this.lbErrorMessageDontAlterAmount);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.txtToPersonName);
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
            this.Controls.Add(this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount);
            this.Controls.Add(this.lbAmountMyEstablishmentAccount2);
            this.Controls.Add(this.lbAmountBankCheckHardText);
            this.Controls.Add(this.txtCheckNumber);
            this.Controls.Add(this.txtFromBankCheck);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNoteCheak);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmountCheck);
            this.Controls.Add(this.label28);
            this.Controls.Add(this.btnGetMyPersonalAccountCheck);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmAddEditCheck";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditCheck_Load);
            this.gbCheckStatus.ResumeLayout(false);
            this.gbCheckStatus.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbCheckCashingDate;
        private System.Windows.Forms.DateTimePicker dtCheckCashingDate;
        private System.Windows.Forms.GroupBox gbCheckStatus;
        private System.Windows.Forms.RadioButton rbCheckIsLater;
        private System.Windows.Forms.RadioButton rbCheckIsDone;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount;
        private System.Windows.Forms.Label lbAmountMyEstablishmentAccount2;
        private System.Windows.Forms.Label lbAmountBankCheckHardText;
        private System.Windows.Forms.TextBox txtCheckNumber;
        private System.Windows.Forms.TextBox txtFromBankCheck;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmountCheck;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbNameBank;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbUserName;
        private System.Windows.Forms.Label lbReleaseDate;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtToPersonName;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.Label lbErrorMessageDontAlterAmount;
        private System.Windows.Forms.Label lbErrorMessageDontAlterAmount2;
        private System.Windows.Forms.Label lbOrderID;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountCheck;
        private FontAwesome.Sharp.IconButton btnDelete;
        private System.Windows.Forms.Label lbChecckIsCancle;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}