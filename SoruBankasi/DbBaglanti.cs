using System.Data.SqlClient;

namespace SoruBankasi
{
    internal class DbBaglanti
    {
        public static SqlConnection BaglantiGetir()
        {
            SqlConnection baglanti = new SqlConnection(
                @"Server=localhost\SQLEXPRESS;Database=SoruBankasiDb;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return baglanti;
        }
    }
}