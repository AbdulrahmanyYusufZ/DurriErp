namespace BDMM_System
{
    partial class frmAddEditPosition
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
            this.txtSalary = new System.Windows.Forms.TextBox();
            this.cbSectionType = new System.Windows.Forms.ComboBox();
            this.lbName = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.label2 = new System.Windows.Forms.Label();
            this.lbPhone = new System.Windows.Forms.Label();
            this.txtNumberOfWorkingDays = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtNumberOfVacitionDays = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtNumberOfWorkingHours = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(567, 248);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(58, 34);
            this.label8.TabIndex = 199;
            this.label8.Text = "الراتب";
            // 
            // txtSalary
            // 
            this.txtSalary.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtSalary.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtSalary.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtSalary.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtSalary.Location = new System.Drawing.Point(417, 250);
            this.txtSalary.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtSalary.MaxLength = 13;
            this.txtSalary.Multiline = true;
            this.txtSalary.Name = "txtSalary";
            this.txtSalary.Size = new System.Drawing.Size(131, 29);
            this.txtSalary.TabIndex = 2;
            this.txtSalary.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtLimit_KeyPress);
            // 
            // cbSectionType
            // 
            this.cbSectionType.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbSectionType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbSectionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSectionType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSectionType.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbSectionType.FormattingEnabled = true;
            this.cbSectionType.Location = new System.Drawing.Point(417, 167);
            this.cbSectionType.Name = "cbSectionType";
            this.cbSectionType.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbSectionType.Size = new System.Drawing.Size(130, 33);
            this.cbSectionType.TabIndex = 1;
            // 
            // lbName
            // 
            this.lbName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbName.AutoSize = true;
            this.lbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbName.Location = new System.Drawing.Point(233, 12);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(214, 37);
            this.lbName.TabIndex = 192;
            this.lbName.Text = "اضافة عميل جديد";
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
            this.btnSave.Location = new System.Drawing.Point(256, 373);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 39);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(567, 165);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 34);
            this.label2.TabIndex = 190;
            this.label2.Text = "القسم";
            // 
            // lbPhone
            // 
            this.lbPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbPhone.AutoSize = true;
            this.lbPhone.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbPhone.ForeColor = System.Drawing.Color.DimGray;
            this.lbPhone.Location = new System.Drawing.Point(175, 94);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(117, 34);
            this.lbPhone.TabIndex = 187;
            this.lbPhone.Text = "عدد ايام العمل";
            // 
            // txtNumberOfWorkingDays
            // 
            this.txtNumberOfWorkingDays.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNumberOfWorkingDays.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNumberOfWorkingDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNumberOfWorkingDays.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtNumberOfWorkingDays.Location = new System.Drawing.Point(48, 96);
            this.txtNumberOfWorkingDays.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNumberOfWorkingDays.MaxLength = 2;
            this.txtNumberOfWorkingDays.Multiline = true;
            this.txtNumberOfWorkingDays.Name = "txtNumberOfWorkingDays";
            this.txtNumberOfWorkingDays.Size = new System.Drawing.Size(108, 29);
            this.txtNumberOfWorkingDays.TabIndex = 3;
            this.txtNumberOfWorkingDays.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(567, 90);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 34);
            this.label6.TabIndex = 185;
            this.label6.Text = "الاسم";
            // 
            // txtName
            // 
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtName.Location = new System.Drawing.Point(324, 93);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtName.MaxLength = 100;
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(224, 29);
            this.txtName.TabIndex = 0;
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 7.25F);
            this.label4.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label4.Location = new System.Drawing.Point(45, 130);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 196;
            this.label4.Text = "اختياري";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 7.25F);
            this.label5.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label5.Location = new System.Drawing.Point(44, 204);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 16);
            this.label5.TabIndex = 202;
            this.label5.Text = "اختياري";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(175, 168);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 34);
            this.label1.TabIndex = 204;
            this.label1.Text = "عدد ايام الاجازة";
            // 
            // txtNumberOfVacitionDays
            // 
            this.txtNumberOfVacitionDays.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNumberOfVacitionDays.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNumberOfVacitionDays.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNumberOfVacitionDays.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtNumberOfVacitionDays.Location = new System.Drawing.Point(47, 170);
            this.txtNumberOfVacitionDays.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNumberOfVacitionDays.MaxLength = 2;
            this.txtNumberOfVacitionDays.Multiline = true;
            this.txtNumberOfVacitionDays.Name = "txtNumberOfVacitionDays";
            this.txtNumberOfVacitionDays.Size = new System.Drawing.Size(109, 29);
            this.txtNumberOfVacitionDays.TabIndex = 4;
            this.txtNumberOfVacitionDays.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft YaHei", 7.25F);
            this.label7.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label7.Location = new System.Drawing.Point(414, 281);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(44, 16);
            this.label7.TabIndex = 205;
            this.label7.Text = "اختياري";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(175, 251);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(138, 34);
            this.label3.TabIndex = 208;
            this.label3.Text = "عدد ساعات العمل";
            // 
            // txtNumberOfWorkingHours
            // 
            this.txtNumberOfWorkingHours.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNumberOfWorkingHours.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNumberOfWorkingHours.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNumberOfWorkingHours.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtNumberOfWorkingHours.Location = new System.Drawing.Point(47, 253);
            this.txtNumberOfWorkingHours.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtNumberOfWorkingHours.MaxLength = 2;
            this.txtNumberOfWorkingHours.Multiline = true;
            this.txtNumberOfWorkingHours.Name = "txtNumberOfWorkingHours";
            this.txtNumberOfWorkingHours.Size = new System.Drawing.Size(109, 29);
            this.txtNumberOfWorkingHours.TabIndex = 5;
            this.txtNumberOfWorkingHours.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNumberOfWorkingHours_KeyPress);
            // 
            // frmAddEditPosition
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(654, 424);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtNumberOfWorkingHours);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtNumberOfVacitionDays);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtSalary);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.cbSectionType);
            this.Controls.Add(this.lbName);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbPhone);
            this.Controls.Add(this.txtNumberOfWorkingDays);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditPosition";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditPosition_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtSalary;
        private System.Windows.Forms.ComboBox cbSectionType;
        private System.Windows.Forms.Label lbName;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbPhone;
        private System.Windows.Forms.TextBox txtNumberOfWorkingDays;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNumberOfVacitionDays;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtNumberOfWorkingHours;
    }
}