namespace SoruBankasi
{
    partial class FrmSoruEkle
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.cmbDersler = new System.Windows.Forms.ComboBox();
            this.cmbKonular = new System.Windows.Forms.ComboBox();
            this.cmbDogruCevap = new System.Windows.Forms.ComboBox();
            this.txtA = new System.Windows.Forms.TextBox();
            this.txtSoruMetni = new System.Windows.Forms.TextBox();
            this.txtD = new System.Windows.Forms.TextBox();
            this.txtC = new System.Windows.Forms.TextBox();
            this.txtB = new System.Windows.Forms.TextBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label1.Location = new System.Drawing.Point(94, 62);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(35, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Ders";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label2.Location = new System.Drawing.Point(94, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Konu";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label3.Location = new System.Drawing.Point(94, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "Soru Metni";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(94, 262);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(45, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "A Şıkkı";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label5.Location = new System.Drawing.Point(94, 302);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(44, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "B Şıkkı";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label6.Location = new System.Drawing.Point(94, 342);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(45, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "C Şıkkı";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label7.Location = new System.Drawing.Point(94, 382);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(46, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "D Şıkkı";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.label8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label8.Location = new System.Drawing.Point(94, 427);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(85, 17);
            this.label8.TabIndex = 7;
            this.label8.Text = "Doğru Cevap";
            // 
            // cmbDersler
            // 
            this.cmbDersler.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDersler.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDersler.FormattingEnabled = true;
            this.cmbDersler.Location = new System.Drawing.Point(209, 57);
            this.cmbDersler.Name = "cmbDersler";
            this.cmbDersler.Size = new System.Drawing.Size(180, 25);
            this.cmbDersler.TabIndex = 8;
            this.cmbDersler.SelectedIndexChanged += new System.EventHandler(this.cmbDersler_SelectedIndexChanged);
            // 
            // cmbKonular
            // 
            this.cmbKonular.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKonular.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbKonular.FormattingEnabled = true;
            this.cmbKonular.Location = new System.Drawing.Point(209, 97);
            this.cmbKonular.Name = "cmbKonular";
            this.cmbKonular.Size = new System.Drawing.Size(180, 25);
            this.cmbKonular.TabIndex = 9;
            // 
            // cmbDogruCevap
            // 
            this.cmbDogruCevap.BackColor = System.Drawing.Color.White;
            this.cmbDogruCevap.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDogruCevap.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbDogruCevap.FormattingEnabled = true;
            this.cmbDogruCevap.Location = new System.Drawing.Point(209, 422);
            this.cmbDogruCevap.Name = "cmbDogruCevap";
            this.cmbDogruCevap.Size = new System.Drawing.Size(180, 25);
            this.cmbDogruCevap.TabIndex = 10;
            // 
            // txtA
            // 
            this.txtA.BackColor = System.Drawing.Color.White;
            this.txtA.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtA.Location = new System.Drawing.Point(209, 257);
            this.txtA.Multiline = true;
            this.txtA.Name = "txtA";
            this.txtA.Size = new System.Drawing.Size(430, 28);
            this.txtA.TabIndex = 11;
            // 
            // txtSoruMetni
            // 
            this.txtSoruMetni.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSoruMetni.Location = new System.Drawing.Point(209, 147);
            this.txtSoruMetni.Multiline = true;
            this.txtSoruMetni.Name = "txtSoruMetni";
            this.txtSoruMetni.Size = new System.Drawing.Size(430, 90);
            this.txtSoruMetni.TabIndex = 12;
            // 
            // txtD
            // 
            this.txtD.BackColor = System.Drawing.Color.White;
            this.txtD.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtD.Location = new System.Drawing.Point(209, 377);
            this.txtD.Name = "txtD";
            this.txtD.Size = new System.Drawing.Size(430, 25);
            this.txtD.TabIndex = 13;
            // 
            // txtC
            // 
            this.txtC.BackColor = System.Drawing.Color.White;
            this.txtC.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtC.Location = new System.Drawing.Point(209, 337);
            this.txtC.Name = "txtC";
            this.txtC.Size = new System.Drawing.Size(430, 25);
            this.txtC.TabIndex = 14;
            // 
            // txtB
            // 
            this.txtB.BackColor = System.Drawing.Color.White;
            this.txtB.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtB.Location = new System.Drawing.Point(209, 297);
            this.txtB.Name = "txtB";
            this.txtB.Size = new System.Drawing.Size(430, 25);
            this.txtB.TabIndex = 28;
            // 
            // btnKaydet
            // 
            this.btnKaydet.BackColor = System.Drawing.Color.SeaGreen;
            this.btnKaydet.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnKaydet.FlatAppearance.BorderSize = 0;
            this.btnKaydet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKaydet.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnKaydet.ForeColor = System.Drawing.Color.White;
            this.btnKaydet.Location = new System.Drawing.Point(298, 472);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(180, 35);
            this.btnKaydet.TabIndex = 16;
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = false;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // FrmSoruEkle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(744, 581);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.txtB);
            this.Controls.Add(this.txtC);
            this.Controls.Add(this.txtD);
            this.Controls.Add(this.txtSoruMetni);
            this.Controls.Add(this.txtA);
            this.Controls.Add(this.cmbDogruCevap);
            this.Controls.Add(this.cmbKonular);
            this.Controls.Add(this.cmbDersler);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmSoruEkle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Soru Ekle";
            this.Load += new System.EventHandler(this.FrmSoruEkle_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox cmbDersler;
        private System.Windows.Forms.ComboBox cmbKonular;
        private System.Windows.Forms.ComboBox cmbDogruCevap;
        private System.Windows.Forms.TextBox txtA;
        private System.Windows.Forms.TextBox txtSoruMetni;
        private System.Windows.Forms.TextBox txtD;
        private System.Windows.Forms.TextBox txtC;
        private System.Windows.Forms.TextBox txtB;
        private System.Windows.Forms.Button btnKaydet;
    }
}