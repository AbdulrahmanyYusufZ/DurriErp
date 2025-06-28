namespace BDMM_System
{
    partial class frmMainTreasurys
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
            this.btnListTreasurys = new FontAwesome.Sharp.IconButton();
            this.btnPrevioustransactionsCashing = new FontAwesome.Sharp.IconButton();
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnCashPayment = new FontAwesome.Sharp.IconButton();
            this.btnReceiveCash = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // btnListTreasurys
            // 
            this.btnListTreasurys.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListTreasurys.FlatAppearance.BorderSize = 0;
            this.btnListTreasurys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListTreasurys.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnListTreasurys.ForeColor = System.Drawing.Color.White;
            this.btnListTreasurys.IconChar = FontAwesome.Sharp.IconChar.LayerGroup;
            this.btnListTreasurys.IconColor = System.Drawing.Color.White;
            this.btnListTreasurys.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListTreasurys.IconSize = 42;
            this.btnListTreasurys.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListTreasurys.Location = new System.Drawing.Point(627, 3);
            this.btnListTreasurys.Name = "btnListTreasurys";
            this.btnListTreasurys.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListTreasurys.Size = new System.Drawing.Size(144, 49);
            this.btnListTreasurys.TabIndex = 9;
            this.btnListTreasurys.Text = "قائمة الخزائن";
            this.btnListTreasurys.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListTreasurys.UseVisualStyleBackColor = false;
            this.btnListTreasurys.Click += new System.EventHandler(this.btnListTreasurys_Click);
            // 
            // btnPrevioustransactionsCashing
            // 
            this.btnPrevioustransactionsCashing.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnPrevioustransactionsCashing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPrevioustransactionsCashing.FlatAppearance.BorderSize = 0;
            this.btnPrevioustransactionsCashing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrevioustransactionsCashing.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.btnPrevioustransactionsCashing.ForeColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsCashing.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.btnPrevioustransactionsCashing.IconColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsCashing.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevioustransactionsCashing.IconSize = 42;
            this.btnPrevioustransactionsCashing.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnPrevioustransactionsCashing.Location = new System.Drawing.Point(347, 3);
            this.btnPrevioustransactionsCashing.Name = "btnPrevioustransactionsCashing";
            this.btnPrevioustransactionsCashing.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnPrevioustransactionsCashing.Size = new System.Drawing.Size(157, 49);
            this.btnPrevioustransactionsCashing.TabIndex = 8;
            this.btnPrevioustransactionsCashing.Text = "   المعاملات السابقة";
            this.btnPrevioustransactionsCashing.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnPrevioustransactionsCashing.UseVisualStyleBackColor = false;
            this.btnPrevioustransactionsCashing.Click += new System.EventHandler(this.btnPrevioustransactionsCashing_Click);
            // 
            // panelDesktop
            // 
            this.panelDesktop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelDesktop.Location = new System.Drawing.Point(0, 81);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1094, 547);
            this.panelDesktop.TabIndex = 7;
            // 
            // btnCashPayment
            // 
            this.btnCashPayment.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnCashPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnCashPayment.FlatAppearance.BorderSize = 0;
            this.btnCashPayment.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCashPayment.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnCashPayment.ForeColor = System.Drawing.Color.White;
            this.btnCashPayment.IconChar = FontAwesome.Sharp.IconChar.HandHoldingUsd;
            this.btnCashPayment.IconColor = System.Drawing.Color.White;
            this.btnCashPayment.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCashPayment.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCashPayment.Location = new System.Drawing.Point(76, 3);
            this.btnCashPayment.Name = "btnCashPayment";
            this.btnCashPayment.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCashPayment.Size = new System.Drawing.Size(144, 49);
            this.btnCashPayment.TabIndex = 13;
            this.btnCashPayment.Tag = "33554432";
            this.btnCashPayment.Text = "دفع نقدي";
            this.btnCashPayment.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCashPayment.UseVisualStyleBackColor = false;
            this.btnCashPayment.Click += new System.EventHandler(this.btnCashPayment_Click);
            // 
            // btnReceiveCash
            // 
            this.btnReceiveCash.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnReceiveCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReceiveCash.FlatAppearance.BorderSize = 0;
            this.btnReceiveCash.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReceiveCash.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnReceiveCash.ForeColor = System.Drawing.Color.White;
            this.btnReceiveCash.IconChar = FontAwesome.Sharp.IconChar.Donate;
            this.btnReceiveCash.IconColor = System.Drawing.Color.White;
            this.btnReceiveCash.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReceiveCash.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnReceiveCash.Location = new System.Drawing.Point(894, 3);
            this.btnReceiveCash.Name = "btnReceiveCash";
            this.btnReceiveCash.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnReceiveCash.Size = new System.Drawing.Size(144, 49);
            this.btnReceiveCash.TabIndex = 14;
            this.btnReceiveCash.Tag = "16777216";
            this.btnReceiveCash.Text = "استلام نقدي";
            this.btnReceiveCash.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnReceiveCash.UseVisualStyleBackColor = false;
            this.btnReceiveCash.Click += new System.EventHandler(this.btnReceiveCash_Click);
            // 
            // frmMainTreasurys
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1094, 635);
            this.Controls.Add(this.btnReceiveCash);
            this.Controls.Add(this.btnCashPayment);
            this.Controls.Add(this.btnListTreasurys);
            this.Controls.Add(this.btnPrevioustransactionsCashing);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainTreasurys";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Load += new System.EventHandler(this.frmMainTreasurys_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListTreasurys;
        private FontAwesome.Sharp.IconButton btnPrevioustransactionsCashing;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnCashPayment;
        private FontAwesome.Sharp.IconButton btnReceiveCash;
    }
}