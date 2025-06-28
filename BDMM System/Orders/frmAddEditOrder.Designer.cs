namespace BDMM_System
{
    partial class frmAddEditOrder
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle11 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle12 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmAddEditOrder));
            this.cmListProducts = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolDeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolChangeMeasuringUnit = new System.Windows.Forms.ToolStripMenuItem();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.label16 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnAddProduct = new FontAwesome.Sharp.IconButton();
            this.btnPreviousForTab2 = new FontAwesome.Sharp.IconButton();
            this.btnNextForTab2 = new FontAwesome.Sharp.IconButton();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.lbActualReceiptDatePart2 = new System.Windows.Forms.Label();
            this.lbActualReceiptDatePart1 = new System.Windows.Forms.Label();
            this.dtActualReceiptDate = new System.Windows.Forms.DateTimePicker();
            this.label9 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtExpectedDeliveryDate = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.txtReceivingStatus = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.btnNextForTab1 = new FontAwesome.Sharp.IconButton();
            this.cmSuppliers = new System.Windows.Forms.ComboBox();
            this.btnSearchSupplier = new FontAwesome.Sharp.IconButton();
            this.txtName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmWareHouse = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tcProduct = new System.Windows.Forms.TabControl();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.gbStatusOfGoods = new System.Windows.Forms.GroupBox();
            this.rbConfirmDelivery = new System.Windows.Forms.RadioButton();
            this.rbWaitDelivery = new System.Windows.Forms.RadioButton();
            this.lbTransferValue = new System.Windows.Forms.Label();
            this.btnNextForTab4 = new FontAwesome.Sharp.IconButton();
            this.txtTransferValue = new System.Windows.Forms.TextBox();
            this.txtVehicleData = new System.Windows.Forms.TextBox();
            this.lbCar = new System.Windows.Forms.Label();
            this.cmDelivery = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.cmPaymentMethod = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.btnGetCar = new FontAwesome.Sharp.IconButton();
            this.btnPreviousForTab4 = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.tabPageCash = new System.Windows.Forms.TabPage();
            this.chCash = new System.Windows.Forms.CheckBox();
            this.chPsotpaid = new System.Windows.Forms.CheckBox();
            this.chBanks = new System.Windows.Forms.CheckBox();
            this.chCheaks = new System.Windows.Forms.CheckBox();
            this.gbChecks = new System.Windows.Forms.GroupBox();
            this.lbCheckCashingDate = new System.Windows.Forms.Label();
            this.dtCheckCashingDate = new System.Windows.Forms.DateTimePicker();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.rbCheckIsLater = new System.Windows.Forms.RadioButton();
            this.rbCheckIsDone = new System.Windows.Forms.RadioButton();
            this.label27 = new System.Windows.Forms.Label();
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount = new System.Windows.Forms.Label();
            this.lbAmountMyEstablishmentAccount2 = new System.Windows.Forms.Label();
            this.lbAmountBankCheckHardText = new System.Windows.Forms.Label();
            this.txtCheckNumber = new System.Windows.Forms.TextBox();
            this.txtFromBankCheck = new System.Windows.Forms.TextBox();
            this.label26 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.txtNoteCheak = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label25 = new System.Windows.Forms.Label();
            this.txtAmountCheck = new System.Windows.Forms.TextBox();
            this.label28 = new System.Windows.Forms.Label();
            this.btnGetMyPersonalAccountCheck = new FontAwesome.Sharp.IconButton();
            this.lbErrorMessageIfAmountMoreThanReq = new System.Windows.Forms.Label();
            this.lbRemainingAmount = new System.Windows.Forms.Label();
            this.gbBanks = new System.Windows.Forms.GroupBox();
            this.label21 = new System.Windows.Forms.Label();
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount = new System.Windows.Forms.Label();
            this.txtToBank = new System.Windows.Forms.TextBox();
            this.txtFromBankTransfer = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.txtNoteBank = new System.Windows.Forms.TextBox();
            this.label19 = new System.Windows.Forms.Label();
            this.txtAmountBank = new System.Windows.Forms.TextBox();
            this.lbAmountMyEstablishmentAccount = new System.Windows.Forms.Label();
            this.lbAmountBanHardText = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.btnGetSupplierAccountData = new FontAwesome.Sharp.IconButton();
            this.btnGetMyPersonalAccountTransfer = new FontAwesome.Sharp.IconButton();
            this.gbPostpaid = new System.Windows.Forms.GroupBox();
            this.lbNextPaymentDate = new System.Windows.Forms.Label();
            this.dtNextPaymentDate = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.txtNotepostpaid = new System.Windows.Forms.TextBox();
            this.label20 = new System.Windows.Forms.Label();
            this.txtAmountPostpaid = new System.Windows.Forms.TextBox();
            this.gbCash = new System.Windows.Forms.GroupBox();
            this.lbErrorMessageIfAmountCashMoreThanReq = new System.Windows.Forms.Label();
            this.lbAmountTreasury = new System.Windows.Forms.Label();
            this.cmTreasurys = new System.Windows.Forms.ComboBox();
            this.lbAmountCashHardText = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtAmountCash = new System.Windows.Forms.TextBox();
            this.btnSave2 = new FontAwesome.Sharp.IconButton();
            this.btnPreviousForTab5 = new FontAwesome.Sharp.IconButton();
            this.tabPageTest = new System.Windows.Forms.TabPage();
            this.dgvTreasurys = new System.Windows.Forms.DataGridView();
            this.btnRecoverGoods = new FontAwesome.Sharp.IconButton();
            this.btnPrint = new FontAwesome.Sharp.IconButton();
            this.printPreviewDialog1 = new System.Windows.Forms.PrintPreviewDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.cmListProducts.SuspendLayout();
            this.tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            this.tabPage1.SuspendLayout();
            this.tcProduct.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.gbStatusOfGoods.SuspendLayout();
            this.tabPageCash.SuspendLayout();
            this.gbChecks.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.gbBanks.SuspendLayout();
            this.gbPostpaid.SuspendLayout();
            this.gbCash.SuspendLayout();
            this.tabPageTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreasurys)).BeginInit();
            this.SuspendLayout();
            // 
            // cmListProducts
            // 
            this.cmListProducts.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmListProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolDeleteRow,
            this.toolStripSeparator1,
            this.ToolChangeMeasuringUnit});
            this.cmListProducts.Name = "cmEmployee";
            this.cmListProducts.Size = new System.Drawing.Size(202, 70);
            // 
            // ToolDeleteRow
            // 
            this.ToolDeleteRow.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteRow.Name = "ToolDeleteRow";
            this.ToolDeleteRow.Size = new System.Drawing.Size(201, 30);
            this.ToolDeleteRow.Text = "حذف ";
            this.ToolDeleteRow.Click += new System.EventHandler(this.ToolDeleteRow_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(198, 6);
            // 
            // ToolChangeMeasuringUnit
            // 
            this.ToolChangeMeasuringUnit.Image = global::BDMM_System.Properties.Resources.exchange;
            this.ToolChangeMeasuringUnit.Name = "ToolChangeMeasuringUnit";
            this.ToolChangeMeasuringUnit.Size = new System.Drawing.Size(201, 30);
            this.ToolChangeMeasuringUnit.Text = "تغيير وحدة القياس";
            this.ToolChangeMeasuringUnit.Click += new System.EventHandler(this.ToolChangeMeasuringUnit_Click);
            // 
            // tabPage2
            // 
            this.tabPage2.BackColor = System.Drawing.Color.White;
            this.tabPage2.Controls.Add(this.label16);
            this.tabPage2.Controls.Add(this.label12);
            this.tabPage2.Controls.Add(this.lbTotalPrice);
            this.tabPage2.Controls.Add(this.dgvProductList);
            this.tabPage2.Controls.Add(this.btnAddProduct);
            this.tabPage2.Controls.Add(this.btnPreviousForTab2);
            this.tabPage2.Controls.Add(this.btnNextForTab2);
            this.tabPage2.Location = new System.Drawing.Point(4, 41);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage2.Size = new System.Drawing.Size(1171, 741);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "الفاتورة";
            // 
            // label16
            // 
            this.label16.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Microsoft Uighur", 14.75F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.DimGray;
            this.label16.Location = new System.Drawing.Point(37, 57);
            this.label16.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(145, 31);
            this.label16.TabIndex = 275;
            this.label16.Text = "السنة - الشهر - اليوم ";
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.Location = new System.Drawing.Point(89, 599);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(79, 38);
            this.label12.TabIndex = 274;
            this.label12.Text = ": Total";
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTotalPrice.AutoSize = true;
            this.lbTotalPrice.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPrice.ForeColor = System.Drawing.Color.DimGray;
            this.lbTotalPrice.Location = new System.Drawing.Point(172, 597);
            this.lbTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(34, 45);
            this.lbTotalPrice.TabIndex = 273;
            this.lbTotalPrice.Text = "0";
            // 
            // dgvProductList
            // 
            this.dgvProductList.AllowUserToAddRows = false;
            this.dgvProductList.AllowUserToOrderColumns = true;
            this.dgvProductList.AllowUserToResizeColumns = false;
            this.dgvProductList.AllowUserToResizeRows = false;
            this.dgvProductList.BackgroundColor = System.Drawing.Color.White;
            this.dgvProductList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvProductList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvProductList.ColumnHeadersHeight = 33;
            this.dgvProductList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dgvProductList.ContextMenuStrip = this.cmListProducts;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProductList.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvProductList.EnableHeadersVisualStyles = false;
            this.dgvProductList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProductList.Location = new System.Drawing.Point(4, 96);
            this.dgvProductList.Margin = new System.Windows.Forms.Padding(4);
            this.dgvProductList.Name = "dgvProductList";
            this.dgvProductList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvProductList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle11.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle11.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle11.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle11.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle11.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle11.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle11.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvProductList.RowHeadersDefaultCellStyle = dataGridViewCellStyle11;
            this.dgvProductList.RowHeadersVisible = false;
            this.dgvProductList.RowHeadersWidth = 51;
            dataGridViewCellStyle12.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle12.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle12.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle12.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle12.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvProductList.RowsDefaultCellStyle = dataGridViewCellStyle12;
            this.dgvProductList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvProductList.Size = new System.Drawing.Size(1149, 500);
            this.dgvProductList.TabIndex = 262;
            this.dgvProductList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellValueChanged);
            this.dgvProductList.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvProductList_RowsRemoved);
            this.dgvProductList.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.dgvProductList_KeyPress);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "اسم المنتج";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 190;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "وحدة القياس";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 160;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "الكمية";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 120;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "سعر الوحدة";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 180;
            // 
            // Column5
            // 
            this.Column5.HeaderText = "السعر الاجمالي";
            this.Column5.MinimumWidth = 6;
            this.Column5.Name = "Column5";
            this.Column5.Width = 180;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "تاريخ الانتاج";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 145;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "تاريخ الانتهاء";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.Width = 145;
            // 
            // btnAddProduct
            // 
            this.btnAddProduct.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnAddProduct.BackColor = System.Drawing.Color.Green;
            this.btnAddProduct.FlatAppearance.BorderSize = 0;
            this.btnAddProduct.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddProduct.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.6F);
            this.btnAddProduct.ForeColor = System.Drawing.Color.White;
            this.btnAddProduct.IconChar = FontAwesome.Sharp.IconChar.Add;
            this.btnAddProduct.IconColor = System.Drawing.Color.White;
            this.btnAddProduct.IconFont = FontAwesome.Sharp.IconFont.Brands;
            this.btnAddProduct.IconSize = 25;
            this.btnAddProduct.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnAddProduct.Location = new System.Drawing.Point(1108, 53);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddProduct.Size = new System.Drawing.Size(45, 36);
            this.btnAddProduct.TabIndex = 263;
            this.btnAddProduct.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // btnPreviousForTab2
            // 
            this.btnPreviousForTab2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPreviousForTab2.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPreviousForTab2.FlatAppearance.BorderSize = 0;
            this.btnPreviousForTab2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousForTab2.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnPreviousForTab2.ForeColor = System.Drawing.Color.White;
            this.btnPreviousForTab2.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnPreviousForTab2.IconColor = System.Drawing.Color.White;
            this.btnPreviousForTab2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPreviousForTab2.IconSize = 25;
            this.btnPreviousForTab2.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPreviousForTab2.Location = new System.Drawing.Point(764, 686);
            this.btnPreviousForTab2.Margin = new System.Windows.Forms.Padding(4);
            this.btnPreviousForTab2.Name = "btnPreviousForTab2";
            this.btnPreviousForTab2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPreviousForTab2.Size = new System.Drawing.Size(103, 36);
            this.btnPreviousForTab2.TabIndex = 261;
            this.btnPreviousForTab2.Text = "السابق";
            this.btnPreviousForTab2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPreviousForTab2.UseVisualStyleBackColor = false;
            this.btnPreviousForTab2.Click += new System.EventHandler(this.btnPreviousForTab2_Click);
            // 
            // btnNextForTab2
            // 
            this.btnNextForTab2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNextForTab2.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNextForTab2.FlatAppearance.BorderSize = 0;
            this.btnNextForTab2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextForTab2.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnNextForTab2.ForeColor = System.Drawing.Color.White;
            this.btnNextForTab2.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnNextForTab2.IconColor = System.Drawing.Color.White;
            this.btnNextForTab2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNextForTab2.IconSize = 25;
            this.btnNextForTab2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNextForTab2.Location = new System.Drawing.Point(909, 686);
            this.btnNextForTab2.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextForTab2.Name = "btnNextForTab2";
            this.btnNextForTab2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNextForTab2.Size = new System.Drawing.Size(103, 36);
            this.btnNextForTab2.TabIndex = 260;
            this.btnNextForTab2.Text = "التالي";
            this.btnNextForTab2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextForTab2.UseVisualStyleBackColor = false;
            this.btnNextForTab2.Click += new System.EventHandler(this.btnNextForTab2_Click);
            // 
            // tabPage1
            // 
            this.tabPage1.BackColor = System.Drawing.Color.White;
            this.tabPage1.Controls.Add(this.lbActualReceiptDatePart2);
            this.tabPage1.Controls.Add(this.lbActualReceiptDatePart1);
            this.tabPage1.Controls.Add(this.dtActualReceiptDate);
            this.tabPage1.Controls.Add(this.label9);
            this.tabPage1.Controls.Add(this.label3);
            this.tabPage1.Controls.Add(this.dtExpectedDeliveryDate);
            this.tabPage1.Controls.Add(this.label1);
            this.tabPage1.Controls.Add(this.label5);
            this.tabPage1.Controls.Add(this.txtNote);
            this.tabPage1.Controls.Add(this.txtReceivingStatus);
            this.tabPage1.Controls.Add(this.label7);
            this.tabPage1.Controls.Add(this.btnNextForTab1);
            this.tabPage1.Controls.Add(this.cmSuppliers);
            this.tabPage1.Controls.Add(this.btnSearchSupplier);
            this.tabPage1.Controls.Add(this.txtName);
            this.tabPage1.Controls.Add(this.label6);
            this.tabPage1.Controls.Add(this.label2);
            this.tabPage1.Controls.Add(this.cmWareHouse);
            this.tabPage1.Controls.Add(this.label4);
            this.tabPage1.Location = new System.Drawing.Point(4, 41);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage1.Size = new System.Drawing.Size(1171, 741);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "   المعلومات الاساسية";
            // 
            // lbActualReceiptDatePart2
            // 
            this.lbActualReceiptDatePart2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbActualReceiptDatePart2.AutoSize = true;
            this.lbActualReceiptDatePart2.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbActualReceiptDatePart2.ForeColor = System.Drawing.Color.DimGray;
            this.lbActualReceiptDatePart2.Location = new System.Drawing.Point(1021, 544);
            this.lbActualReceiptDatePart2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbActualReceiptDatePart2.Name = "lbActualReceiptDatePart2";
            this.lbActualReceiptDatePart2.Size = new System.Drawing.Size(70, 39);
            this.lbActualReceiptDatePart2.TabIndex = 301;
            this.lbActualReceiptDatePart2.Text = "الفعلي";
            // 
            // lbActualReceiptDatePart1
            // 
            this.lbActualReceiptDatePart1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbActualReceiptDatePart1.AutoSize = true;
            this.lbActualReceiptDatePart1.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbActualReceiptDatePart1.ForeColor = System.Drawing.Color.DimGray;
            this.lbActualReceiptDatePart1.Location = new System.Drawing.Point(989, 508);
            this.lbActualReceiptDatePart1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbActualReceiptDatePart1.Name = "lbActualReceiptDatePart1";
            this.lbActualReceiptDatePart1.Size = new System.Drawing.Size(139, 39);
            this.lbActualReceiptDatePart1.TabIndex = 300;
            this.lbActualReceiptDatePart1.Text = "تاريخ الاستلام  ";
            // 
            // dtActualReceiptDate
            // 
            this.dtActualReceiptDate.Checked = false;
            this.dtActualReceiptDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtActualReceiptDate.Location = new System.Drawing.Point(737, 526);
            this.dtActualReceiptDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtActualReceiptDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtActualReceiptDate.Name = "dtActualReceiptDate";
            this.dtActualReceiptDate.Size = new System.Drawing.Size(241, 36);
            this.dtActualReceiptDate.TabIndex = 5;
            this.dtActualReceiptDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.Location = new System.Drawing.Point(509, 452);
            this.label9.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(84, 39);
            this.label9.TabIndex = 298;
            this.label9.Text = " المتوقع";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.Location = new System.Drawing.Point(485, 416);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(132, 39);
            this.label3.TabIndex = 297;
            this.label3.Text = "تاريخ الوصول ";
            // 
            // dtExpectedDeliveryDate
            // 
            this.dtExpectedDeliveryDate.Checked = false;
            this.dtExpectedDeliveryDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtExpectedDeliveryDate.Location = new System.Drawing.Point(241, 431);
            this.dtExpectedDeliveryDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtExpectedDeliveryDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtExpectedDeliveryDate.Name = "dtExpectedDeliveryDate";
            this.dtExpectedDeliveryDate.Size = new System.Drawing.Size(241, 36);
            this.dtExpectedDeliveryDate.TabIndex = 4;
            this.dtExpectedDeliveryDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(1000, 330);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(98, 39);
            this.label1.TabIndex = 293;
            this.label1.Text = "ملاحظات";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label5.Location = new System.Drawing.Point(645, 448);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(56, 29);
            this.label5.TabIndex = 292;
            this.label5.Text = "اختياري";
            // 
            // txtNote
            // 
            this.txtNote.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNote.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNote.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNote.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNote.Location = new System.Drawing.Point(635, 330);
            this.txtNote.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNote.MaxLength = 300;
            this.txtNote.Multiline = true;
            this.txtNote.Name = "txtNote";
            this.txtNote.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNote.Size = new System.Drawing.Size(355, 117);
            this.txtNote.TabIndex = 2;
            this.txtNote.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtReceivingStatus
            // 
            this.txtReceivingStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtReceivingStatus.BackColor = System.Drawing.Color.White;
            this.txtReceivingStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceivingStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.txtReceivingStatus.ForeColor = System.Drawing.Color.Red;
            this.txtReceivingStatus.Location = new System.Drawing.Point(308, 49);
            this.txtReceivingStatus.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtReceivingStatus.Multiline = true;
            this.txtReceivingStatus.Name = "txtReceivingStatus";
            this.txtReceivingStatus.ReadOnly = true;
            this.txtReceivingStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtReceivingStatus.Size = new System.Drawing.Size(509, 58);
            this.txtReceivingStatus.TabIndex = 290;
            this.txtReceivingStatus.Text = "عملية توريد جديدة";
            this.txtReceivingStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label7.Location = new System.Drawing.Point(641, 293);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(56, 29);
            this.label7.TabIndex = 272;
            this.label7.Text = "اختياري";
            // 
            // btnNextForTab1
            // 
            this.btnNextForTab1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNextForTab1.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNextForTab1.FlatAppearance.BorderSize = 0;
            this.btnNextForTab1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextForTab1.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnNextForTab1.ForeColor = System.Drawing.Color.White;
            this.btnNextForTab1.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnNextForTab1.IconColor = System.Drawing.Color.White;
            this.btnNextForTab1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNextForTab1.IconSize = 25;
            this.btnNextForTab1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNextForTab1.Location = new System.Drawing.Point(909, 686);
            this.btnNextForTab1.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextForTab1.Name = "btnNextForTab1";
            this.btnNextForTab1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNextForTab1.Size = new System.Drawing.Size(103, 36);
            this.btnNextForTab1.TabIndex = 6;
            this.btnNextForTab1.Text = "التالي";
            this.btnNextForTab1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextForTab1.UseVisualStyleBackColor = false;
            this.btnNextForTab1.Click += new System.EventHandler(this.btnNextForTab1_Click);
            // 
            // cmSuppliers
            // 
            this.cmSuppliers.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmSuppliers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmSuppliers.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmSuppliers.FormattingEnabled = true;
            this.cmSuppliers.Location = new System.Drawing.Point(112, 226);
            this.cmSuppliers.Margin = new System.Windows.Forms.Padding(4);
            this.cmSuppliers.Name = "cmSuppliers";
            this.cmSuppliers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmSuppliers.Size = new System.Drawing.Size(373, 38);
            this.cmSuppliers.TabIndex = 1;
            this.cmSuppliers.SelectedIndexChanged += new System.EventHandler(this.cmSuppliers_SelectedIndexChanged);
            // 
            // btnSearchSupplier
            // 
            this.btnSearchSupplier.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSearchSupplier.BackColor = System.Drawing.Color.White;
            this.btnSearchSupplier.FlatAppearance.BorderSize = 0;
            this.btnSearchSupplier.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSearchSupplier.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSearchSupplier.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnSearchSupplier.IconColor = System.Drawing.Color.Black;
            this.btnSearchSupplier.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSearchSupplier.IconSize = 20;
            this.btnSearchSupplier.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSearchSupplier.Location = new System.Drawing.Point(60, 233);
            this.btnSearchSupplier.Margin = new System.Windows.Forms.Padding(4);
            this.btnSearchSupplier.Name = "btnSearchSupplier";
            this.btnSearchSupplier.Size = new System.Drawing.Size(44, 25);
            this.btnSearchSupplier.TabIndex = 258;
            this.btnSearchSupplier.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSearchSupplier.UseVisualStyleBackColor = false;
            this.btnSearchSupplier.Click += new System.EventHandler(this.btnSearchSupplier_Click);
            // 
            // txtName
            // 
            this.txtName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtName.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtName.Location = new System.Drawing.Point(635, 224);
            this.txtName.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtName.MaxLength = 200;
            this.txtName.Multiline = true;
            this.txtName.Name = "txtName";
            this.txtName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtName.Size = new System.Drawing.Size(355, 65);
            this.txtName.TabIndex = 0;
            this.txtName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label6
            // 
            this.label6.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.Location = new System.Drawing.Point(995, 219);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(116, 39);
            this.label6.TabIndex = 185;
            this.label6.Text = "اسم العملية";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.Location = new System.Drawing.Point(513, 220);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 39);
            this.label2.TabIndex = 190;
            this.label2.Text = "المورد";
            // 
            // cmWareHouse
            // 
            this.cmWareHouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmWareHouse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmWareHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmWareHouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmWareHouse.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmWareHouse.FormattingEnabled = true;
            this.cmWareHouse.Location = new System.Drawing.Point(112, 326);
            this.cmWareHouse.Margin = new System.Windows.Forms.Padding(4);
            this.cmWareHouse.Name = "cmWareHouse";
            this.cmWareHouse.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmWareHouse.Size = new System.Drawing.Size(373, 38);
            this.cmWareHouse.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(519, 330);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(75, 39);
            this.label4.TabIndex = 213;
            this.label4.Text = "المخزن";
            // 
            // tcProduct
            // 
            this.tcProduct.Controls.Add(this.tabPage1);
            this.tcProduct.Controls.Add(this.tabPage2);
            this.tcProduct.Controls.Add(this.tabPage3);
            this.tcProduct.Controls.Add(this.tabPageCash);
            this.tcProduct.Controls.Add(this.tabPageTest);
            this.tcProduct.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tcProduct.Location = new System.Drawing.Point(16, 9);
            this.tcProduct.Margin = new System.Windows.Forms.Padding(4);
            this.tcProduct.Name = "tcProduct";
            this.tcProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tcProduct.SelectedIndex = 0;
            this.tcProduct.Size = new System.Drawing.Size(1179, 786);
            this.tcProduct.TabIndex = 260;
            // 
            // tabPage3
            // 
            this.tabPage3.BackColor = System.Drawing.Color.White;
            this.tabPage3.Controls.Add(this.gbStatusOfGoods);
            this.tabPage3.Controls.Add(this.lbTransferValue);
            this.tabPage3.Controls.Add(this.btnNextForTab4);
            this.tabPage3.Controls.Add(this.txtTransferValue);
            this.tabPage3.Controls.Add(this.txtVehicleData);
            this.tabPage3.Controls.Add(this.lbCar);
            this.tabPage3.Controls.Add(this.cmDelivery);
            this.tabPage3.Controls.Add(this.label8);
            this.tabPage3.Controls.Add(this.textBox1);
            this.tabPage3.Controls.Add(this.cmPaymentMethod);
            this.tabPage3.Controls.Add(this.label10);
            this.tabPage3.Controls.Add(this.btnGetCar);
            this.tabPage3.Controls.Add(this.btnPreviousForTab4);
            this.tabPage3.Controls.Add(this.btnSave);
            this.tabPage3.Location = new System.Drawing.Point(4, 41);
            this.tabPage3.Margin = new System.Windows.Forms.Padding(4);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(4);
            this.tabPage3.Size = new System.Drawing.Size(1171, 741);
            this.tabPage3.TabIndex = 4;
            this.tabPage3.Text = "طرق الدفع والنقل";
            // 
            // gbStatusOfGoods
            // 
            this.gbStatusOfGoods.Controls.Add(this.rbConfirmDelivery);
            this.gbStatusOfGoods.Controls.Add(this.rbWaitDelivery);
            this.gbStatusOfGoods.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.gbStatusOfGoods.ForeColor = System.Drawing.Color.DimGray;
            this.gbStatusOfGoods.Location = new System.Drawing.Point(665, 66);
            this.gbStatusOfGoods.Margin = new System.Windows.Forms.Padding(4);
            this.gbStatusOfGoods.Name = "gbStatusOfGoods";
            this.gbStatusOfGoods.Padding = new System.Windows.Forms.Padding(4);
            this.gbStatusOfGoods.Size = new System.Drawing.Size(480, 112);
            this.gbStatusOfGoods.TabIndex = 297;
            this.gbStatusOfGoods.TabStop = false;
            this.gbStatusOfGoods.Text = "حالة البضاعة";
            // 
            // rbConfirmDelivery
            // 
            this.rbConfirmDelivery.AutoSize = true;
            this.rbConfirmDelivery.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.rbConfirmDelivery.ForeColor = System.Drawing.Color.Green;
            this.rbConfirmDelivery.Location = new System.Drawing.Point(25, 43);
            this.rbConfirmDelivery.Margin = new System.Windows.Forms.Padding(4);
            this.rbConfirmDelivery.Name = "rbConfirmDelivery";
            this.rbConfirmDelivery.Size = new System.Drawing.Size(126, 43);
            this.rbConfirmDelivery.TabIndex = 287;
            this.rbConfirmDelivery.Text = "تم التسليم";
            this.rbConfirmDelivery.UseVisualStyleBackColor = true;
            this.rbConfirmDelivery.CheckedChanged += new System.EventHandler(this.rbConfirmDelivery_CheckedChanged);
            // 
            // rbWaitDelivery
            // 
            this.rbWaitDelivery.AutoSize = true;
            this.rbWaitDelivery.Checked = true;
            this.rbWaitDelivery.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.rbWaitDelivery.ForeColor = System.Drawing.Color.Red;
            this.rbWaitDelivery.Location = new System.Drawing.Point(193, 43);
            this.rbWaitDelivery.Margin = new System.Windows.Forms.Padding(4);
            this.rbWaitDelivery.Name = "rbWaitDelivery";
            this.rbWaitDelivery.Size = new System.Drawing.Size(146, 43);
            this.rbWaitDelivery.TabIndex = 286;
            this.rbWaitDelivery.TabStop = true;
            this.rbWaitDelivery.Text = "لم تستلم بعد";
            this.rbWaitDelivery.UseVisualStyleBackColor = true;
            // 
            // lbTransferValue
            // 
            this.lbTransferValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTransferValue.AutoSize = true;
            this.lbTransferValue.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbTransferValue.ForeColor = System.Drawing.Color.DimGray;
            this.lbTransferValue.Location = new System.Drawing.Point(507, 374);
            this.lbTransferValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTransferValue.Name = "lbTransferValue";
            this.lbTransferValue.Size = new System.Drawing.Size(105, 39);
            this.lbTransferValue.TabIndex = 296;
            this.lbTransferValue.Text = "قيمة النقل";
            // 
            // btnNextForTab4
            // 
            this.btnNextForTab4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnNextForTab4.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNextForTab4.FlatAppearance.BorderSize = 0;
            this.btnNextForTab4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNextForTab4.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnNextForTab4.ForeColor = System.Drawing.Color.White;
            this.btnNextForTab4.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnNextForTab4.IconColor = System.Drawing.Color.White;
            this.btnNextForTab4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNextForTab4.IconSize = 25;
            this.btnNextForTab4.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNextForTab4.Location = new System.Drawing.Point(909, 686);
            this.btnNextForTab4.Margin = new System.Windows.Forms.Padding(4);
            this.btnNextForTab4.Name = "btnNextForTab4";
            this.btnNextForTab4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnNextForTab4.Size = new System.Drawing.Size(103, 36);
            this.btnNextForTab4.TabIndex = 298;
            this.btnNextForTab4.Text = "التالي";
            this.btnNextForTab4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnNextForTab4.UseVisualStyleBackColor = false;
            this.btnNextForTab4.Visible = false;
            this.btnNextForTab4.Click += new System.EventHandler(this.btnNextForTab4_Click);
            // 
            // txtTransferValue
            // 
            this.txtTransferValue.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtTransferValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtTransferValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTransferValue.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtTransferValue.Location = new System.Drawing.Point(184, 378);
            this.txtTransferValue.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtTransferValue.MaxLength = 13;
            this.txtTransferValue.Multiline = true;
            this.txtTransferValue.Name = "txtTransferValue";
            this.txtTransferValue.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTransferValue.Size = new System.Drawing.Size(317, 34);
            this.txtTransferValue.TabIndex = 295;
            this.txtTransferValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTransferValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtTransferValue_KeyPress);
            // 
            // txtVehicleData
            // 
            this.txtVehicleData.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtVehicleData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtVehicleData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtVehicleData.Enabled = false;
            this.txtVehicleData.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtVehicleData.Location = new System.Drawing.Point(184, 223);
            this.txtVehicleData.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtVehicleData.Multiline = true;
            this.txtVehicleData.Name = "txtVehicleData";
            this.txtVehicleData.ReadOnly = true;
            this.txtVehicleData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtVehicleData.Size = new System.Drawing.Size(317, 86);
            this.txtVehicleData.TabIndex = 293;
            this.txtVehicleData.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbCar
            // 
            this.lbCar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCar.AutoSize = true;
            this.lbCar.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.lbCar.ForeColor = System.Drawing.Color.DimGray;
            this.lbCar.Location = new System.Drawing.Point(507, 217);
            this.lbCar.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCar.Name = "lbCar";
            this.lbCar.Size = new System.Drawing.Size(75, 39);
            this.lbCar.TabIndex = 292;
            this.lbCar.Text = "السيارة";
            // 
            // cmDelivery
            // 
            this.cmDelivery.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmDelivery.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmDelivery.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmDelivery.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmDelivery.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmDelivery.FormattingEnabled = true;
            this.cmDelivery.Items.AddRange(new object[] {
            "غير معلوم حاليا",
            "وصالي",
            "على أرضه"});
            this.cmDelivery.Location = new System.Drawing.Point(679, 222);
            this.cmDelivery.Margin = new System.Windows.Forms.Padding(4);
            this.cmDelivery.Name = "cmDelivery";
            this.cmDelivery.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmDelivery.Size = new System.Drawing.Size(329, 38);
            this.cmDelivery.TabIndex = 291;
            this.cmDelivery.SelectedIndexChanged += new System.EventHandler(this.cmDelivery_SelectedIndexChanged);
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.Location = new System.Drawing.Point(1024, 223);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(62, 39);
            this.label8.TabIndex = 290;
            this.label8.Text = "النقل";
            // 
            // textBox1
            // 
            this.textBox1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.textBox1.BackColor = System.Drawing.Color.White;
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.textBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.textBox1.Location = new System.Drawing.Point(1184, 412);
            this.textBox1.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.ReadOnly = true;
            this.textBox1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.textBox1.Size = new System.Drawing.Size(45, 42);
            this.textBox1.TabIndex = 289;
            // 
            // cmPaymentMethod
            // 
            this.cmPaymentMethod.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmPaymentMethod.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmPaymentMethod.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmPaymentMethod.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmPaymentMethod.FormattingEnabled = true;
            this.cmPaymentMethod.Items.AddRange(new object[] {
            "سيتم تحديدها لاحقا",
            "تحديد طريقة السداد الان"});
            this.cmPaymentMethod.Location = new System.Drawing.Point(679, 374);
            this.cmPaymentMethod.Margin = new System.Windows.Forms.Padding(4);
            this.cmPaymentMethod.Name = "cmPaymentMethod";
            this.cmPaymentMethod.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmPaymentMethod.Size = new System.Drawing.Size(337, 38);
            this.cmPaymentMethod.TabIndex = 275;
            this.cmPaymentMethod.SelectedIndexChanged += new System.EventHandler(this.cmPaymentMethod_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Uighur", 19.75F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.Location = new System.Drawing.Point(1016, 372);
            this.label10.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(115, 39);
            this.label10.TabIndex = 274;
            this.label10.Text = "طريقة الدفع";
            // 
            // btnGetCar
            // 
            this.btnGetCar.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetCar.BackColor = System.Drawing.Color.White;
            this.btnGetCar.FlatAppearance.BorderSize = 0;
            this.btnGetCar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetCar.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetCar.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetCar.IconColor = System.Drawing.Color.Black;
            this.btnGetCar.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetCar.IconSize = 20;
            this.btnGetCar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetCar.Location = new System.Drawing.Point(131, 222);
            this.btnGetCar.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetCar.Name = "btnGetCar";
            this.btnGetCar.Size = new System.Drawing.Size(44, 25);
            this.btnGetCar.TabIndex = 294;
            this.btnGetCar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetCar.UseVisualStyleBackColor = false;
            this.btnGetCar.Click += new System.EventHandler(this.iconButton1_Click);
            // 
            // btnPreviousForTab4
            // 
            this.btnPreviousForTab4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPreviousForTab4.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPreviousForTab4.FlatAppearance.BorderSize = 0;
            this.btnPreviousForTab4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousForTab4.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnPreviousForTab4.ForeColor = System.Drawing.Color.White;
            this.btnPreviousForTab4.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnPreviousForTab4.IconColor = System.Drawing.Color.White;
            this.btnPreviousForTab4.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPreviousForTab4.IconSize = 25;
            this.btnPreviousForTab4.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPreviousForTab4.Location = new System.Drawing.Point(764, 686);
            this.btnPreviousForTab4.Margin = new System.Windows.Forms.Padding(4);
            this.btnPreviousForTab4.Name = "btnPreviousForTab4";
            this.btnPreviousForTab4.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPreviousForTab4.Size = new System.Drawing.Size(103, 36);
            this.btnPreviousForTab4.TabIndex = 277;
            this.btnPreviousForTab4.Text = "السابق";
            this.btnPreviousForTab4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPreviousForTab4.UseVisualStyleBackColor = false;
            this.btnPreviousForTab4.Click += new System.EventHandler(this.btnPreviousForTab4_Click);
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(901, 677);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(117, 48);
            this.btnSave.TabIndex = 276;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // tabPageCash
            // 
            this.tabPageCash.BackColor = System.Drawing.Color.White;
            this.tabPageCash.Controls.Add(this.chCash);
            this.tabPageCash.Controls.Add(this.chPsotpaid);
            this.tabPageCash.Controls.Add(this.chBanks);
            this.tabPageCash.Controls.Add(this.chCheaks);
            this.tabPageCash.Controls.Add(this.gbChecks);
            this.tabPageCash.Controls.Add(this.lbErrorMessageIfAmountMoreThanReq);
            this.tabPageCash.Controls.Add(this.lbRemainingAmount);
            this.tabPageCash.Controls.Add(this.gbBanks);
            this.tabPageCash.Controls.Add(this.gbPostpaid);
            this.tabPageCash.Controls.Add(this.gbCash);
            this.tabPageCash.Controls.Add(this.btnSave2);
            this.tabPageCash.Controls.Add(this.btnPreviousForTab5);
            this.tabPageCash.ForeColor = System.Drawing.Color.Transparent;
            this.tabPageCash.Location = new System.Drawing.Point(4, 41);
            this.tabPageCash.Margin = new System.Windows.Forms.Padding(4);
            this.tabPageCash.Name = "tabPageCash";
            this.tabPageCash.Padding = new System.Windows.Forms.Padding(4);
            this.tabPageCash.Size = new System.Drawing.Size(1171, 741);
            this.tabPageCash.TabIndex = 5;
            this.tabPageCash.Text = "الدفع ";
            // 
            // chCash
            // 
            this.chCash.AutoSize = true;
            this.chCash.Location = new System.Drawing.Point(21, 50);
            this.chCash.Margin = new System.Windows.Forms.Padding(4);
            this.chCash.Name = "chCash";
            this.chCash.Size = new System.Drawing.Size(18, 17);
            this.chCash.TabIndex = 306;
            this.chCash.UseVisualStyleBackColor = true;
            this.chCash.CheckedChanged += new System.EventHandler(this.chCash_CheckedChanged);
            // 
            // chPsotpaid
            // 
            this.chPsotpaid.AutoSize = true;
            this.chPsotpaid.Location = new System.Drawing.Point(21, 159);
            this.chPsotpaid.Margin = new System.Windows.Forms.Padding(4);
            this.chPsotpaid.Name = "chPsotpaid";
            this.chPsotpaid.Size = new System.Drawing.Size(18, 17);
            this.chPsotpaid.TabIndex = 307;
            this.chPsotpaid.UseVisualStyleBackColor = true;
            this.chPsotpaid.CheckedChanged += new System.EventHandler(this.chPsotpaid_CheckedChanged);
            // 
            // chBanks
            // 
            this.chBanks.AutoSize = true;
            this.chBanks.Location = new System.Drawing.Point(21, 302);
            this.chBanks.Margin = new System.Windows.Forms.Padding(4);
            this.chBanks.Name = "chBanks";
            this.chBanks.Size = new System.Drawing.Size(18, 17);
            this.chBanks.TabIndex = 311;
            this.chBanks.UseVisualStyleBackColor = true;
            this.chBanks.CheckedChanged += new System.EventHandler(this.chBanks_CheckedChanged);
            // 
            // chCheaks
            // 
            this.chCheaks.AutoSize = true;
            this.chCheaks.Location = new System.Drawing.Point(23, 475);
            this.chCheaks.Margin = new System.Windows.Forms.Padding(4);
            this.chCheaks.Name = "chCheaks";
            this.chCheaks.Size = new System.Drawing.Size(18, 17);
            this.chCheaks.TabIndex = 311;
            this.chCheaks.UseVisualStyleBackColor = true;
            this.chCheaks.CheckedChanged += new System.EventHandler(this.chCheaks_CheckedChanged);
            // 
            // gbChecks
            // 
            this.gbChecks.Controls.Add(this.lbCheckCashingDate);
            this.gbChecks.Controls.Add(this.dtCheckCashingDate);
            this.gbChecks.Controls.Add(this.groupBox2);
            this.gbChecks.Controls.Add(this.label27);
            this.gbChecks.Controls.Add(this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount);
            this.gbChecks.Controls.Add(this.lbAmountMyEstablishmentAccount2);
            this.gbChecks.Controls.Add(this.lbAmountBankCheckHardText);
            this.gbChecks.Controls.Add(this.txtCheckNumber);
            this.gbChecks.Controls.Add(this.txtFromBankCheck);
            this.gbChecks.Controls.Add(this.label26);
            this.gbChecks.Controls.Add(this.label14);
            this.gbChecks.Controls.Add(this.txtNoteCheak);
            this.gbChecks.Controls.Add(this.label11);
            this.gbChecks.Controls.Add(this.label25);
            this.gbChecks.Controls.Add(this.txtAmountCheck);
            this.gbChecks.Controls.Add(this.label28);
            this.gbChecks.Controls.Add(this.btnGetMyPersonalAccountCheck);
            this.gbChecks.Enabled = false;
            this.gbChecks.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbChecks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbChecks.Location = new System.Drawing.Point(49, 458);
            this.gbChecks.Margin = new System.Windows.Forms.Padding(4);
            this.gbChecks.Name = "gbChecks";
            this.gbChecks.Padding = new System.Windows.Forms.Padding(4);
            this.gbChecks.Size = new System.Drawing.Size(1107, 220);
            this.gbChecks.TabIndex = 305;
            this.gbChecks.TabStop = false;
            this.gbChecks.Text = "الشيكات";
            // 
            // lbCheckCashingDate
            // 
            this.lbCheckCashingDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCheckCashingDate.AutoSize = true;
            this.lbCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.lbCheckCashingDate.ForeColor = System.Drawing.Color.DimGray;
            this.lbCheckCashingDate.Location = new System.Drawing.Point(955, 173);
            this.lbCheckCashingDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbCheckCashingDate.Name = "lbCheckCashingDate";
            this.lbCheckCashingDate.Size = new System.Drawing.Size(139, 34);
            this.lbCheckCashingDate.TabIndex = 324;
            this.lbCheckCashingDate.Text = "موعد صرف الشيك";
            this.lbCheckCashingDate.Visible = false;
            // 
            // dtCheckCashingDate
            // 
            this.dtCheckCashingDate.Checked = false;
            this.dtCheckCashingDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.dtCheckCashingDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtCheckCashingDate.Location = new System.Drawing.Point(655, 162);
            this.dtCheckCashingDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtCheckCashingDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtCheckCashingDate.Name = "dtCheckCashingDate";
            this.dtCheckCashingDate.Size = new System.Drawing.Size(252, 36);
            this.dtCheckCashingDate.TabIndex = 323;
            this.dtCheckCashingDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            this.dtCheckCashingDate.Visible = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.rbCheckIsLater);
            this.groupBox2.Controls.Add(this.rbCheckIsDone);
            this.groupBox2.Location = new System.Drawing.Point(31, 148);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(393, 67);
            this.groupBox2.TabIndex = 317;
            this.groupBox2.TabStop = false;
            // 
            // rbCheckIsLater
            // 
            this.rbCheckIsLater.AutoSize = true;
            this.rbCheckIsLater.Checked = true;
            this.rbCheckIsLater.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsLater.Location = new System.Drawing.Point(5, 18);
            this.rbCheckIsLater.Margin = new System.Windows.Forms.Padding(4);
            this.rbCheckIsLater.Name = "rbCheckIsLater";
            this.rbCheckIsLater.Size = new System.Drawing.Size(137, 41);
            this.rbCheckIsLater.TabIndex = 1;
            this.rbCheckIsLater.TabStop = true;
            this.rbCheckIsLater.Text = "لم يصرف بعد";
            this.rbCheckIsLater.UseVisualStyleBackColor = true;
            this.rbCheckIsLater.CheckedChanged += new System.EventHandler(this.rbCheckIsLater_CheckedChanged);
            // 
            // rbCheckIsDone
            // 
            this.rbCheckIsDone.AutoSize = true;
            this.rbCheckIsDone.ForeColor = System.Drawing.Color.Gray;
            this.rbCheckIsDone.Location = new System.Drawing.Point(221, 20);
            this.rbCheckIsDone.Margin = new System.Windows.Forms.Padding(4);
            this.rbCheckIsDone.Name = "rbCheckIsDone";
            this.rbCheckIsDone.Size = new System.Drawing.Size(101, 41);
            this.rbCheckIsDone.TabIndex = 0;
            this.rbCheckIsDone.Text = "تم صرفه";
            this.rbCheckIsDone.UseVisualStyleBackColor = true;
            this.rbCheckIsDone.CheckedChanged += new System.EventHandler(this.rbCheckIsDone_CheckedChanged);
            // 
            // label27
            // 
            this.label27.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label27.AutoSize = true;
            this.label27.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label27.ForeColor = System.Drawing.Color.DimGray;
            this.label27.Location = new System.Drawing.Point(421, 169);
            this.label27.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label27.Name = "label27";
            this.label27.Size = new System.Drawing.Size(105, 37);
            this.label27.TabIndex = 322;
            this.label27.Text = "حالة الشيك";
            // 
            // lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount
            // 
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.AutoSize = true;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Location = new System.Drawing.Point(185, 77);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Name = "lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount";
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Size = new System.Drawing.Size(214, 29);
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.TabIndex = 321;
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Text = "لا يوجد هذا المبلغ في حسابك البنكي ";
            this.lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount.Visible = false;
            // 
            // lbAmountMyEstablishmentAccount2
            // 
            this.lbAmountMyEstablishmentAccount2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountMyEstablishmentAccount2.AutoSize = true;
            this.lbAmountMyEstablishmentAccount2.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountMyEstablishmentAccount2.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountMyEstablishmentAccount2.Location = new System.Drawing.Point(693, 74);
            this.lbAmountMyEstablishmentAccount2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountMyEstablishmentAccount2.Name = "lbAmountMyEstablishmentAccount2";
            this.lbAmountMyEstablishmentAccount2.Size = new System.Drawing.Size(24, 38);
            this.lbAmountMyEstablishmentAccount2.TabIndex = 319;
            this.lbAmountMyEstablishmentAccount2.Text = "-";
            this.lbAmountMyEstablishmentAccount2.Visible = false;
            // 
            // lbAmountBankCheckHardText
            // 
            this.lbAmountBankCheckHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountBankCheckHardText.AutoSize = true;
            this.lbAmountBankCheckHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountBankCheckHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountBankCheckHardText.Location = new System.Drawing.Point(591, 74);
            this.lbAmountBankCheckHardText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountBankCheckHardText.Name = "lbAmountBankCheckHardText";
            this.lbAmountBankCheckHardText.Size = new System.Drawing.Size(98, 35);
            this.lbAmountBankCheckHardText.TabIndex = 317;
            this.lbAmountBankCheckHardText.Text = ": Amount";
            this.lbAmountBankCheckHardText.Visible = false;
            // 
            // txtCheckNumber
            // 
            this.txtCheckNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCheckNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCheckNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCheckNumber.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtCheckNumber.Location = new System.Drawing.Point(37, 39);
            this.txtCheckNumber.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtCheckNumber.Multiline = true;
            this.txtCheckNumber.Name = "txtCheckNumber";
            this.txtCheckNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCheckNumber.Size = new System.Drawing.Size(385, 34);
            this.txtCheckNumber.TabIndex = 315;
            this.txtCheckNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCheckNumber.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCheckNumber_KeyPress);
            // 
            // txtFromBankCheck
            // 
            this.txtFromBankCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBankCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBankCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBankCheck.Enabled = false;
            this.txtFromBankCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBankCheck.Location = new System.Drawing.Point(592, 39);
            this.txtFromBankCheck.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFromBankCheck.Multiline = true;
            this.txtFromBankCheck.Name = "txtFromBankCheck";
            this.txtFromBankCheck.ReadOnly = true;
            this.txtFromBankCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBankCheck.Size = new System.Drawing.Size(383, 34);
            this.txtFromBankCheck.TabIndex = 314;
            this.txtFromBankCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label26
            // 
            this.label26.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label26.AutoSize = true;
            this.label26.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label26.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label26.Location = new System.Drawing.Point(587, 149);
            this.label26.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label26.Name = "label26";
            this.label26.Size = new System.Drawing.Size(56, 29);
            this.label26.TabIndex = 312;
            this.label26.Text = "اختياري";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.Location = new System.Drawing.Point(983, 106);
            this.label14.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(89, 37);
            this.label14.TabIndex = 313;
            this.label14.Text = "ملاحظات";
            // 
            // txtNoteCheak
            // 
            this.txtNoteCheak.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteCheak.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteCheak.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteCheak.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteCheak.Location = new System.Drawing.Point(593, 113);
            this.txtNoteCheak.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNoteCheak.MaxLength = 150;
            this.txtNoteCheak.Multiline = true;
            this.txtNoteCheak.Name = "txtNoteCheak";
            this.txtNoteCheak.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteCheak.Size = new System.Drawing.Size(381, 34);
            this.txtNoteCheak.TabIndex = 312;
            this.txtNoteCheak.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.Location = new System.Drawing.Point(983, 39);
            this.label11.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(95, 37);
            this.label11.TabIndex = 311;
            this.label11.Text = "من حساب";
            // 
            // label25
            // 
            this.label25.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label25.AutoSize = true;
            this.label25.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label25.ForeColor = System.Drawing.Color.DimGray;
            this.label25.Location = new System.Drawing.Point(429, 106);
            this.label25.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label25.Name = "label25";
            this.label25.Size = new System.Drawing.Size(62, 37);
            this.label25.TabIndex = 305;
            this.label25.Text = "المبلغ";
            // 
            // txtAmountCheck
            // 
            this.txtAmountCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCheck.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCheck.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCheck.Enabled = false;
            this.txtAmountCheck.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountCheck.Location = new System.Drawing.Point(36, 111);
            this.txtAmountCheck.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountCheck.MaxLength = 13;
            this.txtAmountCheck.Multiline = true;
            this.txtAmountCheck.Name = "txtAmountCheck";
            this.txtAmountCheck.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCheck.Size = new System.Drawing.Size(387, 34);
            this.txtAmountCheck.TabIndex = 304;
            this.txtAmountCheck.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCheck.TextChanged += new System.EventHandler(this.txtAmountCheck_TextChanged);
            this.txtAmountCheck.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCheck_KeyPress);
            // 
            // label28
            // 
            this.label28.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label28.AutoSize = true;
            this.label28.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label28.ForeColor = System.Drawing.Color.DimGray;
            this.label28.Location = new System.Drawing.Point(432, 41);
            this.label28.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label28.Name = "label28";
            this.label28.Size = new System.Drawing.Size(96, 37);
            this.label28.TabIndex = 299;
            this.label28.Text = "رقم الشيك";
            // 
            // btnGetMyPersonalAccountCheck
            // 
            this.btnGetMyPersonalAccountCheck.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetMyPersonalAccountCheck.BackColor = System.Drawing.Color.White;
            this.btnGetMyPersonalAccountCheck.FlatAppearance.BorderSize = 0;
            this.btnGetMyPersonalAccountCheck.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetMyPersonalAccountCheck.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetMyPersonalAccountCheck.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetMyPersonalAccountCheck.IconColor = System.Drawing.Color.DimGray;
            this.btnGetMyPersonalAccountCheck.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetMyPersonalAccountCheck.IconSize = 20;
            this.btnGetMyPersonalAccountCheck.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetMyPersonalAccountCheck.Location = new System.Drawing.Point(553, 42);
            this.btnGetMyPersonalAccountCheck.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetMyPersonalAccountCheck.Name = "btnGetMyPersonalAccountCheck";
            this.btnGetMyPersonalAccountCheck.Size = new System.Drawing.Size(37, 28);
            this.btnGetMyPersonalAccountCheck.TabIndex = 316;
            this.btnGetMyPersonalAccountCheck.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountCheck.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountCheck.Click += new System.EventHandler(this.btnGetMyPersonalAccountCheck_Click);
            // 
            // lbErrorMessageIfAmountMoreThanReq
            // 
            this.lbErrorMessageIfAmountMoreThanReq.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountMoreThanReq.AutoSize = true;
            this.lbErrorMessageIfAmountMoreThanReq.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountMoreThanReq.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountMoreThanReq.Location = new System.Drawing.Point(695, 15);
            this.lbErrorMessageIfAmountMoreThanReq.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageIfAmountMoreThanReq.Name = "lbErrorMessageIfAmountMoreThanReq";
            this.lbErrorMessageIfAmountMoreThanReq.Size = new System.Drawing.Size(233, 34);
            this.lbErrorMessageIfAmountMoreThanReq.TabIndex = 304;
            this.lbErrorMessageIfAmountMoreThanReq.Text = "المبلغ اكثر من المبلغ المطلوب !";
            this.lbErrorMessageIfAmountMoreThanReq.Visible = false;
            // 
            // lbRemainingAmount
            // 
            this.lbRemainingAmount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbRemainingAmount.AutoSize = true;
            this.lbRemainingAmount.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbRemainingAmount.ForeColor = System.Drawing.Color.Red;
            this.lbRemainingAmount.Location = new System.Drawing.Point(81, 7);
            this.lbRemainingAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbRemainingAmount.Name = "lbRemainingAmount";
            this.lbRemainingAmount.Size = new System.Drawing.Size(28, 45);
            this.lbRemainingAmount.TabIndex = 303;
            this.lbRemainingAmount.Text = "-";
            // 
            // gbBanks
            // 
            this.gbBanks.Controls.Add(this.label21);
            this.gbBanks.Controls.Add(this.lbErrorMessageIfAmountBankMoreThanExsitInAccount);
            this.gbBanks.Controls.Add(this.txtToBank);
            this.gbBanks.Controls.Add(this.txtFromBankTransfer);
            this.gbBanks.Controls.Add(this.label18);
            this.gbBanks.Controls.Add(this.txtNoteBank);
            this.gbBanks.Controls.Add(this.label19);
            this.gbBanks.Controls.Add(this.txtAmountBank);
            this.gbBanks.Controls.Add(this.lbAmountMyEstablishmentAccount);
            this.gbBanks.Controls.Add(this.lbAmountBanHardText);
            this.gbBanks.Controls.Add(this.label23);
            this.gbBanks.Controls.Add(this.label24);
            this.gbBanks.Controls.Add(this.btnGetSupplierAccountData);
            this.gbBanks.Controls.Add(this.btnGetMyPersonalAccountTransfer);
            this.gbBanks.Enabled = false;
            this.gbBanks.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbBanks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbBanks.Location = new System.Drawing.Point(48, 279);
            this.gbBanks.Margin = new System.Windows.Forms.Padding(4);
            this.gbBanks.Name = "gbBanks";
            this.gbBanks.Padding = new System.Windows.Forms.Padding(4);
            this.gbBanks.Size = new System.Drawing.Size(1107, 180);
            this.gbBanks.TabIndex = 302;
            this.gbBanks.TabStop = false;
            this.gbBanks.Text = "تحويل مصرفي";
            // 
            // label21
            // 
            this.label21.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("Microsoft Uighur", 12.75F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.LightSlateGray;
            this.label21.Location = new System.Drawing.Point(591, 145);
            this.label21.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(56, 29);
            this.label21.TabIndex = 316;
            this.label21.Text = "اختياري";
            // 
            // lbErrorMessageIfAmountBankMoreThanExsitInAccount
            // 
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.AutoSize = true;
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Font = new System.Drawing.Font("Microsoft Uighur", 13F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Location = new System.Drawing.Point(220, 15);
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Name = "lbErrorMessageIfAmountBankMoreThanExsitInAccount";
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Size = new System.Drawing.Size(186, 29);
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.TabIndex = 315;
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Text = "المبلغ اكثر من المبلغ المطلوب !";
            this.lbErrorMessageIfAmountBankMoreThanExsitInAccount.Visible = false;
            // 
            // txtToBank
            // 
            this.txtToBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToBank.Enabled = false;
            this.txtToBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToBank.Location = new System.Drawing.Point(37, 46);
            this.txtToBank.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtToBank.Multiline = true;
            this.txtToBank.Name = "txtToBank";
            this.txtToBank.ReadOnly = true;
            this.txtToBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToBank.Size = new System.Drawing.Size(387, 34);
            this.txtToBank.TabIndex = 312;
            this.txtToBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txtFromBankTransfer
            // 
            this.txtFromBankTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBankTransfer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBankTransfer.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBankTransfer.Enabled = false;
            this.txtFromBankTransfer.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBankTransfer.Location = new System.Drawing.Point(595, 44);
            this.txtFromBankTransfer.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFromBankTransfer.Multiline = true;
            this.txtFromBankTransfer.Name = "txtFromBankTransfer";
            this.txtFromBankTransfer.ReadOnly = true;
            this.txtFromBankTransfer.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBankTransfer.Size = new System.Drawing.Size(383, 34);
            this.txtFromBankTransfer.TabIndex = 311;
            this.txtFromBankTransfer.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label18
            // 
            this.label18.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.DimGray;
            this.label18.Location = new System.Drawing.Point(980, 112);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(89, 37);
            this.label18.TabIndex = 307;
            this.label18.Text = "ملاحظات";
            // 
            // txtNoteBank
            // 
            this.txtNoteBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNoteBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNoteBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNoteBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNoteBank.Location = new System.Drawing.Point(593, 112);
            this.txtNoteBank.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNoteBank.MaxLength = 150;
            this.txtNoteBank.Multiline = true;
            this.txtNoteBank.Name = "txtNoteBank";
            this.txtNoteBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNoteBank.Size = new System.Drawing.Size(384, 34);
            this.txtNoteBank.TabIndex = 306;
            this.txtNoteBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label19
            // 
            this.label19.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.DimGray;
            this.label19.Location = new System.Drawing.Point(435, 108);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(62, 37);
            this.label19.TabIndex = 305;
            this.label19.Text = "المبلغ";
            // 
            // txtAmountBank
            // 
            this.txtAmountBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountBank.Enabled = false;
            this.txtAmountBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountBank.Location = new System.Drawing.Point(39, 110);
            this.txtAmountBank.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountBank.MaxLength = 13;
            this.txtAmountBank.Multiline = true;
            this.txtAmountBank.Name = "txtAmountBank";
            this.txtAmountBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountBank.Size = new System.Drawing.Size(385, 34);
            this.txtAmountBank.TabIndex = 304;
            this.txtAmountBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountBank.TextChanged += new System.EventHandler(this.txtAmountBank_TextChanged);
            this.txtAmountBank.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountBank_KeyPress);
            // 
            // lbAmountMyEstablishmentAccount
            // 
            this.lbAmountMyEstablishmentAccount.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountMyEstablishmentAccount.AutoSize = true;
            this.lbAmountMyEstablishmentAccount.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountMyEstablishmentAccount.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountMyEstablishmentAccount.Location = new System.Drawing.Point(695, 74);
            this.lbAmountMyEstablishmentAccount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountMyEstablishmentAccount.Name = "lbAmountMyEstablishmentAccount";
            this.lbAmountMyEstablishmentAccount.Size = new System.Drawing.Size(24, 38);
            this.lbAmountMyEstablishmentAccount.TabIndex = 303;
            this.lbAmountMyEstablishmentAccount.Text = "-";
            this.lbAmountMyEstablishmentAccount.Visible = false;
            // 
            // lbAmountBanHardText
            // 
            this.lbAmountBanHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountBanHardText.AutoSize = true;
            this.lbAmountBanHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountBanHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountBanHardText.Location = new System.Drawing.Point(593, 74);
            this.lbAmountBanHardText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountBanHardText.Name = "lbAmountBanHardText";
            this.lbAmountBanHardText.Size = new System.Drawing.Size(98, 35);
            this.lbAmountBanHardText.TabIndex = 302;
            this.lbAmountBanHardText.Text = ": Amount";
            this.lbAmountBanHardText.Visible = false;
            // 
            // label23
            // 
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label23.ForeColor = System.Drawing.Color.DimGray;
            this.label23.Location = new System.Drawing.Point(980, 42);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(95, 37);
            this.label23.TabIndex = 299;
            this.label23.Text = "من حساب";
            // 
            // label24
            // 
            this.label24.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label24.ForeColor = System.Drawing.Color.DimGray;
            this.label24.Location = new System.Drawing.Point(432, 38);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(94, 37);
            this.label24.TabIndex = 298;
            this.label24.Text = "الى حساب";
            // 
            // btnGetSupplierAccountData
            // 
            this.btnGetSupplierAccountData.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetSupplierAccountData.BackColor = System.Drawing.Color.White;
            this.btnGetSupplierAccountData.FlatAppearance.BorderSize = 0;
            this.btnGetSupplierAccountData.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetSupplierAccountData.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetSupplierAccountData.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetSupplierAccountData.IconColor = System.Drawing.Color.DimGray;
            this.btnGetSupplierAccountData.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetSupplierAccountData.IconSize = 20;
            this.btnGetSupplierAccountData.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetSupplierAccountData.Location = new System.Drawing.Point(5, 47);
            this.btnGetSupplierAccountData.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetSupplierAccountData.Name = "btnGetSupplierAccountData";
            this.btnGetSupplierAccountData.Size = new System.Drawing.Size(33, 33);
            this.btnGetSupplierAccountData.TabIndex = 310;
            this.btnGetSupplierAccountData.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetSupplierAccountData.UseVisualStyleBackColor = false;
            this.btnGetSupplierAccountData.Click += new System.EventHandler(this.btnGetSupplierAccountData_Click);
            // 
            // btnGetMyPersonalAccountTransfer
            // 
            this.btnGetMyPersonalAccountTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetMyPersonalAccountTransfer.BackColor = System.Drawing.Color.White;
            this.btnGetMyPersonalAccountTransfer.FlatAppearance.BorderSize = 0;
            this.btnGetMyPersonalAccountTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetMyPersonalAccountTransfer.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGetMyPersonalAccountTransfer.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetMyPersonalAccountTransfer.IconColor = System.Drawing.Color.DimGray;
            this.btnGetMyPersonalAccountTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetMyPersonalAccountTransfer.IconSize = 20;
            this.btnGetMyPersonalAccountTransfer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetMyPersonalAccountTransfer.Location = new System.Drawing.Point(555, 46);
            this.btnGetMyPersonalAccountTransfer.Margin = new System.Windows.Forms.Padding(4);
            this.btnGetMyPersonalAccountTransfer.Name = "btnGetMyPersonalAccountTransfer";
            this.btnGetMyPersonalAccountTransfer.Size = new System.Drawing.Size(37, 32);
            this.btnGetMyPersonalAccountTransfer.TabIndex = 309;
            this.btnGetMyPersonalAccountTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountTransfer.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountTransfer.Click += new System.EventHandler(this.btnGetMyPersonalAccount_Click);
            // 
            // gbPostpaid
            // 
            this.gbPostpaid.Controls.Add(this.lbNextPaymentDate);
            this.gbPostpaid.Controls.Add(this.dtNextPaymentDate);
            this.gbPostpaid.Controls.Add(this.label17);
            this.gbPostpaid.Controls.Add(this.txtNotepostpaid);
            this.gbPostpaid.Controls.Add(this.label20);
            this.gbPostpaid.Controls.Add(this.txtAmountPostpaid);
            this.gbPostpaid.Enabled = false;
            this.gbPostpaid.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbPostpaid.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbPostpaid.Location = new System.Drawing.Point(48, 144);
            this.gbPostpaid.Margin = new System.Windows.Forms.Padding(4);
            this.gbPostpaid.Name = "gbPostpaid";
            this.gbPostpaid.Padding = new System.Windows.Forms.Padding(4);
            this.gbPostpaid.Size = new System.Drawing.Size(1107, 134);
            this.gbPostpaid.TabIndex = 301;
            this.gbPostpaid.TabStop = false;
            this.gbPostpaid.Text = "اجل";
            // 
            // lbNextPaymentDate
            // 
            this.lbNextPaymentDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNextPaymentDate.AutoSize = true;
            this.lbNextPaymentDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.lbNextPaymentDate.ForeColor = System.Drawing.Color.DimGray;
            this.lbNextPaymentDate.Location = new System.Drawing.Point(959, 89);
            this.lbNextPaymentDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbNextPaymentDate.Name = "lbNextPaymentDate";
            this.lbNextPaymentDate.Size = new System.Drawing.Size(134, 34);
            this.lbNextPaymentDate.TabIndex = 325;
            this.lbNextPaymentDate.Text = "موعد الدفع القادم";
            this.lbNextPaymentDate.Visible = false;
            // 
            // dtNextPaymentDate
            // 
            this.dtNextPaymentDate.Checked = false;
            this.dtNextPaymentDate.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.dtNextPaymentDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtNextPaymentDate.Location = new System.Drawing.Point(656, 81);
            this.dtNextPaymentDate.Margin = new System.Windows.Forms.Padding(4);
            this.dtNextPaymentDate.MinDate = new System.DateTime(2024, 8, 14, 0, 0, 0, 0);
            this.dtNextPaymentDate.Name = "dtNextPaymentDate";
            this.dtNextPaymentDate.Size = new System.Drawing.Size(252, 36);
            this.dtNextPaymentDate.TabIndex = 301;
            this.dtNextPaymentDate.Value = new System.DateTime(2024, 8, 14, 0, 59, 10, 0);
            this.dtNextPaymentDate.Visible = false;
            // 
            // label17
            // 
            this.label17.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.DimGray;
            this.label17.Location = new System.Drawing.Point(979, 37);
            this.label17.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(89, 37);
            this.label17.TabIndex = 300;
            this.label17.Text = "ملاحظات";
            // 
            // txtNotepostpaid
            // 
            this.txtNotepostpaid.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtNotepostpaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtNotepostpaid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtNotepostpaid.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtNotepostpaid.Location = new System.Drawing.Point(595, 37);
            this.txtNotepostpaid.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtNotepostpaid.MaxLength = 150;
            this.txtNotepostpaid.Multiline = true;
            this.txtNotepostpaid.Name = "txtNotepostpaid";
            this.txtNotepostpaid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtNotepostpaid.Size = new System.Drawing.Size(380, 34);
            this.txtNotepostpaid.TabIndex = 299;
            this.txtNotepostpaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label20
            // 
            this.label20.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label20.ForeColor = System.Drawing.Color.DimGray;
            this.label20.Location = new System.Drawing.Point(437, 33);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(62, 37);
            this.label20.TabIndex = 298;
            this.label20.Text = "المبلغ";
            // 
            // txtAmountPostpaid
            // 
            this.txtAmountPostpaid.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountPostpaid.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountPostpaid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountPostpaid.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountPostpaid.Location = new System.Drawing.Point(36, 37);
            this.txtAmountPostpaid.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountPostpaid.MaxLength = 13;
            this.txtAmountPostpaid.Multiline = true;
            this.txtAmountPostpaid.Name = "txtAmountPostpaid";
            this.txtAmountPostpaid.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountPostpaid.Size = new System.Drawing.Size(387, 34);
            this.txtAmountPostpaid.TabIndex = 297;
            this.txtAmountPostpaid.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountPostpaid.TextChanged += new System.EventHandler(this.txtAmountPostpaid_TextChanged);
            this.txtAmountPostpaid.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountPostpaid_KeyPress);
            // 
            // gbCash
            // 
            this.gbCash.Controls.Add(this.lbErrorMessageIfAmountCashMoreThanReq);
            this.gbCash.Controls.Add(this.lbAmountTreasury);
            this.gbCash.Controls.Add(this.cmTreasurys);
            this.gbCash.Controls.Add(this.lbAmountCashHardText);
            this.gbCash.Controls.Add(this.label15);
            this.gbCash.Controls.Add(this.label13);
            this.gbCash.Controls.Add(this.txtAmountCash);
            this.gbCash.Enabled = false;
            this.gbCash.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.gbCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.gbCash.Location = new System.Drawing.Point(49, 36);
            this.gbCash.Margin = new System.Windows.Forms.Padding(4);
            this.gbCash.Name = "gbCash";
            this.gbCash.Padding = new System.Windows.Forms.Padding(4);
            this.gbCash.Size = new System.Drawing.Size(1107, 110);
            this.gbCash.TabIndex = 298;
            this.gbCash.TabStop = false;
            this.gbCash.Text = "نقدي";
            // 
            // lbErrorMessageIfAmountCashMoreThanReq
            // 
            this.lbErrorMessageIfAmountCashMoreThanReq.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbErrorMessageIfAmountCashMoreThanReq.AutoSize = true;
            this.lbErrorMessageIfAmountCashMoreThanReq.Font = new System.Drawing.Font("Microsoft Uighur", 14F, System.Drawing.FontStyle.Bold);
            this.lbErrorMessageIfAmountCashMoreThanReq.ForeColor = System.Drawing.Color.Red;
            this.lbErrorMessageIfAmountCashMoreThanReq.Location = new System.Drawing.Point(213, 10);
            this.lbErrorMessageIfAmountCashMoreThanReq.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbErrorMessageIfAmountCashMoreThanReq.Name = "lbErrorMessageIfAmountCashMoreThanReq";
            this.lbErrorMessageIfAmountCashMoreThanReq.Size = new System.Drawing.Size(211, 31);
            this.lbErrorMessageIfAmountCashMoreThanReq.TabIndex = 303;
            this.lbErrorMessageIfAmountCashMoreThanReq.Text = "المبلغ اكثر من المبلغ المطلوب !";
            this.lbErrorMessageIfAmountCashMoreThanReq.Visible = false;
            // 
            // lbAmountTreasury
            // 
            this.lbAmountTreasury.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountTreasury.AutoSize = true;
            this.lbAmountTreasury.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasury.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasury.Location = new System.Drawing.Point(693, 75);
            this.lbAmountTreasury.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountTreasury.Name = "lbAmountTreasury";
            this.lbAmountTreasury.Size = new System.Drawing.Size(24, 38);
            this.lbAmountTreasury.TabIndex = 303;
            this.lbAmountTreasury.Text = "-";
            // 
            // cmTreasurys
            // 
            this.cmTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmTreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmTreasurys.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmTreasurys.FormattingEnabled = true;
            this.cmTreasurys.Location = new System.Drawing.Point(591, 36);
            this.cmTreasurys.Margin = new System.Windows.Forms.Padding(4);
            this.cmTreasurys.Name = "cmTreasurys";
            this.cmTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmTreasurys.Size = new System.Drawing.Size(381, 38);
            this.cmTreasurys.TabIndex = 300;
            this.cmTreasurys.SelectedIndexChanged += new System.EventHandler(this.cmTreasurys_SelectedIndexChanged);
            // 
            // lbAmountCashHardText
            // 
            this.lbAmountCashHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashHardText.AutoSize = true;
            this.lbAmountCashHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashHardText.Location = new System.Drawing.Point(583, 75);
            this.lbAmountCashHardText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountCashHardText.Name = "lbAmountCashHardText";
            this.lbAmountCashHardText.Size = new System.Drawing.Size(98, 35);
            this.lbAmountCashHardText.TabIndex = 302;
            this.lbAmountCashHardText.Text = ": Amount";
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.DimGray;
            this.label15.Location = new System.Drawing.Point(977, 36);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(71, 37);
            this.label15.TabIndex = 299;
            this.label15.Text = "الخزينة";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.Location = new System.Drawing.Point(439, 36);
            this.label13.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(62, 37);
            this.label13.TabIndex = 298;
            this.label13.Text = "المبلغ";
            // 
            // txtAmountCash
            // 
            this.txtAmountCash.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCash.Enabled = false;
            this.txtAmountCash.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtAmountCash.Location = new System.Drawing.Point(37, 41);
            this.txtAmountCash.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountCash.MaxLength = 13;
            this.txtAmountCash.Multiline = true;
            this.txtAmountCash.Name = "txtAmountCash";
            this.txtAmountCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCash.Size = new System.Drawing.Size(387, 34);
            this.txtAmountCash.TabIndex = 297;
            this.txtAmountCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCash.TextChanged += new System.EventHandler(this.txtAmountCash_TextChanged);
            this.txtAmountCash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmountCash_KeyPress);
            // 
            // btnSave2
            // 
            this.btnSave2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave2.FlatAppearance.BorderSize = 0;
            this.btnSave2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave2.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave2.ForeColor = System.Drawing.Color.White;
            this.btnSave2.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnSave2.IconColor = System.Drawing.Color.White;
            this.btnSave2.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave2.IconSize = 30;
            this.btnSave2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave2.Location = new System.Drawing.Point(904, 678);
            this.btnSave2.Margin = new System.Windows.Forms.Padding(4);
            this.btnSave2.Name = "btnSave2";
            this.btnSave2.Size = new System.Drawing.Size(117, 48);
            this.btnSave2.TabIndex = 300;
            this.btnSave2.Text = "حفظ";
            this.btnSave2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave2.UseVisualStyleBackColor = false;
            this.btnSave2.Click += new System.EventHandler(this.btnSave2_Click);
            // 
            // btnPreviousForTab5
            // 
            this.btnPreviousForTab5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPreviousForTab5.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPreviousForTab5.FlatAppearance.BorderSize = 0;
            this.btnPreviousForTab5.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPreviousForTab5.Font = new System.Drawing.Font("Myanmar Text", 11.25F);
            this.btnPreviousForTab5.ForeColor = System.Drawing.Color.White;
            this.btnPreviousForTab5.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnPreviousForTab5.IconColor = System.Drawing.Color.White;
            this.btnPreviousForTab5.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPreviousForTab5.IconSize = 25;
            this.btnPreviousForTab5.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPreviousForTab5.Location = new System.Drawing.Point(764, 686);
            this.btnPreviousForTab5.Margin = new System.Windows.Forms.Padding(4);
            this.btnPreviousForTab5.Name = "btnPreviousForTab5";
            this.btnPreviousForTab5.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPreviousForTab5.Size = new System.Drawing.Size(103, 36);
            this.btnPreviousForTab5.TabIndex = 299;
            this.btnPreviousForTab5.Text = "السابق";
            this.btnPreviousForTab5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPreviousForTab5.UseVisualStyleBackColor = false;
            this.btnPreviousForTab5.Click += new System.EventHandler(this.btnPreviousForTab5_Click);
            // 
            // tabPageTest
            // 
            this.tabPageTest.Controls.Add(this.dgvTreasurys);
            this.tabPageTest.Location = new System.Drawing.Point(4, 41);
            this.tabPageTest.Margin = new System.Windows.Forms.Padding(4);
            this.tabPageTest.Name = "tabPageTest";
            this.tabPageTest.Padding = new System.Windows.Forms.Padding(4);
            this.tabPageTest.Size = new System.Drawing.Size(1171, 741);
            this.tabPageTest.TabIndex = 6;
            this.tabPageTest.UseVisualStyleBackColor = true;
            // 
            // dgvTreasurys
            // 
            this.dgvTreasurys.AllowUserToAddRows = false;
            this.dgvTreasurys.AllowUserToOrderColumns = true;
            this.dgvTreasurys.AllowUserToResizeColumns = false;
            this.dgvTreasurys.AllowUserToResizeRows = false;
            this.dgvTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvTreasurys.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvTreasurys.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTreasurys.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTreasurys.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvTreasurys.ColumnHeadersHeight = 33;
            this.dgvTreasurys.ContextMenuStrip = this.cmListProducts;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvTreasurys.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvTreasurys.EnableHeadersVisualStyles = false;
            this.dgvTreasurys.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvTreasurys.Location = new System.Drawing.Point(412, 144);
            this.dgvTreasurys.Margin = new System.Windows.Forms.Padding(4);
            this.dgvTreasurys.Name = "dgvTreasurys";
            this.dgvTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvTreasurys.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvTreasurys.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvTreasurys.RowHeadersVisible = false;
            this.dgvTreasurys.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(213)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvTreasurys.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvTreasurys.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTreasurys.Size = new System.Drawing.Size(43, 23);
            this.dgvTreasurys.TabIndex = 263;
            // 
            // btnRecoverGoods
            // 
            this.btnRecoverGoods.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRecoverGoods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnRecoverGoods.FlatAppearance.BorderSize = 0;
            this.btnRecoverGoods.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRecoverGoods.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRecoverGoods.ForeColor = System.Drawing.Color.White;
            this.btnRecoverGoods.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnRecoverGoods.IconColor = System.Drawing.Color.White;
            this.btnRecoverGoods.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRecoverGoods.IconSize = 30;
            this.btnRecoverGoods.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRecoverGoods.Location = new System.Drawing.Point(517, 734);
            this.btnRecoverGoods.Margin = new System.Windows.Forms.Padding(4);
            this.btnRecoverGoods.Name = "btnRecoverGoods";
            this.btnRecoverGoods.Size = new System.Drawing.Size(151, 48);
            this.btnRecoverGoods.TabIndex = 313;
            this.btnRecoverGoods.Text = "الغاء";
            this.btnRecoverGoods.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRecoverGoods.UseVisualStyleBackColor = false;
            this.btnRecoverGoods.Visible = false;
            this.btnRecoverGoods.Click += new System.EventHandler(this.btnRecoverGoods_Click);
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
            this.btnPrint.Location = new System.Drawing.Point(1045, 4);
            this.btnPrint.Margin = new System.Windows.Forms.Padding(4);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(132, 44);
            this.btnPrint.TabIndex = 317;
            this.btnPrint.Text = "Print";
            this.btnPrint.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnPrint.UseVisualStyleBackColor = false;
            this.btnPrint.Visible = false;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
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
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.printDocument1_PrintPage);
            // 
            // frmAddEditOrder
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1200, 796);
            this.Controls.Add(this.btnPrint);
            this.Controls.Add(this.btnRecoverGoods);
            this.Controls.Add(this.tcProduct);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmAddEditOrder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmAddEditOrder_Load);
            this.cmListProducts.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            this.tabPage1.ResumeLayout(false);
            this.tabPage1.PerformLayout();
            this.tcProduct.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.tabPage3.PerformLayout();
            this.gbStatusOfGoods.ResumeLayout(false);
            this.gbStatusOfGoods.PerformLayout();
            this.tabPageCash.ResumeLayout(false);
            this.tabPageCash.PerformLayout();
            this.gbChecks.ResumeLayout(false);
            this.gbChecks.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.gbBanks.ResumeLayout(false);
            this.gbBanks.PerformLayout();
            this.gbPostpaid.ResumeLayout(false);
            this.gbPostpaid.PerformLayout();
            this.gbCash.ResumeLayout(false);
            this.gbCash.PerformLayout();
            this.tabPageTest.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTreasurys)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ContextMenuStrip cmListProducts;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteRow;
        private System.Windows.Forms.ToolStripMenuItem ToolChangeMeasuringUnit;
        private System.Windows.Forms.TabPage tabPage2;
        private FontAwesome.Sharp.IconButton btnAddProduct;
        private System.Windows.Forms.DataGridView dgvProductList;
        private FontAwesome.Sharp.IconButton btnPreviousForTab2;
        private FontAwesome.Sharp.IconButton btnNextForTab2;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Label label7;
        private FontAwesome.Sharp.IconButton btnNextForTab1;
        private System.Windows.Forms.ComboBox cmSuppliers;
        private FontAwesome.Sharp.IconButton btnSearchSupplier;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmWareHouse;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TabControl tcProduct;
        private System.Windows.Forms.TabPage tabPage3;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.ComboBox cmPaymentMethod;
        private System.Windows.Forms.Label label10;
        private FontAwesome.Sharp.IconButton btnPreviousForTab4;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.ComboBox cmDelivery;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lbCar;
        private FontAwesome.Sharp.IconButton btnGetCar;
        private System.Windows.Forms.TextBox txtVehicleData;
        private System.Windows.Forms.Label lbTransferValue;
        private System.Windows.Forms.TextBox txtTransferValue;
        private System.Windows.Forms.GroupBox gbStatusOfGoods;
        private System.Windows.Forms.RadioButton rbConfirmDelivery;
        private System.Windows.Forms.RadioButton rbWaitDelivery;
        private System.Windows.Forms.TabPage tabPageCash;
        private FontAwesome.Sharp.IconButton btnNextForTab4;
        private System.Windows.Forms.GroupBox gbCash;
        private System.Windows.Forms.Label lbAmountTreasury;
        private System.Windows.Forms.Label lbAmountCashHardText;
        private System.Windows.Forms.ComboBox cmTreasurys;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtAmountCash;
        private FontAwesome.Sharp.IconButton btnSave2;
        private FontAwesome.Sharp.IconButton btnPreviousForTab5;
        private System.Windows.Forms.GroupBox gbBanks;
        private System.Windows.Forms.Label lbAmountMyEstablishmentAccount;
        private System.Windows.Forms.Label lbAmountBanHardText;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.GroupBox gbPostpaid;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.TextBox txtAmountPostpaid;
        private System.Windows.Forms.TabPage tabPageTest;
        private System.Windows.Forms.DataGridView dgvTreasurys;
        private System.Windows.Forms.Label lbErrorMessageIfAmountCashMoreThanReq;
        private System.Windows.Forms.Label lbRemainingAmount;
        private System.Windows.Forms.TextBox txtNotepostpaid;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label lbErrorMessageIfAmountMoreThanReq;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.TextBox txtNoteBank;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtAmountBank;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountTransfer;
        private System.Windows.Forms.TextBox txtReceivingStatus;
        private System.Windows.Forms.GroupBox gbChecks;
        private System.Windows.Forms.Label label25;
        private System.Windows.Forms.TextBox txtAmountCheck;
        private System.Windows.Forms.Label label28;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Label lbActualReceiptDatePart2;
        private System.Windows.Forms.Label lbActualReceiptDatePart1;
        private System.Windows.Forms.DateTimePicker dtActualReceiptDate;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtExpectedDeliveryDate;
        private FontAwesome.Sharp.IconButton btnGetSupplierAccountData;
        private System.Windows.Forms.CheckBox chPsotpaid;
        private System.Windows.Forms.CheckBox chCheaks;
        private System.Windows.Forms.CheckBox chBanks;
        private System.Windows.Forms.CheckBox chCash;
        private System.Windows.Forms.TextBox txtToBank;
        private System.Windows.Forms.TextBox txtFromBankTransfer;
        private System.Windows.Forms.Label lbErrorMessageIfAmountBankMoreThanExsitInAccount;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label26;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtNoteCheak;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.TextBox txtCheckNumber;
        private System.Windows.Forms.TextBox txtFromBankCheck;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountCheck;
        private System.Windows.Forms.Label lbAmountMyEstablishmentAccount2;
        private System.Windows.Forms.Label lbAmountBankCheckHardText;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton rbCheckIsLater;
        private System.Windows.Forms.RadioButton rbCheckIsDone;
        private System.Windows.Forms.Label label27;
        private System.Windows.Forms.Label lbErrorMessageIfAmountBankForChecksMoreThanExsitInAccount;
        private System.Windows.Forms.DateTimePicker dtCheckCashingDate;
        private System.Windows.Forms.DateTimePicker dtNextPaymentDate;
        private System.Windows.Forms.Label lbCheckCashingDate;
        private System.Windows.Forms.Label lbNextPaymentDate;
        private System.Windows.Forms.Label label16;
        private FontAwesome.Sharp.IconButton btnRecoverGoods;
        private FontAwesome.Sharp.IconButton btnPrint;
        private System.Windows.Forms.PrintPreviewDialog printPreviewDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
    }
}