namespace BDMM_System
{
    partial class frmAddPaymentReminders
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
            this.txtTo = new System.Windows.Forms.TextBox();
            this.lbTo = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbAnother = new System.Windows.Forms.RadioButton();
            this.rbEmployee = new System.Windows.Forms.RadioButton();
            this.rbClient = new System.Windows.Forms.RadioButton();
            this.rbExpense = new System.Windows.Forms.RadioButton();
            this.rbToSupplier = new System.Windows.Forms.RadioButton();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmountTransfer = new System.Windows.Forms.TextBox();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.lbNameBank = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.cbSellType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lbNextPaymentDate = new System.Windows.Forms.Label();
            this.dtNextPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.btnGetPerson = new FontAwesome.Sharp.IconButton();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtTo
            // 
            this.txtTo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtTo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtTo.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTo.Enabled = false;
            this.txtTo.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtTo.Location = new System.Drawing.Point(450, 296);
            this.txtTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTo.Multiline = true;
            this.txtTo.Name = "txtTo";
            this.txtTo.ReadOnly = true;
            this.txtTo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTo.Size = new System.Drawing.Size(290, 28);
            this.txtTo.TabIndex = 517;
            this.txtTo.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbTo
            // 
            this.lbTo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTo.AutoSize = true;
            this.lbTo.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbTo.ForeColor = System.Drawing.Color.DimGray;
            this.lbTo.Location = new System.Drawing.Point(751, 293);
            this.lbTo.Name = "lbTo";
            this.lbTo.Size = new System.Drawing.Size(51, 31);
            this.lbTo.TabIndex = 513;
            this.lbTo.Text = "المورد";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbAnother);
            this.groupBox2.Controls.Add(this.rbEmployee);
            this.groupBox2.Controls.Add(this.rbClient);
            this.groupBox2.Controls.Add(this.rbExpense);
            this.groupBox2.Controls.Add(this.rbToSupplier);
            this.groupBox2.Location = new System.Drawing.Point(42, 156);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(778, 52);
            this.groupBox2.TabIndex = 502;
            this.groupBox2.TabStop = false;
            // 
            // rbAnother
            // 
            this.rbAnother.AutoSize = true;
            this.rbAnother.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold);
            this.rbAnother.ForeColor = System.Drawing.Color.Indigo;
            this.rbAnother.Location = new System.Drawing.Point(52, 12);
            this.rbAnother.Name = "rbAnother";
            this.rbAnother.Size = new System.Drawing.Size(70, 38);
            this.rbAnother.TabIndex = 6;
            this.rbAnother.Text = "اخرى";
            this.rbAnother.UseVisualStyleBackColor = true;
            this.rbAnother.CheckedChanged += new System.EventHandler(this.rbExpense_CheckedChanged);
            // 
            // rbEmployee
            // 
            this.rbEmployee.AutoSize = true;
            this.rbEmployee.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold);
            this.rbEmployee.ForeColor = System.Drawing.Color.Red;
            this.rbEmployee.Location = new System.Drawing.Point(383, 12);
            this.rbEmployee.Name = "rbEmployee";
            this.rbEmployee.Size = new System.Drawing.Size(78, 38);
            this.rbEmployee.TabIndex = 4;
            this.rbEmployee.Text = "موظف";
            this.rbEmployee.UseVisualStyleBackColor = true;
            this.rbEmployee.CheckedChanged += new System.EventHandler(this.rbExpense_CheckedChanged);
            // 
            // rbClient
            // 
            this.rbClient.AutoSize = true;
            this.rbClient.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold);
            this.rbClient.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(0)))));
            this.rbClient.Location = new System.Drawing.Point(545, 12);
            this.rbClient.Name = "rbClient";
            this.rbClient.Size = new System.Drawing.Size(70, 38);
            this.rbClient.TabIndex = 1;
            this.rbClient.Text = "عميل";
            this.rbClient.UseVisualStyleBackColor = true;
            this.rbClient.CheckedChanged += new System.EventHandler(this.rbExpense_CheckedChanged);
            // 
            // rbExpense
            // 
            this.rbExpense.AutoSize = true;
            this.rbExpense.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold);
            this.rbExpense.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.rbExpense.Location = new System.Drawing.Point(206, 12);
            this.rbExpense.Name = "rbExpense";
            this.rbExpense.Size = new System.Drawing.Size(93, 38);
            this.rbExpense.TabIndex = 5;
            this.rbExpense.Text = "لمصروف";
            this.rbExpense.UseVisualStyleBackColor = true;
            this.rbExpense.CheckedChanged += new System.EventHandler(this.rbExpense_CheckedChanged);
            // 
            // rbToSupplier
            // 
            this.rbToSupplier.AutoSize = true;
            this.rbToSupplier.Checked = true;
            this.rbToSupplier.Font = new System.Drawing.Font("Microsoft Uighur", 20.25F, System.Drawing.FontStyle.Bold);
            this.rbToSupplier.ForeColor = System.Drawing.Color.Blue;
            this.rbToSupplier.Location = new System.Drawing.Point(699, 12);
            this.rbToSupplier.Name = "rbToSupplier";
            this.rbToSupplier.Size = new System.Drawing.Size(62, 38);
            this.rbToSupplier.TabIndex = 0;
            this.rbToSupplier.TabStop = true;
            this.rbToSupplier.Text = "مورد";
            this.rbToSupplier.UseVisualStyleBackColor = true;
            this.rbToSupplier.CheckedChanged += new System.EventHandler(this.rbExpense_CheckedChanged);
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(42, 384);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(45, 23);
            this.label26.TabIndex = 492;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(331, 305);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 31);
            this.label14.TabIndex = 493;
            this.label14.Text = "ملاحظات";
            // 
            // txtNote
            // 
            this.txtNote.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNote.Location = new System.Drawing.Point(45, 296);
            this.txtNote.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNote.MaxLength = 200;
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNote.Size = new System.Drawing.Size(286, 83);
            this.txtNote.TabIndex = 491;
            this.txtNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.Green;
            this.label25.Location = new System.Drawing.Point(753, 233);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(51, 31);
            this.label25.TabIndex = 490;
            this.label25.Text = "المبلغ";
            // 
            // txtAmountTransfer
            // 
            this.txtAmountTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountTransfer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountTransfer.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountTransfer.Location = new System.Drawing.Point(454, 235);
            this.txtAmountTransfer.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAmountTransfer.MaxLength = 13;
            this.txtAmountTransfer.Multiline = true;
            this.txtAmountTransfer.Name = "txtAmountTransfer";
            this.txtAmountTransfer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountTransfer.Size = new System.Drawing.Size(286, 28);
            this.txtAmountTransfer.TabIndex = 489;
            this.txtAmountTransfer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountTransfer.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountTransfer_KeyPress);
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(63, 20);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(112, 32);
            this.lbReleaseDate.TabIndex = 485;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.CadetBlue;
            this.label1.Location = new System.Drawing.Point(186, 21);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(53, 31);
            this.label1.TabIndex = 484;
            this.label1.Text = "التاريخ";
            // 
            // lbNameBank
            // 
            this.lbNameBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameBank.AutoSize = true;
            this.lbNameBank.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNameBank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbNameBank.Location = new System.Drawing.Point(336, 9);
            this.lbNameBank.Name = "lbNameBank";
            this.lbNameBank.Size = new System.Drawing.Size(130, 45);
            this.lbNameBank.TabIndex = 483;
            this.lbNameBank.Text = "تذكير بالدفع";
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
            this.btnSave.Location = new System.Drawing.Point(337, 430);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(109, 35);
            this.btnSave.TabIndex = 496;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // cbSellType
            // 
            this.cbSellType.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbSellType.BackColor = System.Drawing.Color.LightSteelBlue;
            this.cbSellType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSellType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSellType.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbSellType.FormattingEnabled = true;
            this.cbSellType.Items.AddRange(new object[] {
            "تذكير مدفوعات",
            "تذكير ايرادات"});
            this.cbSellType.Location = new System.Drawing.Point(266, 92);
            this.cbSellType.Name = "cbSellType";
            this.cbSellType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbSellType.Size = new System.Drawing.Size(197, 34);
            this.cbSellType.TabIndex = 521;
            this.cbSellType.SelectedIndexChanged += new System.EventHandler(this.cbSellType_SelectedIndexChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 18.25F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(483, 87);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(129, 33);
            this.label3.TabIndex = 522;
            this.label3.Text = "نوع التذكير";
            // 
            // lbNextPaymentDate
            // 
            this.lbNextPaymentDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNextPaymentDate.AutoSize = true;
            this.lbNextPaymentDate.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbNextPaymentDate.ForeColor = System.Drawing.Color.DimGray;
            this.lbNextPaymentDate.Location = new System.Drawing.Point(331, 233);
            this.lbNextPaymentDate.Name = "lbNextPaymentDate";
            this.lbNextPaymentDate.Size = new System.Drawing.Size(81, 31);
            this.lbNextPaymentDate.TabIndex = 524;
            this.lbNextPaymentDate.Text = "موعد الدفع";
            this.lbNextPaymentDate.Visible = false;
            // 
            // dtNextPaymentDate
            // 
            this.dtNextPaymentDate.Checked = false;
            this.dtNextPaymentDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.dtNextPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtNextPaymentDate.Location = new System.Drawing.Point(94, 235);
            this.dtNextPaymentDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtNextPaymentDate.Name = "dtNextPaymentDate";
            this.dtNextPaymentDate.Size = new System.Drawing.Size(190, 30);
            this.dtNextPaymentDate.TabIndex = 523;
            this.dtNextPaymentDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            // 
            // btnGetPerson
            // 
            this.btnGetPerson.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetPerson.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetPerson.FlatAppearance.BorderSize = 0;
            this.btnGetPerson.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetPerson.Font = new System.Drawing.Font("MS Reference Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetPerson.ForeColor = System.Drawing.Color.White;
            this.btnGetPerson.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetPerson.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetPerson.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetPerson.IconSize = 25;
            this.btnGetPerson.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetPerson.Location = new System.Drawing.Point(412, 296);
            this.btnGetPerson.Name = "btnGetPerson";
            this.btnGetPerson.Size = new System.Drawing.Size(31, 28);
            this.btnGetPerson.TabIndex = 525;
            this.btnGetPerson.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetPerson.UseVisualStyleBackColor = false;
            this.btnGetPerson.Click += new System.EventHandler(this.btnGetPerson_Click);
            // 
            // frmAddPaymentReminders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(841, 489);
            this.Controls.Add(this.btnGetPerson);
            this.Controls.Add(this.lbNextPaymentDate);
            this.Controls.Add(this.dtNextPaymentDate);
            this.Controls.Add(this.cbSellType);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtTo);
            this.Controls.Add(this.lbTo);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label26);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtNote);
            this.Controls.Add(this.label25);
            this.Controls.Add(this.txtAmountTransfer);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbNameBank);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddPaymentReminders";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddPaymentReminders_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtTo;
        private System.Windows.Forms.Label lbTo;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbEmployee;
        private System.Windows.Forms.RadioButton rbClient;
        private System.Windows.Forms.RadioButton rbExpense;
        private System.Windows.Forms.RadioButton rbToSupplier;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmountTransfer;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbNameBank;
        private System.Windows.Forms.ComboBox cbSellType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.RadioButton rbAnother;
        private System.Windows.Forms.Label lbNextPaymentDate;
        private System.Windows.Forms.DateTimePicker dtNextPaymentDate;
        private FontAwesome.Sharp.IconButton btnGetPerson;
    }
}