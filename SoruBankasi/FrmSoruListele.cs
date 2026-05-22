using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace SoruBankasi
{
    public partial class FrmSoruListele : Form
    {
        int secilenSoruId = 0;

        public FrmSoruListele()
        {
            InitializeComponent();
        }

        private void FrmSoruListele_Load(object sender, EventArgs e)
        {
            DersleriGetir();
            KonulariGetir();
            SorulariListele();

            cmbDogruCevap.Items.Clear();
            cmbDogruCevap.Items.Add("A");
            cmbDogruCevap.Items.Add("B");
            cmbDogruCevap.Items.Add("C");
            cmbDogruCevap.Items.Add("D");
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (secilenSoruId == 0)
            {
                MessageBox.Show("Lütfen güncellemek için bir soru seçiniz.");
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

            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"UPDATE Sorular SET
                                    soru_metni = @soru_metni,
                                    A = @A,
                                    B = @B,
                                    C = @C,
                                    D = @D,
                                    dogru_cevap = @dogru_cevap
                               WHERE soru_id = @soru_id";

                SqlCommand komut = new SqlCommand(sql, baglanti);

                komut.Parameters.AddWithValue("@soru_metni", txtSoruMetni.Text.Trim());
                komut.Parameters.AddWithValue("@A", txtA.Text.Trim());
                komut.Parameters.AddWithValue("@B", txtB.Text.Trim());
                komut.Parameters.AddWithValue("@C", txtC.Text.Trim());
                komut.Parameters.AddWithValue("@D", txtD.Text.Trim());
                komut.Parameters.AddWithValue("@dogru_cevap", cmbDogruCevap.Text.Trim());
                komut.Parameters.AddWithValue("@soru_id", secilenSoruId);

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Soru başarıyla güncellendi.");

                SorulariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru güncellenirken hata oluştu: " + ex.Message);
            }
        }

        private void Temizle()
        {
            secilenSoruId = 0;

            txtSoruMetni.Clear();
            txtA.Clear();
            txtB.Clear();
            txtC.Clear();
            txtD.Clear();
            cmbDogruCevap.SelectedIndex = -1;
        }

        private void dgvSorular_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow satir = dgvSorular.Rows[e.RowIndex];

            secilenSoruId = Convert.ToInt32(satir.Cells["ID"].Value);

            txtSoruMetni.Text = satir.Cells["Soru"].Value.ToString();
            txtA.Text = satir.Cells["A"].Value.ToString();
            txtB.Text = satir.Cells["B"].Value.ToString();
            txtC.Text = satir.Cells["C"].Value.ToString();
            txtD.Text = satir.Cells["D"].Value.ToString();
            cmbDogruCevap.Text = satir.Cells["Doğru Cevap"].Value.ToString();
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

                DataRow row = dt.NewRow();
                row["ders_id"] = 0;
                row["ders_adi"] = "Tüm Dersler";
                dt.Rows.InsertAt(row, 0);

                cmbDersFiltre.DataSource = dt;
                cmbDersFiltre.DisplayMember = "ders_adi";
                cmbDersFiltre.ValueMember = "ders_id";

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Dersler yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void KonulariGetir()
        {
            try
            {
                int dersId = ComboBoxDegerAl(cmbDersFiltre, "ders_id");

                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql;
                SqlCommand komut;

                if (dersId == 0)
                {
                    sql = "SELECT konu_id, konu_adi FROM Konular";
                    komut = new SqlCommand(sql, baglanti);
                }
                else
                {
                    sql = "SELECT konu_id, konu_adi FROM Konular WHERE ders_id = @ders_id";
                    komut = new SqlCommand(sql, baglanti);
                    komut.Parameters.AddWithValue("@ders_id", dersId);
                }

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow row = dt.NewRow();
                row["konu_id"] = 0;
                row["konu_adi"] = "Tüm Konular";
                dt.Rows.InsertAt(row, 0);

                cmbKonuFiltre.DataSource = dt;
                cmbKonuFiltre.DisplayMember = "konu_adi";
                cmbKonuFiltre.ValueMember = "konu_id";

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Konular yüklenirken hata oluştu: " + ex.Message);
            }
        }

        private void SorulariListele()
        {
            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"SELECT 
                                    Sorular.soru_id AS 'ID',
                                    Dersler.ders_adi AS 'Ders',
                                    Konular.konu_adi AS 'Konu',
                                    Sorular.soru_metni AS 'Soru',
                                    Sorular.A AS 'A',
                                    Sorular.B AS 'B',
                                    Sorular.C AS 'C',
                                    Sorular.D AS 'D',
                                    Sorular.dogru_cevap AS 'Doğru Cevap'
                               FROM Sorular
                               INNER JOIN Dersler ON Sorular.ders_id = Dersler.ders_id
                               INNER JOIN Konular ON Sorular.konu_id = Konular.konu_id";

                SqlDataAdapter da = new SqlDataAdapter(sql, baglanti);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSorular.DataSource = dt;
                dgvSorular.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvSorular.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                dgvSorular.MultiSelect = false;
                dgvSorular.ReadOnly = true;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorular listelenirken hata oluştu: " + ex.Message);
            }
        }

        private void cmbDersFiltre_SelectedIndexChanged(object sender, EventArgs e)
        {
            KonulariGetir();
        }

        private void btnYenile_Click(object sender, EventArgs e)
        {
            SorulariListele();
        }

        private void btnFiltrele_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = @"SELECT 
                                    Sorular.soru_id AS 'ID',
                                    Dersler.ders_adi AS 'Ders',
                                    Konular.konu_adi AS 'Konu',
                                    Sorular.soru_metni AS 'Soru',
                                    Sorular.A AS 'A',
                                    Sorular.B AS 'B',
                                    Sorular.C AS 'C',
                                    Sorular.D AS 'D',
                                    Sorular.dogru_cevap AS 'Doğru Cevap'
                               FROM Sorular
                               INNER JOIN Dersler ON Sorular.ders_id = Dersler.ders_id
                               INNER JOIN Konular ON Sorular.konu_id = Konular.konu_id
                               WHERE 1=1";

                SqlCommand komut = new SqlCommand();
                komut.Connection = baglanti;

                int dersId;
                if (cmbDersFiltre.SelectedValue != null &&
                    int.TryParse(cmbDersFiltre.SelectedValue.ToString(), out dersId) &&
                    dersId != 0)
                {
                    sql += " AND Sorular.ders_id = @ders_id";
                    komut.Parameters.AddWithValue("@ders_id", dersId);
                }

                int konuId;
                if (cmbKonuFiltre.SelectedValue != null &&
                    int.TryParse(cmbKonuFiltre.SelectedValue.ToString(), out konuId) &&
                    konuId != 0)
                {
                    sql += " AND Sorular.konu_id = @konu_id";
                    komut.Parameters.AddWithValue("@konu_id", konuId);
                }

                komut.CommandText = sql;

                SqlDataAdapter da = new SqlDataAdapter(komut);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvSorular.DataSource = dt;

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filtreleme yapılırken hata oluştu: " + ex.Message);
            }
        }

        private int ComboBoxDegerAl(ComboBox cmb, string valueMember)
        {
            if (cmb.SelectedValue == null)
                return 0;

            if (cmb.SelectedValue is DataRowView rowView)
            {
                return Convert.ToInt32(rowView[valueMember]);
            }

            int sonuc;
            if (int.TryParse(cmb.SelectedValue.ToString(), out sonuc))
                return sonuc;

            return 0;
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvSorular.SelectedRows.Count == 0)
            {
                MessageBox.Show("Lütfen silmek için bir soru seçiniz.");
                return;
            }

            DialogResult sonuc = MessageBox.Show(
                "Seçili soruyu silmek istediğinize emin misiniz?",
                "Silme Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (sonuc == DialogResult.No)
                return;

            try
            {
                int soruId = Convert.ToInt32(dgvSorular.SelectedRows[0].Cells["ID"].Value);

                SqlConnection baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                string sql = "DELETE FROM Sorular WHERE soru_id = @soru_id";

                SqlCommand komut = new SqlCommand(sql, baglanti);
                komut.Parameters.AddWithValue("@soru_id", soruId);

                komut.ExecuteNonQuery();

                baglanti.Close();

                MessageBox.Show("Soru başarıyla silindi.");
                SorulariListele();
                Temizle();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Soru silinirken hata oluştu: " + ex.Message);
            }
        }
    }
}