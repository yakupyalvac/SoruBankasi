namespace SoruBankasi
{
    partial class FrmTestCoz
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
            this.lblDers = new System.Windows.Forms.Label();
            this.lblKonu = new System.Windows.Forms.Label();
            this.cmbDersler = new System.Windows.Forms.ComboBox();
            this.cmbKonular = new System.Windows.Forms.ComboBox();
            this.btnSoruGetir = new System.Windows.Forms.Button();
            this.lblSoruBaslik = new System.Windows.Forms.Label();
            this.lblSoruMetni = new System.Windows.Forms.Label();
            this.rbA = new System.Windows.Forms.RadioButton();
            this.rbB = new System.Windows.Forms.RadioButton();
            this.rbC = new System.Windows.Forms.RadioButton();
            this.rbD = new System.Windows.Forms.RadioButton();
            this.btnCevapla = new System.Windows.Forms.Button();
            this.btnSonraki = new System.Windows.Forms.Button();
            this.lblDogru = new System.Windows.Forms.Label();
            this.lblYanlis = new System.Windows.Forms.Label();
            this.lblPuan = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblDers
            // 
            this.lblDers.AutoSize = true;
            this.lblDers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDers.Location = new System.Drawing.Point(50, 85);
            this.lblDers.Name = "lblDers";
            this.lblDers.Size = new System.Drawing.Size(37, 19);
            this.lblDers.TabIndex = 0;
            this.lblDers.Text = "Ders";
            // 
            // lblKonu
            // 
            this.lblKonu.AutoSize = true;
            this.lblKonu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblKonu.Location = new System.Drawing.Point(305, 85);
            this.lblKonu.Name = "lblKonu";
            this.lblKonu.Size = new System.Drawing.Size(41, 19);
            this.lblKonu.TabIndex = 1;
            this.lblKonu.Text = "Konu";
            // 
            // cmbDersler
            // 
            this.cmbDersler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDersler.FormattingEnabled = true;
            this.cmbDersler.Location = new System.Drawing.Point(110, 80);
            this.cmbDersler.Name = "cmbDersler";
            this.cmbDersler.Size = new System.Drawing.Size(160, 25);
            this.cmbDersler.TabIndex = 2;
            this.cmbDersler.SelectedIndexChanged += new System.EventHandler(this.cmbDersler_SelectedIndexChanged);
            // 
            // cmbKonular
            // 
            this.cmbKonular.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKonular.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKonular.FormattingEnabled = true;
            this.cmbKonular.Location = new System.Drawing.Point(355, 80);
            this.cmbKonular.Name = "cmbKonular";
            this.cmbKonular.Size = new System.Drawing.Size(160, 25);
            this.cmbKonular.TabIndex = 3;
            this.cmbKonular.SelectedIndexChanged += new System.EventHandler(this.cmbKonular_SelectedIndexChanged);
            // 
            // btnSoruGetir
            // 
            this.btnSoruGetir.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnSoruGetir.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSoruGetir.FlatAppearance.BorderSize = 0;
            this.btnSoruGetir.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoruGetir.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSoruGetir.ForeColor = System.Drawing.Color.White;
            this.btnSoruGetir.Location = new System.Drawing.Point(585, 77);
            this.btnSoruGetir.Name = "btnSoruGetir";
            this.btnSoruGetir.Size = new System.Drawing.Size(110, 25);
            this.btnSoruGetir.TabIndex = 4;
            this.btnSoruGetir.Text = "Soru Getir";
            this.btnSoruGetir.UseVisualStyleBackColor = false;
            this.btnSoruGetir.Click += new System.EventHandler(this.btnSoruGetir_Click);
            // 
            // lblSoruBaslik
            // 
            this.lblSoruBaslik.AutoSize = true;
            this.lblSoruBaslik.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoruBaslik.Location = new System.Drawing.Point(50, 130);
            this.lblSoruBaslik.Name = "lblSoruBaslik";
            this.lblSoruBaslik.Size = new System.Drawing.Size(77, 19);
            this.lblSoruBaslik.TabIndex = 5;
            this.lblSoruBaslik.Text = "Soru Metni";
            // 
            // lblSoruMetni
            // 
            this.lblSoruMetni.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lblSoruMetni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSoruMetni.Location = new System.Drawing.Point(50, 160);
            this.lblSoruMetni.Name = "lblSoruMetni";
            this.lblSoruMetni.Size = new System.Drawing.Size(650, 85);
            this.lblSoruMetni.TabIndex = 6;
            // 
            // rbA
            // 
            this.rbA.AutoSize = true;
            this.rbA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbA.Location = new System.Drawing.Point(60, 275);
            this.rbA.Name = "rbA";
            this.rbA.Size = new System.Drawing.Size(36, 23);
            this.rbA.TabIndex = 7;
            this.rbA.TabStop = true;
            this.rbA.Text = "A";
            this.rbA.UseVisualStyleBackColor = true;
            // 
            // rbB
            // 
            this.rbB.AutoSize = true;
            this.rbB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbB.Location = new System.Drawing.Point(60, 320);
            this.rbB.Name = "rbB";
            this.rbB.Size = new System.Drawing.Size(35, 23);
            this.rbB.TabIndex = 8;
            this.rbB.TabStop = true;
            this.rbB.Text = "B";
            this.rbB.UseVisualStyleBackColor = true;
            // 
            // rbC
            // 
            this.rbC.AutoSize = true;
            this.rbC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbC.Location = new System.Drawing.Point(60, 365);
            this.rbC.Name = "rbC";
            this.rbC.Size = new System.Drawing.Size(36, 23);
            this.rbC.TabIndex = 9;
            this.rbC.TabStop = true;
            this.rbC.Text = "C";
            this.rbC.UseVisualStyleBackColor = true;
            // 
            // rbD
            // 
            this.rbD.AutoSize = true;
            this.rbD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.rbD.Location = new System.Drawing.Point(60, 410);
            this.rbD.Name = "rbD";
            this.rbD.Size = new System.Drawing.Size(37, 23);
            this.rbD.TabIndex = 10;
            this.rbD.TabStop = true;
            this.rbD.Text = "D";
            this.rbD.UseVisualStyleBackColor = true;
            // 
            // btnCevapla
            // 
            this.btnCevapla.BackColor = System.Drawing.Color.SeaGreen;
            this.btnCevapla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnCevapla.FlatAppearance.BorderSize = 0;
            this.btnCevapla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCevapla.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnCevapla.ForeColor = System.Drawing.Color.White;
            this.btnCevapla.Location = new System.Drawing.Point(98, 465);
            this.btnCevapla.Name = "btnCevapla";
            this.btnCevapla.Size = new System.Drawing.Size(120, 30);
            this.btnCevapla.TabIndex = 11;
            this.btnCevapla.Text = "Cevapla";
            this.btnCevapla.UseVisualStyleBackColor = false;
            this.btnCevapla.Click += new System.EventHandler(this.btnCevapla_Click);
            // 
            // btnSonraki
            // 
            this.btnSonraki.BackColor = System.Drawing.Color.SlateGray;
            this.btnSonraki.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSonraki.FlatAppearance.BorderSize = 0;
            this.btnSonraki.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSonraki.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnSonraki.ForeColor = System.Drawing.Color.White;
            this.btnSonraki.Location = new System.Drawing.Point(238, 465);
            this.btnSonraki.Name = "btnSonraki";
            this.btnSonraki.Size = new System.Drawing.Size(120, 30);
            this.btnSonraki.TabIndex = 12;
            this.btnSonraki.Text = "Sonraki Soru";
            this.btnSonraki.UseVisualStyleBackColor = false;
            this.btnSonraki.Click += new System.EventHandler(this.btnSonraki_Click);
            // 
            // lblDogru
            // 
            this.lblDogru.AutoSize = true;
            this.lblDogru.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDogru.Location = new System.Drawing.Point(50, 530);
            this.lblDogru.Name = "lblDogru";
            this.lblDogru.Size = new System.Drawing.Size(63, 19);
            this.lblDogru.TabIndex = 13;
            this.lblDogru.Text = "Doğru: 0";
            // 
            // lblYanlis
            // 
            this.lblYanlis.AutoSize = true;
            this.lblYanlis.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblYanlis.Location = new System.Drawing.Point(165, 530);
            this.lblYanlis.Name = "lblYanlis";
            this.lblYanlis.Size = new System.Drawing.Size(58, 19);
            this.lblYanlis.TabIndex = 14;
            this.lblYanlis.Text = "Yanlış: 0";
            // 
            // lblPuan
            // 
            this.lblPuan.AutoSize = true;
            this.lblPuan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblPuan.Location = new System.Drawing.Point(280, 530);
            this.lblPuan.Name = "lblPuan";
            this.lblPuan.Size = new System.Drawing.Size(55, 19);
            this.lblPuan.TabIndex = 15;
            this.lblPuan.Text = "Puan: 0";
            // 
            // FrmTestCoz
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(764, 561);
            this.Controls.Add(this.lblPuan);
            this.Controls.Add(this.lblYanlis);
            this.Controls.Add(this.lblDogru);
            this.Controls.Add(this.btnSonraki);
            this.Controls.Add(this.btnCevapla);
            this.Controls.Add(this.rbD);
            this.Controls.Add(this.rbC);
            this.Controls.Add(this.rbB);
            this.Controls.Add(this.rbA);
            this.Controls.Add(this.lblSoruMetni);
            this.Controls.Add(this.lblSoruBaslik);
            this.Controls.Add(this.btnSoruGetir);
            this.Controls.Add(this.cmbKonular);
            this.Controls.Add(this.cmbDersler);
            this.Controls.Add(this.lblKonu);
            this.Controls.Add(this.lblDers);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmTestCoz";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Test Çöz";
            this.Load += new System.EventHandler(this.FrmTestCoz_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblDers;
        private System.Windows.Forms.Label lblKonu;
        private System.Windows.Forms.ComboBox cmbDersler;
        private System.Windows.Forms.ComboBox cmbKonular;
        private System.Windows.Forms.Button btnSoruGetir;
        private System.Windows.Forms.Label lblSoruBaslik;
        private System.Windows.Forms.Label lblSoruMetni;
        private System.Windows.Forms.RadioButton rbA;
        private System.Windows.Forms.RadioButton rbB;
        private System.Windows.Forms.RadioButton rbC;
        private System.Windows.Forms.RadioButton rbD;
        private System.Windows.Forms.Button btnCevapla;
        private System.Windows.Forms.Button btnSonraki;
        private System.Windows.Forms.Label lblDogru;
        private System.Windows.Forms.Label lblYanlis;
        private System.Windows.Forms.Label lblPuan;
    }
}