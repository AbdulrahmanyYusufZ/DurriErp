namespace BDMM_System
{
    partial class frmAddEditEmoloyee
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
            this.lbPhone = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.lbName = new System.Windows.Forms.Label();
            this.cbPosition = new System.Windows.Forms.ComboBox();
            this.cbSection = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.udStartTimeHours = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.udEndTimeHours = new System.Windows.Forms.NumericUpDown();
            this.cmStartTimaAMorPM = new System.Windows.Forms.ComboBox();
            this.cmEndTimaAMorPM = new System.Windows.Forms.ComboBox();
            this.udEndTimeMinuts = new System.Windows.Forms.NumericUpDown();
            this.udStartTimeMinuts = new System.Windows.Forms.NumericUpDown();
            this.lbNumberOfWorkingTime = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.udStartTimeHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udEndTimeHours)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udEndTimeMinuts)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.udStartTimeMinuts)).BeginInit();
            this.SuspendLayout();
            // 
            // lbPhone
            // 
            this.lbPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbPhone.AutoSize = true;
            this.lbPhone.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.lbPhone.Location = new System.Drawing.Point(272, 79);
            this.lbPhone.Name = "lbPhone";
            this.lbPhone.Size = new System.Drawing.Size(86, 34);
            this.lbPhone.TabIndex = 146;
            this.lbPhone.Text = "رقم الهاتف";
            // 
            // txtPhone
            // 
            this.txtPhone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPhone.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtPhone.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPhone.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtPhone.Location = new System.Drawing.Point(47, 80);
            this.txtPhone.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPhone.MaxLength = 20;
            this.txtPhone.Multiline = true;
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(206, 29);
            this.txtPhone.TabIndex = 1;
            this.txtPhone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtPhone_KeyPress);
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label6.Location = new System.Drawing.Point(665, 80);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(52, 34);
            this.label6.TabIndex = 144;
            this.label6.Text = "الاسم";
            // 
            // txtName
            // 
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtName.Location = new System.Drawing.Point(422, 82);
            this.txtName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtName.MaxLength = 200;
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(224, 29);
            this.txtName.TabIndex = 0;
            this.txtName.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtName_KeyPress);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label2.Location = new System.Drawing.Point(654, 156);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 34);
            this.label2.TabIndex = 152;
            this.label2.Text = "الوظيفة";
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
            this.btnSave.Location = new System.Drawing.Point(336, 365);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 39);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbName
            // 
            this.lbName.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lbName.AutoSize = true;
            this.lbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbName.Location = new System.Drawing.Point(257, 9);
            this.lbName.Name = "lbName";
            this.lbName.Size = new System.Drawing.Size(257, 37);
            this.lbName.TabIndex = 157;
            this.lbName.Text = "تعديل بيانات الموظف";
            // 
            // cbPosition
            // 
            this.cbPosition.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbPosition.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPosition.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPosition.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPosition.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbPosition.FormattingEnabled = true;
            this.cbPosition.Location = new System.Drawing.Point(429, 156);
            this.cbPosition.Name = "cbPosition";
            this.cbPosition.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPosition.Size = new System.Drawing.Size(107, 33);
            this.cbPosition.TabIndex = 3;
            // 
            // cbSection
            // 
            this.cbSection.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbSection.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbSection.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbSection.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbSection.FormattingEnabled = true;
            this.cbSection.Location = new System.Drawing.Point(538, 155);
            this.cbSection.Name = "cbSection";
            this.cbSection.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbSection.Size = new System.Drawing.Size(96, 33);
            this.cbSection.TabIndex = 2;
            this.cbSection.SelectedIndexChanged += new System.EventHandler(this.cbSection_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label1.Location = new System.Drawing.Point(654, 237);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(66, 34);
            this.label1.TabIndex = 161;
            this.label1.Text = "العنوان";
            // 
            // txtAddress
            // 
            this.txtAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAddress.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAddress.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAddress.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtAddress.Location = new System.Drawing.Point(429, 237);
            this.txtAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtAddress.MaxLength = 200;
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAddress.Size = new System.Drawing.Size(205, 78);
            this.txtAddress.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 7.25F);
            this.label4.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label4.Location = new System.Drawing.Point(428, 320);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(44, 16);
            this.label4.TabIndex = 162;
            this.label4.Text = "اختياري";
            // 
            // udStartTimeHours
            // 
            this.udStartTimeHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.udStartTimeHours.Location = new System.Drawing.Point(212, 158);
            this.udStartTimeHours.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.udStartTimeHours.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udStartTimeHours.Name = "udStartTimeHours";
            this.udStartTimeHours.Size = new System.Drawing.Size(49, 22);
            this.udStartTimeHours.TabIndex = 5;
            this.udStartTimeHours.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            this.udStartTimeHours.ValueChanged += new System.EventHandler(this.udEndTimeMinuts_ValueChanged);
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label3.Location = new System.Drawing.Point(272, 154);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(116, 34);
            this.label3.TabIndex = 164;
            this.label3.Text = "وقت بدأ العمل";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label5.Location = new System.Drawing.Point(272, 234);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 34);
            this.label5.TabIndex = 166;
            this.label5.Text = "وقت انتهاء العمل";
            // 
            // udEndTimeHours
            // 
            this.udEndTimeHours.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.udEndTimeHours.Location = new System.Drawing.Point(212, 241);
            this.udEndTimeHours.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.udEndTimeHours.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.udEndTimeHours.Name = "udEndTimeHours";
            this.udEndTimeHours.Size = new System.Drawing.Size(49, 22);
            this.udEndTimeHours.TabIndex = 7;
            this.udEndTimeHours.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.udEndTimeHours.ValueChanged += new System.EventHandler(this.udEndTimeMinuts_ValueChanged);
            // 
            // cmStartTimaAMorPM
            // 
            this.cmStartTimaAMorPM.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmStartTimaAMorPM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmStartTimaAMorPM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmStartTimaAMorPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmStartTimaAMorPM.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmStartTimaAMorPM.FormattingEnabled = true;
            this.cmStartTimaAMorPM.Items.AddRange(new object[] {
            "AM",
            "PM"});
            this.cmStartTimaAMorPM.Location = new System.Drawing.Point(47, 155);
            this.cmStartTimaAMorPM.Name = "cmStartTimaAMorPM";
            this.cmStartTimaAMorPM.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmStartTimaAMorPM.Size = new System.Drawing.Size(78, 33);
            this.cmStartTimaAMorPM.TabIndex = 167;
            this.cmStartTimaAMorPM.SelectedIndexChanged += new System.EventHandler(this.cmStartTimaAMorPM_SelectedIndexChanged);
            // 
            // cmEndTimaAMorPM
            // 
            this.cmEndTimaAMorPM.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmEndTimaAMorPM.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmEndTimaAMorPM.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmEndTimaAMorPM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmEndTimaAMorPM.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmEndTimaAMorPM.FormattingEnabled = true;
            this.cmEndTimaAMorPM.Items.AddRange(new object[] {
            "PM",
            "AM"});
            this.cmEndTimaAMorPM.Location = new System.Drawing.Point(47, 237);
            this.cmEndTimaAMorPM.Name = "cmEndTimaAMorPM";
            this.cmEndTimaAMorPM.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmEndTimaAMorPM.Size = new System.Drawing.Size(78, 33);
            this.cmEndTimaAMorPM.TabIndex = 168;
            this.cmEndTimaAMorPM.SelectedIndexChanged += new System.EventHandler(this.cmStartTimaAMorPM_SelectedIndexChanged);
            // 
            // udEndTimeMinuts
            // 
            this.udEndTimeMinuts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.udEndTimeMinuts.Location = new System.Drawing.Point(139, 241);
            this.udEndTimeMinuts.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.udEndTimeMinuts.Name = "udEndTimeMinuts";
            this.udEndTimeMinuts.Size = new System.Drawing.Size(49, 22);
            this.udEndTimeMinuts.TabIndex = 8;
            this.udEndTimeMinuts.ValueChanged += new System.EventHandler(this.udEndTimeMinuts_ValueChanged);
            // 
            // udStartTimeMinuts
            // 
            this.udStartTimeMinuts.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.udStartTimeMinuts.Location = new System.Drawing.Point(139, 158);
            this.udStartTimeMinuts.Maximum = new decimal(new int[] {
            59,
            0,
            0,
            0});
            this.udStartTimeMinuts.Name = "udStartTimeMinuts";
            this.udStartTimeMinuts.Size = new System.Drawing.Size(49, 22);
            this.udStartTimeMinuts.TabIndex = 6;
            this.udStartTimeMinuts.ValueChanged += new System.EventHandler(this.udEndTimeMinuts_ValueChanged);
            // 
            // lbNumberOfWorkingTime
            // 
            this.lbNumberOfWorkingTime.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNumberOfWorkingTime.AutoSize = true;
            this.lbNumberOfWorkingTime.Font = new System.Drawing.Font("Microsoft YaHei", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbNumberOfWorkingTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(19)))), ((int)(((byte)(30)))), ((int)(((byte)(51)))));
            this.lbNumberOfWorkingTime.Location = new System.Drawing.Point(180, 295);
            this.lbNumberOfWorkingTime.Name = "lbNumberOfWorkingTime";
            this.lbNumberOfWorkingTime.Size = new System.Drawing.Size(29, 31);
            this.lbNumberOfWorkingTime.TabIndex = 172;
            this.lbNumberOfWorkingTime.Text = "8";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label8.Location = new System.Drawing.Point(272, 295);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(138, 34);
            this.label8.TabIndex = 173;
            this.label8.Text = "عدد ساعات العمل";
            // 
            // frmAddEditEmoloyee
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(751, 416);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lbNumberOfWorkingTime);
            this.Controls.Add(this.udEndTimeMinuts);
            this.Controls.Add(this.udStartTimeMinuts);
            this.Controls.Add(this.cmEndTimaAMorPM);
            this.Controls.Add(this.cmStartTimaAMorPM);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.udEndTimeHours);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.udStartTimeHours);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtAddress);
            this.Controls.Add(this.cbSection);
            this.Controls.Add(this.cbPosition);
            this.Controls.Add(this.lbName);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbPhone);
            this.Controls.Add(this.txtPhone);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtName);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditEmoloyee";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditEmoloyee_Load);
            ((System.ComponentModel.ISupportInitialize)(this.udStartTimeHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udEndTimeHours)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udEndTimeMinuts)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.udStartTimeMinuts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lbPhone;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label2;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label lbName;
        private System.Windows.Forms.ComboBox cbPosition;
        private System.Windows.Forms.ComboBox cbSection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.NumericUpDown udStartTimeHours;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown udEndTimeHours;
        private System.Windows.Forms.ComboBox cmStartTimaAMorPM;
        private System.Windows.Forms.ComboBox cmEndTimaAMorPM;
        private System.Windows.Forms.NumericUpDown udEndTimeMinuts;
        private System.Windows.Forms.NumericUpDown udStartTimeMinuts;
        private System.Windows.Forms.Label lbNumberOfWorkingTime;
        private System.Windows.Forms.Label label8;
    }
}