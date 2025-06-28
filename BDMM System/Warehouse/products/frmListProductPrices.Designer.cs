namespace BDMM_System
{
    partial class frmListProductPrices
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
            this.dgvProductPricrs = new System.Windows.Forms.DataGridView();
            this.cmPriceOfProduct = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolEditPrice = new System.Windows.Forms.ToolStripMenuItem();
            this.linkLabel1 = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductPricrs)).BeginInit();
            this.cmPriceOfProduct.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvProductPricrs
            // 
            this.dgvProductPricrs.AllowUserToAddRows = false;
            this.dgvProductPricrs.AllowUserToDeleteRows = false;
            this.dgvProductPricrs.AllowUserToResizeColumns = false;
            this.dgvProductPricrs.AllowUserToResizeRows = false;
            this.dgvProductPricrs.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductPricrs.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductPricrs.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductPricrs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProductPricrs.ColumnHeadersHeight = 33;
            this.dgvProductPricrs.ContextMenuStrip = this.cmPriceOfProduct;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProductPricrs.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductPricrs.EnableHeadersVisualStyles = false;
            this.dgvProductPricrs.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProductPricrs.Location = new System.Drawing.Point(12, 52);
            this.dgvProductPricrs.Name = "dgvProductPricrs";
            this.dgvProductPricrs.ReadOnly = true;
            this.dgvProductPricrs.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProductPricrs.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductPricrs.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProductPricrs.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProductPricrs.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProductPricrs.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductPricrs.Size = new System.Drawing.Size(549, 188);
            this.dgvProductPricrs.TabIndex = 173;
            // 
            // cmPriceOfProduct
            // 
            this.cmPriceOfProduct.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmPriceOfProduct.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolEditPrice});
            this.cmPriceOfProduct.Name = "cmEmployee";
            this.cmPriceOfProduct.Size = new System.Drawing.Size(150, 34);
            // 
            // ToolEditPrice
            // 
            this.ToolEditPrice.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolEditPrice.Name = "ToolEditPrice";
            this.ToolEditPrice.Size = new System.Drawing.Size(149, 30);
            this.ToolEditPrice.Text = "تعديل الاسعار";
            this.ToolEditPrice.Click += new System.EventHandler(this.ToolEditPrice_Click);
            // 
            // linkLabel1
            // 
            this.linkLabel1.AutoSize = true;
            this.linkLabel1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linkLabel1.Location = new System.Drawing.Point(207, 261);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new System.Drawing.Size(168, 28);
            this.linkLabel1.TabIndex = 174;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "البيانات التاريخية لاسعار المنتج";
            this.linkLabel1.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // frmListProductPrices
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(573, 311);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.dgvProductPricrs);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmListProductPrices";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmListProductPrices_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductPricrs)).EndInit();
            this.cmPriceOfProduct.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProductPricrs;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.ContextMenuStrip cmPriceOfProduct;
        private System.Windows.Forms.ToolStripMenuItem ToolEditPrice;
    }
}