using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SoruBankasi
{
    public partial class FrmAnaMenu : Form
    {
        public FrmAnaMenu()
        {
            InitializeComponent();
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnBaglantiTest_Click(object sender, EventArgs e)
        {
            try
            {
                var baglanti = DbBaglanti.BaglantiGetir();
                baglanti.Open();

                MessageBox.Show("SQL bağlantısı başarılı!");

                baglanti.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bağlantı hatası: " + ex.Message);
            }
        }

        private void btnKonular_Click(object sender, EventArgs e)
        {
            FrmKonular frm = new FrmKonular();
            frm.ShowDialog();
        }

        private void btnSoruEkle_Click(object sender, EventArgs e)
        {
            FrmSoruEkle frm = new FrmSoruEkle();
            frm.ShowDialog();
        }

        private void btnSorulariListele_Click(object sender, EventArgs e)
        {
            FrmSoruListele frm = new FrmSoruListele();
            frm.ShowDialog();
        }

        private void btnTestCoz_Click(object sender, EventArgs e)
        {
            try
            {
                using (FrmTestCoz frm = new FrmTestCoz())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Test Çöz ekranı açılırken hata oluştu: " + ex.Message,
                    "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
