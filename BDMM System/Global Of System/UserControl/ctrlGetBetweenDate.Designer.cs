namespace BDMM_System
{
    partial class ctrlGetBetweenDate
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label3 = new System.Windows.Forms.Label();
            this.nupMounthStartDate = new System.Windows.Forms.NumericUpDown();
            this.label1 = new System.Windows.Forms.Label();
            this.nupYearStartDate = new System.Windows.Forms.NumericUpDown();
            this.label2 = new System.Windows.Forms.Label();
            this.nupDayStartDate = new System.Windows.Forms.NumericUpDown();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.nupYearEndDate = new System.Windows.Forms.NumericUpDown();
            this.nupMounthEndDate = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.nupDayEndDate = new System.Windows.Forms.NumericUpDown();
            this.btnDone = new FontAwesome.Sharp.IconButton();
            ((System.ComponentModel.ISupportInitialize)(this.nupMounthStartDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupYearStartDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupDayStartDate)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupYearEndDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupMounthEndDate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupDayEndDate)).BeginInit();
            this.SuspendLayout();
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Blue;
            this.label3.Location = new System.Drawing.Point(194, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(40, 18);
            this.label3.TabIndex = 380;
            this.label3.Text = "الشهر";
            this.label3.Visible = false;
            // 
            // nupMounthStartDate
            // 
            this.nupMounthStartDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupMounthStartDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupMounthStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupMounthStartDate.Location = new System.Drawing.Point(124, 25);
            this.nupMounthStartDate.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nupMounthStartDate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupMounthStartDate.Name = "nupMounthStartDate";
            this.nupMounthStartDate.ReadOnly = true;
            this.nupMounthStartDate.Size = new System.Drawing.Size(64, 22);
            this.nupMounthStartDate.TabIndex = 379;
            this.nupMounthStartDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupMounthStartDate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupMounthStartDate.ValueChanged += new System.EventHandler(this.nupMounthStartDate_ValueChanged);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(325, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 18);
            this.label1.TabIndex = 378;
            this.label1.Text = "العام";
            this.label1.Visible = false;
            // 
            // nupYearStartDate
            // 
            this.nupYearStartDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupYearStartDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupYearStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupYearStartDate.Location = new System.Drawing.Point(245, 25);
            this.nupYearStartDate.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.nupYearStartDate.Minimum = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            this.nupYearStartDate.Name = "nupYearStartDate";
            this.nupYearStartDate.ReadOnly = true;
            this.nupYearStartDate.Size = new System.Drawing.Size(74, 22);
            this.nupYearStartDate.TabIndex = 377;
            this.nupYearStartDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupYearStartDate.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            this.nupYearStartDate.ValueChanged += new System.EventHandler(this.nupMounthStartDate_ValueChanged);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Blue;
            this.label2.Location = new System.Drawing.Point(80, 25);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(34, 18);
            this.label2.TabIndex = 382;
            this.label2.Text = "اليوم";
            this.label2.Visible = false;
            // 
            // nupDayStartDate
            // 
            this.nupDayStartDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupDayStartDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupDayStartDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupDayStartDate.Location = new System.Drawing.Point(10, 25);
            this.nupDayStartDate.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nupDayStartDate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupDayStartDate.Name = "nupDayStartDate";
            this.nupDayStartDate.ReadOnly = true;
            this.nupDayStartDate.Size = new System.Drawing.Size(64, 22);
            this.nupDayStartDate.TabIndex = 383;
            this.nupDayStartDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupDayStartDate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.nupYearStartDate);
            this.groupBox1.Controls.Add(this.nupMounthStartDate);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.nupDayStartDate);
            this.groupBox1.Font = new System.Drawing.Font("MS PGothic", 14.25F, System.Drawing.FontStyle.Bold);
            this.groupBox1.ForeColor = System.Drawing.Color.Gray;
            this.groupBox1.Location = new System.Drawing.Point(433, 2);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(366, 64);
            this.groupBox1.TabIndex = 391;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "بداية الفترة";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.nupYearEndDate);
            this.groupBox2.Controls.Add(this.nupMounthEndDate);
            this.groupBox2.Controls.Add(this.label8);
            this.groupBox2.Controls.Add(this.label9);
            this.groupBox2.Controls.Add(this.nupDayEndDate);
            this.groupBox2.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.groupBox2.ForeColor = System.Drawing.Color.Gray;
            this.groupBox2.Location = new System.Drawing.Point(58, 2);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(368, 64);
            this.groupBox2.TabIndex = 392;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "نهاية الفترة";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label7.Location = new System.Drawing.Point(324, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(35, 18);
            this.label7.TabIndex = 378;
            this.label7.Text = "العام";
            this.label7.Visible = false;
            // 
            // nupYearEndDate
            // 
            this.nupYearEndDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupYearEndDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupYearEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupYearEndDate.Location = new System.Drawing.Point(244, 25);
            this.nupYearEndDate.Maximum = new decimal(new int[] {
            2030,
            0,
            0,
            0});
            this.nupYearEndDate.Minimum = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            this.nupYearEndDate.Name = "nupYearEndDate";
            this.nupYearEndDate.ReadOnly = true;
            this.nupYearEndDate.Size = new System.Drawing.Size(74, 22);
            this.nupYearEndDate.TabIndex = 377;
            this.nupYearEndDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupYearEndDate.Value = new decimal(new int[] {
            2024,
            0,
            0,
            0});
            this.nupYearEndDate.ValueChanged += new System.EventHandler(this.nupMounthEndDate_ValueChanged);
            // 
            // nupMounthEndDate
            // 
            this.nupMounthEndDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupMounthEndDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupMounthEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupMounthEndDate.Location = new System.Drawing.Point(123, 25);
            this.nupMounthEndDate.Maximum = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.nupMounthEndDate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupMounthEndDate.Name = "nupMounthEndDate";
            this.nupMounthEndDate.ReadOnly = true;
            this.nupMounthEndDate.Size = new System.Drawing.Size(64, 22);
            this.nupMounthEndDate.TabIndex = 379;
            this.nupMounthEndDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupMounthEndDate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupMounthEndDate.ValueChanged += new System.EventHandler(this.nupMounthEndDate_ValueChanged);
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label8.Location = new System.Drawing.Point(193, 25);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(40, 18);
            this.label8.TabIndex = 380;
            this.label8.Text = "الشهر";
            this.label8.Visible = false;
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("MS PGothic", 13.25F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.RoyalBlue;
            this.label9.Location = new System.Drawing.Point(79, 25);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(34, 18);
            this.label9.TabIndex = 382;
            this.label9.Text = "اليوم";
            this.label9.Visible = false;
            // 
            // nupDayEndDate
            // 
            this.nupDayEndDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupDayEndDate.Font = new System.Drawing.Font("Microsoft YaHei", 8.25F, System.Drawing.FontStyle.Bold);
            this.nupDayEndDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupDayEndDate.Location = new System.Drawing.Point(9, 25);
            this.nupDayEndDate.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nupDayEndDate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupDayEndDate.Name = "nupDayEndDate";
            this.nupDayEndDate.ReadOnly = true;
            this.nupDayEndDate.Size = new System.Drawing.Size(64, 22);
            this.nupDayEndDate.TabIndex = 383;
            this.nupDayEndDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupDayEndDate.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btnDone
            // 
            this.btnDone.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnDone.BackColor = System.Drawing.Color.Teal;
            this.btnDone.FlatAppearance.BorderSize = 0;
            this.btnDone.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDone.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDone.ForeColor = System.Drawing.Color.White;
            this.btnDone.IconChar = FontAwesome.Sharp.IconChar.CheckSquare;
            this.btnDone.IconColor = System.Drawing.Color.White;
            this.btnDone.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnDone.IconSize = 36;
            this.btnDone.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDone.Location = new System.Drawing.Point(8, 14);
            this.btnDone.Name = "btnDone";
            this.btnDone.Size = new System.Drawing.Size(44, 44);
            this.btnDone.TabIndex = 393;
            this.btnDone.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnDone.UseVisualStyleBackColor = false;
            this.btnDone.Click += new System.EventHandler(this.btnDone_Click);
            // 
            // ctrlGetBetweenDate
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnDone);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "ctrlGetBetweenDate";
            this.Size = new System.Drawing.Size(805, 71);
            this.Load += new System.EventHandler(this.ctrlGetBetweenDate_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupMounthStartDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupYearStartDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupDayStartDate)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nupYearEndDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupMounthEndDate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupDayEndDate)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.NumericUpDown nupMounthStartDate;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown nupYearStartDate;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nupDayStartDate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.NumericUpDown nupYearEndDate;
        private System.Windows.Forms.NumericUpDown nupMounthEndDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.NumericUpDown nupDayEndDate;
        private FontAwesome.Sharp.IconButton btnDone;
    }
}
