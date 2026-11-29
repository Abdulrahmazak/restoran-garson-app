using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;

namespace RestoranGarsonApp
{
    public partial class Form1 : Form
    {
        // Başarılı girişten sonra Program.Main tarafından okunur.
        public int GirisYapanPersonelId { get; private set; }

        public string GirisYapanAdSoyad { get; private set; } = "";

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

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            personel_id,
                            ad_soyad,
                            rol
                        FROM personel
                        WHERE kullanici_adi = @kullaniciAdi
                          AND sifre = @sifre
                          AND rol = 'garson'
                          AND aktif = 1";

                    using (SqlCommand komut =
                        new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@kullaniciAdi",
                            kullaniciAdi);

                        komut.Parameters.AddWithValue(
                            "@sifre",
                            sifre);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            if (okuyucu.Read())
                            {
                                int personelId =
                                    Convert.ToInt32(
                                        okuyucu["personel_id"]);

                                string adSoyad =
                                    okuyucu["ad_soyad"]
                                        .ToString() ?? "";

                                // Giriş formu Dashboard'u kendisi açmaz;
                                // sadece sonucu bildirip kapanır.
                                // Dashboard'u Program.Main açar
                                // (bkz. Program.cs).
                                GirisYapanPersonelId = personelId;
                                GirisYapanAdSoyad = adSoyad;

                                this.DialogResult = DialogResult.OK;
                                this.Close();
                            }
                            else
                            {
                                MessageBox.Show(
                                    "Kullanıcı adı veya şifre hatalı.",
                                    "Giriş Başarısız",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error);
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
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}