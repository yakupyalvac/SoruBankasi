using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SoruBankasi
{
    public partial class FrmKonular : Form
    {
        public FrmKonular()
        {
            InitializeComponent();
        }

        private void FrmKonular_Load(object sender, EventArgs e)
        {
            DersleriListele();
            DersleriComboBoxaGetir();
            KonulariListele();
        }

        private void DersleriListele()
        {
            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "SELECT ders_id AS 'ID', ders_adi AS 'Ders Adı' FROM Dersler";

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvDersler.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dersler listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void DersleriComboBoxaGetir()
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dersler ComboBox'a yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void KonulariListele()
        {
            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"SELECT 
                                    Konular.konu_id AS 'ID',
                                    Dersler.ders_adi AS 'Ders Adı',
                                    Konular.konu_adi AS 'Konu Adı'
                               FROM Konular
                               INNER JOIN Dersler ON Konular.ders_id = Dersler.ders_id";

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvKonular.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konular listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnDersEkle_Click(object sender, EventArgs e)
        {
            if (txtDersAdi.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen ders adı giriniz.");
                return;
            }

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "INSERT INTO Dersler (ders_adi) VALUES (@ders_adi)";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@ders_adi", txtDersAdi.Text.Trim());

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Ders başarıyla eklendi.");

                txtDersAdi.Clear();
                DersleriListele();
                DersleriComboBoxaGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ders eklenirken hata oluştu: " + ex.Message);
            }
        }

        private void btnKonuEkle_Click(object sender, EventArgs e)
        {
            if (cmbDersler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ders seçiniz.");
                return;
            }

            if (txtKonuAdi.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen konu adı giriniz.");
                return;
            }

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "INSERT INTO Konular (ders_id, konu_adi) VALUES (@ders_id, @konu_adi)";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@ders_id", cmbDersler.SelectedValue);
                komut.Parameters.AddWithValue("@konu_adi", txtKonuAdi.Text.Trim());

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Konu başarıyla eklendi.");

                txtKonuAdi.Clear();
                KonulariListele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konu eklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}