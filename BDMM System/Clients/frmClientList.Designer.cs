namespace BDMM_System
{
    partial class frmClientList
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmClientList));
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.lblRecordsCount = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cbFilterBy = new System.Windows.Forms.ComboBox();
            this.txtFilterValue = new System.Windows.Forms.TextBox();
            this.cmClient = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.dgvClients = new System.Windows.Forms.DataGridView();
            this.cbClientType = new System.Windows.Forms.ComboBox();
            this.txtPageNumber = new System.Windows.Forms.TextBox();
            this.cbPageOrAll = new System.Windows.Forms.ComboBox();
            this.iconButton1 = new FontAwesome.Sharp.IconButton();
            this.ToolcmCustomerAccountStatementByDetails = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmCustomerAccountStatement = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolClientPurchases = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolAddClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolcmEditClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolDeleteClient = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolShowClientInfo = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolClientListDeleted = new System.Windows.Forms.ToolStripMenuItem();
            this.btnNext = new FontAwesome.Sharp.IconButton();
            this.btnPrevious = new FontAwesome.Sharp.IconButton();
            this.cmClient.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRecordsCount
            // 
            resources.ApplyResources(this.lblRecordsCount, "lblRecordsCount");
            this.lblRecordsCount.Name = "lblRecordsCount";
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.Name = "label2";
            // 
            // cbFilterBy
            // 
            resources.ApplyResources(this.cbFilterBy, "cbFilterBy");
            this.cbFilterBy.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbFilterBy.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbFilterBy.ForeColor = System.Drawing.Color.Black;
            this.cbFilterBy.FormattingEnabled = true;
            this.cbFilterBy.Items.AddRange(new object[] {
            resources.GetString("cbFilterBy.Items"),
            resources.GetString("cbFilterBy.Items1"),
            resources.GetString("cbFilterBy.Items2"),
            resources.GetString("cbFilterBy.Items3"),
            resources.GetString("cbFilterBy.Items4")});
            this.cbFilterBy.Name = "cbFilterBy";
            this.cbFilterBy.SelectedIndexChanged += new System.EventHandler(this.cbFilterBy_SelectedIndexChanged);
            // 
            // txtFilterValue
            // 
            resources.ApplyResources(this.txtFilterValue, "txtFilterValue");
            this.txtFilterValue.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.txtFilterValue.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtFilterValue.Name = "txtFilterValue";
            this.txtFilterValue.TextChanged += new System.EventHandler(this.txtFilterValue_TextChanged);
            this.txtFilterValue.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtFilterValue_KeyPress);
            // 
            // cmClient
            // 
            resources.ApplyResources(this.cmClient, "cmClient");
            this.cmClient.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.cmClient.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolcmCustomerAccountStatementByDetails,
            this.toolStripSeparator4,
            this.ToolcmCustomerAccountStatement,
            this.toolStripSeparator3,
            this.ToolClientPurchases,
            this.toolStripSeparator2,
            this.ToolAddClient,
            this.ToolcmEditClient,
            this.ToolDeleteClient,
            this.ToolShowClientInfo,
            this.toolStripSeparator1,
            this.ToolClientListDeleted});
            this.cmClient.Name = "cmEmployee";
            // 
            // toolStripSeparator4
            // 
            resources.ApplyResources(this.toolStripSeparator4, "toolStripSeparator4");
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            // 
            // toolStripSeparator3
            // 
            resources.ApplyResources(this.toolStripSeparator3, "toolStripSeparator3");
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            // 
            // toolStripSeparator2
            // 
            resources.ApplyResources(this.toolStripSeparator2, "toolStripSeparator2");
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            // 
            // toolStripSeparator1
            // 
            resources.ApplyResources(this.toolStripSeparator1, "toolStripSeparator1");
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            // 
            // dgvClients
            // 
            resources.ApplyResources(this.dgvClients, "dgvClients");
            this.dgvClients.AllowUserToAddRows = false;
            this.dgvClients.AllowUserToDeleteRows = false;
            this.dgvClients.AllowUserToResizeColumns = false;
            this.dgvClients.AllowUserToResizeRows = false;
            this.dgvClients.BackgroundColor = System.Drawing.Color.White;
            this.dgvClients.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvClients.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClients.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvClients.ContextMenuStrip = this.cmClient;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvClients.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvClients.EnableHeadersVisualStyles = false;
            this.dgvClients.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(178)))), ((int)(((byte)(55)))));
            this.dgvClients.Name = "dgvClients";
            this.dgvClients.ReadOnly = true;
            this.dgvClients.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft YaHei", 14F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.GradientActiveCaption;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvClients.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dgvClients.RowHeadersVisible = false;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft YaHei", 10.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.DimGray;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(165)))), ((int)(((byte)(227)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.Black;
            this.dgvClients.RowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvClients.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvClients.DoubleClick += new System.EventHandler(this.dgvClients_DoubleClick);
            this.dgvClients.KeyDown += new System.Windows.Forms.KeyEventHandler(this.dgvClients_KeyDown);
            // 
            // cbClientType
            // 
            resources.ApplyResources(this.cbClientType, "cbClientType");
            this.cbClientType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbClientType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbClientType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbClientType.FormattingEnabled = true;
            this.cbClientType.Items.AddRange(new object[] {
            resources.GetString("cbClientType.Items")});
            this.cbClientType.Name = "cbClientType";
            this.cbClientType.SelectedIndexChanged += new System.EventHandler(this.cbClientType_SelectedIndexChanged);
            // 
            // txtPageNumber
            // 
            resources.ApplyResources(this.txtPageNumber, "txtPageNumber");
            this.txtPageNumber.BackColor = System.Drawing.Color.White;
            this.txtPageNumber.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPageNumber.ForeColor = System.Drawing.Color.Gray;
            this.txtPageNumber.Name = "txtPageNumber";
            this.txtPageNumber.ReadOnly = true;
            // 
            // cbPageOrAll
            // 
            resources.ApplyResources(this.cbPageOrAll, "cbPageOrAll");
            this.cbPageOrAll.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(230)))), ((int)(((byte)(176)))));
            this.cbPageOrAll.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbPageOrAll.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.cbPageOrAll.FormattingEnabled = true;
            this.cbPageOrAll.Items.AddRange(new object[] {
            resources.GetString("cbPageOrAll.Items"),
            resources.GetString("cbPageOrAll.Items1")});
            this.cbPageOrAll.Name = "cbPageOrAll";
            this.cbPageOrAll.SelectedIndexChanged += new System.EventHandler(this.cbPageOrAll_SelectedIndexChanged);
            // 
            // iconButton1
            // 
            resources.ApplyResources(this.iconButton1, "iconButton1");
            this.iconButton1.BackColor = System.Drawing.Color.RoyalBlue;
            this.iconButton1.FlatAppearance.BorderSize = 0;
            this.iconButton1.ForeColor = System.Drawing.Color.White;
            this.iconButton1.IconChar = FontAwesome.Sharp.IconChar.Print;
            this.iconButton1.IconColor = System.Drawing.Color.White;
            this.iconButton1.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.iconButton1.IconSize = 32;
            this.iconButton1.Name = "iconButton1";
            this.iconButton1.UseVisualStyleBackColor = false;
            // 
            // ToolcmCustomerAccountStatementByDetails
            // 
            resources.ApplyResources(this.ToolcmCustomerAccountStatementByDetails, "ToolcmCustomerAccountStatementByDetails");
            this.ToolcmCustomerAccountStatementByDetails.Image = global::BDMM_System.Properties.Resources.AccountStatement;
            this.ToolcmCustomerAccountStatementByDetails.Name = "ToolcmCustomerAccountStatementByDetails";
            this.ToolcmCustomerAccountStatementByDetails.Tag = "2";
            this.ToolcmCustomerAccountStatementByDetails.Click += new System.EventHandler(this.ToolcmCustomerAccountStatementByDetails_Click);
            // 
            // ToolcmCustomerAccountStatement
            // 
            resources.ApplyResources(this.ToolcmCustomerAccountStatement, "ToolcmCustomerAccountStatement");
            this.ToolcmCustomerAccountStatement.Image = global::BDMM_System.Properties.Resources.AccountStatement;
            this.ToolcmCustomerAccountStatement.Name = "ToolcmCustomerAccountStatement";
            this.ToolcmCustomerAccountStatement.Tag = "2";
            this.ToolcmCustomerAccountStatement.Click += new System.EventHandler(this.ToolcmCustomerAccountStatement_Click);
            // 
            // ToolClientPurchases
            // 
            resources.ApplyResources(this.ToolClientPurchases, "ToolClientPurchases");
            this.ToolClientPurchases.Image = global::BDMM_System.Properties.Resources.ClientPurchases;
            this.ToolClientPurchases.Name = "ToolClientPurchases";
            this.ToolClientPurchases.Tag = "2";
            this.ToolClientPurchases.Click += new System.EventHandler(this.ToolClientPurchases_Click);
            // 
            // ToolAddClient
            // 
            resources.ApplyResources(this.ToolAddClient, "ToolAddClient");
            this.ToolAddClient.Image = global::BDMM_System.Properties.Resources.add;
            this.ToolAddClient.Name = "ToolAddClient";
            this.ToolAddClient.Click += new System.EventHandler(this.ToolAddClient_Click);
            // 
            // ToolcmEditClient
            // 
            resources.ApplyResources(this.ToolcmEditClient, "ToolcmEditClient");
            this.ToolcmEditClient.Image = global::BDMM_System.Properties.Resources.pen;
            this.ToolcmEditClient.Name = "ToolcmEditClient";
            this.ToolcmEditClient.Click += new System.EventHandler(this.ToolcmEditClient_Click);
            // 
            // ToolDeleteClient
            // 
            resources.ApplyResources(this.ToolDeleteClient, "ToolDeleteClient");
            this.ToolDeleteClient.Image = global::BDMM_System.Properties.Resources.removeNew;
            this.ToolDeleteClient.Name = "ToolDeleteClient";
            this.ToolDeleteClient.Click += new System.EventHandler(this.ToolDeleteClient_Click);
            // 
            // ToolShowClientInfo
            // 
            resources.ApplyResources(this.ToolShowClientInfo, "ToolShowClientInfo");
            this.ToolShowClientInfo.Image = global::BDMM_System.Properties.Resources.Client;
            this.ToolShowClientInfo.Name = "ToolShowClientInfo";
            this.ToolShowClientInfo.Click += new System.EventHandler(this.ToolShowClientInfo_Click);
            // 
            // ToolClientListDeleted
            // 
            resources.ApplyResources(this.ToolClientListDeleted, "ToolClientListDeleted");
            this.ToolClientListDeleted.Image = global::BDMM_System.Properties.Resources.delete;
            this.ToolClientListDeleted.Name = "ToolClientListDeleted";
            this.ToolClientListDeleted.Click += new System.EventHandler(this.ToolClientListDeleted_Click);
            // 
            // btnNext
            // 
            resources.ApplyResources(this.btnNext, "btnNext");
            this.btnNext.BackColor = System.Drawing.Color.SteelBlue;
            this.btnNext.FlatAppearance.BorderSize = 0;
            this.btnNext.ForeColor = System.Drawing.Color.White;
            this.btnNext.IconChar = FontAwesome.Sharp.IconChar.ArrowLeft;
            this.btnNext.IconColor = System.Drawing.Color.White;
            this.btnNext.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnNext.IconSize = 25;
            this.btnNext.Name = "btnNext";
            this.btnNext.UseVisualStyleBackColor = false;
            this.btnNext.Click += new System.EventHandler(this.btnNext_Click);
            // 
            // btnPrevious
            // 
            resources.ApplyResources(this.btnPrevious, "btnPrevious");
            this.btnPrevious.BackColor = System.Drawing.Color.SteelBlue;
            this.btnPrevious.FlatAppearance.BorderSize = 0;
            this.btnPrevious.ForeColor = System.Drawing.Color.White;
            this.btnPrevious.IconChar = FontAwesome.Sharp.IconChar.ArrowRight;
            this.btnPrevious.IconColor = System.Drawing.Color.White;
            this.btnPrevious.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevious.IconSize = 25;
            this.btnPrevious.Name = "btnPrevious";
            this.btnPrevious.UseVisualStyleBackColor = false;
            this.btnPrevious.Click += new System.EventHandler(this.btnPrevious_Click);
            // 
            // frmClientList
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.iconButton1);
            this.Controls.Add(this.cbPageOrAll);
            this.Controls.Add(this.txtPageNumber);
            this.Controls.Add(this.btnNext);
            this.Controls.Add(this.btnPrevious);
            this.Controls.Add(this.cbClientType);
            this.Controls.Add(this.dgvClients);
            this.Controls.Add(this.lblRecordsCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cbFilterBy);
            this.Controls.Add(this.txtFilterValue);
            this.Name = "frmClientList";
            this.Load += new System.EventHandler(this.frmClientList_Load);
            this.cmClient.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvClients)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRecordsCount;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cbFilterBy;
        private System.Windows.Forms.TextBox txtFilterValue;
        private System.Windows.Forms.ContextMenuStrip cmClient;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatement;
        private System.Windows.Forms.ToolStripMenuItem ToolAddClient;
        private System.Windows.Forms.ToolStripMenuItem ToolcmEditClient;
        private System.Windows.Forms.ToolStripMenuItem ToolDeleteClient;
        private System.Windows.Forms.DataGridView dgvClients;
        private System.Windows.Forms.ToolStripMenuItem ToolShowClientInfo;
        private System.Windows.Forms.ComboBox cbClientType;
        private System.Windows.Forms.TextBox txtPageNumber;
        private FontAwesome.Sharp.IconButton btnNext;
        private FontAwesome.Sharp.IconButton btnPrevious;
        private System.Windows.Forms.ComboBox cbPageOrAll;
        private System.Windows.Forms.ToolStripMenuItem ToolClientListDeleted;
        private System.Windows.Forms.ToolStripMenuItem ToolClientPurchases;
        private System.Windows.Forms.ToolStripMenuItem ToolcmCustomerAccountStatementByDetails;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private FontAwesome.Sharp.IconButton iconButton1;
    }
}