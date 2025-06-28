namespace BDMM_System
{
    partial class frmViewInvoice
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmViewInvoice));
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.label12 = new System.Windows.Forms.Label();
            this.lbTax = new System.Windows.Forms.Label();
            this.lbTitleName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDiscount = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.btnPrint = new FontAwesome.Sharp.IconButton();
            this.lbDiscountAmount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbAmountTax = new System.Windows.Forms.Label();
            this.lbPriceTransaction = new System.Windows.Forms.Label();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.nupNumberInvoiceSales = new System.Windows.Forms.NumericUpDown();
            this.label4 = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.TextBox();
            this.lbDateoflastModification = new System.Windows.Forms.TextBox();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNumberInvoiceSales)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvProductList
            // 
            this.dgvProductList.AllowUserToAddRows = false;
            this.dgvProductList.AllowUserToDeleteRows = false;
            this.dgvProductList.AllowUserToOrderColumns = true;
            this.dgvProductList.AllowUserToResizeColumns = false;
            this.dgvProductList.AllowUserToResizeRows = false;
            this.dgvProductList.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvProductList.ColumnHeadersHeight = 33;
            this.dgvProductList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProductList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductList.EnableHeadersVisualStyles = false;
            this.dgvProductList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProductList.Location = new System.Drawing.Point(4, 111);
            this.dgvProductList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.ReadOnly = true;
            this.dgvProductList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProductList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvProductList.RowHeadersVisible = false;
            this.dgvProductList.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProductList.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvProductList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductList.Size = new System.Drawing.Size(925, 566);
            this.dgvProductList.TabIndex = 263;
            this.dgvProductList.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellContentClick);
            this.dgvProductList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellValueChanged);
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.DimGray;
            this.label12.Location = new System.Drawing.Point(291, 748);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(103, 43);
            this.label12.TabIndex = 276;
            this.label12.Text = ": الاجمالي";
            // 
            // lbTax
            // 
            this.lbTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTax.AutoSize = true;
            this.lbTax.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbTax.ForeColor = System.Drawing.Color.DimGray;
            this.lbTax.Location = new System.Drawing.Point(833, 748);
            this.lbTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTax.Name = "lbTax";
            this.lbTax.Size = new System.Drawing.Size(95, 43);
            this.lbTax.TabIndex = 317;
            this.lbTax.Text = ": الضريبة";
            // 
            // lbTitleName
            // 
            this.lbTitleName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTitleName.BackColor = System.Drawing.Color.White;
            this.lbTitleName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbTitleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbTitleName.ForeColor = System.Drawing.Color.Red;
            this.lbTitleName.Location = new System.Drawing.Point(245, -6);
            this.lbTitleName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbTitleName.Multiline = true;
            this.lbTitleName.Name = "lbTitleName";
            this.lbTitleName.ReadOnly = true;
            this.lbTitleName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbTitleName.Size = new System.Drawing.Size(499, 58);
            this.lbTitleName.TabIndex = 318;
            this.lbTitleName.Text = "عملية توريد جديدة";
            this.lbTitleName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(843, 58);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 43);
            this.label1.TabIndex = 319;
            this.label1.Text = ": التاريخ";
            // 
            // lbDiscount
            // 
            this.lbDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbDiscount.AutoSize = true;
            this.lbDiscount.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbDiscount.ForeColor = System.Drawing.Color.DimGray;
            this.lbDiscount.Location = new System.Drawing.Point(828, 684);
            this.lbDiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscount.Name = "lbDiscount";
            this.lbDiscount.Size = new System.Drawing.Size(100, 43);
            this.lbDiscount.TabIndex = 322;
            this.lbDiscount.Text = " : الخصم ";
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // printPreviewDialog1
            // 
            this.printPreviewDialog1.AutoScrollMargin = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.AutoScrollMinSize = new System.Drawing.Size(0, 0);
            this.printPreviewDialog1.ClientSize = new System.Drawing.Size(400, 300);
            this.printPreviewDialog1.Document = this.printDocument1;
            this.printPreviewDialog1.Enabled = true;
            this.printPreviewDialog1.Icon = ((System.Drawing.Icon)(resources.GetObject("printPreviewDialog1.Icon")));
            this.printPreviewDialog1.Name = "printPreviewDialog1";
            this.printPreviewDialog1.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrint.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.btnPrint.IconColor = System.Drawing.Color.White;
            this.btnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrint.IconSize = 32;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrint.Location = new System.Drawing.Point(876, 2);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(53, 42);
            this.btnPrint.TabIndex = 323;
            this.btnPrint.Text = "طباعة";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lbDiscountAmount
            // 
            this.lbDiscountAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbDiscountAmount.ForeColor = System.Drawing.Color.Black;
            this.lbDiscountAmount.Location = new System.Drawing.Point(580, 687);
            this.lbDiscountAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscountAmount.Name = "lbDiscountAmount";
            this.lbDiscountAmount.Size = new System.Drawing.Size(240, 36);
            this.lbDiscountAmount.TabIndex = 355;
            this.lbDiscountAmount.Text = "00,00";
            this.lbDiscountAmount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(291, 686);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 43);
            this.label2.TabIndex = 356;
            this.label2.Text = ": النقل";
            // 
            // lbAmountTax
            // 
            this.lbAmountTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbAmountTax.ForeColor = System.Drawing.Color.Black;
            this.lbAmountTax.Location = new System.Drawing.Point(580, 751);
            this.lbAmountTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountTax.Name = "lbAmountTax";
            this.lbAmountTax.Size = new System.Drawing.Size(240, 36);
            this.lbAmountTax.TabIndex = 357;
            this.lbAmountTax.Text = "00,00";
            this.lbAmountTax.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbPriceTransaction
            // 
            this.lbPriceTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbPriceTransaction.ForeColor = System.Drawing.Color.Black;
            this.lbPriceTransaction.Location = new System.Drawing.Point(4, 687);
            this.lbPriceTransaction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPriceTransaction.Name = "lbPriceTransaction";
            this.lbPriceTransaction.Size = new System.Drawing.Size(279, 36);
            this.lbPriceTransaction.TabIndex = 358;
            this.lbPriceTransaction.Text = "00,00";
            this.lbPriceTransaction.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbTotalPrice.ForeColor = System.Drawing.Color.Black;
            this.lbTotalPrice.Location = new System.Drawing.Point(9, 751);
            this.lbTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(273, 36);
            this.lbTotalPrice.TabIndex = 359;
            this.lbTotalPrice.Text = "00,00";
            this.lbTotalPrice.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // nupNumberInvoiceSales
            // 
            this.nupNumberInvoiceSales.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupNumberInvoiceSales.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold);
            this.nupNumberInvoiceSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupNumberInvoiceSales.Location = new System.Drawing.Point(799, 9);
            this.nupNumberInvoiceSales.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.nupNumberInvoiceSales.Maximum = new decimal(new int[] {
            127,
            0,
            0,
            0});
            this.nupNumberInvoiceSales.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupNumberInvoiceSales.Name = "nupNumberInvoiceSales";
            this.nupNumberInvoiceSales.ReadOnly = true;
            this.nupNumberInvoiceSales.Size = new System.Drawing.Size(69, 32);
            this.nupNumberInvoiceSales.TabIndex = 376;
            this.nupNumberInvoiceSales.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nupNumberInvoiceSales.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nupNumberInvoiceSales.ValueChanged += new System.EventHandler(this.nupNumberInvoiceSales_ValueChanged);
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(211, 58);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(178, 43);
            this.label4.TabIndex = 377;
            this.label4.Text = " : تاريخ اخر تعديل";
            this.label4.Visible = false;
            // 
            // lbDate
            // 
            this.lbDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbDate.BackColor = System.Drawing.Color.White;
            this.lbDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbDate.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lbDate.ForeColor = System.Drawing.Color.Black;
            this.lbDate.Location = new System.Drawing.Point(611, 57);
            this.lbDate.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbDate.Multiline = true;
            this.lbDate.Name = "lbDate";
            this.lbDate.ReadOnly = true;
            this.lbDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbDate.Size = new System.Drawing.Size(235, 46);
            this.lbDate.TabIndex = 379;
            this.lbDate.Text = "--";
            this.lbDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbDateoflastModification
            // 
            this.lbDateoflastModification.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbDateoflastModification.BackColor = System.Drawing.Color.White;
            this.lbDateoflastModification.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbDateoflastModification.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lbDateoflastModification.ForeColor = System.Drawing.Color.Black;
            this.lbDateoflastModification.Location = new System.Drawing.Point(-16, 57);
            this.lbDateoflastModification.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbDateoflastModification.Multiline = true;
            this.lbDateoflastModification.Name = "lbDateoflastModification";
            this.lbDateoflastModification.ReadOnly = true;
            this.lbDateoflastModification.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbDateoflastModification.Size = new System.Drawing.Size(235, 46);
            this.lbDateoflastModification.TabIndex = 380;
            this.lbDateoflastModification.Text = "000";
            this.lbDateoflastModification.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.lbDateoflastModification.Visible = false;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "اسم المنتج";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.ReadOnly = true;
            this.Column1.Width = 200;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "وحدة القياس";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.ReadOnly = true;
            this.Column2.Width = 150;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "الكمية";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.ReadOnly = true;
            this.Column3.Width = 160;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "سعر الوحدة";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.ReadOnly = true;
            this.Column4.Width = 180;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "السعر الاجمالي";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.ReadOnly = true;
            this.Column5.Width = 200;
            // 
            // frmViewInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(957, 795);
            this.Controls.Add(this.lbDateoflastModification);
            this.Controls.Add(this.lbDate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.nupNumberInvoiceSales);
            this.Controls.Add(this.lbTotalPrice);
            this.Controls.Add(this.lbPriceTransaction);
            this.Controls.Add(this.lbAmountTax);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lbDiscountAmount);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.lbDiscount);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbTitleName);
            this.Controls.Add(this.lbTax);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.dgvProductList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmViewInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmViewInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nupNumberInvoiceSales)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvProductList;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbTax;
        private System.Windows.Forms.TextBox lbTitleName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbDiscount;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private FontAwesome.Sharp.IconButton btnPrint;
        private System.Windows.Forms.Label lbDiscountAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbAmountTax;
        private System.Windows.Forms.Label lbPriceTransaction;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.NumericUpDown nupNumberInvoiceSales;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox lbDate;
        private System.Windows.Forms.TextBox lbDateoflastModification;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
    }
}