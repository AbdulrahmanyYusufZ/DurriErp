namespace BDMM_System
{
    partial class frmMainCars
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMainCars));
            this.panelDesktop = new System.Windows.Forms.Panel();
            this.btnListTransportationExpensesDueFromSuppliers = new FontAwesome.Sharp.IconButton();
            this.btnCurrentTransportationsExpenses = new FontAwesome.Sharp.IconButton();
            this.btnListCars = new FontAwesome.Sharp.IconButton();
            this.SuspendLayout();
            // 
            // panelDesktop
            // 
            resources.ApplyResources(this.panelDesktop, "panelDesktop");
            this.panelDesktop.Name = "panelDesktop";
            // 
            // btnListTransportationExpensesDueFromSuppliers
            // 
            resources.ApplyResources(this.btnListTransportationExpensesDueFromSuppliers, "btnListTransportationExpensesDueFromSuppliers");
            this.btnListTransportationExpensesDueFromSuppliers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListTransportationExpensesDueFromSuppliers.FlatAppearance.BorderSize = 0;
            this.btnListTransportationExpensesDueFromSuppliers.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnListTransportationExpensesDueFromSuppliers.IconChar = FontAwesome.Sharp.IconChar.Donate;
            this.btnListTransportationExpensesDueFromSuppliers.IconColor = System.Drawing.Color.White;
            this.btnListTransportationExpensesDueFromSuppliers.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListTransportationExpensesDueFromSuppliers.IconSize = 42;
            this.btnListTransportationExpensesDueFromSuppliers.Name = "btnListTransportationExpensesDueFromSuppliers";
            this.btnListTransportationExpensesDueFromSuppliers.UseVisualStyleBackColor = false;
            this.btnListTransportationExpensesDueFromSuppliers.Click += new System.EventHandler(this.btnListTransportationExpensesDueFromSuppliers_Click);
            // 
            // btnCurrentTransportationsExpenses
            // 
            resources.ApplyResources(this.btnCurrentTransportationsExpenses, "btnCurrentTransportationsExpenses");
            this.btnCurrentTransportationsExpenses.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnCurrentTransportationsExpenses.FlatAppearance.BorderSize = 0;
            this.btnCurrentTransportationsExpenses.ForeColor = System.Drawing.Color.White;
            this.btnCurrentTransportationsExpenses.IconChar = FontAwesome.Sharp.IconChar.TruckArrowRight;
            this.btnCurrentTransportationsExpenses.IconColor = System.Drawing.Color.White;
            this.btnCurrentTransportationsExpenses.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnCurrentTransportationsExpenses.IconSize = 42;
            this.btnCurrentTransportationsExpenses.Name = "btnCurrentTransportationsExpenses";
            this.btnCurrentTransportationsExpenses.UseVisualStyleBackColor = false;
            this.btnCurrentTransportationsExpenses.Click += new System.EventHandler(this.btnCurrentTransportationsExpenses_Click);
            // 
            // btnListCars
            // 
            resources.ApplyResources(this.btnListCars, "btnListCars");
            this.btnListCars.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(86)))), ((int)(((byte)(92)))));
            this.btnListCars.FlatAppearance.BorderSize = 0;
            this.btnListCars.ForeColor = System.Drawing.Color.White;
            this.btnListCars.IconChar = FontAwesome.Sharp.IconChar.Truck;
            this.btnListCars.IconColor = System.Drawing.Color.White;
            this.btnListCars.IconFont = FontAwesome.Sharp.IconFont.Auto;
            this.btnListCars.IconSize = 42;
            this.btnListCars.Name = "btnListCars";
            this.btnListCars.UseVisualStyleBackColor = false;
            this.btnListCars.Click += new System.EventHandler(this.btnListCars_Click);
            // 
            // frmMainCars
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btnListTransportationExpensesDueFromSuppliers);
            this.Controls.Add(this.btnCurrentTransportationsExpenses);
            this.Controls.Add(this.btnListCars);
            this.Controls.Add(this.panelDesktop);
            this.Name = "frmMainCars";
            this.Load += new System.EventHandler(this.frmMainCars_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private FontAwesome.Sharp.IconButton btnListCars;
        private System.Windows.Forms.Panel panelDesktop;
        private FontAwesome.Sharp.IconButton btnCurrentTransportationsExpenses;
        private FontAwesome.Sharp.IconButton btnListTransportationExpensesDueFromSuppliers;
    }
}