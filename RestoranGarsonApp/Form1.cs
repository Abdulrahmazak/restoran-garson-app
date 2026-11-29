using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class Form1 : Form
    {
        // Başarılı girişten sonra Program.Main tarafından okunur.
        public int GirisYapanPersonelId { get; private set; }

        public string GirisYapanAdSoyad { get; private set; } = "";

        public string GirisYapanRol { get; private set; } = "";

        public Form1()
        {
            InitializeComponent();
        }

        private void GirisBtn_Click_1(object sender, EventArgs e)
        {
            string kullaniciAdi = KullaniciAdiTxt.Text.Trim();
            string sifre = SifreTxt.Text;

            if (string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                MessageBox.Show(
                    "Kullanıcı adı ve şifre giriniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            bool basarili = false;
            int personelId = 0;
            string adSoyad = "";
            string rol = "";

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // Şifre sorguya girmez: kullanıcı adına göre kayıt
                    // okunur, şifre uygulamada PBKDF2 hash'i ile
                    // sabit zamanlı olarak doğrulanır.
                    string sorgu = @"
                        SELECT
                            personel_id,
                            ad_soyad,
                            rol,
                            sifre_hash,
                            sifre_tuz,
                            sifre_iterasyon
                        FROM personel
                        WHERE kullanici_adi = @kullaniciAdi
                          AND aktif = 1";

                    using (SqlCommand komut =
                        new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@kullaniciAdi",
                            kullaniciAdi);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                byte[] hash =
                                    okuyucu["sifre_hash"] == DBNull.Value
                                        ? null
                                        : (byte[])okuyucu["sifre_hash"];

                                byte[] tuz =
                                    okuyucu["sifre_tuz"] == DBNull.Value
                                        ? null
                                        : (byte[])okuyucu["sifre_tuz"];

                                int iterasyon =
                                    okuyucu["sifre_iterasyon"] == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(
                                            okuyucu["sifre_iterasyon"]);

                                rol =
                                    okuyucu["rol"].ToString() ?? "";

                                // Önce şifre, sonra rol kontrol edilir;
                                // her durumda aynı hash hesabı yapılır.
                                bool sifreDogru =
                                    SifreHasher.Dogrula(
                                        sifre,
                                        hash,
                                        tuz,
                                        iterasyon);

                                basarili =
                                    sifreDogru &&
                                    Roller.GirisYapabilir(rol);

                                if (basarili)
                                {
                                    personelId =
                                        Convert.ToInt32(
                                            okuyucu["personel_id"]);

                                    adSoyad =
                                        okuyucu["ad_soyad"]
                                            .ToString() ?? "";
                                }
                            }
                            else
                            {
                                // Kullanıcı yoksa da aynı süre harcanır.
                                SifreHasher.SahteDogrula(sifre);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabanına bağlanırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (!basarili)
            {
                // Kullanıcı yok, şifre yanlış, şifresi henüz hash'lenmemiş
                // veya rolü giriş yapamıyor: hepsi için tek genel mesaj.
                MessageBox.Show(
                    "Kullanıcı adı veya şifre hatalı.",
                    "Giriş Başarısız",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                SifreTxt.Clear();
                SifreTxt.Focus();

                return;
            }

            // Giriş formu Dashboard'u kendisi açmaz; sadece sonucu
            // bildirip kapanır. Dashboard'u Program.Main açar.
            GirisYapanPersonelId = personelId;
            GirisYapanAdSoyad = adSoyad;
            GirisYapanRol = rol;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}
