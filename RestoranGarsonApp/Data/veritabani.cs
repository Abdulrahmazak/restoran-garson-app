using Microsoft.Data.SqlClient;

namespace RestoranGarsonApp.Data
{
    public static class Veritabani
    {
        private static readonly string connectionString =
            "Server=.;Database=RestoranProje;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection BaglantiOlustur()
        {
            return new SqlConnection(connectionString);
        }
    }
}