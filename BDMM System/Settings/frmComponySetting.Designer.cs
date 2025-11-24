namespace BDMM_System
{
    partial class frmComponySetting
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
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.cmlanguage = new System.Windows.Forms.ComboBox();
            this.llRemoveLogoImage = new System.Windows.Forms.LinkLabel();
            this.llRemoveLogoText = new System.Windows.Forms.LinkLabel();
            this.llEditLogoText = new System.Windows.Forms.LinkLabel();
            this.pbLogoText = new System.Windows.Forms.PictureBox();
            this.lbLogoText = new System.Windows.Forms.Label();
            this.lbLogoImage = new System.Windows.Forms.Label();
            this.llEditLogoImage = new System.Windows.Forms.LinkLabel();
            this.pbLogoImage = new System.Windows.Forms.PictureBox();
            this.btnGetBackupPath = new FontAwesome.Sharp.IconButton();
            this.txtBackupPath = new System.Windows.Forms.TextBox();
            this.lbBackupPath = new System.Windows.Forms.Label();
            this.lbMessageSale = new System.Windows.Forms.Label();
            this.lbMessageTax = new System.Windows.Forms.Label();
            this.lbPercent = new System.Windows.Forms.TextBox();
            this.btnSave = new FontAwesome.Sharp.IconButton();
            this.lbTitle = new System.Windows.Forms.Label();
            this.lblbMaximumTimeToReturnTheGoodsDay = new System.Windows.Forms.TextBox();
            this.lbMaximumTimeToReturnTheGoods = new System.Windows.Forms.Label();
            this.txtMaximumTmeToReturnTheGoods = new System.Windows.Forms.TextBox();
            this.lbPercentTax = new System.Windows.Forms.Label();
            this.txtPercentTax = new System.Windows.Forms.TextBox();
            this.txtTaxNumber = new System.Windows.Forms.TextBox();
            this.lbTaxNumber = new System.Windows.Forms.Label();
            this.txtCommercialRegistrationNumber = new System.Windows.Forms.TextBox();
            this.lbCommercialRegistrationNumber = new System.Windows.Forms.Label();
            this.txtFax = new System.Windows.Forms.TextBox();
            this.lbNumFax = new System.Windows.Forms.Label();
            this.txtMainTitle = new System.Windows.Forms.TextBox();
            this.lbMainAddress = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lbEmail = new System.Windows.Forms.Label();
            this.txtCompanyPhoneNumber = new System.Windows.Forms.TextBox();
            this.lbPhoneNumber = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lbHeaderNameCompany = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoText)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoImage)).BeginInit();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.FileName = "openFileDialog1";
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.label1.Location = new System.Drawing.Point(264, 202);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(67, 45);
            this.label1.TabIndex = 450;
            this.label1.Text = "اللغة";
            // 
            // cmlanguage
            // 
            this.cmlanguage.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.cmlanguage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cmlanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmlanguage.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cmlanguage.Font = new System.Drawing.Font("Myanmar Text", 10.25F);
            this.cmlanguage.FormattingEnabled = true;
            this.cmlanguage.Items.AddRange(new object[] {
            "English",
            "العربية"});
            this.cmlanguage.Location = new System.Drawing.Point(103, 202);
            this.cmlanguage.Name = "cmlanguage";
            this.cmlanguage.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.cmlanguage.Size = new System.Drawing.Size(124, 38);
            this.cmlanguage.TabIndex = 449;
            // 
            // llRemoveLogoImage
            // 
            this.llRemoveLogoImage.AutoSize = true;
            this.llRemoveLogoImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.llRemoveLogoImage.Location = new System.Drawing.Point(72, 250);
            this.llRemoveLogoImage.Name = "llRemoveLogoImage";
            this.llRemoveLogoImage.Size = new System.Drawing.Size(76, 22);
            this.llRemoveLogoImage.TabIndex = 358;
            this.llRemoveLogoImage.TabStop = true;
            this.llRemoveLogoImage.Text = "Remove";
            this.llRemoveLogoImage.Visible = false;
            this.llRemoveLogoImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llRemoveLogoImage_LinkClicked);
            // 
            // llRemoveLogoText
            // 
            this.llRemoveLogoText.AutoSize = true;
            this.llRemoveLogoText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.25F);
            this.llRemoveLogoText.Location = new System.Drawing.Point(373, 505);
            this.llRemoveLogoText.Name = "llRemoveLogoText";
            this.llRemoveLogoText.Size = new System.Drawing.Size(76, 22);
            this.llRemoveLogoText.TabIndex = 357;
            this.llRemoveLogoText.TabStop = true;
            this.llRemoveLogoText.Text = "Remove";
            this.llRemoveLogoText.Visible = false;
            this.llRemoveLogoText.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llRemoveLogoText_LinkClicked);
            // 
            // llEditLogoText
            // 
            this.llEditLogoText.AutoSize = true;
            this.llEditLogoText.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.75F);
            this.llEditLogoText.Location = new System.Drawing.Point(359, 480);
            this.llEditLogoText.Name = "llEditLogoText";
            this.llEditLogoText.Size = new System.Drawing.Size(120, 22);
            this.llEditLogoText.TabIndex = 356;
            this.llEditLogoText.TabStop = true;
            this.llEditLogoText.Text = "Edit Logo text";
            this.llEditLogoText.Visible = false;
            this.llEditLogoText.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llEditLogoText_LinkClicked);
            // 
            // pbLogoText
            // 
            this.pbLogoText.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbLogoText.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbLogoText.InitialImage = null;
            this.pbLogoText.Location = new System.Drawing.Point(325, 308);
            this.pbLogoText.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbLogoText.Name = "pbLogoText";
            this.pbLogoText.Size = new System.Drawing.Size(169, 167);
            this.pbLogoText.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogoText.TabIndex = 355;
            this.pbLogoText.TabStop = false;
            this.pbLogoText.Visible = false;
            // 
            // lbLogoText
            // 
            this.lbLogoText.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbLogoText.AutoSize = true;
            this.lbLogoText.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.lbLogoText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbLogoText.Location = new System.Drawing.Point(279, 261);
            this.lbLogoText.Name = "lbLogoText";
            this.lbLogoText.Size = new System.Drawing.Size(137, 45);
            this.lbLogoText.TabIndex = 354;
            this.lbLogoText.Text = "صورة اضافية";
            this.lbLogoText.Visible = false;
            // 
            // lbLogoImage
            // 
            this.lbLogoImage.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbLogoImage.AutoSize = true;
            this.lbLogoImage.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.lbLogoImage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbLogoImage.Location = new System.Drawing.Point(42, 8);
            this.lbLogoImage.Name = "lbLogoImage";
            this.lbLogoImage.Size = new System.Drawing.Size(132, 45);
            this.lbLogoImage.TabIndex = 353;
            this.lbLogoImage.Text = "شعار الشركة";
            this.lbLogoImage.Visible = false;
            // 
            // llEditLogoImage
            // 
            this.llEditLogoImage.AutoSize = true;
            this.llEditLogoImage.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.75F);
            this.llEditLogoImage.Location = new System.Drawing.Point(46, 225);
            this.llEditLogoImage.Name = "llEditLogoImage";
            this.llEditLogoImage.Size = new System.Drawing.Size(139, 22);
            this.llEditLogoImage.TabIndex = 352;
            this.llEditLogoImage.TabStop = true;
            this.llEditLogoImage.Text = "Edit Logo image";
            this.llEditLogoImage.Visible = false;
            this.llEditLogoImage.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.llEditLogoImage_LinkClicked);
            // 
            // pbLogoImage
            // 
            this.pbLogoImage.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbLogoImage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbLogoImage.InitialImage = null;
            this.pbLogoImage.Location = new System.Drawing.Point(28, 53);
            this.pbLogoImage.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.pbLogoImage.Name = "pbLogoImage";
            this.pbLogoImage.Size = new System.Drawing.Size(169, 167);
            this.pbLogoImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbLogoImage.TabIndex = 351;
            this.pbLogoImage.TabStop = false;
            this.pbLogoImage.Visible = false;
            // 
            // btnGetBackupPath
            // 
            this.btnGetBackupPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnGetBackupPath.BackColor = System.Drawing.Color.DarkBlue;
            this.btnGetBackupPath.Cursor = System.Windows.Forms.Cursors.WaitCursor;
            this.btnGetBackupPath.FlatAppearance.BorderSize = 0;
            this.btnGetBackupPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGetBackupPath.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.btnGetBackupPath.ForeColor = System.Drawing.Color.White;
            this.btnGetBackupPath.IconChar = FontAwesome.Sharp.IconChar.MagnifyingGlass;
            this.btnGetBackupPath.IconColor = System.Drawing.Color.White;
            this.btnGetBackupPath.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnGetBackupPath.IconSize = 25;
            this.btnGetBackupPath.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnGetBackupPath.Location = new System.Drawing.Point(564, 500);
            this.btnGetBackupPath.Name = "btnGetBackupPath";
            this.btnGetBackupPath.Size = new System.Drawing.Size(31, 28);
            this.btnGetBackupPath.TabIndex = 348;
            this.btnGetBackupPath.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnGetBackupPath.UseVisualStyleBackColor = false;
            this.btnGetBackupPath.UseWaitCursor = true;
            this.btnGetBackupPath.Visible = false;
            this.btnGetBackupPath.Click += new System.EventHandler(this.btnGetBackupPath_Click);
            // 
            // txtBackupPath
            // 
            this.txtBackupPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtBackupPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtBackupPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtBackupPath.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F);
            this.txtBackupPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.txtBackupPath.Location = new System.Drawing.Point(602, 501);
            this.txtBackupPath.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtBackupPath.MaxLength = 150;
            this.txtBackupPath.Multiline = true;
            this.txtBackupPath.Name = "txtBackupPath";
            this.txtBackupPath.ReadOnly = true;
            this.txtBackupPath.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtBackupPath.Size = new System.Drawing.Size(264, 27);
            this.txtBackupPath.TabIndex = 9;
            this.txtBackupPath.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtBackupPath.Visible = false;
            // 
            // lbBackupPath
            // 
            this.lbBackupPath.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbBackupPath.AutoSize = true;
            this.lbBackupPath.Font = new System.Drawing.Font("Microsoft Uighur", 16.75F, System.Drawing.FontStyle.Bold);
            this.lbBackupPath.ForeColor = System.Drawing.Color.DimGray;
            this.lbBackupPath.Location = new System.Drawing.Point(875, 486);
            this.lbBackupPath.Name = "lbBackupPath";
            this.lbBackupPath.Size = new System.Drawing.Size(153, 68);
            this.lbBackupPath.TabIndex = 347;
            this.lbBackupPath.Text = "مكان تخزين النسخة\r\n الاحتياطية";
            this.lbBackupPath.Visible = false;
            // 
            // lbMessageSale
            // 
            this.lbMessageSale.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMessageSale.AutoSize = true;
            this.lbMessageSale.Font = new System.Drawing.Font("Microsoft Uighur", 14F, System.Drawing.FontStyle.Bold);
            this.lbMessageSale.ForeColor = System.Drawing.Color.Gray;
            this.lbMessageSale.Location = new System.Drawing.Point(175, 155);
            this.lbMessageSale.Name = "lbMessageSale";
            this.lbMessageSale.Size = new System.Drawing.Size(83, 31);
            this.lbMessageSale.TabIndex = 345;
            this.lbMessageSale.Text = "(للمبيعات)";
            this.lbMessageSale.Visible = false;
            // 
            // lbMessageTax
            // 
            this.lbMessageTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMessageTax.AutoSize = true;
            this.lbMessageTax.Font = new System.Drawing.Font("Microsoft Uighur", 14F, System.Drawing.FontStyle.Bold);
            this.lbMessageTax.ForeColor = System.Drawing.Color.Gray;
            this.lbMessageTax.Location = new System.Drawing.Point(220, 90);
            this.lbMessageTax.Name = "lbMessageTax";
            this.lbMessageTax.Size = new System.Drawing.Size(129, 31);
            this.lbMessageTax.TabIndex = 344;
            this.lbMessageTax.Text = "(للعملاء الضريبين)";
            this.lbMessageTax.Visible = false;
            // 
            // lbPercent
            // 
            this.lbPercent.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbPercent.BackColor = System.Drawing.Color.White;
            this.lbPercent.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbPercent.Enabled = false;
            this.lbPercent.Font = new System.Drawing.Font("Microsoft Uighur", 18.75F, System.Drawing.FontStyle.Bold);
            this.lbPercent.ForeColor = System.Drawing.Color.Brown;
            this.lbPercent.Location = new System.Drawing.Point(60, 91);
            this.lbPercent.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lbPercent.MaxLength = 2;
            this.lbPercent.Multiline = true;
            this.lbPercent.Name = "lbPercent";
            this.lbPercent.Size = new System.Drawing.Size(41, 29);
            this.lbPercent.TabIndex = 343;
            this.lbPercent.Text = "%";
            this.lbPercent.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lbPercent.Visible = false;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(159)))), ((int)(((byte)(118)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IconChar = FontAwesome.Sharp.IconChar.HardDrive;
            this.btnSave.IconColor = System.Drawing.Color.White;
            this.btnSave.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnSave.IconSize = 30;
            this.btnSave.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSave.Location = new System.Drawing.Point(134, 547);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(106, 39);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "حفظ";
            this.btnSave.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Visible = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lbTitle
            // 
            this.lbTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTitle.AutoSize = true;
            this.lbTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 24F, System.Drawing.FontStyle.Bold);
            this.lbTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbTitle.Location = new System.Drawing.Point(354, 18);
            this.lbTitle.Name = "lbTitle";
            this.lbTitle.Size = new System.Drawing.Size(404, 46);
            this.lbTitle.TabIndex = 338;
            this.lbTitle.Text = "معلومات واعدادات الشركة ";
            this.lbTitle.Visible = false;
            // 
            // lblbMaximumTimeToReturnTheGoodsDay
            // 
            this.lblbMaximumTimeToReturnTheGoodsDay.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblbMaximumTimeToReturnTheGoodsDay.BackColor = System.Drawing.Color.White;
            this.lblbMaximumTimeToReturnTheGoodsDay.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lblbMaximumTimeToReturnTheGoodsDay.Enabled = false;
            this.lblbMaximumTimeToReturnTheGoodsDay.Font = new System.Drawing.Font("Microsoft Uighur", 15.75F, System.Drawing.FontStyle.Bold);
            this.lblbMaximumTimeToReturnTheGoodsDay.ForeColor = System.Drawing.Color.DimGray;
            this.lblbMaximumTimeToReturnTheGoodsDay.Location = new System.Drawing.Point(60, 152);
            this.lblbMaximumTimeToReturnTheGoodsDay.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.lblbMaximumTimeToReturnTheGoodsDay.MaxLength = 5;
            this.lblbMaximumTimeToReturnTheGoodsDay.Multiline = true;
            this.lblbMaximumTimeToReturnTheGoodsDay.Name = "lblbMaximumTimeToReturnTheGoodsDay";
            this.lblbMaximumTimeToReturnTheGoodsDay.Size = new System.Drawing.Size(41, 29);
            this.lblbMaximumTimeToReturnTheGoodsDay.TabIndex = 332;
            this.lblbMaximumTimeToReturnTheGoodsDay.Text = "يوم";
            this.lblbMaximumTimeToReturnTheGoodsDay.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.lblbMaximumTimeToReturnTheGoodsDay.Visible = false;
            // 
            // lbMaximumTimeToReturnTheGoods
            // 
            this.lbMaximumTimeToReturnTheGoods.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMaximumTimeToReturnTheGoods.AutoSize = true;
            this.lbMaximumTimeToReturnTheGoods.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.lbMaximumTimeToReturnTheGoods.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbMaximumTimeToReturnTheGoods.Location = new System.Drawing.Point(256, 149);
            this.lbMaximumTimeToReturnTheGoods.Name = "lbMaximumTimeToReturnTheGoods";
            this.lbMaximumTimeToReturnTheGoods.Size = new System.Drawing.Size(252, 45);
            this.lbMaximumTimeToReturnTheGoods.TabIndex = 331;
            this.lbMaximumTimeToReturnTheGoods.Text = "اقصى مدة لارجاع البضاعة";
            this.lbMaximumTimeToReturnTheGoods.Visible = false;
            // 
            // txtMaximumTmeToReturnTheGoods
            // 
            this.txtMaximumTmeToReturnTheGoods.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMaximumTmeToReturnTheGoods.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtMaximumTmeToReturnTheGoods.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMaximumTmeToReturnTheGoods.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaximumTmeToReturnTheGoods.ForeColor = System.Drawing.Color.Gray;
            this.txtMaximumTmeToReturnTheGoods.Location = new System.Drawing.Point(109, 153);
            this.txtMaximumTmeToReturnTheGoods.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMaximumTmeToReturnTheGoods.MaxLength = 3;
            this.txtMaximumTmeToReturnTheGoods.Multiline = true;
            this.txtMaximumTmeToReturnTheGoods.Name = "txtMaximumTmeToReturnTheGoods";
            this.txtMaximumTmeToReturnTheGoods.Size = new System.Drawing.Size(59, 29);
            this.txtMaximumTmeToReturnTheGoods.TabIndex = 8;
            this.txtMaximumTmeToReturnTheGoods.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMaximumTmeToReturnTheGoods.Visible = false;
            this.txtMaximumTmeToReturnTheGoods.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMaximumTmeToReturnTheGoods_KeyPress);
            // 
            // lbPercentTax
            // 
            this.lbPercentTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbPercentTax.AutoSize = true;
            this.lbPercentTax.Font = new System.Drawing.Font("Microsoft Uighur", 22F, System.Drawing.FontStyle.Bold);
            this.lbPercentTax.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.lbPercentTax.Location = new System.Drawing.Point(354, 79);
            this.lbPercentTax.Name = "lbPercentTax";
            this.lbPercentTax.Size = new System.Drawing.Size(140, 45);
            this.lbPercentTax.TabIndex = 329;
            this.lbPercentTax.Text = "نسبة الضريبة";
            this.lbPercentTax.Visible = false;
            // 
            // txtPercentTax
            // 
            this.txtPercentTax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtPercentTax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtPercentTax.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPercentTax.Font = new System.Drawing.Font("Microsoft YaHei", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPercentTax.ForeColor = System.Drawing.Color.Gray;
            this.txtPercentTax.Location = new System.Drawing.Point(109, 89);
            this.txtPercentTax.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtPercentTax.MaxLength = 3;
            this.txtPercentTax.Multiline = true;
            this.txtPercentTax.Name = "txtPercentTax";
            this.txtPercentTax.Size = new System.Drawing.Size(59, 29);
            this.txtPercentTax.TabIndex = 7;
            this.txtPercentTax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPercentTax.Visible = false;
            this.txtPercentTax.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtMaximumTmeToReturnTheGoods_KeyPress);
            // 
            // txtTaxNumber
            // 
            this.txtTaxNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtTaxNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtTaxNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtTaxNumber.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtTaxNumber.Location = new System.Drawing.Point(601, 447);
            this.txtTaxNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTaxNumber.MaxLength = 150;
            this.txtTaxNumber.Multiline = true;
            this.txtTaxNumber.Name = "txtTaxNumber";
            this.txtTaxNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtTaxNumber.Size = new System.Drawing.Size(265, 28);
            this.txtTaxNumber.TabIndex = 6;
            this.txtTaxNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtTaxNumber.Visible = false;
            // 
            // lbTaxNumber
            // 
            this.lbTaxNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbTaxNumber.AutoSize = true;
            this.lbTaxNumber.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbTaxNumber.ForeColor = System.Drawing.Color.DimGray;
            this.lbTaxNumber.Location = new System.Drawing.Point(870, 445);
            this.lbTaxNumber.Name = "lbTaxNumber";
            this.lbTaxNumber.Size = new System.Drawing.Size(118, 37);
            this.lbTaxNumber.TabIndex = 326;
            this.lbTaxNumber.Text = "الرقم الضريبي";
            this.lbTaxNumber.Visible = false;
            // 
            // txtCommercialRegistrationNumber
            // 
            this.txtCommercialRegistrationNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCommercialRegistrationNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCommercialRegistrationNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCommercialRegistrationNumber.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtCommercialRegistrationNumber.Location = new System.Drawing.Point(602, 394);
            this.txtCommercialRegistrationNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCommercialRegistrationNumber.MaxLength = 150;
            this.txtCommercialRegistrationNumber.Multiline = true;
            this.txtCommercialRegistrationNumber.Name = "txtCommercialRegistrationNumber";
            this.txtCommercialRegistrationNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCommercialRegistrationNumber.Size = new System.Drawing.Size(265, 28);
            this.txtCommercialRegistrationNumber.TabIndex = 5;
            this.txtCommercialRegistrationNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCommercialRegistrationNumber.Visible = false;
            // 
            // lbCommercialRegistrationNumber
            // 
            this.lbCommercialRegistrationNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbCommercialRegistrationNumber.AutoSize = true;
            this.lbCommercialRegistrationNumber.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbCommercialRegistrationNumber.ForeColor = System.Drawing.Color.DimGray;
            this.lbCommercialRegistrationNumber.Location = new System.Drawing.Point(870, 393);
            this.lbCommercialRegistrationNumber.Name = "lbCommercialRegistrationNumber";
            this.lbCommercialRegistrationNumber.Size = new System.Drawing.Size(161, 37);
            this.lbCommercialRegistrationNumber.TabIndex = 324;
            this.lbCommercialRegistrationNumber.Text = "رقم السجل التجاري";
            this.lbCommercialRegistrationNumber.Visible = false;
            // 
            // txtFax
            // 
            this.txtFax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtFax.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFax.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFax.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtFax.Location = new System.Drawing.Point(602, 333);
            this.txtFax.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtFax.MaxLength = 150;
            this.txtFax.Multiline = true;
            this.txtFax.Name = "txtFax";
            this.txtFax.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtFax.Size = new System.Drawing.Size(265, 28);
            this.txtFax.TabIndex = 4;
            this.txtFax.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtFax.Visible = false;
            // 
            // lbNumFax
            // 
            this.lbNumFax.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbNumFax.AutoSize = true;
            this.lbNumFax.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbNumFax.ForeColor = System.Drawing.Color.DimGray;
            this.lbNumFax.Location = new System.Drawing.Point(871, 331);
            this.lbNumFax.Name = "lbNumFax";
            this.lbNumFax.Size = new System.Drawing.Size(101, 37);
            this.lbNumFax.TabIndex = 322;
            this.lbNumFax.Text = "رقم الفاكس";
            this.lbNumFax.Visible = false;
            // 
            // txtMainTitle
            // 
            this.txtMainTitle.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtMainTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtMainTitle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtMainTitle.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtMainTitle.Location = new System.Drawing.Point(602, 272);
            this.txtMainTitle.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMainTitle.MaxLength = 150;
            this.txtMainTitle.Multiline = true;
            this.txtMainTitle.Name = "txtMainTitle";
            this.txtMainTitle.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtMainTitle.Size = new System.Drawing.Size(265, 28);
            this.txtMainTitle.TabIndex = 3;
            this.txtMainTitle.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMainTitle.Visible = false;
            // 
            // lbMainAddress
            // 
            this.lbMainAddress.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbMainAddress.AutoSize = true;
            this.lbMainAddress.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbMainAddress.ForeColor = System.Drawing.Color.DimGray;
            this.lbMainAddress.Location = new System.Drawing.Point(871, 270);
            this.lbMainAddress.Name = "lbMainAddress";
            this.lbMainAddress.Size = new System.Drawing.Size(135, 37);
            this.lbMainAddress.TabIndex = 320;
            this.lbMainAddress.Text = "العنوان الرئيسي";
            this.lbMainAddress.Visible = false;
            // 
            // txtEmail
            // 
            this.txtEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtEmail.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtEmail.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtEmail.Location = new System.Drawing.Point(602, 212);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtEmail.MaxLength = 150;
            this.txtEmail.Multiline = true;
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtEmail.Size = new System.Drawing.Size(265, 28);
            this.txtEmail.TabIndex = 2;
            this.txtEmail.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtEmail.Visible = false;
            // 
            // lbEmail
            // 
            this.lbEmail.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbEmail.AutoSize = true;
            this.lbEmail.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbEmail.ForeColor = System.Drawing.Color.DimGray;
            this.lbEmail.Location = new System.Drawing.Point(871, 210);
            this.lbEmail.Name = "lbEmail";
            this.lbEmail.Size = new System.Drawing.Size(140, 37);
            this.lbEmail.TabIndex = 318;
            this.lbEmail.Text = "البريد الالكتروني";
            this.lbEmail.Visible = false;
            // 
            // txtCompanyPhoneNumber
            // 
            this.txtCompanyPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCompanyPhoneNumber.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCompanyPhoneNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCompanyPhoneNumber.Font = new System.Drawing.Font("Microsoft YaHei", 13.25F);
            this.txtCompanyPhoneNumber.Location = new System.Drawing.Point(601, 155);
            this.txtCompanyPhoneNumber.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCompanyPhoneNumber.MaxLength = 150;
            this.txtCompanyPhoneNumber.Multiline = true;
            this.txtCompanyPhoneNumber.Name = "txtCompanyPhoneNumber";
            this.txtCompanyPhoneNumber.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCompanyPhoneNumber.Size = new System.Drawing.Size(265, 28);
            this.txtCompanyPhoneNumber.TabIndex = 1;
            this.txtCompanyPhoneNumber.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCompanyPhoneNumber.Visible = false;
            // 
            // lbPhoneNumber
            // 
            this.lbPhoneNumber.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbPhoneNumber.AutoSize = true;
            this.lbPhoneNumber.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbPhoneNumber.ForeColor = System.Drawing.Color.DimGray;
            this.lbPhoneNumber.Location = new System.Drawing.Point(870, 153);
            this.lbPhoneNumber.Name = "lbPhoneNumber";
            this.lbPhoneNumber.Size = new System.Drawing.Size(97, 37);
            this.lbPhoneNumber.TabIndex = 316;
            this.lbPhoneNumber.Text = "رقم الهاتف";
            this.lbPhoneNumber.Visible = false;
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.txtCompanyName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtCompanyName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtCompanyName.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.txtCompanyName.Location = new System.Drawing.Point(601, 92);
            this.txtCompanyName.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtCompanyName.MaxLength = 150;
            this.txtCompanyName.Multiline = true;
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.txtCompanyName.Size = new System.Drawing.Size(265, 28);
            this.txtCompanyName.TabIndex = 0;
            this.txtCompanyName.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtCompanyName.Visible = false;
            // 
            // lbHeaderNameCompany
            // 
            this.lbHeaderNameCompany.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lbHeaderNameCompany.AutoSize = true;
            this.lbHeaderNameCompany.Font = new System.Drawing.Font("Microsoft Uighur", 17.75F, System.Drawing.FontStyle.Bold);
            this.lbHeaderNameCompany.ForeColor = System.Drawing.Color.DimGray;
            this.lbHeaderNameCompany.Location = new System.Drawing.Point(870, 91);
            this.lbHeaderNameCompany.Name = "lbHeaderNameCompany";
            this.lbHeaderNameCompany.Size = new System.Drawing.Size(101, 37);
            this.lbHeaderNameCompany.TabIndex = 314;
            this.lbHeaderNameCompany.Text = "اسم الشركة";
            this.lbHeaderNameCompany.Visible = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lbLogoImage);
            this.panel1.Controls.Add(this.pbLogoImage);
            this.panel1.Controls.Add(this.llEditLogoImage);
            this.panel1.Controls.Add(this.llRemoveLogoImage);
            this.panel1.Location = new System.Drawing.Point(52, 257);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(221, 284);
            this.panel1.TabIndex = 451;
            // 
            // frmComponySetting
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1008, 594);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmlanguage);
            this.Controls.Add(this.llRemoveLogoText);
            this.Controls.Add(this.llEditLogoText);
            this.Controls.Add(this.pbLogoText);
            this.Controls.Add(this.lbLogoText);
            this.Controls.Add(this.btnGetBackupPath);
            this.Controls.Add(this.txtBackupPath);
            this.Controls.Add(this.lbBackupPath);
            this.Controls.Add(this.lbMessageSale);
            this.Controls.Add(this.lbMessageTax);
            this.Controls.Add(this.lbPercent);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.lbTitle);
            this.Controls.Add(this.lblbMaximumTimeToReturnTheGoodsDay);
            this.Controls.Add(this.lbMaximumTimeToReturnTheGoods);
            this.Controls.Add(this.txtMaximumTmeToReturnTheGoods);
            this.Controls.Add(this.lbPercentTax);
            this.Controls.Add(this.txtPercentTax);
            this.Controls.Add(this.txtTaxNumber);
            this.Controls.Add(this.lbTaxNumber);
            this.Controls.Add(this.txtCommercialRegistrationNumber);
            this.Controls.Add(this.lbCommercialRegistrationNumber);
            this.Controls.Add(this.txtFax);
            this.Controls.Add(this.lbNumFax);
            this.Controls.Add(this.txtMainTitle);
            this.Controls.Add(this.lbMainAddress);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.lbEmail);
            this.Controls.Add(this.txtCompanyPhoneNumber);
            this.Controls.Add(this.lbPhoneNumber);
            this.Controls.Add(this.txtCompanyName);
            this.Controls.Add(this.lbHeaderNameCompany);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmComponySetting";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmComponySetting_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoText)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pbLogoImage)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lbHeaderNameCompany;
        private System.Windows.Forms.TextBox txtCompanyPhoneNumber;
        private System.Windows.Forms.Label lbPhoneNumber;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lbEmail;
        private System.Windows.Forms.TextBox txtMainTitle;
        private System.Windows.Forms.Label lbMainAddress;
        private System.Windows.Forms.TextBox txtFax;
        private System.Windows.Forms.Label lbNumFax;
        private System.Windows.Forms.TextBox txtCommercialRegistrationNumber;
        private System.Windows.Forms.TextBox txtTaxNumber;
        private System.Windows.Forms.Label lbTaxNumber;
        private System.Windows.Forms.TextBox txtPercentTax;
        private System.Windows.Forms.Label lbPercentTax;
        private System.Windows.Forms.Label lbMaximumTimeToReturnTheGoods;
        private System.Windows.Forms.TextBox lblbMaximumTimeToReturnTheGoodsDay;
        private System.Windows.Forms.Label lbTitle;
        private FontAwesome.Sharp.IconButton btnSave;
        private System.Windows.Forms.TextBox txtMaximumTmeToReturnTheGoods;
        private System.Windows.Forms.Label lbCommercialRegistrationNumber;
        private System.Windows.Forms.TextBox lbPercent;
        private System.Windows.Forms.Label lbMessageTax;
        private System.Windows.Forms.Label lbMessageSale;
        private System.Windows.Forms.TextBox txtBackupPath;
        private System.Windows.Forms.Label lbBackupPath;
        private FontAwesome.Sharp.IconButton btnGetBackupPath;
        private System.Windows.Forms.LinkLabel llEditLogoImage;
        private System.Windows.Forms.PictureBox pbLogoImage;
        private System.Windows.Forms.Label lbLogoImage;
        private System.Windows.Forms.Label lbLogoText;
        private System.Windows.Forms.LinkLabel llEditLogoText;
        private System.Windows.Forms.PictureBox pbLogoText;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.LinkLabel llRemoveLogoText;
        private System.Windows.Forms.LinkLabel llRemoveLogoImage;
        private System.Windows.Forms.ComboBox cmlanguage;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
    }
}