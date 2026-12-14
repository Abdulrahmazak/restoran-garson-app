using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class FrmUrunEkle : Form
    {
        private string secilenResimYolu = "";

        // Resim klasörleri UygulamaAyarlari'ndan okunur:
        //  - Garson uygulaması: exe'nin yanındaki UrunResimleri
        //  - QR / Web projesi: App.Local.config'teki WebResimKlasoru

        // =====================================================
        // YETKİ: YALNIZCA YÖNETİCİ (K2)
        // =====================================================
        // Form hangi yoldan açılırsa açılsın, yönetici olmayan
        // kullanıcı için veri yüklenmeden kapanır.

        protected override void OnLoad(EventArgs e)
        {
            if (!Yetki.YoneticiMiKontrolEt(null))
            {
                DialogResult = DialogResult.Cancel;
                Close();

                return;
            }

            base.OnLoad(e);
        }

        public FrmUrunEkle()
        {
            InitializeComponent();
        }

        private void FrmUrunEkle_Load(object sender, EventArgs e)
        {
            KategorileriGetir();
        }

        // =========================================================
        // KATEGORİLERİ GETİR
        // =========================================================

        private void KategorileriGetir()
        {
            try
            {
                using (SqlConnection baglanti =
                       Veritabani.BaglantiOlustur())
                {
                    string sorgu = @"
                        SELECT kategori_id, kategori_adi
                        FROM kategoriler
                        WHERE aktif = 1
                        ORDER BY kategori_adi";

                    SqlDataAdapter adapter =
                        new SqlDataAdapter(
                            sorgu,
                            baglanti
                        );

                    DataTable tablo =
                        new DataTable();

                    adapter.Fill(tablo);

                    cmbKategori.DataSource =
                        tablo;

                    cmbKategori.DisplayMember =
                        "kategori_adi";

                    cmbKategori.ValueMember =
                        "kategori_id";

                    cmbKategori.SelectedIndex =
                        -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler yüklenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // RESİM SEÇ
        // =========================================================

        private void btnResimSec_Click(
            object sender,
            EventArgs e)
        {
            using (OpenFileDialog dosyaSec =
                   new OpenFileDialog())
            {
                dosyaSec.Title =
                    "Ürün Resmi Seç";

                dosyaSec.Filter =
                    "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dosyaSec.ShowDialog() ==
                    DialogResult.OK)
                {
                    secilenResimYolu =
                        dosyaSec.FileName;

                    try
                    {
                        if (picResim.Image != null)
                        {
                            picResim.Image.Dispose();
                            picResim.Image = null;
                        }

                        using (Image geciciResim =
                               Image.FromFile(
                                   secilenResimYolu))
                        {
                            picResim.Image =
                                new Bitmap(geciciResim);
                        }

                        picResim.SizeMode =
                            PictureBoxSizeMode.Zoom;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            "Resim yüklenemedi:\n\n" +
                            ex.Message,
                            "Hata",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                }
            }
        }

        // =========================================================
        // RESMİ İKİ KLASÖRE KOPYALA
        // =========================================================

        private string ResmiKaydetVeKopyala()
        {
            // Resim seçilmediyse
            if (string.IsNullOrWhiteSpace(
                    secilenResimYolu))
            {
                return "";
            }

            // Dosya gerçekten var mı?
            if (!File.Exists(secilenResimYolu))
            {
                throw new FileNotFoundException(
                    "Seçilen resim dosyası bulunamadı.",
                    secilenResimYolu
                );
            }

            // Web resim klasörü ayarlanmamışsa ya da yoksa resim
            // hiçbir klasöre kopyalanmaz; ürün resimsiz kaydedilir.
            string webResimKlasoru;
            string ayarHatasi;

            if (!UygulamaAyarlari.WebResimKlasorunuAl(
                    out webResimKlasoru,
                    out ayarHatasi))
            {
                MessageBox.Show(
                    ayarHatasi +
                    "\n\nÜrün resimsiz kaydedilecek.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return "";
            }

            string garsonResimKlasoru =
                UygulamaAyarlari.GarsonResimKlasoru;

            // Garson klasörü yoksa oluşturulur; web klasörü
            // yukarıda var olduğu doğrulandı, oluşturulmaz.
            Directory.CreateDirectory(
                garsonResimKlasoru
            );

            // Uzantıyı al
            string uzanti =
                Path.GetExtension(
                    secilenResimYolu
                );

            // Her ürün resmi için benzersiz isim
            string yeniResimAdi =
                Guid.NewGuid().ToString() +
                uzanti;

            // Hedef yollar
            string garsonHedefYol =
                Path.Combine(
                    garsonResimKlasoru,
                    yeniResimAdi
                );

            string webHedefYol =
                Path.Combine(
                    webResimKlasoru,
                    yeniResimAdi
                );

            // Aynı resmi iki yere kopyala
            File.Copy(
                secilenResimYolu,
                garsonHedefYol,
                true
            );

            File.Copy(
                secilenResimYolu,
                webHedefYol,
                true
            );

            // SQL'e sadece dosya adı gider
            return yeniResimAdi;
        }

        // =========================================================
        // KAYDET
        // =========================================================

        private void btnKaydet_Click(
            object sender,
            EventArgs e)
        {
            // -----------------------------------------------------
            // ÜRÜN ADI KONTROL
            // -----------------------------------------------------

            if (string.IsNullOrWhiteSpace(
                    txtUrunAdi.Text))
            {
                MessageBox.Show(
                    "Lütfen ürün adını giriniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtUrunAdi.Focus();

                return;
            }

            // -----------------------------------------------------
            // KATEGORİ KONTROL
            // -----------------------------------------------------

            if (cmbKategori.SelectedIndex == -1 ||
                cmbKategori.SelectedValue == null)
            {
                MessageBox.Show(
                    "Lütfen kategori seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                cmbKategori.Focus();

                return;
            }

            // -----------------------------------------------------
            // FİYAT KONTROL
            // -----------------------------------------------------

            // "12.50" ve "12,50" ikisi de 12,50 olarak yorumlanır;
            // fiyat 0'dan büyük ve üst sınırın altında olmalıdır.
            decimal fiyat;
            string fiyatHatasi;

            if (!FiyatYardimcisi.FiyatCozumle(
                    txtFiyat.Text,
                    out fiyat,
                    out fiyatHatasi))
            {
                MessageBox.Show(
                    fiyatHatasi,
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtFiyat.Focus();

                return;
            }

            try
            {
                // -------------------------------------------------
                // RESMİ KOPYALA
                // -------------------------------------------------

                string resimAdi =
                    ResmiKaydetVeKopyala();

                // -------------------------------------------------
                // VERİTABANINA KAYDET
                // -------------------------------------------------

                using (SqlConnection baglanti =
                       Veritabani.BaglantiOlustur())
                {
                    string sorgu = @"
                        INSERT INTO urunler
                        (
                            urun_adi,
                            kategori_id,
                            fiyat,
                            aciklama,
                            stokta,
                            aktif,
                            stok_durumu,
                            resim
                        )
                        VALUES
                        (
                            @urun_adi,
                            @kategori_id,
                            @fiyat,
                            @aciklama,
                            @stokta,
                            @aktif,
                            @stok_durumu,
                            @resim
                        )";

                    using (SqlCommand komut =
                           new SqlCommand(
                               sorgu,
                               baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@urun_adi",
                            txtUrunAdi.Text.Trim()
                        );

                        komut.Parameters.AddWithValue(
                            "@kategori_id",
                            Convert.ToInt32(
                                cmbKategori.SelectedValue
                            )
                        );

                        komut.Parameters.AddWithValue(
                            "@fiyat",
                            fiyat
                        );

                        komut.Parameters.AddWithValue(
                            "@aciklama",
                            txtAciklama.Text.Trim()
                        );

                        komut.Parameters.AddWithValue(
                            "@stokta",
                            chkStokta.Checked
                        );

                        komut.Parameters.AddWithValue(
                            "@aktif",
                            chkAktif.Checked
                        );

                        komut.Parameters.AddWithValue(
                            "@stok_durumu",
                            chkStokta.Checked
                        );

                        // SQL'e sadece dosya adı kaydedilir
                        if (string.IsNullOrWhiteSpace(
                                resimAdi))
                        {
                            komut.Parameters.AddWithValue(
                                "@resim",
                                DBNull.Value
                            );
                        }
                        else
                        {
                            komut.Parameters.AddWithValue(
                                "@resim",
                                resimAdi
                            );
                        }

                        baglanti.Open();

                        int sonuc =
                            komut.ExecuteNonQuery();

                        if (sonuc > 0)
                        {
                            MessageBox.Show(
                                "Ürün başarıyla kaydedildi.",
                                "Başarılı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            this.DialogResult =
                                DialogResult.OK;

                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Ürün kaydedilemedi.",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün kaydedilirken hata oluştu:\n\n" +
                    ex.Message,
                    "Veritabanı Hatası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =========================================================
        // İPTAL
        // =========================================================

        private void btnIptal_Click(
            object sender,
            EventArgs e)
        {
            this.DialogResult =
                DialogResult.Cancel;

            this.Close();
        }
    }
}