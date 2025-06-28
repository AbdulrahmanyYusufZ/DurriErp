namespace BDMM_System
{
    partial class frmAddEditBanksAccounts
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
            this.label8 = new System.Windows.Forms.Label();
            this.txtAccountNumber = new System.Windows.Forms.TextBox();
            this.cbSection = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cbName = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtIBAN = new System.Windows.Forms.TextBox();
            this.ckPersonalOrNo = new System.Windows.Forms.CheckBox();
            this.lbInitialBalanceName = new System.Windows.Forms.Label();
            this.txtInitialBalance = new System.Windows.Forms.TextBox();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnSearchName = new FontAwesome.Sharp.IconButton();
            this.cmBanks = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(547, 158);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 34);
            this.label8.TabIndex = 198;
            this.label8.Text = "رقم الحساب";
            // 
            // txtAccountNumber
            // 
            this.txtAccountNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAccountNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAccountNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAccountNumber.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtAccountNumber.Location = new System.Drawing.Point(68, 158);
            this.txtAccountNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAccountNumber.MaxLength = 34;
            this.txtAccountNumber.Multiline = true;
            this.txtAccountNumber.Name = "txtAccountNumber";
            this.txtAccountNumber.Size = new System.Drawing.Size(456, 29);
            this.txtAccountNumber.TabIndex = 4;
            this.txtAccountNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAccountNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAccountNumber_KeyPress);
            // 
            // cbSection
            // 
            this.cbSection.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSection.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbSection.FormattingEnabled = true;
            this.cbSection.Items.AddRange(new object[] {
            "موظف",
            "عميل",
            "مورد"});
            this.cbSection.Location = new System.Drawing.Point(346, 97);
            this.cbSection.Name = "cbSection";
            this.cbSection.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbSection.Size = new System.Drawing.Size(178, 33);
            this.cbSection.TabIndex = 2;
            this.cbSection.SelectedIndexChanged += new System.EventHandler(this.cbSection_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(543, 98);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 34);
            this.label2.TabIndex = 190;
            this.label2.Text = "اسم الشخص";
            // 
            // cbName
            // 
            this.cbName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbName.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbName.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbName.FormattingEnabled = true;
            this.cbName.Location = new System.Drawing.Point(113, 98);
            this.cbName.Name = "cbName";
            this.cbName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbName.Size = new System.Drawing.Size(227, 33);
            this.cbName.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 7.25F);
            this.label3.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label3.Location = new System.Drawing.Point(424, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(43, 16);
            this.label3.TabIndex = 203;
            this.label3.Text = "التصنيف";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(547, 219);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(70, 34);
            this.label1.TabIndex = 205;
            this.label1.Text = " IBAN ";
            // 
            // txtIBAN
            // 
            this.txtIBAN.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtIBAN.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtIBAN.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtIBAN.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtIBAN.Location = new System.Drawing.Point(68, 219);
            this.txtIBAN.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtIBAN.MaxLength = 34;
            this.txtIBAN.Multiline = true;
            this.txtIBAN.Name = "txtIBAN";
            this.txtIBAN.Size = new System.Drawing.Size(456, 29);
            this.txtIBAN.TabIndex = 5;
            this.txtIBAN.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // ckPersonalOrNo
            // 
            this.ckPersonalOrNo.AutoSize = true;
            this.ckPersonalOrNo.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.ckPersonalOrNo.ForeColor = System.Drawing.Color.DimGray;
            this.ckPersonalOrNo.Location = new System.Drawing.Point(67, 39);
            this.ckPersonalOrNo.Name = "ckPersonalOrNo";
            this.ckPersonalOrNo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.ckPersonalOrNo.Size = new System.Drawing.Size(180, 38);
            this.ckPersonalOrNo.TabIndex = 1;
            this.ckPersonalOrNo.Text = "حساب خاص بالمنشأة";
            this.ckPersonalOrNo.UseVisualStyleBackColor = true;
            this.ckPersonalOrNo.CheckedChanged += new System.EventHandler(this.ckPersonalOrNo_CheckedChanged);
            // 
            // lbInitialBalanceName
            // 
            this.lbInitialBalanceName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbInitialBalanceName.AutoSize = true;
            this.lbInitialBalanceName.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbInitialBalanceName.ForeColor = System.Drawing.Color.DimGray;
            this.lbInitialBalanceName.Location = new System.Drawing.Point(531, 283);
            this.lbInitialBalanceName.Name = "lbInitialBalanceName";
            this.lbInitialBalanceName.Size = new System.Drawing.Size(127, 34);
            this.lbInitialBalanceName.TabIndex = 209;
            this.lbInitialBalanceName.Text = "الرصيد الافتتاحي";
            this.lbInitialBalanceName.Visible = false;
            // 
            // txtInitialBalance
            // 
            this.txtInitialBalance.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtInitialBalance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtInitialBalance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtInitialBalance.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtInitialBalance.Location = new System.Drawing.Point(68, 280);
            this.txtInitialBalance.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtInitialBalance.MaxLength = 13;
            this.txtInitialBalance.Multiline = true;
            this.txtInitialBalance.Name = "txtInitialBalance";
            this.txtInitialBalance.Size = new System.Drawing.Size(456, 29);
            this.txtInitialBalance.TabIndex = 6;
            this.txtInitialBalance.Text = "0";
            this.txtInitialBalance.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtInitialBalance.Visible = false;
            this.txtInitialBalance.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtInitialBalance_KeyPress);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(264, 338);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 39);
            this.btnSave.TabIndex = 7;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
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
            this.btnSearchName.IconSize = 30;
            this.btnSearchName.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchName.Location = new System.Drawing.Point(67, 95);
            this.btnSearchName.Name = "btnSearchName";
            this.btnSearchName.Size = new System.Drawing.Size(39, 34);
            this.btnSearchName.TabIndex = 210;
            this.btnSearchName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchName.UseVisualStyleBackColor = false;
            this.btnSearchName.Click += new System.EventHandler(this.btnSearchName_Click);
            // 
            // cmBanks
            // 
            this.cmBanks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmBanks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmBanks.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmBanks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmBanks.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmBanks.FormattingEnabled = true;
            this.cmBanks.Location = new System.Drawing.Point(346, 36);
            this.cmBanks.Name = "cmBanks";
            this.cmBanks.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmBanks.Size = new System.Drawing.Size(178, 33);
            this.cmBanks.TabIndex = 0;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(559, 34);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 34);
            this.label4.TabIndex = 211;
            this.label4.Text = "البنك";
            // 
            // frmAddEditBanksAccounts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(661, 389);
            this.Controls.Add(this.cmBanks);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btnSearchName);
            this.Controls.Add(this.lbInitialBalanceName);
            this.Controls.Add(this.txtInitialBalance);
            this.Controls.Add(this.ckPersonalOrNo);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtIBAN);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cbName);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtAccountNumber);
            this.Controls.Add(this.cbSection);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditBanksAccounts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditBanksAccounts_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtAccountNumber;
        private System.Windows.Forms.ComboBox cbSection;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbName;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtIBAN;
        private System.Windows.Forms.CheckBox ckPersonalOrNo;
        private System.Windows.Forms.Label lbInitialBalanceName;
        private System.Windows.Forms.TextBox txtInitialBalance;
        private FontAwesome.Sharp.IconButton btnSearchName;
        private System.Windows.Forms.ComboBox cmBanks;
        private System.Windows.Forms.Label label4;
    }
}