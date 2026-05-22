using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SoruBankasi
{
    public partial class FrmSoruEkle : Form
    {
        public FrmSoruEkle()
        {
            InitializeComponent();
        }

        private void FrmSoruEkle_Load(object sender, EventArgs e)
        {
            DersleriGetir();

            cmbDogruCevap.Items.Clear();
            cmbDogruCevap.Items.Add("A");
            cmbDogruCevap.Items.Add("B");
            cmbDogruCevap.Items.Add("C");
            cmbDogruCevap.Items.Add("D");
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

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (cmbDersler.SelectedValue == null)
            {
                MessageBox.Show("Lütfen ders seçiniz.");
                return;
            }

            if (cmbKonular.SelectedValue == null)
            {
                MessageBox.Show("Lütfen konu seçiniz.");
                return;
            }

            if (txtSoruMetni.Text.Trim() == "" ||
                txtA.Text.Trim() == "" ||
                txtB.Text.Trim() == "" ||
                txtC.Text.Trim() == "" ||
                txtD.Text.Trim() == "" ||
                cmbDogruCevap.Text.Trim() == "")
            {
                MessageBox.Show("Lütfen tüm alanları doldurunuz.");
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
                dersId = Convert.ToInt32(cmbDersler.SelectedValue);
            }

            if (cmbKonular.SelectedValue is DataRowView konuRow)
            {
                konuId = Convert.ToInt32(konuRow["konu_id"]);
            }
            else
            {
                konuId = Convert.ToInt32(cmbKonular.SelectedValue);
            }

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"INSERT INTO Sorular 
                       (ders_id, konu_id, soru_metni, A, B, C, D, dogru_cevap)
                       VALUES
                       (@ders_id, @konu_id, @soru_metni, @A, @B, @C, @D, @dogru_cevap)";

                SqlCommand komut = new SqlCommand(sql, baglanti);

                komut.Parameters.AddWithValue("@ders_id", dersId);
                komut.Parameters.AddWithValue("@konu_id", konuId);
                komut.Parameters.AddWithValue("@soru_metni", txtSoruMetni.Text.Trim());
                komut.Parameters.AddWithValue("@A", txtA.Text.Trim());
                komut.Parameters.AddWithValue("@B", txtB.Text.Trim());
                komut.Parameters.AddWithValue("@C", txtC.Text.Trim());
                komut.Parameters.AddWithValue("@D", txtD.Text.Trim());
                komut.Parameters.AddWithValue("@dogru_cevap", cmbDogruCevap.Text.Trim());

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Soru başarıyla eklendi.");

                txtSoruMetni.Clear();
                txtA.Clear();
                txtB.Clear();
                txtC.Clear();
                txtD.Clear();
                cmbDogruCevap.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru eklenirken hata oluştu: " + ex.Message);
            }
        }
    }
}