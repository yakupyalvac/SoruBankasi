namespace SoruBankasi
{
    partial class FrmSoruListele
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
            this.Label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cmbDersFiltre = new System.Windows.Forms.ComboBox();
            this.cmbKonuFiltre = new System.Windows.Forms.ComboBox();
            this.btnFiltrele = new System.Windows.Forms.Button();
            this.btnYenile = new System.Windows.Forms.Button();
            this.btnSil = new System.Windows.Forms.Button();
            this.dgvSorular = new System.Windows.Forms.DataGridView();
            this.lblSoruMetni = new System.Windows.Forms.Label();
            this.txtSoruMetni = new System.Windows.Forms.TextBox();
            this.lblA = new System.Windows.Forms.Label();
            this.lblB = new System.Windows.Forms.Label();
            this.lblC = new System.Windows.Forms.Label();
            this.lblD = new System.Windows.Forms.Label();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtD = new System.Windows.Forms.TextBox();
            this.lblDogruCevap = new System.Windows.Forms.Label();
            this.cmbDogruCevap = new System.Windows.Forms.ComboBox();
            this.btnGuncelle = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorular)).BeginInit();
            this.SuspendLayout();
            // 
            // Label1
            // 
            this.Label1.AutoSize = true;
            this.Label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Label1.Location = new System.Drawing.Point(75, 95);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(37, 19);
            this.Label1.TabIndex = 0;
            this.Label1.Text = "Ders";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label2.Location = new System.Drawing.Point(315, 95);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(41, 19);
            this.label2.TabIndex = 1;
            this.label2.Text = "Konu";
            // 
            // cmbDersFiltre
            // 
            this.cmbDersFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersFiltre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDersFiltre.FormattingEnabled = true;
            this.cmbDersFiltre.Location = new System.Drawing.Point(130, 90);
            this.cmbDersFiltre.Name = "cmbDersFiltre";
            this.cmbDersFiltre.Size = new System.Drawing.Size(125, 25);
            this.cmbDersFiltre.TabIndex = 2;
            this.cmbDersFiltre.SelectedIndexChanged += new System.EventHandler(this.cmbDersFiltre_SelectedIndexChanged);
            // 
            // cmbKonuFiltre
            // 
            this.cmbKonuFiltre.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKonuFiltre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKonuFiltre.FormattingEnabled = true;
            this.cmbKonuFiltre.Location = new System.Drawing.Point(375, 90);
            this.cmbKonuFiltre.Name = "cmbKonuFiltre";
            this.cmbKonuFiltre.Size = new System.Drawing.Size(125, 25);
            this.cmbKonuFiltre.TabIndex = 3;
            // 
            // btnFiltrele
            // 
            this.btnFiltrele.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnFiltrele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFiltrele.FlatAppearance.BorderSize = 0;
            this.btnFiltrele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFiltrele.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnFiltrele.ForeColor = System.Drawing.Color.White;
            this.btnFiltrele.Location = new System.Drawing.Point(535, 88);
            this.btnFiltrele.Name = "btnFiltrele";
            this.btnFiltrele.Size = new System.Drawing.Size(75, 25);
            this.btnFiltrele.TabIndex = 4;
            this.btnFiltrele.Text = "Filtrele";
            this.btnFiltrele.UseVisualStyleBackColor = false;
            this.btnFiltrele.Click += new System.EventHandler(this.btnFiltrele_Click);
            // 
            // btnYenile
            // 
            this.btnYenile.BackColor = System.Drawing.Color.SlateGray;
            this.btnYenile.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnYenile.FlatAppearance.BorderSize = 0;
            this.btnYenile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYenile.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnYenile.ForeColor = System.Drawing.Color.White;
            this.btnYenile.Location = new System.Drawing.Point(635, 88);
            this.btnYenile.Name = "btnYenile";
            this.btnYenile.Size = new System.Drawing.Size(75, 25);
            this.btnYenile.TabIndex = 5;
            this.btnYenile.Text = "Yenile";
            this.btnYenile.UseVisualStyleBackColor = false;
            this.btnYenile.Click += new System.EventHandler(this.btnYenile_Click);
            // 
            // btnSil
            // 
            this.btnSil.BackColor = System.Drawing.Color.Firebrick;
            this.btnSil.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSil.FlatAppearance.BorderSize = 0;
            this.btnSil.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSil.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSil.ForeColor = System.Drawing.Color.White;
            this.btnSil.Location = new System.Drawing.Point(735, 88);
            this.btnSil.Name = "btnSil";
            this.btnSil.Size = new System.Drawing.Size(75, 25);
            this.btnSil.TabIndex = 6;
            this.btnSil.Text = "Sil";
            this.btnSil.UseVisualStyleBackColor = false;
            this.btnSil.Click += new System.EventHandler(this.btnSil_Click);
            // 
            // dgvSorular
            // 
            this.dgvSorular.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSorular.BackgroundColor = System.Drawing.Color.White;
            this.dgvSorular.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSorular.Location = new System.Drawing.Point(70, 145);
            this.dgvSorular.MultiSelect = false;
            this.dgvSorular.Name = "dgvSorular";
            this.dgvSorular.ReadOnly = true;
            this.dgvSorular.RowHeadersVisible = false;
            this.dgvSorular.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvSorular.Size = new System.Drawing.Size(745, 155);
            this.dgvSorular.TabIndex = 7;
            this.dgvSorular.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvSorular_CellClick);
            // 
            // lblSoruMetni
            // 
            this.lblSoruMetni.AutoSize = true;
            this.lblSoruMetni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoruMetni.Location = new System.Drawing.Point(70, 325);
            this.lblSoruMetni.Name = "lblSoruMetni";
            this.lblSoruMetni.Size = new System.Drawing.Size(77, 19);
            this.lblSoruMetni.TabIndex = 8;
            this.lblSoruMetni.Text = "Soru Metni";
            // 
            // txtSoruMetni
            // 
            this.txtSoruMetni.BackColor = System.Drawing.Color.White;
            this.txtSoruMetni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoruMetni.Location = new System.Drawing.Point(70, 345);
            this.txtSoruMetni.Multiline = true;
            this.txtSoruMetni.Name = "txtSoruMetni";
            this.txtSoruMetni.Size = new System.Drawing.Size(610, 60);
            this.txtSoruMetni.TabIndex = 9;
            // 
            // lblA
            // 
            this.lblA.AutoSize = true;
            this.lblA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblA.Location = new System.Drawing.Point(70, 430);
            this.lblA.Name = "lblA";
            this.lblA.Size = new System.Drawing.Size(49, 19);
            this.lblA.TabIndex = 10;
            this.lblA.Text = "A Şıkkı";
            // 
            // lblB
            // 
            this.lblB.AutoSize = true;
            this.lblB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblB.Location = new System.Drawing.Point(70, 485);
            this.lblB.Name = "lblB";
            this.lblB.Size = new System.Drawing.Size(48, 19);
            this.lblB.TabIndex = 11;
            this.lblB.Text = "B Şıkkı";
            // 
            // lblC
            // 
            this.lblC.AutoSize = true;
            this.lblC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblC.Location = new System.Drawing.Point(420, 430);
            this.lblC.Name = "lblC";
            this.lblC.Size = new System.Drawing.Size(49, 19);
            this.lblC.TabIndex = 12;
            this.lblC.Text = "C Şıkkı";
            // 
            // lblD
            // 
            this.lblD.AutoSize = true;
            this.lblD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblD.Location = new System.Drawing.Point(420, 485);
            this.lblD.Name = "lblD";
            this.lblD.Size = new System.Drawing.Size(50, 19);
            this.lblD.TabIndex = 13;
            this.lblD.Text = "D Şıkkı";
            // 
            // txtA
            // 
            this.txtA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtA.Location = new System.Drawing.Point(125, 425);
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(280, 25);
            this.txtA.TabIndex = 14;
            // 
            // txtB
            // 
            this.txtB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtB.Location = new System.Drawing.Point(125, 480);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(280, 25);
            this.txtB.TabIndex = 15;
            // 
            // txtC
            // 
            this.txtC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtC.Location = new System.Drawing.Point(475, 425);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(280, 25);
            this.txtC.TabIndex = 16;
            // 
            // txtD
            // 
            this.txtD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtD.Location = new System.Drawing.Point(475, 480);
            this.txtD.Name = "txtD";
            this.txtD.Size = new System.Drawing.Size(280, 25);
            this.txtD.TabIndex = 17;
            // 
            // lblDogruCevap
            // 
            this.lblDogruCevap.AutoSize = true;
            this.lblDogruCevap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDogruCevap.Location = new System.Drawing.Point(70, 545);
            this.lblDogruCevap.Name = "lblDogruCevap";
            this.lblDogruCevap.Size = new System.Drawing.Size(90, 19);
            this.lblDogruCevap.TabIndex = 18;
            this.lblDogruCevap.Text = "Doğru Cevap";
            // 
            // cmbDogruCevap
            // 
            this.cmbDogruCevap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDogruCevap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDogruCevap.FormattingEnabled = true;
            this.cmbDogruCevap.Location = new System.Drawing.Point(175, 540);
            this.cmbDogruCevap.Name = "cmbDogruCevap";
            this.cmbDogruCevap.Size = new System.Drawing.Size(125, 25);
            this.cmbDogruCevap.TabIndex = 19;
            // 
            // btnGuncelle
            // 
            this.btnGuncelle.BackColor = System.Drawing.Color.SeaGreen;
            this.btnGuncelle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGuncelle.FlatAppearance.BorderSize = 0;
            this.btnGuncelle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuncelle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnGuncelle.ForeColor = System.Drawing.Color.White;
            this.btnGuncelle.Location = new System.Drawing.Point(424, 534);
            this.btnGuncelle.Name = "btnGuncelle";
            this.btnGuncelle.Size = new System.Drawing.Size(135, 38);
            this.btnGuncelle.TabIndex = 20;
            this.btnGuncelle.Text = "Güncelle";
            this.btnGuncelle.UseVisualStyleBackColor = false;
            this.btnGuncelle.Click += new System.EventHandler(this.btnGuncelle_Click);
            // 
            // FrmSoruListele
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(834, 581);
            this.Controls.Add(this.btnGuncelle);
            this.Controls.Add(this.cmbDogruCevap);
            this.Controls.Add(this.lblDogruCevap);
            this.Controls.Add(this.txtD);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.lblD);
            this.Controls.Add(this.lblC);
            this.Controls.Add(this.lblB);
            this.Controls.Add(this.lblA);
            this.Controls.Add(this.txtSoruMetni);
            this.Controls.Add(this.lblSoruMetni);
            this.Controls.Add(this.dgvSorular);
            this.Controls.Add(this.btnSil);
            this.Controls.Add(this.btnYenile);
            this.Controls.Add(this.btnFiltrele);
            this.Controls.Add(this.cmbKonuFiltre);
            this.Controls.Add(this.cmbDersFiltre);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.Label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmSoruListele";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soruları Listele";
            this.Load += new System.EventHandler(this.FrmSoruListele_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSorular)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmbDersFiltre;
        private System.Windows.Forms.ComboBox cmbKonuFiltre;
        private System.Windows.Forms.Button btnFiltrele;
        private System.Windows.Forms.Button btnYenile;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.DataGridView dgvSorular;
        private System.Windows.Forms.Label lblSoruMetni;
        private System.Windows.Forms.TextBox txtSoruMetni;
        private System.Windows.Forms.Label lblA;
        private System.Windows.Forms.Label lblB;
        private System.Windows.Forms.Label lblC;
        private System.Windows.Forms.Label lblD;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtD;
        private System.Windows.Forms.Label lblDogruCevap;
        private System.Windows.Forms.ComboBox cmbDogruCevap;
        private System.Windows.Forms.Button btnGuncelle;
    }
}