namespace SoruBankasi
{
    partial class FrmAnaMenu
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.btnSoruEkle = new System.Windows.Forms.Button();
            this.btnSorulariListele = new System.Windows.Forms.Button();
            this.btnTestCoz = new System.Windows.Forms.Button();
            this.btnKonular = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.btnBaglantiTest = new System.Windows.Forms.Button();
            this.lblAciklama = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnSoruEkle
            // 
            this.btnSoruEkle.BackColor = System.Drawing.Color.DodgerBlue;
            this.btnSoruEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSoruEkle.FlatAppearance.BorderSize = 0;
            this.btnSoruEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSoruEkle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.btnSoruEkle.ForeColor = System.Drawing.Color.White;
            this.btnSoruEkle.Location = new System.Drawing.Point(200, 125);
            this.btnSoruEkle.Name = "btnSoruEkle";
            this.btnSoruEkle.Size = new System.Drawing.Size(260, 48);
            this.btnSoruEkle.TabIndex = 0;
            this.btnSoruEkle.Text = "Soru Ekle";
            this.btnSoruEkle.UseVisualStyleBackColor = false;
            this.btnSoruEkle.Click += new System.EventHandler(this.btnSoruEkle_Click);
            // 
            // btnSorulariListele
            // 
            this.btnSorulariListele.BackColor = System.Drawing.Color.SlateBlue;
            this.btnSorulariListele.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSorulariListele.FlatAppearance.BorderSize = 0;
            this.btnSorulariListele.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSorulariListele.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnSorulariListele.ForeColor = System.Drawing.Color.White;
            this.btnSorulariListele.Location = new System.Drawing.Point(200, 185);
            this.btnSorulariListele.Name = "btnSorulariListele";
            this.btnSorulariListele.Size = new System.Drawing.Size(260, 48);
            this.btnSorulariListele.TabIndex = 1;
            this.btnSorulariListele.Text = "Soruları Listele";
            this.btnSorulariListele.UseVisualStyleBackColor = false;
            this.btnSorulariListele.Click += new System.EventHandler(this.btnSorulariListele_Click);
            // 
            // btnTestCoz
            // 
            this.btnTestCoz.BackColor = System.Drawing.Color.SeaGreen;
            this.btnTestCoz.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTestCoz.FlatAppearance.BorderSize = 0;
            this.btnTestCoz.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestCoz.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnTestCoz.ForeColor = System.Drawing.Color.White;
            this.btnTestCoz.Location = new System.Drawing.Point(200, 245);
            this.btnTestCoz.Name = "btnTestCoz";
            this.btnTestCoz.Size = new System.Drawing.Size(260, 48);
            this.btnTestCoz.TabIndex = 2;
            this.btnTestCoz.Text = "Test Çöz";
            this.btnTestCoz.UseVisualStyleBackColor = false;
            this.btnTestCoz.Click += new System.EventHandler(this.btnTestCoz_Click);
            // 
            // btnKonular
            // 
            this.btnKonular.BackColor = System.Drawing.Color.OrangeRed;
            this.btnKonular.FlatAppearance.BorderSize = 0;
            this.btnKonular.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnKonular.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.btnKonular.ForeColor = System.Drawing.Color.White;
            this.btnKonular.Location = new System.Drawing.Point(200, 305);
            this.btnKonular.Name = "btnKonular";
            this.btnKonular.Size = new System.Drawing.Size(260, 48);
            this.btnKonular.TabIndex = 3;
            this.btnKonular.Text = "Konular";
            this.btnKonular.UseVisualStyleBackColor = false;
            this.btnKonular.Click += new System.EventHandler(this.btnKonular_Click);
            // 
            // btnCikis
            // 
            this.btnCikis.BackColor = System.Drawing.Color.Firebrick;
            this.btnCikis.FlatAppearance.BorderSize = 0;
            this.btnCikis.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCikis.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCikis.ForeColor = System.Drawing.Color.White;
            this.btnCikis.Location = new System.Drawing.Point(200, 380);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(125, 42);
            this.btnCikis.TabIndex = 4;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = false;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(215, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(232, 47);
            this.label1.TabIndex = 5;
            this.label1.Text = "Soru Bankası";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // btnBaglantiTest
            // 
            this.btnBaglantiTest.BackColor = System.Drawing.Color.SlateGray;
            this.btnBaglantiTest.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnBaglantiTest.FlatAppearance.BorderSize = 0;
            this.btnBaglantiTest.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBaglantiTest.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnBaglantiTest.ForeColor = System.Drawing.Color.White;
            this.btnBaglantiTest.Location = new System.Drawing.Point(335, 380);
            this.btnBaglantiTest.Name = "btnBaglantiTest";
            this.btnBaglantiTest.Size = new System.Drawing.Size(125, 42);
            this.btnBaglantiTest.TabIndex = 6;
            this.btnBaglantiTest.Text = "Veritabanı";
            this.btnBaglantiTest.UseVisualStyleBackColor = false;
            this.btnBaglantiTest.Click += new System.EventHandler(this.btnBaglantiTest_Click);
            // 
            // lblAciklama
            // 
            this.lblAciklama.AutoSize = true;
            this.lblAciklama.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.lblAciklama.Location = new System.Drawing.Point(210, 82);
            this.lblAciklama.Name = "lblAciklama";
            this.lblAciklama.Size = new System.Drawing.Size(247, 17);
            this.lblAciklama.TabIndex = 7;
            this.lblAciklama.Text = "Ders, konu ve sorularınızı kolayca yönetin";
            // 
            // FrmAnaMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(684, 481);
            this.Controls.Add(this.lblAciklama);
            this.Controls.Add(this.btnBaglantiTest);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnKonular);
            this.Controls.Add(this.btnTestCoz);
            this.Controls.Add(this.btnSorulariListele);
            this.Controls.Add(this.btnSoruEkle);
            this.Name = "FrmAnaMenu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = " ";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSoruEkle;
        private System.Windows.Forms.Button btnSorulariListele;
        private System.Windows.Forms.Button btnTestCoz;
        private System.Windows.Forms.Button btnKonular;
        private System.Windows.Forms.Button btnCikis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnBaglantiTest;
        private System.Windows.Forms.Label lblAciklama;
    }
}

