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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainTreasurys));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnReceiveCash = new FontAwesome.Sharp.IconButton();
            this.btnCashPayment = new FontAwesome.Sharp.IconButton();
            this.btnListTreasurys = new FontAwesome.Sharp.IconButton();
            this.btnPrevioustransactionsCashing = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnReceiveCash
            // 
            resources.ApplyResources(this.btnReceiveCash, "btnReceiveCash");
            this.btnReceiveCash.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReceiveCash.FlatAppearance.BorderSize = 0;
            this.btnReceiveCash.ForeColor = System.Drawing.Color.White;
            this.btnReceiveCash.IconChar = FontAwesome.Sharp.IconChar.Donate;
            this.btnReceiveCash.IconColor = System.Drawing.Color.White;
            this.btnReceiveCash.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReceiveCash.Name = "btnReceiveCash";
            this.btnReceiveCash.Tag = "16777216";
            this.btnReceiveCash.UseVisualStyleBackColor = false;
            this.btnReceiveCash.Click += new System.EventHandler(this.btnReceiveCash_Click);
            // 
            // btnCashPayment
            // 
            resources.ApplyResources(this.btnCashPayment, "btnCashPayment");
            this.btnCashPayment.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnCashPayment.FlatAppearance.BorderSize = 0;
            this.btnCashPayment.ForeColor = System.Drawing.Color.White;
            this.btnCashPayment.IconChar = FontAwesome.Sharp.IconChar.HandHoldingUsd;
            this.btnCashPayment.IconColor = System.Drawing.Color.White;
            this.btnCashPayment.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCashPayment.Name = "btnCashPayment";
            this.btnCashPayment.Tag = "33554432";
            this.btnCashPayment.UseVisualStyleBackColor = false;
            this.btnCashPayment.Click += new System.EventHandler(this.btnCashPayment_Click);
            // 
            // btnListTreasurys
            // 
            resources.ApplyResources(this.btnListTreasurys, "btnListTreasurys");
            this.btnListTreasurys.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListTreasurys.FlatAppearance.BorderSize = 0;
            this.btnListTreasurys.ForeColor = System.Drawing.Color.White;
            this.btnListTreasurys.IconChar = FontAwesome.Sharp.IconChar.LayerGroup;
            this.btnListTreasurys.IconColor = System.Drawing.Color.White;
            this.btnListTreasurys.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListTreasurys.IconSize = 42;
            this.btnListTreasurys.Name = "btnListTreasurys";
            this.btnListTreasurys.UseVisualStyleBackColor = false;
            this.btnListTreasurys.Click += new System.EventHandler(this.btnListTreasurys_Click);
            // 
            // btnPrevioustransactionsCashing
            // 
            resources.ApplyResources(this.btnPrevioustransactionsCashing, "btnPrevioustransactionsCashing");
            this.btnPrevioustransactionsCashing.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnPrevioustransactionsCashing.FlatAppearance.BorderSize = 0;
            this.btnPrevioustransactionsCashing.ForeColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsCashing.IconChar = FontAwesome.Sharp.IconChar.FileInvoiceDollar;
            this.btnPrevioustransactionsCashing.IconColor = System.Drawing.Color.White;
            this.btnPrevioustransactionsCashing.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnPrevioustransactionsCashing.IconSize = 42;
            this.btnPrevioustransactionsCashing.Name = "btnPrevioustransactionsCashing";
            this.btnPrevioustransactionsCashing.UseVisualStyleBackColor = false;
            this.btnPrevioustransactionsCashing.Click += new System.EventHandler(this.btnPrevioustransactionsCashing_Click);
            // 
            // frmMainTreasurys
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnReceiveCash);
            this.Controls.Add(this.btnCashPayment);
            this.Controls.Add(this.btnListTreasurys);
            this.Controls.Add(this.btnPrevioustransactionsCashing);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainTreasurys";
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