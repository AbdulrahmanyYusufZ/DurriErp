namespace BDMM_System
{
    partial class frmMainOrders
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainOrders));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnRegisterReturns = new FontAwesome.Sharp.IconButton();
            this.btnRemainingGoodsFromOrders = new FontAwesome.Sharp.IconButton();
            this.btmAddNewOrder = new FontAwesome.Sharp.IconButton();
            this.btnListOfOrderCancled = new FontAwesome.Sharp.IconButton();
            this.btnListOfOrderExc = new FontAwesome.Sharp.IconButton();
            this.btnListOrderRequested = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnRegisterReturns
            // 
            resources.ApplyResources(this.btnRegisterReturns, "btnRegisterReturns");
            this.btnRegisterReturns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnRegisterReturns.FlatAppearance.BorderSize = 0;
            this.btnRegisterReturns.ForeColor = System.Drawing.Color.White;
            this.btnRegisterReturns.IconChar = FontAwesome.Sharp.IconChar.Scroll;
            this.btnRegisterReturns.IconColor = System.Drawing.Color.White;
            this.btnRegisterReturns.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegisterReturns.IconSize = 42;
            this.btnRegisterReturns.Name = "btnRegisterReturns";
            this.btnRegisterReturns.UseVisualStyleBackColor = false;
            this.btnRegisterReturns.Click += new System.EventHandler(this.btnRegisterReturns_Click);
            // 
            // btnRemainingGoodsFromOrders
            // 
            resources.ApplyResources(this.btnRemainingGoodsFromOrders, "btnRemainingGoodsFromOrders");
            this.btnRemainingGoodsFromOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnRemainingGoodsFromOrders.FlatAppearance.BorderSize = 0;
            this.btnRemainingGoodsFromOrders.ForeColor = System.Drawing.Color.White;
            this.btnRemainingGoodsFromOrders.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnRemainingGoodsFromOrders.IconColor = System.Drawing.Color.White;
            this.btnRemainingGoodsFromOrders.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRemainingGoodsFromOrders.IconSize = 40;
            this.btnRemainingGoodsFromOrders.Name = "btnRemainingGoodsFromOrders";
            this.btnRemainingGoodsFromOrders.UseVisualStyleBackColor = false;
            this.btnRemainingGoodsFromOrders.Click += new System.EventHandler(this.btnRemainingGoodsFromOrders_Click);
            // 
            // btmAddNewOrder
            // 
            resources.ApplyResources(this.btmAddNewOrder, "btmAddNewOrder");
            this.btmAddNewOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btmAddNewOrder.FlatAppearance.BorderSize = 0;
            this.btmAddNewOrder.ForeColor = System.Drawing.Color.White;
            this.btmAddNewOrder.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            this.btmAddNewOrder.IconColor = System.Drawing.Color.White;
            this.btmAddNewOrder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btmAddNewOrder.IconSize = 42;
            this.btmAddNewOrder.Name = "btmAddNewOrder";
            this.btmAddNewOrder.Tag = "4194304";
            this.btmAddNewOrder.UseVisualStyleBackColor = false;
            this.btmAddNewOrder.Click += new System.EventHandler(this.btmAddNewOrder_Click);
            // 
            // btnListOfOrderCancled
            // 
            resources.ApplyResources(this.btnListOfOrderCancled, "btnListOfOrderCancled");
            this.btnListOfOrderCancled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOfOrderCancled.FlatAppearance.BorderSize = 0;
            this.btnListOfOrderCancled.ForeColor = System.Drawing.Color.White;
            this.btnListOfOrderCancled.IconChar = FontAwesome.Sharp.IconChar.HandshakeAltSlash;
            this.btnListOfOrderCancled.IconColor = System.Drawing.Color.White;
            this.btnListOfOrderCancled.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOfOrderCancled.IconSize = 40;
            this.btnListOfOrderCancled.Name = "btnListOfOrderCancled";
            this.btnListOfOrderCancled.UseVisualStyleBackColor = false;
            this.btnListOfOrderCancled.Click += new System.EventHandler(this.btnListOfOrderCancled_Click);
            // 
            // btnListOfOrderExc
            // 
            resources.ApplyResources(this.btnListOfOrderExc, "btnListOfOrderExc");
            this.btnListOfOrderExc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOfOrderExc.FlatAppearance.BorderSize = 0;
            this.btnListOfOrderExc.ForeColor = System.Drawing.Color.White;
            this.btnListOfOrderExc.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnListOfOrderExc.IconColor = System.Drawing.Color.White;
            this.btnListOfOrderExc.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOfOrderExc.IconSize = 40;
            this.btnListOfOrderExc.Name = "btnListOfOrderExc";
            this.btnListOfOrderExc.UseVisualStyleBackColor = false;
            this.btnListOfOrderExc.Click += new System.EventHandler(this.btnListOfOrderExc_Click);
            // 
            // btnListOrderRequested
            // 
            resources.ApplyResources(this.btnListOrderRequested, "btnListOrderRequested");
            this.btnListOrderRequested.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOrderRequested.FlatAppearance.BorderSize = 0;
            this.btnListOrderRequested.ForeColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconChar = FontAwesome.Sharp.IconChar.ClockFour;
            this.btnListOrderRequested.IconColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOrderRequested.IconSize = 42;
            this.btnListOrderRequested.Name = "btnListOrderRequested";
            this.btnListOrderRequested.UseVisualStyleBackColor = false;
            this.btnListOrderRequested.Click += new System.EventHandler(this.btnListOrderRequested_Click);
            // 
            // frmMainOrders
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnRegisterReturns);
            this.Controls.Add(this.btnRemainingGoodsFromOrders);
            this.Controls.Add(this.btmAddNewOrder);
            this.Controls.Add(this.btnListOfOrderCancled);
            this.Controls.Add(this.btnListOfOrderExc);
            this.Controls.Add(this.btnListOrderRequested);
            this.Controls.Add(this.panelDesktop);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmMainOrders";
            this.Load += new System.EventHandler(this.frmMainOrders_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListOrderRequested;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnListOfOrderExc;
        private FontAwesome.Sharp.IconButton btnListOfOrderCancled;
        private FontAwesome.Sharp.IconButton btmAddNewOrder;
        private FontAwesome.Sharp.IconButton btnRemainingGoodsFromOrders;
        private FontAwesome.Sharp.IconButton btnRegisterReturns;
    }
}