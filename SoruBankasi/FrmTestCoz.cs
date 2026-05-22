using System;
using System.Data;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace SoruBankasi
{
    public partial class FrmTestCoz : Form
    {
        int mevcutSoruId = 0;
        string dogruCevap = "";
        int dogruSayisi = 0;
        int yanlisSayisi = 0;
        bool cevaplandiMi = false;
        List<int> cozulenSorular = new List<int>();

        public FrmTestCoz()
        {
            InitializeComponent();
        }

        private void FrmTestCoz_Load(object sender, EventArgs e)
        {
            DersleriGetir();
            SayaclariGuncelle();

            btnCevapla.Enabled = false;
            rbA.Enabled = false;
            rbB.Enabled = false;
            rbC.Enabled = false;
            rbD.Enabled = false;
        }

        private void DersleriGetir()
        {
            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "SELECT ders_id, ders_adi FROM Dersler";

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbDersler.DataSource = dt;
                cmbDersler.DisplayMember = "ders_adi";
                cmbDersler.ValueMember = "ders_id";

                baglanti.Close();

                KonulariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dersler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void KonulariGetir()
        {
            if (cmbDersler.SelectedValue == null)
                return;

            int dersId;

            if (cmbDersler.SelectedValue is DataRowView rowView)
            {
                dersId = Convert.ToInt32(rowView["ders_id"]);
            }
            else
            {
                if (!int.TryParse(cmbDersler.SelectedValue.ToString(), out dersId))
                    return;
            }

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "SELECT konu_id, konu_adi FROM Konular WHERE ders_id = @ders_id";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@ders_id", dersId);

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbKonular.DataSource = dt;
                cmbKonular.DisplayMember = "konu_adi";
                cmbKonular.ValueMember = "konu_id";

                baglanti.Close();

                TestiSifirla();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konular yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void cmbDersler_SelectedIndexChanged(object sender, EventArgs e)
        {
            KonulariGetir();
        }

        private void cmbKonular_SelectedIndexChanged(object sender, EventArgs e)
        {
            TestiSifirla();
        }

        private void btnSoruGetir_Click(object sender, EventArgs e)
        {
            RastgeleSoruGetir();
        }

        private void btnSonraki_Click(object sender, EventArgs e)
        {
            RastgeleSoruGetir();
        }

        private void RastgeleSoruGetir()
        {
            if (cmbDersler.SelectedValue == null || cmbKonular.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ders ve konu seçiniz.");
                return;
            }

            int dersId;
            int konuId;

            if (cmbDersler.SelectedValue is DataRowView dersRow)
            {
                dersId = Convert.ToInt32(dersRow["ders_id"]);
            }
            else
            {
                if (!int.TryParse(cmbDersler.SelectedValue.ToString(), out dersId))
                    return;
            }

            if (cmbKonular.SelectedValue is DataRowView konuRow)
            {
                konuId = Convert.ToInt32(konuRow["konu_id"]);
            }
            else
            {
                if (!int.TryParse(cmbKonular.SelectedValue.ToString(), out konuId))
                    return;
            }

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"SELECT TOP 1 *
                               FROM Sorular
                               WHERE ders_id = @ders_id AND konu_id = @konu_id";

                if (cozulenSorular.Count > 0)
                {
                    sql += " AND soru_id NOT IN (" + string.Join(",", cozulenSorular) + ")";
                }

                sql += " ORDER BY NEWID()";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@ders_id", dersId);
                komut.Parameters.AddWithValue("@konu_id", konuId);

                SqlDataReader dr = komut.ExecuteReader();

                if (dr.Read())
                {
                    mevcutSoruId = Convert.ToInt32(dr["soru_id"]);
                    dogruCevap = dr["dogru_cevap"].ToString();

                    lblSoruMetni.Text = dr["soru_metni"].ToString();

                    rbA.Text = "A) " + dr["A"].ToString();
                    rbB.Text = "B) " + dr["B"].ToString();
                    rbC.Text = "C) " + dr["C"].ToString();
                    rbD.Text = "D) " + dr["D"].ToString();

                    rbA.Checked = false;
                    rbB.Checked = false;
                    rbC.Checked = false;
                    rbD.Checked = false;

                    cevaplandiMi = false;

                    btnCevapla.Enabled = true;
                    rbA.Enabled = true;
                    rbB.Enabled = true;
                    rbC.Enabled = true;
                    rbD.Enabled = true;
                }
                else
                {
                    mevcutSoruId = 0;
                    dogruCevap = "";
                    cevaplandiMi = false;

                    lblSoruMetni.Text = "Bu ders ve konudaki tüm soruları çözdünüz.";

                    rbA.Text = "A)";
                    rbB.Text = "B)";
                    rbC.Text = "C)";
                    rbD.Text = "D)";

                    rbA.Checked = false;
                    rbB.Checked = false;
                    rbC.Checked = false;
                    rbD.Checked = false;

                    btnCevapla.Enabled = false;

                    rbA.Enabled = false;
                    rbB.Enabled = false;
                    rbC.Enabled = false;
                    rbD.Enabled = false;

                    MessageBox.Show("Bu ders ve konudaki tüm soruları çözdünüz.");
                }

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru getirilirken hata oluştu: " + ex.Message);
            }
        }

        private void btnCevapla_Click(object sender, EventArgs e)
        {
            if (mevcutSoruId == 0)
            {
                MessageBox.Show("Önce soru getiriniz.");
                return;
            }

            if (cevaplandiMi)
            {
                MessageBox.Show("Bu soruyu zaten cevapladınız. Sonraki soruya geçiniz.");
                return;
            }

            string kullaniciCevap = "";

            if (rbA.Checked)
                kullaniciCevap = "A";
            else if (rbB.Checked)
                kullaniciCevap = "B";
            else if (rbC.Checked)
                kullaniciCevap = "C";
            else if (rbD.Checked)
                kullaniciCevap = "D";

            if (kullaniciCevap == "")
            {
                MessageBox.Show("Lütfen bir cevap seçiniz.");
                return;
            }

            if (kullaniciCevap == dogruCevap)
            {
                dogruSayisi++;
                MessageBox.Show("Doğru cevap!");
            }
            else
            {
                yanlisSayisi++;
                MessageBox.Show("Yanlış cevap. Doğru cevap: " + dogruCevap);
            }

            cevaplandiMi = true;

            if (!cozulenSorular.Contains(mevcutSoruId))
            {
                cozulenSorular.Add(mevcutSoruId);
            }

            btnCevapla.Enabled = false;

            rbA.Enabled = false;
            rbB.Enabled = false;
            rbC.Enabled = false;
            rbD.Enabled = false;

            SayaclariGuncelle();
        }

        private void SayaclariGuncelle()
        {
            int puan = dogruSayisi * 10;

            lblDogru.Text = "Doğru: " + dogruSayisi;
            lblYanlis.Text = "Yanlış: " + yanlisSayisi;
            lblPuan.Text = "Puan: " + puan;
        }

        private void TestiSifirla()
        {
            mevcutSoruId = 0;
            dogruCevap = "";
            dogruSayisi = 0;
            yanlisSayisi = 0;
            cevaplandiMi = false;
            cozulenSorular.Clear();

            lblSoruMetni.Text = "Soru burada görünecek.";

            rbA.Text = "A)";
            rbB.Text = "B)";
            rbC.Text = "C)";
            rbD.Text = "D)";

            rbA.Checked = false;
            rbB.Checked = false;
            rbC.Checked = false;
            rbD.Checked = false;

            rbA.Enabled = false;
            rbB.Enabled = false;
            rbC.Enabled = false;
            rbD.Enabled = false;

            btnCevapla.Enabled = false;

            SayaclariGuncelle();
        }
    }
}