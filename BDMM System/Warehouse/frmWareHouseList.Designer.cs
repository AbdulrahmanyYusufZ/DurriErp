namespace BDMM_System
{
    partial class frmWareHouseList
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
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.dgvWareHouse = new System.Windows.Forms.DataGridView();
            this.cmWareHouse = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmAddWareHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolEditWareHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolcmDeleteWareHouse = new System.Windows.Forms.ToolStripMenuItem();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvWareHouse)).BeginInit();
            this.cmWareHouse.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(180, 471);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(21, 16);
            this.lblRecordsCount.TabIndex = 168;
            this.lblRecordsCount.Text = "??";
            // 
            // dgvWareHouse
            // 
            this.dgvWareHouse.AllowUserToAddRows = false;
            this.dgvWareHouse.AllowUserToDeleteRows = false;
            this.dgvWareHouse.AllowUserToResizeColumns = false;
            this.dgvWareHouse.AllowUserToResizeRows = false;
            this.dgvWareHouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvWareHouse.BackgroundColor = System.Drawing.Color.White;
            this.dgvWareHouse.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvWareHouse.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWareHouse.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvWareHouse.ColumnHeadersHeight = 33;
            this.dgvWareHouse.ContextMenuStrip = this.cmWareHouse;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvWareHouse.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvWareHouse.EnableHeadersVisualStyles = false;
            this.dgvWareHouse.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvWareHouse.Location = new System.Drawing.Point(33, 100);
            this.dgvWareHouse.Name = "dgvWareHouse";
            this.dgvWareHouse.ReadOnly = true;
            this.dgvWareHouse.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvWareHouse.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvWareHouse.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvWareHouse.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvWareHouse.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvWareHouse.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvWareHouse.Size = new System.Drawing.Size(981, 363);
            this.dgvWareHouse.TabIndex = 166; 
            // 
            // cmWareHouse
            // 
            this.cmWareHouse.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmWareHouse.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmAddWareHouse,
            this.toolStripSeparator2,
            this.ToolEditWareHouse,
            this.toolStripSeparator1,
            this.ToolcmDeleteWareHouse});
            this.cmWareHouse.Name = "cmEmployee";
            this.cmWareHouse.Size = new System.Drawing.Size(187, 106);
            // 
            // ToolcmAddWareHouse
            // 
            this.ToolcmAddWareHouse.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolcmAddWareHouse.Name = "ToolcmAddWareHouse";
            this.ToolcmAddWareHouse.Size = new System.Drawing.Size(186, 30);
            this.ToolcmAddWareHouse.Text = "اضافة مخزن جديد";
            this.ToolcmAddWareHouse.Click += new System.EventHandler(this.ToolcmAddWareHouse_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(183, 6);
            // 
            // ToolEditWareHouse
            // 
            this.ToolEditWareHouse.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolEditWareHouse.Name = "ToolEditWareHouse";
            this.ToolEditWareHouse.Size = new System.Drawing.Size(186, 30);
            this.ToolEditWareHouse.Text = "تعديل بيانات المخزن  ";
            this.ToolEditWareHouse.Click += new System.EventHandler(this.ToolEditWareHouse_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(183, 6);
            // 
            // ToolcmDeleteWareHouse
            // 
            this.ToolcmDeleteWareHouse.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolcmDeleteWareHouse.Name = "ToolcmDeleteWareHouse";
            this.ToolcmDeleteWareHouse.Size = new System.Drawing.Size(186, 30);
            this.ToolcmDeleteWareHouse.Text = "حذف المخزن";
            this.ToolcmDeleteWareHouse.Click += new System.EventHandler(this.ToolcmDeleteWareHouse_Click);
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.label2.Location = new System.Drawing.Point(79, 466);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(99, 24);
            this.label2.TabIndex = 167;
            this.label2.Text = "# Records:";
            // 
            // frmWareHouseList
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1078, 508);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.dgvWareHouse);
            this.Controls.Add(this.label2);
            this.Name = "frmWareHouseList";
            this.Text = "frmWareHouseList";
            this.Load += new System.EventHandler(this.frmWareHouseList_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvWareHouse)).EndInit();
            this.cmWareHouse.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.DataGridView dgvWareHouse;
        private System.Windows.Forms.ContextMenuStrip cmWareHouse;
        private System.Windows.Forms.ToolStripMenuItem ToolcmAddWareHouse;
        private System.Windows.Forms.ToolStripMenuItem ToolEditWareHouse;
        private System.Windows.Forms.ToolStripMenuItem ToolcmDeleteWareHouse;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
    }
}