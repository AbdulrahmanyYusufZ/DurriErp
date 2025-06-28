namespace BDMM_System
{
    partial class frmTransferringGoodsBetweenWarehouses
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtReceivingStatus = new System.Windows.Forms.TextBox();
            this.cmToWareHouse = new System.Windows.Forms.ComboBox();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.lbReleaseDate = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmFromWareHouse = new System.Windows.Forms.ComboBox();
            this.cmListProducts = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.ToolDeleteRow = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolChangeMeasuringUnit = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.ToolSelectASpecificExpiryDate = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvProductList = new System.Windows.Forms.DataGridView();
            this.btnAddProduct = new FontAwesome.Sharp.IconButton();
            this.dgvFromAnyInvoice = new System.Windows.Forms.DataGridView();
            this.Column7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cmListProducts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFromAnyInvoice)).BeginInit();
            this.SuspendLayout();
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.Location = new System.Drawing.Point(856, 97);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(113, 31);
            this.label4.TabIndex = 223;
            this.label4.Text = "من المخزن";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(375, 95);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(124, 31);
            this.label1.TabIndex = 225;
            this.label1.Text = " الى المخزن";
            // 
            // txtReceivingStatus
            // 
            this.txtReceivingStatus.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtReceivingStatus.BackColor = System.Drawing.Color.White;
            this.txtReceivingStatus.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtReceivingStatus.Font = new System.Drawing.Font("Microsoft Uighur", 27.75F, System.Drawing.FontStyle.Bold);
            this.txtReceivingStatus.ForeColor = System.Drawing.Color.Red;
            this.txtReceivingStatus.Location = new System.Drawing.Point(392, -6);
            this.txtReceivingStatus.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            this.txtReceivingStatus.Multiline = true;
            this.txtReceivingStatus.Name = "txtReceivingStatus";
            this.txtReceivingStatus.ReadOnly = true;
            this.txtReceivingStatus.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtReceivingStatus.Size = new System.Drawing.Size(268, 58);
            this.txtReceivingStatus.TabIndex = 291;
            this.txtReceivingStatus.Text = "تحويل بين المخازن";
            this.txtReceivingStatus.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // cmToWareHouse
            // 
            this.cmToWareHouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmToWareHouse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmToWareHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmToWareHouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmToWareHouse.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmToWareHouse.FormattingEnabled = true;
            this.cmToWareHouse.Location = new System.Drawing.Point(93, 95);
            this.cmToWareHouse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmToWareHouse.Name = "cmToWareHouse";
            this.cmToWareHouse.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmToWareHouse.Size = new System.Drawing.Size(275, 38);
            this.cmToWareHouse.TabIndex = 224;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.Random;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(412, 566);
            this.btnSave.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(140, 48);
            this.btnSave.TabIndex = 303;
            this.btnSave.Text = "تحويل";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbReleaseDate
            // 
            this.lbReleaseDate.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbReleaseDate.AutoSize = true;
            this.lbReleaseDate.Font = new System.Drawing.Font("Microsoft Uighur", 19.25F, System.Drawing.FontStyle.Bold);
            this.lbReleaseDate.ForeColor = System.Drawing.Color.Maroon;
            this.lbReleaseDate.Location = new System.Drawing.Point(55, 5);
            this.lbReleaseDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbReleaseDate.Name = "lbReleaseDate";
            this.lbReleaseDate.Size = new System.Drawing.Size(135, 39);
            this.lbReleaseDate.TabIndex = 404;
            this.lbReleaseDate.Text = "2024 - 10 - 1";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.CadetBlue;
            this.label8.Location = new System.Drawing.Point(219, 6);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 37);
            this.label8.TabIndex = 403;
            this.label8.Text = "التاريخ";
            // 
            // cmFromWareHouse
            // 
            this.cmFromWareHouse.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmFromWareHouse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmFromWareHouse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmFromWareHouse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmFromWareHouse.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmFromWareHouse.FormattingEnabled = true;
            this.cmFromWareHouse.Location = new System.Drawing.Point(572, 94);
            this.cmFromWareHouse.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmFromWareHouse.Name = "cmFromWareHouse";
            this.cmFromWareHouse.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmFromWareHouse.Size = new System.Drawing.Size(275, 38);
            this.cmFromWareHouse.TabIndex = 405;
            this.cmFromWareHouse.TextChanged += new System.EventHandler(this.cmFromWareHouse_TextChanged);
            // 
            // cmListProducts
            // 
            this.cmListProducts.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmListProducts.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolDeleteRow,
            this.toolStripSeparator2,
            this.ToolChangeMeasuringUnit,
            this.toolStripSeparator1,
            this.ToolSelectASpecificExpiryDate});
            this.cmListProducts.Name = "cmEmployee";
            this.cmListProducts.Size = new System.Drawing.Size(250, 106);
            // 
            // ToolDeleteRow
            // 
            this.ToolDeleteRow.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteRow.Name = "ToolDeleteRow";
            this.ToolDeleteRow.Size = new System.Drawing.Size(249, 30);
            this.ToolDeleteRow.Text = "حذف ";
            this.ToolDeleteRow.Click += new System.EventHandler(this.ToolDeleteRow_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(246, 6);
            // 
            // ToolChangeMeasuringUnit
            // 
            this.ToolChangeMeasuringUnit.Image = global::BDMM_System.Properties.Resources.exchange;
            this.ToolChangeMeasuringUnit.Name = "ToolChangeMeasuringUnit";
            this.ToolChangeMeasuringUnit.Size = new System.Drawing.Size(249, 30);
            this.ToolChangeMeasuringUnit.Text = "تغيير وحدة القياس";
            this.ToolChangeMeasuringUnit.Click += new System.EventHandler(this.ToolChangeMeasuringUnit_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(246, 6);
            // 
            // ToolSelectASpecificExpiryDate
            // 
            this.ToolSelectASpecificExpiryDate.Image = global::BDMM_System.Properties.Resources.choice;
            this.ToolSelectASpecificExpiryDate.Name = "ToolSelectASpecificExpiryDate";
            this.ToolSelectASpecificExpiryDate.Size = new System.Drawing.Size(249, 30);
            this.ToolSelectASpecificExpiryDate.Text = "اختيار بتاريخ صلاحية معين ";
            this.ToolSelectASpecificExpiryDate.Click += new System.EventHandler(this.ToolSelectASpecificExpiryDate_Click);
            // 
            // dgvProductList
            // 
            this.dgvProductList.AllowUserToAddRows = false;
            this.dgvProductList.AllowUserToOrderColumns = true;
            this.dgvProductList.AllowUserToResizeColumns = false;
            this.dgvProductList.AllowUserToResizeRows = false;
            this.dgvProductList.Anchor = System.Windows.Forms.AnchorStyles.None;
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
            this.Column6});
            this.dgvProductList.ContextMenuStrip = this.cmListProducts;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvProductList.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvProductList.EnableHeadersVisualStyles = false;
            this.dgvProductList.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvProductList.Location = new System.Drawing.Point(8, 191);
            this.dgvProductList.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvProductList.Name = "dgvProductList";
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
            this.dgvProductList.Size = new System.Drawing.Size(955, 368);
            this.dgvProductList.TabIndex = 408;
            this.dgvProductList.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvProductList_CellValueChanged);
            this.dgvProductList.RowsRemoved += new System.Windows.Forms.DataGridViewRowsRemovedEventHandler(this.dgvProductList_RowsRemoved);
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
            this.btnAddProduct.Location = new System.Drawing.Point(917, 153);
            this.btnAddProduct.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnAddProduct.Name = "btnAddProduct";
            this.btnAddProduct.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnAddProduct.Size = new System.Drawing.Size(45, 36);
            this.btnAddProduct.TabIndex = 409;
            this.btnAddProduct.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnAddProduct.UseVisualStyleBackColor = false;
            this.btnAddProduct.Click += new System.EventHandler(this.btnAddProduct_Click);
            // 
            // dgvFromAnyInvoice
            // 
            this.dgvFromAnyInvoice.AllowUserToAddRows = false;
            this.dgvFromAnyInvoice.AllowUserToDeleteRows = false;
            this.dgvFromAnyInvoice.AllowUserToOrderColumns = true;
            this.dgvFromAnyInvoice.AllowUserToResizeColumns = false;
            this.dgvFromAnyInvoice.AllowUserToResizeRows = false;
            this.dgvFromAnyInvoice.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.dgvFromAnyInvoice.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.dgvFromAnyInvoice.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvFromAnyInvoice.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFromAnyInvoice.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvFromAnyInvoice.ColumnHeadersHeight = 33;
            this.dgvFromAnyInvoice.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column7,
            this.Column8,
            this.Column9,
            this.Column10,
            this.Column11});
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvFromAnyInvoice.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvFromAnyInvoice.EnableHeadersVisualStyles = false;
            this.dgvFromAnyInvoice.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvFromAnyInvoice.Location = new System.Drawing.Point(28, 176);
            this.dgvFromAnyInvoice.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvFromAnyInvoice.Name = "dgvFromAnyInvoice";
            this.dgvFromAnyInvoice.ReadOnly = true;
            this.dgvFromAnyInvoice.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvFromAnyInvoice.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvFromAnyInvoice.RowHeadersDefaultCellStyle = dataGridViewCellStyle7;
            this.dgvFromAnyInvoice.RowHeadersVisible = false;
            this.dgvFromAnyInvoice.RowHeadersWidth = 51;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(120)))), ((int)(((byte)(213)))));
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvFromAnyInvoice.RowsDefaultCellStyle = dataGridViewCellStyle8;
            this.dgvFromAnyInvoice.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFromAnyInvoice.Size = new System.Drawing.Size(13, 12);
            this.dgvFromAnyInvoice.TabIndex = 410;
            this.dgvFromAnyInvoice.Visible = false;
            // 
            // Column7
            // 
            this.Column7.HeaderText = "PurchaseInvoiceID";
            this.Column7.MinimumWidth = 6;
            this.Column7.Name = "Column7";
            this.Column7.ReadOnly = true;
            this.Column7.Width = 150;
            // 
            // Column8
            // 
            this.Column8.HeaderText = "MeasuringUnit";
            this.Column8.MinimumWidth = 6;
            this.Column8.Name = "Column8";
            this.Column8.ReadOnly = true;
            this.Column8.Width = 125;
            // 
            // Column9
            // 
            this.Column9.HeaderText = "Amount";
            this.Column9.MinimumWidth = 6;
            this.Column9.Name = "Column9";
            this.Column9.ReadOnly = true;
            this.Column9.Width = 125;
            // 
            // Column10
            // 
            this.Column10.HeaderText = "SaleID";
            this.Column10.MinimumWidth = 6;
            this.Column10.Name = "Column10";
            this.Column10.ReadOnly = true;
            this.Column10.Width = 125;
            // 
            // Column11
            // 
            this.Column11.HeaderText = "OldOrNew";
            this.Column11.MinimumWidth = 6;
            this.Column11.Name = "Column11";
            this.Column11.ReadOnly = true;
            this.Column11.Width = 125;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "اسم المنتج";
            this.Column1.MinimumWidth = 6;
            this.Column1.Name = "Column1";
            this.Column1.Width = 250;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "وحدة القياس";
            this.Column2.MinimumWidth = 6;
            this.Column2.Name = "Column2";
            this.Column2.Width = 180;
            // 
            // Column3
            // 
            this.Column3.HeaderText = "الكمية";
            this.Column3.MinimumWidth = 6;
            this.Column3.Name = "Column3";
            this.Column3.Width = 160;
            // 
            // Column6
            // 
            this.Column6.HeaderText = "ملاحظات";
            this.Column6.MinimumWidth = 6;
            this.Column6.Name = "Column6";
            this.Column6.Width = 350;
            // 
            // frmTransferringGoodsBetweenWarehouses
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(987, 619);
            this.Controls.Add(this.dgvFromAnyInvoice);
            this.Controls.Add(this.btnAddProduct);
            this.Controls.Add(this.dgvProductList);
            this.Controls.Add(this.cmFromWareHouse);
            this.Controls.Add(this.lbReleaseDate);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtReceivingStatus);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmToWareHouse);
            this.Controls.Add(this.label4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmTransferringGoodsBetweenWarehouses";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmTransferringGoodsBetweenWarehouses_Load);
            this.cmListProducts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvProductList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFromAnyInvoice)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtReceivingStatus;
        private System.Windows.Forms.ComboBox cmToWareHouse;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.Label lbReleaseDate;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmFromWareHouse;
        private System.Windows.Forms.ContextMenuStrip cmListProducts;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteRow;
        private System.Windows.Forms.ToolStripMenuItem ToolChangeMeasuringUnit;
        private System.Windows.Forms.DataGridView dgvProductList;
        private FontAwesome.Sharp.IconButton btnAddProduct;
        private System.Windows.Forms.DataGridView dgvFromAnyInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column7;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column8;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column9;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column10;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column11;
        private System.Windows.Forms.ToolStripMenuItem ToolSelectASpecificExpiryDate;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
    }
}