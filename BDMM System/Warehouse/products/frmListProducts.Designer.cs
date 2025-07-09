namespace BDMM_System
{
    partial class frmListProducts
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
            this.lbMessageRecord = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cmProduct = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolcmCustomerAccountStatement = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDetailsOfGoods = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolAddItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteProduct = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolAddInWareHouses = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolHostoryOfDamage = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolRecoverDeletedProducts = new System.Windows.Forms.ToolStripMenuItem();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.dgvProducts = new System.Windows.Forms.DataGridView();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.cmProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            this.lblRecordsCount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblRecordsCount.AutoSize = true;
            this.lblRecordsCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordsCount.Location = new System.Drawing.Point(152, 587);
            this.lblRecordsCount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordsCount.Name = "lblRecordsCount";
            this.lblRecordsCount.Size = new System.Drawing.Size(27, 20);
            this.lblRecordsCount.TabIndex = 171;
            this.lblRecordsCount.Text = "??";
            this.lblRecordsCount.Visible = false;
            // 
            // lbMessageRecord
            // 
            this.lbMessageRecord.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMessageRecord.AutoSize = true;
            this.lbMessageRecord.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.lbMessageRecord.Location = new System.Drawing.Point(12, 581);
            this.lbMessageRecord.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbMessageRecord.Name = "lbMessageRecord";
            this.lbMessageRecord.Size = new System.Drawing.Size(131, 30);
            this.lbMessageRecord.TabIndex = 170;
            this.lbMessageRecord.Text = "# Records:";
            this.lbMessageRecord.Visible = false;
            // 
            // cbFilterBy
            // 
            this.cbFilterBy.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbFilterBy.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            "الكل",
            "ID",
            "المنتج",
            "الصنف",
            "المخزن"});
            this.cbFilterBy.Location = new System.Drawing.Point(532, 2);
            this.cbFilterBy.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbFilterBy.Size = new System.Drawing.Size(233, 38);
            this.cbFilterBy.TabIndex = 169;
            this.cbFilterBy.Visible = false;
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            this.txtFilterValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Font = new System.Drawing.Font("Myanmar Text", 12.25F);
            this.txtFilterValue.Location = new System.Drawing.Point(493, 68);
            this.txtFilterValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFilterValue.Multiline = true;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFilterValue.Size = new System.Drawing.Size(327, 36);
            this.txtFilterValue.TabIndex = 168;
            this.txtFilterValue.Visible = false;
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cmProduct
            // 
            this.cmProduct.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmProduct.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmCustomerAccountStatement,
            this.ToolDetailsOfGoods,
            this.toolStripSeparator4,
            this.ToolAddItem,
            this.ToolcmEditItem,
            this.ToolDeleteProduct,
            this.toolStripSeparator3,
            this.ToolAddInWareHouses,
            this.toolStripSeparator2,
            this.ToolHostoryOfDamage,
            this.toolStripSeparator1,
            this.ToolRecoverDeletedProducts});
            this.cmProduct.Name = "cmEmployee";
            this.cmProduct.Size = new System.Drawing.Size(243, 268);
            // 
            // ToolcmCustomerAccountStatement
            // 
            this.ToolcmCustomerAccountStatement.Image = global::BDMM_System.Properties.Resources.pricing;
            this.ToolcmCustomerAccountStatement.Name = "ToolcmCustomerAccountStatement";
            this.ToolcmCustomerAccountStatement.Size = new System.Drawing.Size(242, 30);
            this.ToolcmCustomerAccountStatement.Tag = "65536";
            this.ToolcmCustomerAccountStatement.Text = "الاسعار";
            this.ToolcmCustomerAccountStatement.Click += new System.EventHandler(this.ToolcmCustomerAccountStatement_Click);
            // 
            // ToolDetailsOfGoods
            // 
            this.ToolDetailsOfGoods.Image = global::BDMM_System.Properties.Resources.Details;
            this.ToolDetailsOfGoods.Name = "ToolDetailsOfGoods";
            this.ToolDetailsOfGoods.Size = new System.Drawing.Size(242, 30);
            this.ToolDetailsOfGoods.Text = "تفاصيل البضاعة";
            this.ToolDetailsOfGoods.Click += new System.EventHandler(this.ToolDetailsOfGoods_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(239, 6);
            // 
            // ToolAddItem
            // 
            this.ToolAddItem.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolAddItem.Name = "ToolAddItem";
            this.ToolAddItem.Size = new System.Drawing.Size(242, 30);
            this.ToolAddItem.Tag = "65536";
            this.ToolAddItem.Text = "اضافة منتج جديد";
            this.ToolAddItem.Click += new System.EventHandler(this.ToolAddItem_Click);
            // 
            // ToolcmEditItem
            // 
            this.ToolcmEditItem.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditItem.Name = "ToolcmEditItem";
            this.ToolcmEditItem.Size = new System.Drawing.Size(242, 30);
            this.ToolcmEditItem.Tag = "65536";
            this.ToolcmEditItem.Text = "تعديل بيانات المنتج";
            this.ToolcmEditItem.Click += new System.EventHandler(this.ToolcmEditItem_Click);
            // 
            // ToolDeleteProduct
            // 
            this.ToolDeleteProduct.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteProduct.Name = "ToolDeleteProduct";
            this.ToolDeleteProduct.Size = new System.Drawing.Size(242, 30);
            this.ToolDeleteProduct.Tag = "65536";
            this.ToolDeleteProduct.Text = "حذف المنتج";
            this.ToolDeleteProduct.Click += new System.EventHandler(this.ToolDeleteProduct_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(239, 6);
            // 
            // ToolAddInWareHouses
            // 
            this.ToolAddInWareHouses.Image = global::BDMM_System.Properties.Resources.addWareHouse;
            this.ToolAddInWareHouses.Name = "ToolAddInWareHouses";
            this.ToolAddInWareHouses.Size = new System.Drawing.Size(242, 30);
            this.ToolAddInWareHouses.Tag = "65536";
            this.ToolAddInWareHouses.Text = "اضافة في مخازن اخرى";
            this.ToolAddInWareHouses.Click += new System.EventHandler(this.ToolAddInWareHouses_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(239, 6);
            // 
            // ToolHostoryOfDamage
            // 
            this.ToolHostoryOfDamage.Image = global::BDMM_System.Properties.Resources.document__1_;
            this.ToolHostoryOfDamage.Name = "ToolHostoryOfDamage";
            this.ToolHostoryOfDamage.Size = new System.Drawing.Size(242, 30);
            this.ToolHostoryOfDamage.Text = "تاريخ الاهلاك السابق";
            this.ToolHostoryOfDamage.Click += new System.EventHandler(this.ToolHostoryOfDamage_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(239, 6);
            // 
            // ToolRecoverDeletedProducts
            // 
            this.ToolRecoverDeletedProducts.Image = global::BDMM_System.Properties.Resources.delete;
            this.ToolRecoverDeletedProducts.Name = "ToolRecoverDeletedProducts";
            this.ToolRecoverDeletedProducts.Size = new System.Drawing.Size(242, 30);
            this.ToolRecoverDeletedProducts.Tag = "65536";
            this.ToolRecoverDeletedProducts.Text = "قائمة المنتجات المحذوفة";
            this.ToolRecoverDeletedProducts.Click += new System.EventHandler(this.ToolRecoverDeletedProducts_Click);
            // 
            // cbPageOrAll
            // 
            this.cbPageOrAll.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cbPageOrAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPageOrAll.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageOrAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cbPageOrAll.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cbPageOrAll.FormattingEnabled = true;
            this.cbPageOrAll.Items.AddRange(new object[] {
            "افتراضي",
            "الكل"});
            this.cbPageOrAll.Location = new System.Drawing.Point(40, 69);
            this.cbPageOrAll.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cbPageOrAll.Size = new System.Drawing.Size(103, 38);
            this.cbPageOrAll.TabIndex = 177;
            this.cbPageOrAll.Visible = false;
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged);
            // 
            // txtPageNumber
            // 
            this.txtPageNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.Enabled = false;
            this.txtPageNumber.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Location = new System.Drawing.Point(579, 587);
            this.txtPageNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtPageNumber.Multiline = true;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            this.txtPageNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtPageNumber.Size = new System.Drawing.Size(103, 36);
            this.txtPageNumber.TabIndex = 176;
            this.txtPageNumber.Text = "1";
            this.txtPageNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPageNumber.Visible = false;
            // 
            // dgvProducts
            // 
            this.dgvProducts.AllowUserToAddRows = false;
            this.dgvProducts.AllowUserToDeleteRows = false;
            this.dgvProducts.AllowUserToResizeColumns = false;
            this.dgvProducts.AllowUserToResizeRows = false;
            this.dgvProducts.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvProducts.BackgroundColor = System.Drawing.Color.White;
            this.dgvProducts.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProducts.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProducts.ColumnHeadersHeight = 33;
            this.dgvProducts.ContextMenuStrip = this.cmProduct;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProducts.EnableHeadersVisualStyles = false;
            this.dgvProducts.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProducts.Location = new System.Drawing.Point(13, 122);
            this.dgvProducts.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvProducts.Name = "dgvProducts";
            this.dgvProducts.ReadOnly = true;
            this.dgvProducts.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProducts.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProducts.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProducts.RowHeadersVisible = false;
            this.dgvProducts.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProducts.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProducts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProducts.Size = new System.Drawing.Size(1239, 447);
            this.dgvProducts.TabIndex = 172;
            // 
            // btnNext
            // 
            this.btnNext.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNext.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNext.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnNext.IconColor = System.Drawing.Color.White;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNext.IconSize = 25;
            this.btnNext.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNext.Location = new System.Drawing.Point(467, 583);
            this.btnNext.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnNext.Name = "btnNext";
            this.btnNext.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNext.Size = new System.Drawing.Size(103, 36);
            this.btnNext.TabIndex = 175;
            this.btnNext.Text = "التالي";
            this.btnNext.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Visible = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            this.btnPrevious.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrevious.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevious.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnPrevious.IconColor = System.Drawing.Color.White;
            this.btnPrevious.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevious.IconSize = 25;
            this.btnPrevious.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrevious.Location = new System.Drawing.Point(691, 583);
            this.btnPrevious.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevious.Size = new System.Drawing.Size(103, 36);
            this.btnPrevious.TabIndex = 174;
            this.btnPrevious.Text = "السابق";
            this.btnPrevious.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Visible = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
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
            this.iconButton1.Location = new System.Drawing.Point(1199, 73);
            this.iconButton1.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.Size = new System.Drawing.Size(53, 42);
            this.iconButton1.TabIndex = 358;
            this.iconButton1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // frmListProducts
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1265, 625);
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.lbMessageRecord);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.dgvProducts);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmListProducts";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmListProducts_Load);
            this.cmProduct.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProducts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label lbMessageRecord;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ContextMenuStrip cmProduct;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatement;
        private System.Windows.Forms.ToolStripMenuItem ToolAddItem;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditItem;
        private System.Windows.Forms.ToolStripMenuItem ToolAddInWareHouses;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnNext;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteProduct;
        private System.Windows.Forms.ToolStripMenuItem ToolRecoverDeletedProducts;
        private System.Windows.Forms.ToolStripMenuItem ToolHostoryOfDamage;
        private System.Windows.Forms.ToolStripMenuItem ToolDetailsOfGoods;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}