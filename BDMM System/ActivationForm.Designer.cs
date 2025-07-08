namespace BDMM_System
{
    partial class ActivationForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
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
            this.btnActivation = new FontAwesome.Sharp.IconButton();
            this.txtActivationCode = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtMacAddress = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.btnCopy = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // btnActivation
            // 
            this.btnActivation.BackColor = System.Drawing.Color.White;
            this.btnActivation.FlatAppearance.BorderSize = 0;
            this.btnActivation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnActivation.Font = new System.Drawing.Font("Microsoft Tai Le", 15F, System.Drawing.FontStyle.Bold);
            this.btnActivation.ForeColor = System.Drawing.Color.Black;
            this.btnActivation.IconChar = FontAwesome.Sharp.IconChar.SignIn;
            this.btnActivation.IconColor = System.Drawing.Color.White;
            this.btnActivation.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnActivation.IconSize = 35;
            this.btnActivation.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnActivation.Location = new System.Drawing.Point(30, 436);
            this.btnActivation.Margin = new System.Windows.Forms.Padding(4);
            this.btnActivation.Name = "btnActivation";
            this.btnActivation.Padding = new System.Windows.Forms.Padding(13, 0, 27, 0);
            this.btnActivation.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnActivation.Size = new System.Drawing.Size(323, 54);
            this.btnActivation.TabIndex = 179;
            this.btnActivation.Text = "Active";
            this.btnActivation.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnActivation.UseVisualStyleBackColor = false;
            this.btnActivation.Click += new System.EventHandler(this.btnActivation_Click);
            // 
            // txtActivationCode
            // 
            this.txtActivationCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtActivationCode.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtActivationCode.Location = new System.Drawing.Point(30, 224);
            this.txtActivationCode.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtActivationCode.Multiline = true;
            this.txtActivationCode.Name = "txtActivationCode";
            this.txtActivationCode.Size = new System.Drawing.Size(918, 203);
            this.txtActivationCode.TabIndex = 178;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(26, 190);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(54, 29);
            this.label2.TabIndex = 177;
            this.label2.Text = "Key";
            // 
            // txtMacAddress
            // 
            this.txtMacAddress.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMacAddress.Enabled = false;
            this.txtMacAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this.txtMacAddress.Location = new System.Drawing.Point(30, 133);
            this.txtMacAddress.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtMacAddress.Name = "txtMacAddress";
            this.txtMacAddress.Size = new System.Drawing.Size(918, 38);
            this.txtMacAddress.TabIndex = 176;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.Location = new System.Drawing.Point(26, 99);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(153, 29);
            this.label1.TabIndex = 175;
            this.label1.Text = "Mac Address";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.Location = new System.Drawing.Point(23, 27);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(587, 39);
            this.label8.TabIndex = 174;
            this.label8.Text = "Enter Your Key To upgrade Version";
            // 
            // btnCopy
            // 
            this.btnCopy.BackColor = System.Drawing.Color.White;
            this.btnCopy.FlatAppearance.BorderSize = 0;
            this.btnCopy.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopy.Font = new System.Drawing.Font("Microsoft Tai Le", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCopy.ForeColor = System.Drawing.Color.Black;
            this.btnCopy.IconChar = FontAwesome.Sharp.IconChar.SignIn;
            this.btnCopy.IconColor = System.Drawing.Color.White;
            this.btnCopy.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCopy.IconSize = 35;
            this.btnCopy.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.btnCopy.Location = new System.Drawing.Point(816, 103);
            this.btnCopy.Margin = new System.Windows.Forms.Padding(4);
            this.btnCopy.Name = "btnCopy";
            this.btnCopy.Padding = new System.Windows.Forms.Padding(13, 0, 27, 0);
            this.btnCopy.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.btnCopy.Size = new System.Drawing.Size(132, 25);
            this.btnCopy.TabIndex = 180;
            this.btnCopy.Text = "Copy";
            this.btnCopy.TextImageRelation = System.Windows.Forms.TextImageRelation.ImageBeforeText;
            this.btnCopy.UseVisualStyleBackColor = false;
            this.btnCopy.Click += new System.EventHandler(this.btnCopy_Click);
            // 
            // ActivationForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(976, 534);
            this.Controls.Add(this.btnCopy);
            this.Controls.Add(this.btnActivation);
            this.Controls.Add(this.txtActivationCode);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtMacAddress);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ActivationForm";
            this.Padding = new System.Windows.Forms.Padding(12, 11, 12, 11);
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ActivationForm";
            this.Load += new System.EventHandler(this.ActivationForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnActivation;
        private System.Windows.Forms.TextBox txtActivationCode;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtMacAddress;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label8;
        private FontAwesome.Sharp.IconButton btnCopy;
    }
}
