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
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnListOrderRequested = new FontAwesome.Sharp.IconButton();
            this.btnListOfOrderExc = new FontAwesome.Sharp.IconButton();
            this.btnListOfOrderCancled = new FontAwesome.Sharp.IconButton();
            this.btmAddNewOrder = new FontAwesome.Sharp.IconButton();
            this.btnRemainingGoodsFromOrders = new FontAwesome.Sharp.IconButton();
            this.btnRegisterReturns = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            this.panelDesktop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.panelDesktop.Location = new System.Drawing.Point(1, 81);
            this.panelDesktop.Name = "panelDesktop";
            this.panelDesktop.Size = new System.Drawing.Size(1181, 547);
            this.panelDesktop.TabIndex = 7;
            // 
            // btnListOrderRequested
            // 
            this.btnListOrderRequested.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListOrderRequested.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOrderRequested.FlatAppearance.BorderSize = 0;
            this.btnListOrderRequested.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListOrderRequested.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btnListOrderRequested.ForeColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconChar = FontAwesome.Sharp.IconChar.ClockFour;
            this.btnListOrderRequested.IconColor = System.Drawing.Color.White;
            this.btnListOrderRequested.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOrderRequested.IconSize = 42;
            this.btnListOrderRequested.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListOrderRequested.Location = new System.Drawing.Point(816, 3);
            this.btnListOrderRequested.Name = "btnListOrderRequested";
            this.btnListOrderRequested.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListOrderRequested.Size = new System.Drawing.Size(144, 49);
            this.btnListOrderRequested.TabIndex = 9;
            this.btnListOrderRequested.Text = "قائمة طلباتي";
            this.btnListOrderRequested.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListOrderRequested.UseVisualStyleBackColor = false;
            this.btnListOrderRequested.Click += new System.EventHandler(this.btnListOrderRequested_Click);
            // 
            // btnListOfOrderExc
            // 
            this.btnListOfOrderExc.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListOfOrderExc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOfOrderExc.FlatAppearance.BorderSize = 0;
            this.btnListOfOrderExc.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListOfOrderExc.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnListOfOrderExc.ForeColor = System.Drawing.Color.White;
            this.btnListOfOrderExc.IconChar = FontAwesome.Sharp.IconChar.Download;
            this.btnListOfOrderExc.IconColor = System.Drawing.Color.White;
            this.btnListOfOrderExc.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOfOrderExc.IconSize = 40;
            this.btnListOfOrderExc.ImageAlign = System.Drawing.ContentAlignment.BottomLeft;
            this.btnListOfOrderExc.Location = new System.Drawing.Point(424, 3);
            this.btnListOfOrderExc.Name = "btnListOfOrderExc";
            this.btnListOfOrderExc.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListOfOrderExc.Size = new System.Drawing.Size(144, 49);
            this.btnListOfOrderExc.TabIndex = 10;
            this.btnListOfOrderExc.Text = "    الطلبات السابقة";
            this.btnListOfOrderExc.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListOfOrderExc.UseVisualStyleBackColor = false;
            this.btnListOfOrderExc.Click += new System.EventHandler(this.btnListOfOrderExc_Click);
            // 
            // btnListOfOrderCancled
            // 
            this.btnListOfOrderCancled.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnListOfOrderCancled.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListOfOrderCancled.FlatAppearance.BorderSize = 0;
            this.btnListOfOrderCancled.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnListOfOrderCancled.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnListOfOrderCancled.ForeColor = System.Drawing.Color.White;
            this.btnListOfOrderCancled.IconChar = FontAwesome.Sharp.IconChar.HandshakeAltSlash;
            this.btnListOfOrderCancled.IconColor = System.Drawing.Color.White;
            this.btnListOfOrderCancled.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListOfOrderCancled.IconSize = 40;
            this.btnListOfOrderCancled.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnListOfOrderCancled.Location = new System.Drawing.Point(32, 3);
            this.btnListOfOrderCancled.Name = "btnListOfOrderCancled";
            this.btnListOfOrderCancled.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnListOfOrderCancled.Size = new System.Drawing.Size(144, 49);
            this.btnListOfOrderCancled.TabIndex = 11;
            this.btnListOfOrderCancled.Text = "    الطلبات الملغاه";
            this.btnListOfOrderCancled.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnListOfOrderCancled.UseVisualStyleBackColor = false;
            this.btnListOfOrderCancled.Click += new System.EventHandler(this.btnListOfOrderCancled_Click);
            // 
            // btmAddNewOrder
            // 
            this.btmAddNewOrder.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btmAddNewOrder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btmAddNewOrder.FlatAppearance.BorderSize = 0;
            this.btmAddNewOrder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btmAddNewOrder.Font = new System.Drawing.Font("Microsoft Uighur", 18F, System.Drawing.FontStyle.Bold);
            this.btmAddNewOrder.ForeColor = System.Drawing.Color.White;
            this.btmAddNewOrder.IconChar = FontAwesome.Sharp.IconChar.CartPlus;
            this.btmAddNewOrder.IconColor = System.Drawing.Color.White;
            this.btmAddNewOrder.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btmAddNewOrder.IconSize = 42;
            this.btmAddNewOrder.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btmAddNewOrder.Location = new System.Drawing.Point(1012, 3);
            this.btmAddNewOrder.Name = "btmAddNewOrder";
            this.btmAddNewOrder.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btmAddNewOrder.Size = new System.Drawing.Size(144, 49);
            this.btmAddNewOrder.TabIndex = 12;
            this.btmAddNewOrder.Tag = "4194304";
            this.btmAddNewOrder.Text = "طلب جديد";
            this.btmAddNewOrder.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btmAddNewOrder.UseVisualStyleBackColor = false;
            this.btmAddNewOrder.Click += new System.EventHandler(this.btmAddNewOrder_Click);
            // 
            // btnRemainingGoodsFromOrders
            // 
            this.btnRemainingGoodsFromOrders.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRemainingGoodsFromOrders.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnRemainingGoodsFromOrders.FlatAppearance.BorderSize = 0;
            this.btnRemainingGoodsFromOrders.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRemainingGoodsFromOrders.Font = new System.Drawing.Font("Microsoft Uighur", 16F, System.Drawing.FontStyle.Bold);
            this.btnRemainingGoodsFromOrders.ForeColor = System.Drawing.Color.White;
            this.btnRemainingGoodsFromOrders.IconChar = FontAwesome.Sharp.IconChar.CircleInfo;
            this.btnRemainingGoodsFromOrders.IconColor = System.Drawing.Color.White;
            this.btnRemainingGoodsFromOrders.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRemainingGoodsFromOrders.IconSize = 40;
            this.btnRemainingGoodsFromOrders.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRemainingGoodsFromOrders.Location = new System.Drawing.Point(620, 3);
            this.btnRemainingGoodsFromOrders.Name = "btnRemainingGoodsFromOrders";
            this.btnRemainingGoodsFromOrders.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnRemainingGoodsFromOrders.Size = new System.Drawing.Size(144, 49);
            this.btnRemainingGoodsFromOrders.TabIndex = 13;
            this.btnRemainingGoodsFromOrders.Text = "تفاصيل البضاعة";
            this.btnRemainingGoodsFromOrders.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRemainingGoodsFromOrders.UseVisualStyleBackColor = false;
            this.btnRemainingGoodsFromOrders.Click += new System.EventHandler(this.btnRemainingGoodsFromOrders_Click);
            // 
            // btnRegisterReturns
            // 
            this.btnRegisterReturns.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.btnRegisterReturns.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnRegisterReturns.FlatAppearance.BorderSize = 0;
            this.btnRegisterReturns.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegisterReturns.Font = new System.Drawing.Font("Microsoft Uighur", 17F, System.Drawing.FontStyle.Bold);
            this.btnRegisterReturns.ForeColor = System.Drawing.Color.White;
            this.btnRegisterReturns.IconChar = FontAwesome.Sharp.IconChar.Scroll;
            this.btnRegisterReturns.IconColor = System.Drawing.Color.White;
            this.btnRegisterReturns.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnRegisterReturns.IconSize = 42;
            this.btnRegisterReturns.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRegisterReturns.Location = new System.Drawing.Point(228, 3);
            this.btnRegisterReturns.Name = "btnRegisterReturns";
            this.btnRegisterReturns.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnRegisterReturns.Size = new System.Drawing.Size(144, 49);
            this.btnRegisterReturns.TabIndex = 14;
            this.btnRegisterReturns.Text = "سجل المرتجعات";
            this.btnRegisterReturns.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnRegisterReturns.UseVisualStyleBackColor = false;
            this.btnRegisterReturns.Click += new System.EventHandler(this.btnRegisterReturns_Click);
            // 
            // frmMainOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1182, 635);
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