namespace VrticPlus
{
    partial class FrmPocetna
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmPocetna));
            this.btnEvidentiranjeZaposlenika = new System.Windows.Forms.Button();
            this.btnGeneriranjeUplatnice = new System.Windows.Forms.Button();
            this.pblogo = new System.Windows.Forms.PictureBox();
            this.lblPozdrav = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnEvidentiranjeZaposlenika
            // 
            this.btnEvidentiranjeZaposlenika.BackColor = System.Drawing.Color.Ivory;
            this.btnEvidentiranjeZaposlenika.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEvidentiranjeZaposlenika.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnEvidentiranjeZaposlenika.Location = new System.Drawing.Point(182, 363);
            this.btnEvidentiranjeZaposlenika.Name = "btnEvidentiranjeZaposlenika";
            this.btnEvidentiranjeZaposlenika.Size = new System.Drawing.Size(221, 34);
            this.btnEvidentiranjeZaposlenika.TabIndex = 0;
            this.btnEvidentiranjeZaposlenika.Text = "Evidentiraj Zaposlenike";
            this.btnEvidentiranjeZaposlenika.UseVisualStyleBackColor = false;
            this.btnEvidentiranjeZaposlenika.Click += new System.EventHandler(this.btnEvidentiranjeZaposlenika_Click);
            // 
            // btnGeneriranjeUplatnice
            // 
            this.btnGeneriranjeUplatnice.BackColor = System.Drawing.Color.Ivory;
            this.btnGeneriranjeUplatnice.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneriranjeUplatnice.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnGeneriranjeUplatnice.Location = new System.Drawing.Point(182, 289);
            this.btnGeneriranjeUplatnice.Name = "btnGeneriranjeUplatnice";
            this.btnGeneriranjeUplatnice.Size = new System.Drawing.Size(221, 37);
            this.btnGeneriranjeUplatnice.TabIndex = 1;
            this.btnGeneriranjeUplatnice.Text = "Generiranje uplatnice";
            this.btnGeneriranjeUplatnice.UseVisualStyleBackColor = false;
            this.btnGeneriranjeUplatnice.Click += new System.EventHandler(this.btnGeneriranjeUplatnice_Click);
            // 
            // pblogo
            // 
            this.pblogo.Image = ((System.Drawing.Image)(resources.GetObject("pblogo.Image")));
            this.pblogo.Location = new System.Drawing.Point(219, 12);
            this.pblogo.Name = "pblogo";
            this.pblogo.Size = new System.Drawing.Size(150, 150);
            this.pblogo.TabIndex = 2;
            this.pblogo.TabStop = false;
            this.pblogo.Click += new System.EventHandler(this.pblogo_Click);
            // 
            // lblPozdrav
            // 
            this.lblPozdrav.AutoSize = true;
            this.lblPozdrav.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblPozdrav.Location = new System.Drawing.Point(177, 194);
            this.lblPozdrav.Name = "lblPozdrav";
            this.lblPozdrav.Size = new System.Drawing.Size(241, 25);
            this.lblPozdrav.TabIndex = 3;
            this.lblPozdrav.Text = "Pozdrav, ravnateljice!";
            this.lblPozdrav.Click += new System.EventHandler(this.label1_Click);
            // 
            // FrmPocetna
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.ClientSize = new System.Drawing.Size(584, 453);
            this.Controls.Add(this.lblPozdrav);
            this.Controls.Add(this.pblogo);
            this.Controls.Add(this.btnGeneriranjeUplatnice);
            this.Controls.Add(this.btnEvidentiranjeZaposlenika);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmPocetna";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " VrtićPlus - Dobrodošli!";
            this.Load += new System.EventHandler(this.FrmPocetna_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pblogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnEvidentiranjeZaposlenika;
        private System.Windows.Forms.Button btnGeneriranjeUplatnice;
        private System.Windows.Forms.PictureBox pblogo;
        private System.Windows.Forms.Label lblPozdrav;
    }
}

