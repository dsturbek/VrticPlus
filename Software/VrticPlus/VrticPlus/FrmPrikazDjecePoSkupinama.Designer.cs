namespace VrticPlus
{
    partial class FrmPrikazDjecePoSkupinama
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvPrikazDjece = new System.Windows.Forms.DataGridView();
            this.cmbSkupine = new System.Windows.Forms.ComboBox();
            this.btnOznaci = new System.Windows.Forms.Button();
            this.btnOdznaci = new System.Windows.Forms.Button();
            this.btnGeneriranjeSkupina = new System.Windows.Forms.Button();
            this.btnGeneriranjeOznaceni = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrikazDjece)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvPrikazDjece
            // 
            this.dgvPrikazDjece.AllowUserToAddRows = false;
            this.dgvPrikazDjece.AllowUserToDeleteRows = false;
            this.dgvPrikazDjece.BackgroundColor = System.Drawing.Color.White;
            this.dgvPrikazDjece.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.MediumSeaGreen;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvPrikazDjece.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvPrikazDjece.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.Color.DodgerBlue;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvPrikazDjece.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvPrikazDjece.GridColor = System.Drawing.Color.LightGray;
            this.dgvPrikazDjece.Location = new System.Drawing.Point(51, 103);
            this.dgvPrikazDjece.Margin = new System.Windows.Forms.Padding(4);
            this.dgvPrikazDjece.Name = "dgvPrikazDjece";
            this.dgvPrikazDjece.ReadOnly = true;
            this.dgvPrikazDjece.RowHeadersVisible = false;
            this.dgvPrikazDjece.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPrikazDjece.Size = new System.Drawing.Size(1205, 398);
            this.dgvPrikazDjece.TabIndex = 0;
            // 
            // cmbSkupine
            // 
            this.cmbSkupine.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSkupine.FormattingEnabled = true;
            this.cmbSkupine.Location = new System.Drawing.Point(51, 46);
            this.cmbSkupine.Margin = new System.Windows.Forms.Padding(4);
            this.cmbSkupine.Name = "cmbSkupine";
            this.cmbSkupine.Size = new System.Drawing.Size(154, 25);
            this.cmbSkupine.TabIndex = 1;
            this.cmbSkupine.SelectedIndexChanged += new System.EventHandler(this.cmbSkupine_SelectedIndexChanged);
            // 
            // btnOznaci
            // 
            this.btnOznaci.BackColor = System.Drawing.Color.White;
            this.btnOznaci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOznaci.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnOznaci.Location = new System.Drawing.Point(301, 43);
            this.btnOznaci.Margin = new System.Windows.Forms.Padding(4);
            this.btnOznaci.Name = "btnOznaci";
            this.btnOznaci.Size = new System.Drawing.Size(88, 30);
            this.btnOznaci.TabIndex = 2;
            this.btnOznaci.Text = "Označi Sve";
            this.btnOznaci.UseVisualStyleBackColor = false;
            this.btnOznaci.Click += new System.EventHandler(this.btnOznaci_Click);
            // 
            // btnOdznaci
            // 
            this.btnOdznaci.BackColor = System.Drawing.Color.White;
            this.btnOdznaci.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnOdznaci.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnOdznaci.Location = new System.Drawing.Point(412, 43);
            this.btnOdznaci.Margin = new System.Windows.Forms.Padding(4);
            this.btnOdznaci.Name = "btnOdznaci";
            this.btnOdznaci.Size = new System.Drawing.Size(93, 30);
            this.btnOdznaci.TabIndex = 3;
            this.btnOdznaci.Text = "Odznači Sve";
            this.btnOdznaci.UseVisualStyleBackColor = false;
            this.btnOdznaci.Click += new System.EventHandler(this.btnOdznaci_Click);
            // 
            // btnGeneriranjeSkupina
            // 
            this.btnGeneriranjeSkupina.BackColor = System.Drawing.Color.White;
            this.btnGeneriranjeSkupina.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneriranjeSkupina.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnGeneriranjeSkupina.Location = new System.Drawing.Point(51, 526);
            this.btnGeneriranjeSkupina.Margin = new System.Windows.Forms.Padding(4);
            this.btnGeneriranjeSkupina.Name = "btnGeneriranjeSkupina";
            this.btnGeneriranjeSkupina.Size = new System.Drawing.Size(203, 30);
            this.btnGeneriranjeSkupina.TabIndex = 4;
            this.btnGeneriranjeSkupina.Text = "Generiraj za cijelu skupinu";
            this.btnGeneriranjeSkupina.UseVisualStyleBackColor = false;
            this.btnGeneriranjeSkupina.Click += new System.EventHandler(this.btnGeneriranjeSkupina_Click);
            // 
            // btnGeneriranjeOznaceni
            // 
            this.btnGeneriranjeOznaceni.BackColor = System.Drawing.Color.White;
            this.btnGeneriranjeOznaceni.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGeneriranjeOznaceni.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnGeneriranjeOznaceni.Location = new System.Drawing.Point(290, 526);
            this.btnGeneriranjeOznaceni.Margin = new System.Windows.Forms.Padding(4);
            this.btnGeneriranjeOznaceni.Name = "btnGeneriranjeOznaceni";
            this.btnGeneriranjeOznaceni.Size = new System.Drawing.Size(203, 30);
            this.btnGeneriranjeOznaceni.TabIndex = 5;
            this.btnGeneriranjeOznaceni.Text = "Generiraj za označenu djecu";
            this.btnGeneriranjeOznaceni.UseVisualStyleBackColor = false;
            this.btnGeneriranjeOznaceni.Click += new System.EventHandler(this.btnGeneriranjeOznaceni_Click);
            // 
            // FrmPrikazDjecePoSkupinama
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.PaleGreen;
            this.ClientSize = new System.Drawing.Size(1303, 588);
            this.Controls.Add(this.btnGeneriranjeOznaceni);
            this.Controls.Add(this.btnGeneriranjeSkupina);
            this.Controls.Add(this.btnOdznaci);
            this.Controls.Add(this.btnOznaci);
            this.Controls.Add(this.cmbSkupine);
            this.Controls.Add(this.dgvPrikazDjece);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmPrikazDjecePoSkupinama";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Prikaz djece";
            this.Load += new System.EventHandler(this.FrmPrikazDjecePoSkupinama_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvPrikazDjece)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvPrikazDjece;
        private System.Windows.Forms.ComboBox cmbSkupine;
        private System.Windows.Forms.Button btnOznaci;
        private System.Windows.Forms.Button btnOdznaci;
        private System.Windows.Forms.Button btnGeneriranjeSkupina;
        private System.Windows.Forms.Button btnGeneriranjeOznaceni;
    }
}