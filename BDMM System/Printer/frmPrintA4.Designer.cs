namespace BDMM_System
{
    partial class frmPrintA4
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
            this.panelInvoice = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbDiscount = new System.Windows.Forms.Label();
            this.lbDiscountAmount = new System.Windows.Forms.Label();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbAmountTax = new System.Windows.Forms.Label();
            this.lbPriceTransaction = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbTax = new System.Windows.Forms.Label();
            this.btnPrint = new FontAwesome.Sharp.IconButton();
            this.lblDate = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.TextBox();
            this.lbNameOfTheEntity = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblCompanyName = new System.Windows.Forms.TextBox();
            this.lblInvoiceNumber = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.panelInvoice.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // panelInvoice
            // 
            this.panelInvoice.Controls.Add(this.groupBox1);
            this.panelInvoice.Controls.Add(this.btnPrint);
            this.panelInvoice.Controls.Add(this.lblDate);
            this.panelInvoice.Controls.Add(this.label4);
            this.panelInvoice.Controls.Add(this.lblCustomer);
            this.panelInvoice.Controls.Add(this.lbNameOfTheEntity);
            this.panelInvoice.Controls.Add(this.picLogo);
            this.panelInvoice.Controls.Add(this.lblCompanyName);
            this.panelInvoice.Controls.Add(this.lblInvoiceNumber);
            this.panelInvoice.Controls.Add(this.label1);
            this.panelInvoice.Controls.Add(this.dgvItems);
            this.panelInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInvoice.Location = new System.Drawing.Point(0, 0);
            this.panelInvoice.Name = "panelInvoice";
            this.panelInvoice.Size = new System.Drawing.Size(966, 1055);
            this.panelInvoice.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.lbDiscount);
            this.groupBox1.Controls.Add(this.lbDiscountAmount);
            this.groupBox1.Controls.Add(this.lbTotalPrice);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.lbAmountTax);
            this.groupBox1.Controls.Add(this.lbPriceTransaction);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.lbTax);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(12, 226);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(937, 140);
            this.groupBox1.TabIndex = 407;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ملخص الدفع";
            // 
            // lbDiscount
            // 
            this.lbDiscount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbDiscount.AutoSize = true;
            this.lbDiscount.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbDiscount.ForeColor = System.Drawing.Color.Black;
            this.lbDiscount.Location = new System.Drawing.Point(812, 32);
            this.lbDiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscount.Name = "lbDiscount";
            this.lbDiscount.Size = new System.Drawing.Size(95, 43);
            this.lbDiscount.TabIndex = 395;
            this.lbDiscount.Text = " الخصم :";
            // 
            // lbDiscountAmount
            // 
            this.lbDiscountAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbDiscountAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbDiscountAmount.Location = new System.Drawing.Point(569, 32);
            this.lbDiscountAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscountAmount.Name = "lbDiscountAmount";
            this.lbDiscountAmount.Size = new System.Drawing.Size(240, 36);
            this.lbDiscountAmount.TabIndex = 396;
            this.lbDiscountAmount.Text = "00,00";
            this.lbDiscountAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbTotalPrice.Location = new System.Drawing.Point(25, 94);
            this.lbTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(273, 36);
            this.lbTotalPrice.TabIndex = 400;
            this.lbTotalPrice.Text = "00,00";
            this.lbTotalPrice.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(312, 32);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 43);
            this.label2.TabIndex = 397;
            this.label2.Text = " النقل :";
            // 
            // lbAmountTax
            // 
            this.lbAmountTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbAmountTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbAmountTax.Location = new System.Drawing.Point(564, 94);
            this.lbAmountTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountTax.Name = "lbAmountTax";
            this.lbAmountTax.Size = new System.Drawing.Size(240, 36);
            this.lbAmountTax.TabIndex = 398;
            this.lbAmountTax.Text = "00,00";
            this.lbAmountTax.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbPriceTransaction
            // 
            this.lbPriceTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbPriceTransaction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbPriceTransaction.Location = new System.Drawing.Point(25, 31);
            this.lbPriceTransaction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPriceTransaction.Name = "lbPriceTransaction";
            this.lbPriceTransaction.Size = new System.Drawing.Size(279, 36);
            this.lbPriceTransaction.TabIndex = 399;
            this.lbPriceTransaction.Text = "00,00";
            this.lbPriceTransaction.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(312, 94);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(98, 43);
            this.label12.TabIndex = 393;
            this.label12.Text = "الاجمالي:";
            // 
            // lbTax
            // 
            this.lbTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTax.AutoSize = true;
            this.lbTax.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbTax.ForeColor = System.Drawing.Color.Black;
            this.lbTax.Location = new System.Drawing.Point(812, 94);
            this.lbTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTax.Name = "lbTax";
            this.lbTax.Size = new System.Drawing.Size(95, 43);
            this.lbTax.TabIndex = 394;
            this.lbTax.Text = "الضريبة :";
            // 
            // btnPrint
            // 
            this.btnPrint.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrint.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.btnPrint.IconColor = System.Drawing.Color.White;
            this.btnPrint.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrint.IconSize = 35;
            this.btnPrint.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrint.Location = new System.Drawing.Point(12, 13);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(132, 44);
            this.btnPrint.TabIndex = 405;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // lblDate
            // 
            this.lblDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblDate.BackColor = System.Drawing.Color.White;
            this.lblDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblDate.Location = new System.Drawing.Point(50, 121);
            this.lblDate.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblDate.Multiline = true;
            this.lblDate.Name = "lblDate";
            this.lblDate.ReadOnly = true;
            this.lblDate.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblDate.Size = new System.Drawing.Size(235, 42);
            this.lblDate.TabIndex = 404;
            this.lblDate.Text = "محمود";
            this.lblDate.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(284, 120);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(87, 43);
            this.label4.TabIndex = 403;
            this.label4.Text = " :التاريخ";
            // 
            // lblCustomer
            // 
            this.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCustomer.BackColor = System.Drawing.Color.White;
            this.lblCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblCustomer.Location = new System.Drawing.Point(582, 175);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblCustomer.Multiline = true;
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.ReadOnly = true;
            this.lblCustomer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCustomer.Size = new System.Drawing.Size(235, 42);
            this.lblCustomer.TabIndex = 402;
            this.lblCustomer.Text = "محمود";
            this.lblCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbNameOfTheEntity
            // 
            this.lbNameOfTheEntity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameOfTheEntity.AutoSize = true;
            this.lbNameOfTheEntity.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbNameOfTheEntity.ForeColor = System.Drawing.Color.Black;
            this.lbNameOfTheEntity.Location = new System.Drawing.Point(816, 174);
            this.lbNameOfTheEntity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNameOfTheEntity.Name = "lbNameOfTheEntity";
            this.lbNameOfTheEntity.Size = new System.Drawing.Size(133, 43);
            this.lbNameOfTheEntity.TabIndex = 401;
            this.lbNameOfTheEntity.Text = " :اسم العميل";
            // 
            // picLogo
            // 
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.picLogo.InitialImage = null;
            this.picLogo.Location = new System.Drawing.Point(576, 32);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(131, 109);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 400;
            this.picLogo.TabStop = false;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCompanyName.BackColor = System.Drawing.Color.White;
            this.lblCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblCompanyName.Font = new System.Drawing.Font("Microsoft Uighur", 25.75F, System.Drawing.FontStyle.Bold);
            this.lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblCompanyName.Location = new System.Drawing.Point(227, 51);
            this.lblCompanyName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblCompanyName.Multiline = true;
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.ReadOnly = true;
            this.lblCompanyName.Size = new System.Drawing.Size(346, 46);
            this.lblCompanyName.TabIndex = 399;
            this.lblCompanyName.Text = "شركة الجبر للمقاولات";
            this.lblCompanyName.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lblInvoiceNumber
            // 
            this.lblInvoiceNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblInvoiceNumber.BackColor = System.Drawing.Color.White;
            this.lblInvoiceNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblInvoiceNumber.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblInvoiceNumber.Location = new System.Drawing.Point(582, 120);
            this.lblInvoiceNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblInvoiceNumber.Multiline = true;
            this.lblInvoiceNumber.Name = "lblInvoiceNumber";
            this.lblInvoiceNumber.ReadOnly = true;
            this.lblInvoiceNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblInvoiceNumber.Size = new System.Drawing.Size(235, 42);
            this.lblInvoiceNumber.TabIndex = 395;
            this.lblInvoiceNumber.Text = "00";
            this.lblInvoiceNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(816, 119);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(130, 43);
            this.label1.TabIndex = 385;
            this.label1.Text = " :رقم الفاتورة";
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AllowUserToOrderColumns = true;
            this.dgvItems.AllowUserToResizeColumns = false;
            this.dgvItems.AllowUserToResizeRows = false;
            this.dgvItems.BackgroundColor = System.Drawing.Color.White;
            this.dgvItems.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvItems.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.ColumnHeadersHeight = 33;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvItems.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvItems.Location = new System.Drawing.Point(0, 398);
            this.dgvItems.Margin = new System.Windows.Forms.Padding(4);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvItems.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItems.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvItems.RowHeadersVisible = false;
            this.dgvItems.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvItems.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(966, 657);
            this.dgvItems.TabIndex = 381;
            // 
            // frmPrintA4
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(966, 1055);
            this.Controls.Add(this.panelInvoice);
            this.Name = "frmPrintA4";
            this.Text = "frmPrintA4";
            this.Load += new System.EventHandler(this.frmPrintA4_Load);
            this.panelInvoice.ResumeLayout(false);
            this.panelInvoice.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelInvoice;
        private System.Windows.Forms.TextBox lblInvoiceNumber;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.TextBox lblCompanyName;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.TextBox lblCustomer;
        private System.Windows.Forms.Label lbNameOfTheEntity;
        private System.Windows.Forms.TextBox lblDate;
        private System.Windows.Forms.Label label4;
        private FontAwesome.Sharp.IconButton btnPrint;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbDiscount;
        private System.Windows.Forms.Label lbDiscountAmount;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbAmountTax;
        private System.Windows.Forms.Label lbPriceTransaction;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbTax;
    }
}