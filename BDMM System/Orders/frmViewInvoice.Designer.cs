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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmViewInvoice));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label12 = new System.Windows.Forms.Label();
            this.lbTax = new System.Windows.Forms.Label();
            this.lblCompanyName = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lbDiscount = new System.Windows.Forms.Label();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.lbDiscountAmount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbAmountTax = new System.Windows.Forms.Label();
            this.lbPriceTransaction = new System.Windows.Forms.Label();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.nupNumberInvoiceSales = new System.Windows.Forms.NumericUpDown();
            this.lbTextForLastEditDate = new System.Windows.Forms.Label();
            this.lbDate = new System.Windows.Forms.TextBox();
            this.lbDateoflastModification = new System.Windows.Forms.TextBox();
            this.btnPrint = new FontAwesome.Sharp.IconButton();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lblInvoiceNumber = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbCashAmount = new System.Windows.Forms.Label();
            this.lbPostPaidAmount = new System.Windows.Forms.Label();
            this.lbBankTranAmount = new System.Windows.Forms.Label();
            this.lbCheckAmount = new System.Windows.Forms.Label();
            this.lblCustomer = new System.Windows.Forms.TextBox();
            this.lbNameOfTheEntity = new System.Windows.Forms.Label();
            this.panelInvoice = new System.Windows.Forms.Panel();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.nupNumberInvoiceSales)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panelInvoice.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(319, 80);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(103, 43);
            this.label12.TabIndex = 276;
            this.label12.Text = "الاجمالي :";
            // 
            // lbTax
            // 
            this.lbTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTax.AutoSize = true;
            this.lbTax.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbTax.ForeColor = System.Drawing.Color.Black;
            this.lbTax.Location = new System.Drawing.Point(746, 80);
            this.lbTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTax.Name = "lbTax";
            this.lbTax.Size = new System.Drawing.Size(95, 43);
            this.lbTax.TabIndex = 317;
            this.lbTax.Text = "الضريبة :";
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCompanyName.BackColor = System.Drawing.Color.White;
            this.lblCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblCompanyName.Enabled = false;
            this.lblCompanyName.Font = new System.Drawing.Font("Microsoft Uighur", 25.75F, System.Drawing.FontStyle.Bold);
            this.lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblCompanyName.Location = new System.Drawing.Point(233, 24);
            this.lblCompanyName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblCompanyName.Multiline = true;
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.ReadOnly = true;
            this.lblCompanyName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblCompanyName.Size = new System.Drawing.Size(308, 60);
            this.lblCompanyName.TabIndex = 318;
            this.lblCompanyName.Text = "عملية توريد جديدة";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(329, 118);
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
            this.lbDiscount.ForeColor = System.Drawing.Color.Black;
            this.lbDiscount.Location = new System.Drawing.Point(746, 33);
            this.lbDiscount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscount.Name = "lbDiscount";
            this.lbDiscount.Size = new System.Drawing.Size(90, 43);
            this.lbDiscount.TabIndex = 322;
            this.lbDiscount.Text = "الخصم :";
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
            // lbDiscountAmount
            // 
            this.lbDiscountAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbDiscountAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbDiscountAmount.Location = new System.Drawing.Point(507, 33);
            this.lbDiscountAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbDiscountAmount.Name = "lbDiscountAmount";
            this.lbDiscountAmount.Size = new System.Drawing.Size(240, 36);
            this.lbDiscountAmount.TabIndex = 355;
            this.lbDiscountAmount.Text = "00,00";
            this.lbDiscountAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(322, 33);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(78, 43);
            this.label2.TabIndex = 356;
            this.label2.Text = "النقل :";
            // 
            // lbAmountTax
            // 
            this.lbAmountTax.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbAmountTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbAmountTax.Location = new System.Drawing.Point(507, 81);
            this.lbAmountTax.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountTax.Name = "lbAmountTax";
            this.lbAmountTax.Size = new System.Drawing.Size(240, 36);
            this.lbAmountTax.TabIndex = 357;
            this.lbAmountTax.Text = "00,00";
            this.lbAmountTax.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbPriceTransaction
            // 
            this.lbPriceTransaction.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbPriceTransaction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbPriceTransaction.Location = new System.Drawing.Point(38, 32);
            this.lbPriceTransaction.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPriceTransaction.Name = "lbPriceTransaction";
            this.lbPriceTransaction.Size = new System.Drawing.Size(279, 36);
            this.lbPriceTransaction.TabIndex = 358;
            this.lbPriceTransaction.Text = "00,00";
            this.lbPriceTransaction.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13F, System.Drawing.FontStyle.Bold);
            this.lbTotalPrice.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbTotalPrice.Location = new System.Drawing.Point(38, 79);
            this.lbTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(273, 36);
            this.lbTotalPrice.TabIndex = 359;
            this.lbTotalPrice.Text = "00,00";
            this.lbTotalPrice.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // nupNumberInvoiceSales
            // 
            this.nupNumberInvoiceSales.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.nupNumberInvoiceSales.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Bold);
            this.nupNumberInvoiceSales.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nupNumberInvoiceSales.Location = new System.Drawing.Point(35, 82);
            this.nupNumberInvoiceSales.Margin = new System.Windows.Forms.Padding(4);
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
            this.nupNumberInvoiceSales.Visible = false;
            this.nupNumberInvoiceSales.ValueChanged += new System.EventHandler(this.nupNumberInvoiceSales_ValueChanged);
            // 
            // lbTextForLastEditDate
            // 
            this.lbTextForLastEditDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTextForLastEditDate.AutoSize = true;
            this.lbTextForLastEditDate.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbTextForLastEditDate.ForeColor = System.Drawing.Color.Black;
            this.lbTextForLastEditDate.Location = new System.Drawing.Point(329, 184);
            this.lbTextForLastEditDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTextForLastEditDate.Name = "lbTextForLastEditDate";
            this.lbTextForLastEditDate.Size = new System.Drawing.Size(178, 43);
            this.lbTextForLastEditDate.TabIndex = 377;
            this.lbTextForLastEditDate.Text = " : تاريخ اخر تعديل";
            // 
            // lbDate
            // 
            this.lbDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbDate.BackColor = System.Drawing.Color.White;
            this.lbDate.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbDate.Enabled = false;
            this.lbDate.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lbDate.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbDate.Location = new System.Drawing.Point(95, 119);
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
            this.lbDateoflastModification.Enabled = false;
            this.lbDateoflastModification.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lbDateoflastModification.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbDateoflastModification.Location = new System.Drawing.Point(95, 183);
            this.lbDateoflastModification.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lbDateoflastModification.Multiline = true;
            this.lbDateoflastModification.Name = "lbDateoflastModification";
            this.lbDateoflastModification.ReadOnly = true;
            this.lbDateoflastModification.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lbDateoflastModification.Size = new System.Drawing.Size(235, 46);
            this.lbDateoflastModification.TabIndex = 380;
            this.lbDateoflastModification.Text = "000";
            this.lbDateoflastModification.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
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
            this.btnPrint.Location = new System.Drawing.Point(35, 24);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(132, 44);
            this.btnPrint.TabIndex = 406;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // picLogo
            // 
            this.picLogo.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.picLogo.InitialImage = null;
            this.picLogo.Location = new System.Drawing.Point(582, 5);
            this.picLogo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(131, 109);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogo.TabIndex = 407;
            this.picLogo.TabStop = false;
            // 
            // lblInvoiceNumber
            // 
            this.lblInvoiceNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblInvoiceNumber.BackColor = System.Drawing.Color.White;
            this.lblInvoiceNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblInvoiceNumber.Enabled = false;
            this.lblInvoiceNumber.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblInvoiceNumber.Location = new System.Drawing.Point(582, 120);
            this.lblInvoiceNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblInvoiceNumber.Multiline = true;
            this.lblInvoiceNumber.Name = "lblInvoiceNumber";
            this.lblInvoiceNumber.ReadOnly = true;
            this.lblInvoiceNumber.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblInvoiceNumber.Size = new System.Drawing.Size(235, 42);
            this.lblInvoiceNumber.TabIndex = 409;
            this.lblInvoiceNumber.Text = "00";
            this.lblInvoiceNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(816, 119);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(130, 43);
            this.label3.TabIndex = 408;
            this.label3.Text = " :رقم الفاتورة";
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.groupBox2);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.lbTax);
            this.groupBox1.Controls.Add(this.lbDiscount);
            this.groupBox1.Controls.Add(this.lbDiscountAmount);
            this.groupBox1.Controls.Add(this.lbAmountTax);
            this.groupBox1.Controls.Add(this.lbPriceTransaction);
            this.groupBox1.Controls.Add(this.lbTotalPrice);
            this.groupBox1.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(78, 233);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox1.Size = new System.Drawing.Size(861, 263);
            this.groupBox1.TabIndex = 410;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ملخص الدفع";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.lbCashAmount);
            this.groupBox2.Controls.Add(this.lbPostPaidAmount);
            this.groupBox2.Controls.Add(this.lbBankTranAmount);
            this.groupBox2.Controls.Add(this.lbCheckAmount);
            this.groupBox2.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(100, 127);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.groupBox2.Size = new System.Drawing.Size(660, 136);
            this.groupBox2.TabIndex = 411;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "طرق الدفع";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Uighur", 16.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.Location = new System.Drawing.Point(220, 37);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(107, 34);
            this.label4.TabIndex = 356;
            this.label4.Text = "تحويل بنكي :";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.Location = new System.Drawing.Point(220, 90);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(75, 43);
            this.label5.TabIndex = 276;
            this.label5.Text = "شيك :";
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.Location = new System.Drawing.Point(565, 90);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(70, 43);
            this.label6.TabIndex = 317;
            this.label6.Text = "اجل :";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.Location = new System.Drawing.Point(565, 36);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(77, 43);
            this.label7.TabIndex = 322;
            this.label7.Text = "نقدي :";
            // 
            // lbCashAmount
            // 
            this.lbCashAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbCashAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbCashAmount.Location = new System.Drawing.Point(339, 36);
            this.lbCashAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCashAmount.Name = "lbCashAmount";
            this.lbCashAmount.Size = new System.Drawing.Size(228, 36);
            this.lbCashAmount.TabIndex = 355;
            this.lbCashAmount.Text = "00,00";
            this.lbCashAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbPostPaidAmount
            // 
            this.lbPostPaidAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbPostPaidAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbPostPaidAmount.Location = new System.Drawing.Point(339, 89);
            this.lbPostPaidAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbPostPaidAmount.Name = "lbPostPaidAmount";
            this.lbPostPaidAmount.Size = new System.Drawing.Size(228, 36);
            this.lbPostPaidAmount.TabIndex = 357;
            this.lbPostPaidAmount.Text = "00,00";
            this.lbPostPaidAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbBankTranAmount
            // 
            this.lbBankTranAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbBankTranAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbBankTranAmount.Location = new System.Drawing.Point(8, 35);
            this.lbBankTranAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbBankTranAmount.Name = "lbBankTranAmount";
            this.lbBankTranAmount.Size = new System.Drawing.Size(204, 36);
            this.lbBankTranAmount.TabIndex = 358;
            this.lbBankTranAmount.Text = "00,00";
            this.lbBankTranAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbCheckAmount
            // 
            this.lbCheckAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbCheckAmount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lbCheckAmount.Location = new System.Drawing.Point(7, 89);
            this.lbCheckAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCheckAmount.Name = "lbCheckAmount";
            this.lbCheckAmount.Size = new System.Drawing.Size(205, 36);
            this.lbCheckAmount.TabIndex = 359;
            this.lbCheckAmount.Text = "00,00";
            this.lbCheckAmount.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lblCustomer
            // 
            this.lblCustomer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCustomer.BackColor = System.Drawing.Color.White;
            this.lblCustomer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblCustomer.Enabled = false;
            this.lblCustomer.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(81)))), ((int)(((byte)(88)))));
            this.lblCustomer.Location = new System.Drawing.Point(582, 183);
            this.lblCustomer.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.lblCustomer.Multiline = true;
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.ReadOnly = true;
            this.lblCustomer.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblCustomer.Size = new System.Drawing.Size(235, 42);
            this.lblCustomer.TabIndex = 412;
            this.lblCustomer.Text = "محمود";
            this.lblCustomer.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // lbNameOfTheEntity
            // 
            this.lbNameOfTheEntity.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNameOfTheEntity.AutoSize = true;
            this.lbNameOfTheEntity.Font = new System.Drawing.Font("Microsoft Uighur", 20.75F, System.Drawing.FontStyle.Bold);
            this.lbNameOfTheEntity.ForeColor = System.Drawing.Color.Black;
            this.lbNameOfTheEntity.Location = new System.Drawing.Point(816, 183);
            this.lbNameOfTheEntity.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNameOfTheEntity.Name = "lbNameOfTheEntity";
            this.lbNameOfTheEntity.Size = new System.Drawing.Size(133, 43);
            this.lbNameOfTheEntity.TabIndex = 411;
            this.lbNameOfTheEntity.Text = " :اسم العميل";
            // 
            // panelInvoice
            // 
            this.panelInvoice.Controls.Add(this.dgvItems);
            this.panelInvoice.Controls.Add(this.groupBox1);
            this.panelInvoice.Controls.Add(this.lblCustomer);
            this.panelInvoice.Controls.Add(this.nupNumberInvoiceSales);
            this.panelInvoice.Controls.Add(this.lbNameOfTheEntity);
            this.panelInvoice.Controls.Add(this.btnPrint);
            this.panelInvoice.Controls.Add(this.label1);
            this.panelInvoice.Controls.Add(this.lblInvoiceNumber);
            this.panelInvoice.Controls.Add(this.lbTextForLastEditDate);
            this.panelInvoice.Controls.Add(this.label3);
            this.panelInvoice.Controls.Add(this.lbDate);
            this.panelInvoice.Controls.Add(this.picLogo);
            this.panelInvoice.Controls.Add(this.lbDateoflastModification);
            this.panelInvoice.Controls.Add(this.lblCompanyName);
            this.panelInvoice.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelInvoice.Location = new System.Drawing.Point(0, 0);
            this.panelInvoice.Name = "panelInvoice";
            this.panelInvoice.Size = new System.Drawing.Size(966, 1055);
            this.panelInvoice.TabIndex = 413;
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
            this.dgvItems.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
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
            this.dgvItems.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvItems.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvItems.Location = new System.Drawing.Point(0, 532);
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
            this.dgvItems.Size = new System.Drawing.Size(966, 523);
            this.dgvItems.TabIndex = 413;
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
            this.ClientSize = new System.Drawing.Size(966, 1055);
            this.Controls.Add(this.panelInvoice);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmViewInvoice";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmViewInvoice_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nupNumberInvoiceSales)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelInvoice.ResumeLayout(false);
            this.panelInvoice.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbTax;
        private System.Windows.Forms.TextBox lblCompanyName;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbDiscount;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Windows.Forms.Label lbDiscountAmount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lbAmountTax;
        private System.Windows.Forms.Label lbPriceTransaction;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.NumericUpDown nupNumberInvoiceSales;
        private System.Windows.Forms.Label lbTextForLastEditDate;
        private System.Windows.Forms.TextBox lbDate;
        private System.Windows.Forms.TextBox lbDateoflastModification;
        private FontAwesome.Sharp.IconButton btnPrint;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.TextBox lblInvoiceNumber;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label lbNameOfTheEntity;
        private System.Windows.Forms.TextBox lblCustomer;
        private System.Windows.Forms.Panel panelInvoice;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lbCashAmount;
        private System.Windows.Forms.Label lbPostPaidAmount;
        private System.Windows.Forms.Label lbBankTranAmount;
        private System.Windows.Forms.Label lbCheckAmount;
    }
}