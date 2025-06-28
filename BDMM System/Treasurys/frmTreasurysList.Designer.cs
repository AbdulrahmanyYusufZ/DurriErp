namespace BDMM_System
{
    partial class frmTreasurysList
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
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvTreasurys = new System.Windows.Forms.DataGridView();
            this.cmTreasury = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolHistory = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolAddTreasurys = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolEditTreasurys = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteTreasury = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreasurys)).BeginInit();
            this.cmTreasury.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTreasurys
            // 
            this.dgvTreasurys.AllowUserToAddRows = false;
            this.dgvTreasurys.AllowUserToDeleteRows = false;
            this.dgvTreasurys.AllowUserToResizeColumns = false;
            this.dgvTreasurys.AllowUserToResizeRows = false;
            this.dgvTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvTreasurys.BackgroundColor = System.Drawing.Color.White;
            this.dgvTreasurys.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTreasurys.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTreasurys.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTreasurys.ColumnHeadersHeight = 33;
            this.dgvTreasurys.ContextMenuStrip = this.cmTreasury;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTreasurys.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTreasurys.EnableHeadersVisualStyles = false;
            this.dgvTreasurys.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvTreasurys.Location = new System.Drawing.Point(138, 92);
            this.dgvTreasurys.Name = "dgvTreasurys";
            this.dgvTreasurys.ReadOnly = true;
            this.dgvTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvTreasurys.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTreasurys.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTreasurys.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvTreasurys.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvTreasurys.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTreasurys.Size = new System.Drawing.Size(772, 363);
            this.dgvTreasurys.TabIndex = 162;
            // 
            // cmTreasury
            // 
            this.cmTreasury.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmTreasury.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolHistory,
            this.toolStripSeparator1,
            this.ToolAddTreasurys,
            this.ToolEditTreasurys,
            this.ToolDeleteTreasury});
            this.cmTreasury.Name = "cmEmployee";
            this.cmTreasury.Size = new System.Drawing.Size(181, 130);
            // 
            // ToolHistory
            // 
            this.ToolHistory.Image = global::BDMM_System.Properties.Resources.clipboard;
            this.ToolHistory.Name = "ToolHistory";
            this.ToolHistory.Size = new System.Drawing.Size(180, 30);
            this.ToolHistory.Text = " المعاملات السابقة";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(177, 6);
            // 
            // ToolAddTreasurys
            // 
            this.ToolAddTreasurys.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolAddTreasurys.Name = "ToolAddTreasurys";
            this.ToolAddTreasurys.Size = new System.Drawing.Size(180, 30);
            this.ToolAddTreasurys.Text = "اضافة خزينة جديدة";
            this.ToolAddTreasurys.Click += new System.EventHandler(this.ToolAddTreasurys_Click);
            // 
            // ToolEditTreasurys
            // 
            this.ToolEditTreasurys.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolEditTreasurys.Name = "ToolEditTreasurys";
            this.ToolEditTreasurys.Size = new System.Drawing.Size(180, 30);
            this.ToolEditTreasurys.Text = "تعديل بيانات الخزينة";
            this.ToolEditTreasurys.Click += new System.EventHandler(this.ToolEditTreasurys_Click);
            // 
            // ToolDeleteTreasury
            // 
            this.ToolDeleteTreasury.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteTreasury.Name = "ToolDeleteTreasury";
            this.ToolDeleteTreasury.Size = new System.Drawing.Size(180, 30);
            this.ToolDeleteTreasury.Text = "حذف الخزينة";
            this.ToolDeleteTreasury.Click += new System.EventHandler(this.ToolDeleteTreasury_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(62, 477);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 160;
            this.label2.Text = "# Records:";
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(443, 41);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(245, 29);
            this.txtFilterValue.TabIndex = 158;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(167, 482);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 161;
            this.lblRecordsCount.Text = "??";
            // 
            // frmTreasurysList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 508);
            this.Controls.Add(this.dgvTreasurys);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.lblRecordsCount);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmTreasurysList";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmTreasurysList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreasurys)).EndInit();
            this.cmTreasury.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTreasurys;
        private System.Windows.Forms.ContextMenuStrip cmTreasury;
        private System.Windows.Forms.ToolStripMenuItem ToolHistory;
        private System.Windows.Forms.ToolStripMenuItem ToolAddTreasurys;
        private System.Windows.Forms.ToolStripMenuItem ToolEditTreasurys;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteTreasury;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}