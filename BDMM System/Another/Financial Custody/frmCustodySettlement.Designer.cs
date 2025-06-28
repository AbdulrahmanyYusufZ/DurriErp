namespace BDMM_System
{
    partial class frmCustodySettlement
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
            this.dgvExpensesList = new System.Windows.Forms.DataGridView();
            this.cmListProducts = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.اضافةمصروفجديدToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolDeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.label12 = new System.Windows.Forms.Label();
            this.lbTotalPrice = new System.Windows.Forms.Label();
            this.chReturnToTreasury = new System.Windows.Forms.CheckBox();
            this.chReturnToAccBank = new System.Windows.Forms.CheckBox();
            this.lbAmountTreasuryTo = new System.Windows.Forms.Label();
            this.cmToTreasurys = new System.Windows.Forms.ComboBox();
            this.lbAmountCashFromHardText = new System.Windows.Forms.Label();
            this.txtAmountCash = new System.Windows.Forms.TextBox();
            this.txtAmountBank = new System.Windows.Forms.TextBox();
            this.txtToBankAcc = new System.Windows.Forms.TextBox();
            this.btnGetMyPersonalAccountTransfer = new FontAwesome.Sharp.IconButton();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.btnGetExpenses = new FontAwesome.Sharp.IconButton();
            this.btnGetBanks = new FontAwesome.Sharp.IconButton();
            this.txtFromBank = new System.Windows.Forms.TextBox();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpensesList)).BeginInit();
            this.cmListProducts.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvExpensesList
            // 
            this.dgvExpensesList.AllowUserToAddRows = false;
            this.dgvExpensesList.AllowUserToOrderColumns = true;
            this.dgvExpensesList.AllowUserToResizeColumns = false;
            this.dgvExpensesList.AllowUserToResizeRows = false;
            this.dgvExpensesList.BackgroundColor = System.Drawing.Color.White;
            this.dgvExpensesList.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvExpensesList.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvExpensesList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvExpensesList.ColumnHeadersHeight = 33;
            this.dgvExpensesList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column4,
            this.Column1,
            this.Column2,
            this.Column3});
            this.dgvExpensesList.ContextMenuStrip = this.cmListProducts;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvExpensesList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvExpensesList.EnableHeadersVisualStyles = false;
            this.dgvExpensesList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvExpensesList.Location = new System.Drawing.Point(3, 63);
            this.dgvExpensesList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvExpensesList.Name = "dgvExpensesList";
            this.dgvExpensesList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvExpensesList.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvExpensesList.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvExpensesList.RowHeadersVisible = false;
            this.dgvExpensesList.RowHeadersWidth = 51;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvExpensesList.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvExpensesList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvExpensesList.Size = new System.Drawing.Size(885, 345);
            this.dgvExpensesList.TabIndex = 0;
            this.dgvExpensesList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvExpensesList_CellValueChanged);
            this.dgvExpensesList.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvExpensesList_RowsRemoved);
            // 
            // cmListProducts
            // 
            this.cmListProducts.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmListProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.اضافةمصروفجديدToolStripMenuItem,
            this.toolStripSeparator1,
            this.ToolDeleteRow});
            this.cmListProducts.Name = "cmEmployee";
            this.cmListProducts.Size = new System.Drawing.Size(215, 70);
            // 
            // اضافةمصروفجديدToolStripMenuItem
            // 
            this.اضافةمصروفجديدToolStripMenuItem.Image = global::BDMM_System.Properties.Resources.add;
            this.اضافةمصروفجديدToolStripMenuItem.Name = "اضافةمصروفجديدToolStripMenuItem";
            this.اضافةمصروفجديدToolStripMenuItem.Size = new System.Drawing.Size(214, 30);
            this.اضافةمصروفجديدToolStripMenuItem.Text = "اضافة مصروف جديد";
            this.اضافةمصروفجديدToolStripMenuItem.Click += new System.EventHandler(this.اضافةمصروفجديدToolStripMenuItem_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(211, 6);
            // 
            // ToolDeleteRow
            // 
            this.ToolDeleteRow.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteRow.Name = "ToolDeleteRow";
            this.ToolDeleteRow.Size = new System.Drawing.Size(214, 30);
            this.ToolDeleteRow.Text = "حذف ";
            this.ToolDeleteRow.Click += new System.EventHandler(this.ToolDeleteRow_Click);
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.label12.Location = new System.Drawing.Point(21, 20);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(124, 35);
            this.label12.TabIndex = 276;
            this.label12.Text = "Remaining  :";
            // 
            // lbTotalPrice
            // 
            this.lbTotalPrice.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTotalPrice.AutoSize = true;
            this.lbTotalPrice.Font = new System.Drawing.Font("Microsoft Uighur", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbTotalPrice.ForeColor = System.Drawing.Color.Green;
            this.lbTotalPrice.Location = new System.Drawing.Point(152, 18);
            this.lbTotalPrice.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbTotalPrice.Name = "lbTotalPrice";
            this.lbTotalPrice.Size = new System.Drawing.Size(34, 45);
            this.lbTotalPrice.TabIndex = 275;
            this.lbTotalPrice.Text = "0";
            // 
            // chReturnToTreasury
            // 
            this.chReturnToTreasury.AutoSize = true;
            this.chReturnToTreasury.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.chReturnToTreasury.ForeColor = System.Drawing.Color.Green;
            this.chReturnToTreasury.Location = new System.Drawing.Point(609, 428);
            this.chReturnToTreasury.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chReturnToTreasury.Name = "chReturnToTreasury";
            this.chReturnToTreasury.Size = new System.Drawing.Size(283, 39);
            this.chReturnToTreasury.TabIndex = 2;
            this.chReturnToTreasury.Text = "      ارجاع المبلغ المتبقي للخزينة     ";
            this.chReturnToTreasury.UseVisualStyleBackColor = true;
            this.chReturnToTreasury.CheckedChanged += new System.EventHandler(this.chReturnToTreasury_CheckedChanged);
            // 
            // chReturnToAccBank
            // 
            this.chReturnToAccBank.AutoSize = true;
            this.chReturnToAccBank.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold);
            this.chReturnToAccBank.ForeColor = System.Drawing.SystemColors.Highlight;
            this.chReturnToAccBank.Location = new System.Drawing.Point(609, 505);
            this.chReturnToAccBank.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.chReturnToAccBank.Name = "chReturnToAccBank";
            this.chReturnToAccBank.Size = new System.Drawing.Size(294, 39);
            this.chReturnToAccBank.TabIndex = 5;
            this.chReturnToAccBank.Text = "ارجاع المبلغ المتبقي لحسابي البنكي";
            this.chReturnToAccBank.UseVisualStyleBackColor = true;
            this.chReturnToAccBank.CheckedChanged += new System.EventHandler(this.chReturnToAccBank_CheckedChanged);
            // 
            // lbAmountTreasuryTo
            // 
            this.lbAmountTreasuryTo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountTreasuryTo.AutoSize = true;
            this.lbAmountTreasuryTo.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbAmountTreasuryTo.ForeColor = System.Drawing.Color.DarkSeaGreen;
            this.lbAmountTreasuryTo.Location = new System.Drawing.Point(167, 474);
            this.lbAmountTreasuryTo.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountTreasuryTo.Name = "lbAmountTreasuryTo";
            this.lbAmountTreasuryTo.Size = new System.Drawing.Size(24, 38);
            this.lbAmountTreasuryTo.TabIndex = 458;
            this.lbAmountTreasuryTo.Text = "-";
            // 
            // cmToTreasurys
            // 
            this.cmToTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmToTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmToTreasurys.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmToTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmToTreasurys.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmToTreasurys.FormattingEnabled = true;
            this.cmToTreasurys.Location = new System.Drawing.Point(64, 432);
            this.cmToTreasurys.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmToTreasurys.Name = "cmToTreasurys";
            this.cmToTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmToTreasurys.Size = new System.Drawing.Size(340, 38);
            this.cmToTreasurys.TabIndex = 4;
            // 
            // lbAmountCashFromHardText
            // 
            this.lbAmountCashFromHardText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbAmountCashFromHardText.AutoSize = true;
            this.lbAmountCashFromHardText.Font = new System.Drawing.Font("Microsoft Uighur", 17.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAmountCashFromHardText.ForeColor = System.Drawing.Color.DimGray;
            this.lbAmountCashFromHardText.Location = new System.Drawing.Point(60, 474);
            this.lbAmountCashFromHardText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbAmountCashFromHardText.Name = "lbAmountCashFromHardText";
            this.lbAmountCashFromHardText.Size = new System.Drawing.Size(91, 35);
            this.lbAmountCashFromHardText.TabIndex = 457;
            this.lbAmountCashFromHardText.Text = "Balance :";
            // 
            // txtAmountCash
            // 
            this.txtAmountCash.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountCash.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountCash.Enabled = false;
            this.txtAmountCash.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtAmountCash.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAmountCash.Location = new System.Drawing.Point(423, 433);
            this.txtAmountCash.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountCash.MaxLength = 13;
            this.txtAmountCash.Multiline = true;
            this.txtAmountCash.Name = "txtAmountCash";
            this.txtAmountCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountCash.Size = new System.Drawing.Size(171, 34);
            this.txtAmountCash.TabIndex = 3;
            this.txtAmountCash.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountCash.TextChanged += new System.EventHandler(this.txtAmountCash_TextChanged);
            this.txtAmountCash.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            // 
            // txtAmountBank
            // 
            this.txtAmountBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtAmountBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtAmountBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtAmountBank.Enabled = false;
            this.txtAmountBank.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold);
            this.txtAmountBank.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtAmountBank.Location = new System.Drawing.Point(423, 508);
            this.txtAmountBank.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtAmountBank.MaxLength = 13;
            this.txtAmountBank.Multiline = true;
            this.txtAmountBank.Name = "txtAmountBank";
            this.txtAmountBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtAmountBank.Size = new System.Drawing.Size(171, 34);
            this.txtAmountBank.TabIndex = 6;
            this.txtAmountBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtAmountBank.TextChanged += new System.EventHandler(this.txtAmountBank_TextChanged);
            this.txtAmountBank.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtAmount_KeyPress);
            // 
            // txtToBankAcc
            // 
            this.txtToBankAcc.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtToBankAcc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtToBankAcc.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtToBankAcc.Enabled = false;
            this.txtToBankAcc.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtToBankAcc.Location = new System.Drawing.Point(64, 508);
            this.txtToBankAcc.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtToBankAcc.Multiline = true;
            this.txtToBankAcc.Name = "txtToBankAcc";
            this.txtToBankAcc.ReadOnly = true;
            this.txtToBankAcc.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtToBankAcc.Size = new System.Drawing.Size(339, 34);
            this.txtToBankAcc.TabIndex = 777;
            this.txtToBankAcc.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btnGetMyPersonalAccountTransfer
            // 
            this.btnGetMyPersonalAccountTransfer.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetMyPersonalAccountTransfer.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetMyPersonalAccountTransfer.FlatAppearance.BorderSize = 0;
            this.btnGetMyPersonalAccountTransfer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetMyPersonalAccountTransfer.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetMyPersonalAccountTransfer.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetMyPersonalAccountTransfer.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetMyPersonalAccountTransfer.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetMyPersonalAccountTransfer.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetMyPersonalAccountTransfer.IconSize = 25;
            this.btnGetMyPersonalAccountTransfer.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetMyPersonalAccountTransfer.Location = new System.Drawing.Point(17, 508);
            this.btnGetMyPersonalAccountTransfer.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGetMyPersonalAccountTransfer.Name = "btnGetMyPersonalAccountTransfer";
            this.btnGetMyPersonalAccountTransfer.Size = new System.Drawing.Size(40, 34);
            this.btnGetMyPersonalAccountTransfer.TabIndex = 7;
            this.btnGetMyPersonalAccountTransfer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetMyPersonalAccountTransfer.UseVisualStyleBackColor = false;
            this.btnGetMyPersonalAccountTransfer.Click += new System.EventHandler(this.btnGetMyPersonalAccountTransfer_Click);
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
            this.btnSave.Location = new System.Drawing.Point(395, 610);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(145, 43);
            this.btnSave.TabIndex = 9;
            this.btnSave.Text = "تأكيد";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnGetExpenses
            // 
            this.btnGetExpenses.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetExpenses.BackColor = System.Drawing.Color.Green;
            this.btnGetExpenses.FlatAppearance.BorderSize = 0;
            this.btnGetExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetExpenses.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.6F);
            this.btnGetExpenses.ForeColor = System.Drawing.Color.White;
            this.btnGetExpenses.IconChar = FontAwesome.Sharp.IconChar.Add;
            this.btnGetExpenses.IconColor = System.Drawing.Color.White;
            this.btnGetExpenses.IconFont = FontAwesome.Sharp.IconFont.Brands;
            this.btnGetExpenses.IconSize = 25;
            this.btnGetExpenses.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetExpenses.Location = new System.Drawing.Point(843, 20);
            this.btnGetExpenses.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGetExpenses.Name = "btnGetExpenses";
            this.btnGetExpenses.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnGetExpenses.Size = new System.Drawing.Size(45, 36);
            this.btnGetExpenses.TabIndex = 1;
            this.btnGetExpenses.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetExpenses.UseVisualStyleBackColor = false;
            this.btnGetExpenses.Click += new System.EventHandler(this.btnGetExpenses_Click);
            // 
            // btnGetBanks
            // 
            this.btnGetBanks.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetBanks.BackColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetBanks.FlatAppearance.BorderSize = 0;
            this.btnGetBanks.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetBanks.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnGetBanks.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.btnGetBanks.IconChar = FontAwesome.Sharp.IconChar.Sistrix;
            this.btnGetBanks.IconColor = System.Drawing.Color.WhiteSmoke;
            this.btnGetBanks.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetBanks.IconSize = 25;
            this.btnGetBanks.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetBanks.Location = new System.Drawing.Point(17, 555);
            this.btnGetBanks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnGetBanks.Name = "btnGetBanks";
            this.btnGetBanks.Size = new System.Drawing.Size(40, 34);
            this.btnGetBanks.TabIndex = 8;
            this.btnGetBanks.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnGetBanks.UseVisualStyleBackColor = false;
            this.btnGetBanks.Click += new System.EventHandler(this.btnGetBanks_Click);
            // 
            // txtFromBank
            // 
            this.txtFromBank.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFromBank.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFromBank.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFromBank.Enabled = false;
            this.txtFromBank.Font = new System.Drawing.Font("Microsoft YaHei", 12.25F);
            this.txtFromBank.Location = new System.Drawing.Point(67, 555);
            this.txtFromBank.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtFromBank.Multiline = true;
            this.txtFromBank.Name = "txtFromBank";
            this.txtFromBank.ReadOnly = true;
            this.txtFromBank.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFromBank.Size = new System.Drawing.Size(339, 34);
            this.txtFromBank.TabIndex = 465;
            this.txtFromBank.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // Column4
            // 
            this.Column4.HeaderText = "0";
            this.Column4.MinimumWidth = 6;
            this.Column4.Name = "Column4";
            this.Column4.Width = 6;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "المصروف";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 266;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "المبلغ";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 213;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "ملاحظات";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 373;
            // 
            // frmCustodySettlement
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(909, 657);
            this.Controls.Add(this.txtFromBank);
            this.Controls.Add(this.btnGetBanks);
            this.Controls.Add(this.btnGetMyPersonalAccountTransfer);
            this.Controls.Add(this.txtToBankAcc);
            this.Controls.Add(this.txtAmountBank);
            this.Controls.Add(this.txtAmountCash);
            this.Controls.Add(this.lbAmountTreasuryTo);
            this.Controls.Add(this.cmToTreasurys);
            this.Controls.Add(this.lbAmountCashFromHardText);
            this.Controls.Add(this.chReturnToAccBank);
            this.Controls.Add(this.chReturnToTreasury);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.lbTotalPrice);
            this.Controls.Add(this.btnGetExpenses);
            this.Controls.Add(this.dgvExpensesList);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmCustodySettlement";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmCustodySettlement_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvExpensesList)).EndInit();
            this.cmListProducts.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private FontAwesome.Sharp.IconButton btnGetExpenses;
        private System.Windows.Forms.ContextMenuStrip cmListProducts;
        private System.Windows.Forms.ToolStripMenuItem اضافةمصروفجديدToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteRow;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lbTotalPrice;
        private System.Windows.Forms.DataGridView dgvExpensesList;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.CheckBox chReturnToTreasury;
        private System.Windows.Forms.CheckBox chReturnToAccBank;
        private System.Windows.Forms.Label lbAmountTreasuryTo;
        private System.Windows.Forms.ComboBox cmToTreasurys;
        private System.Windows.Forms.Label lbAmountCashFromHardText;
        private System.Windows.Forms.TextBox txtAmountCash;
        private System.Windows.Forms.TextBox txtAmountBank;
        private System.Windows.Forms.TextBox txtToBankAcc;
        private FontAwesome.Sharp.IconButton btnGetMyPersonalAccountTransfer;
        private FontAwesome.Sharp.IconButton btnGetBanks;
        private System.Windows.Forms.TextBox txtFromBank;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
    }
}