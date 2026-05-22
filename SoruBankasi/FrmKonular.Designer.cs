namespace SoruBankasi
{
    partial class FrmKonular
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
            this.lblDersAdi = new System.Windows.Forms.Label();
            this.txtDersAdi = new System.Windows.Forms.TextBox();
            this.btnDersEkle = new System.Windows.Forms.Button();
            this.dgvDersler = new System.Windows.Forms.DataGridView();
            this.cmbDersler = new System.Windows.Forms.ComboBox();
            this.lblKonuAdi = new System.Windows.Forms.Label();
            this.txtKonuAdi = new System.Windows.Forms.TextBox();
            this.btnKonuEkle = new System.Windows.Forms.Button();
            this.dgvKonular = new System.Windows.Forms.DataGridView();
            this.lblDersSec = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersler)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKonular)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDersAdi
            // 
            this.lblDersAdi.AutoSize = true;
            this.lblDersAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDersAdi.Location = new System.Drawing.Point(70, 80);
            this.lblDersAdi.Name = "lblDersAdi";
            this.lblDersAdi.Size = new System.Drawing.Size(61, 19);
            this.lblDersAdi.TabIndex = 0;
            this.lblDersAdi.Text = "Ders Adı";
            // 
            // txtDersAdi
            // 
            this.txtDersAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDersAdi.Location = new System.Drawing.Point(70, 120);
            this.txtDersAdi.Name = "txtDersAdi";
            this.txtDersAdi.Size = new System.Drawing.Size(190, 25);
            this.txtDersAdi.TabIndex = 1;
            // 
            // btnDersEkle
            // 
            this.btnDersEkle.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnDersEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDersEkle.FlatAppearance.BorderSize = 0;
            this.btnDersEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDersEkle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnDersEkle.ForeColor = System.Drawing.Color.White;
            this.btnDersEkle.Location = new System.Drawing.Point(105, 165);
            this.btnDersEkle.Name = "btnDersEkle";
            this.btnDersEkle.Size = new System.Drawing.Size(120, 30);
            this.btnDersEkle.TabIndex = 2;
            this.btnDersEkle.Text = "Ders Ekle";
            this.btnDersEkle.UseVisualStyleBackColor = false;
            this.btnDersEkle.Click += new System.EventHandler(this.btnDersEkle_Click);
            // 
            // dgvDersler
            // 
            this.dgvDersler.AllowUserToAddRows = false;
            this.dgvDersler.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDersler.BackgroundColor = System.Drawing.Color.White;
            this.dgvDersler.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDersler.Location = new System.Drawing.Point(70, 245);
            this.dgvDersler.MultiSelect = false;
            this.dgvDersler.Name = "dgvDersler";
            this.dgvDersler.ReadOnly = true;
            this.dgvDersler.RowHeadersVisible = false;
            this.dgvDersler.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDersler.Size = new System.Drawing.Size(290, 170);
            this.dgvDersler.TabIndex = 3;
            // 
            // cmbDersler
            // 
            this.cmbDersler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDersler.FormattingEnabled = true;
            this.cmbDersler.Location = new System.Drawing.Point(340, 120);
            this.cmbDersler.Name = "cmbDersler";
            this.cmbDersler.Size = new System.Drawing.Size(190, 25);
            this.cmbDersler.TabIndex = 4;
            // 
            // lblKonuAdi
            // 
            this.lblKonuAdi.AutoSize = true;
            this.lblKonuAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKonuAdi.Location = new System.Drawing.Point(680, 80);
            this.lblKonuAdi.Name = "lblKonuAdi";
            this.lblKonuAdi.Size = new System.Drawing.Size(65, 19);
            this.lblKonuAdi.TabIndex = 5;
            this.lblKonuAdi.Text = "Konu Adı\n";
            // 
            // txtKonuAdi
            // 
            this.txtKonuAdi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtKonuAdi.Location = new System.Drawing.Point(620, 120);
            this.txtKonuAdi.Name = "txtKonuAdi";
            this.txtKonuAdi.Size = new System.Drawing.Size(190, 25);
            this.txtKonuAdi.TabIndex = 6;
            // 
            // btnKonuEkle
            // 
            this.btnKonuEkle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKonuEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKonuEkle.FlatAppearance.BorderSize = 0;
            this.btnKonuEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKonuEkle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnKonuEkle.ForeColor = System.Drawing.Color.White;
            this.btnKonuEkle.Location = new System.Drawing.Point(655, 165);
            this.btnKonuEkle.Name = "btnKonuEkle";
            this.btnKonuEkle.Size = new System.Drawing.Size(120, 30);
            this.btnKonuEkle.TabIndex = 7;
            this.btnKonuEkle.Text = "Konu Ekle\n";
            this.btnKonuEkle.UseVisualStyleBackColor = false;
            this.btnKonuEkle.Click += new System.EventHandler(this.btnKonuEkle_Click);
            // 
            // dgvKonular
            // 
            this.dgvKonular.AllowUserToAddRows = false;
            this.dgvKonular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvKonular.BackgroundColor = System.Drawing.Color.White;
            this.dgvKonular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvKonular.Location = new System.Drawing.Point(520, 245);
            this.dgvKonular.MultiSelect = false;
            this.dgvKonular.Name = "dgvKonular";
            this.dgvKonular.ReadOnly = true;
            this.dgvKonular.RowHeadersVisible = false;
            this.dgvKonular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvKonular.Size = new System.Drawing.Size(295, 170);
            this.dgvKonular.TabIndex = 8;
            // 
            // lblDersSec
            // 
            this.lblDersSec.AutoSize = true;
            this.lblDersSec.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDersSec.Location = new System.Drawing.Point(390, 80);
            this.lblDersSec.Name = "lblDersSec";
            this.lblDersSec.Size = new System.Drawing.Size(61, 19);
            this.lblDersSec.TabIndex = 9;
            this.lblDersSec.Text = "Ders Seç";
            // 
            // FrmKonular
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(834, 521);
            this.Controls.Add(this.lblDersSec);
            this.Controls.Add(this.dgvKonular);
            this.Controls.Add(this.btnKonuEkle);
            this.Controls.Add(this.txtKonuAdi);
            this.Controls.Add(this.lblKonuAdi);
            this.Controls.Add(this.cmbDersler);
            this.Controls.Add(this.dgvDersler);
            this.Controls.Add(this.btnDersEkle);
            this.Controls.Add(this.txtDersAdi);
            this.Controls.Add(this.lblDersAdi);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmKonular";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ders ve Konu Yönetimi";
            this.Load += new System.EventHandler(this.FrmKonular_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDersler)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvKonular)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDersAdi;
        private System.Windows.Forms.TextBox txtDersAdi;
        private System.Windows.Forms.Button btnDersEkle;
        private System.Windows.Forms.DataGridView dgvDersler;
        private System.Windows.Forms.ComboBox cmbDersler;
        private System.Windows.Forms.Label lblKonuAdi;
        private System.Windows.Forms.TextBox txtKonuAdi;
        private System.Windows.Forms.Button btnKonuEkle;
        private System.Windows.Forms.DataGridView dgvKonular;
        private System.Windows.Forms.Label lblDersSec;
    }
}