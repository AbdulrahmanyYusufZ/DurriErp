namespace BDMM_System
{
    partial class frmMainSales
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainSales));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnReturnsSales = new FontAwesome.Sharp.IconButton();
            this.btnReturnSale = new FontAwesome.Sharp.IconButton();
            this.btnListOfHistorySales = new FontAwesome.Sharp.IconButton();
            this.btnListOrderRequested = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnReturnsSales
            // 
            resources.ApplyResources(this.btnReturnsSales, "btnReturnsSales");
            this.btnReturnsSales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReturnsSales.FlatAppearance.BorderSize = 0;
            this.btnReturnsSales.ForeColor = System.Drawing.Color.White;
            this.btnReturnsSales.IconChar = FontAwesome.Sharp.IconChar.Scroll;
            this.btnReturnsSales.IconColor = System.Drawing.Color.White;
            this.btnReturnsSales.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReturnsSales.IconSize = 42;
            this.btnReturnsSales.Name = "btnReturnsSales";
            this.btnReturnsSales.UseVisualStyleBackColor = false;
            this.btnReturnsSales.Click += new System.EventHandler(this.btnReturnsSales_Click);
            // 
            // btnReturnSale
            // 
            resources.ApplyResources(this.btnReturnSale, "btnReturnSale");
            this.btnReturnSale.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnReturnSale.FlatAppearance.BorderSize = 0;
            this.btnReturnSale.ForeColor = System.Drawing.Color.White;
            this.btnReturnSale.IconChar = FontAwesome.Sharp.IconChar.ArrowsRotate;
            this.btnReturnSale.IconColor = System.Drawing.Color.White;
            this.btnReturnSale.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnReturnSale.IconSize = 42;
            this.btnReturnSale.Name = "btnReturnSale";
            this.btnReturnSale.Tag = "2097152";
            this.btnReturnSale.UseVisualStyleBackColor = false;
            this.btnReturnSale.Click += new System.EventHandler(this.btnReturnSale_Click);
            // 
            // btnListOfHistorySales
            // 
            resources.ApplyResources(this.btnListOfHistorySales, "btnListOfHistorySales");
            this.btnListOfHistorySales.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOfHistorySales.FlatAppearance.BorderSize = 0;
            this.btnListOfHistorySales.ForeColor = System.Drawing.Color.White;
            this.btnListOfHistorySales.IconChar = FontAwesome.Sharp.IconChar.Scroll;
            this.btnListOfHistorySales.IconColor = System.Drawing.Color.White;
            this.btnListOfHistorySales.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOfHistorySales.IconSize = 42;
            this.btnListOfHistorySales.Name = "btnListOfHistorySales";
            this.btnListOfHistorySales.UseVisualStyleBackColor = false;
            this.btnListOfHistorySales.Click += new System.EventHandler(this.btnListOfHistorySales_Click);
            // 
            // btnListOrderRequested
            // 
            resources.ApplyResources(this.btnListOrderRequested, "btnListOrderRequested");
            this.btnListOrderRequested.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOrderRequested.FlatAppearance.BorderSize = 0;
            this.btnListOrderRequested.ForeColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            this.btnListOrderRequested.IconColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOrderRequested.IconSize = 42;
            this.btnListOrderRequested.Name = "btnListOrderRequested";
            this.btnListOrderRequested.Tag = "1048576";
            this.btnListOrderRequested.UseVisualStyleBackColor = false;
            this.btnListOrderRequested.Click += new System.EventHandler(this.btnListOrderRequested_Click);
            // 
            // frmMainSales
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnReturnsSales);
            this.Controls.Add(this.btnReturnSale);
            this.Controls.Add(this.btnListOfHistorySales);
            this.Controls.Add(this.btnListOrderRequested);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainSales";
            this.Load += new System.EventHandler(this.frmMainSales_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnReturnSale;
        private FontAwesome.Sharp.IconButton btnListOfHistorySales;
        private FontAwesome.Sharp.IconButton btnListOrderRequested;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnReturnsSales;
    }
}