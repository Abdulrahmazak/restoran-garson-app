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
    public partial class FrmUrunGuncelle : Form
    {
        private int urunId;

        // Veritabanındaki mevcut resmin dosya adı
        private string mevcutResimAdi = "";

        // Kullanıcının yeni seçtiği resmin tam yolu
        private string yeniSecilenResimYolu = "";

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

        public FrmUrunGuncelle(int gelenUrunId)
        {
            InitializeComponent();

            urunId = gelenUrunId;

            this.Load += FrmUrunGuncelle_Load;
        }

        private void FrmUrunGuncelle_Load(
            object sender,
            EventArgs e)
        {
            KategorileriGetir();
            UrunBilgileriniGetir();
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

                    SqlDataAdapter da =
                        new SqlDataAdapter(sorgu, baglanti);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    cmbKategori.DataSource = dt;
                    cmbKategori.DisplayMember = "kategori_adi";
                    cmbKategori.ValueMember = "kategori_id";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler yüklenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // ÜRÜN BİLGİLERİNİ GETİR
        // =========================================================

        private void UrunBilgileriniGetir()
        {
            try
            {
                using (SqlConnection baglanti =
                       Veritabani.BaglantiOlustur())
                {
                    string sorgu = @"
                        SELECT
                            urun_adi,
                            kategori_id,
                            fiyat,
                            aciklama,
                            stokta,
                            aktif,
                            resim
                        FROM urunler
                        WHERE urun_id = @urun_id";

                    using (SqlCommand komut =
                           new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@urun_id",
                            urunId);

                        baglanti.Open();

                        using (SqlDataReader reader =
                               komut.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtUrunAdi.Text =
                                    reader["urun_adi"].ToString();

                                cmbKategori.SelectedValue =
                                    Convert.ToInt32(
                                        reader["kategori_id"]);

                                txtFiyat.Text =
                                    Convert.ToDecimal(
                                        reader["fiyat"])
                                    .ToString("0.00");

                                txtAciklama.Text =
                                    reader["aciklama"] == DBNull.Value
                                        ? ""
                                        : reader["aciklama"].ToString();

                                chkStokta.Checked =
                                    Convert.ToBoolean(
                                        reader["stokta"]);

                                chkAktif.Checked =
                                    Convert.ToBoolean(
                                        reader["aktif"]);

                                mevcutResimAdi =
                                    reader["resim"] == DBNull.Value
                                        ? ""
                                        : reader["resim"].ToString() ?? "";

                                // Henüz yeni resim seçilmedi
                                yeniSecilenResimYolu = "";

                                // Mevcut resmi göster
                                if (!string.IsNullOrWhiteSpace(
                                    mevcutResimAdi))
                                {
                                    string garsonResimYolu =
                                        Path.Combine(
                                            UygulamaAyarlari.GarsonResimKlasoru,
                                            mevcutResimAdi);

                                    ResmiGoster(garsonResimYolu);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün bilgileri yüklenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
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
                dosyaSec.Title = "Ürün Resmi Seç";

                dosyaSec.Filter =
                    "Resim Dosyaları|*.jpg;*.jpeg;*.png;*.bmp;*.gif";

                if (dosyaSec.ShowDialog() == DialogResult.OK)
                {
                    yeniSecilenResimYolu =
                        dosyaSec.FileName;

                    ResmiGoster(yeniSecilenResimYolu);
                }
            }
        }

        // =========================================================
        // RESMİ GÖSTER
        // =========================================================

        private void ResmiGoster(string resimYolu)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(resimYolu))
                    return;

                if (!File.Exists(resimYolu))
                    return;

                if (picResim.Image != null)
                {
                    picResim.Image.Dispose();
                    picResim.Image = null;
                }

                using (Image geciciResim =
                       Image.FromFile(resimYolu))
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
                    "Resim yüklenemedi:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // GÜNCELLE
        // =========================================================

        private void btnGuncelle_Click(
            object sender,
            EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUrunAdi.Text))
            {
                MessageBox.Show(
                    "Ürün adı boş bırakılamaz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                txtUrunAdi.Focus();
                return;
            }

            if (cmbKategori.SelectedValue == null)
            {
                MessageBox.Show(
                    "Lütfen kategori seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                cmbKategori.Focus();
                return;
            }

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
                    MessageBoxIcon.Warning);

                txtFiyat.Focus();
                return;
            }

            string yeniResimAdi = mevcutResimAdi;
            string yeniGarsonResimYolu = "";
            string yeniQrResimYolu = "";

            bool yeniResimKopyalandi = false;

            // =====================================================
            // WEB RESİM KLASÖRÜ KONTROLÜ
            // =====================================================
            // Yeni resim seçildiyse web resim klasörü ayarı kontrol
            // edilir. Klasör kullanılamıyorsa yeni resim atlanır:
            // mevcut resim (veritabanı ve dosyalar) korunur, ürünün
            // diğer bilgileri yine güncellenir.

            bool yeniResimKaydedilecek =
                !string.IsNullOrWhiteSpace(yeniSecilenResimYolu);

            string qrResimKlasoru = "";

            if (yeniResimKaydedilecek)
            {
                string ayarHatasi;

                if (!UygulamaAyarlari.WebResimKlasorunuAl(
                        out qrResimKlasoru,
                        out ayarHatasi))
                {
                    MessageBox.Show(
                        ayarHatasi +
                        "\n\nYeni resim kaydedilmeyecek; ürünün mevcut resmi " +
                        "korunacak, diğer bilgileri güncellenecek.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    yeniResimKaydedilecek = false;
                }
            }

            try
            {
                // =================================================
                // YENİ RESİM SEÇİLDİYSE
                // =================================================

                if (yeniResimKaydedilecek)
                {
                    if (!File.Exists(yeniSecilenResimYolu))
                    {
                        throw new Exception(
                            "Seçilen yeni resim dosyası bulunamadı.");
                    }

                    string uzanti =
                        Path.GetExtension(
                            yeniSecilenResimYolu);

                    yeniResimAdi =
                        Guid.NewGuid().ToString() +
                        uzanti;

                    // Garson uygulaması resim klasörü
                    string garsonResimKlasoru =
                        UygulamaAyarlari.GarsonResimKlasoru;

                    if (!Directory.Exists(
                        garsonResimKlasoru))
                    {
                        Directory.CreateDirectory(
                            garsonResimKlasoru);
                    }

                    yeniGarsonResimYolu =
                        Path.Combine(
                            garsonResimKlasoru,
                            yeniResimAdi);

                    // QR Web resim klasörü: var olduğu yukarıda
                    // doğrulandı (qrResimKlasoru), oluşturulmaz.
                    yeniQrResimYolu =
                        Path.Combine(
                            qrResimKlasoru,
                            yeniResimAdi);

                    // Resmi Garson uygulamasına kopyala
                    File.Copy(
                        yeniSecilenResimYolu,
                        yeniGarsonResimYolu,
                        true);

                    // Resmi QR Web projesine kopyala
                    File.Copy(
                        yeniSecilenResimYolu,
                        yeniQrResimYolu,
                        true);

                    yeniResimKopyalandi = true;
                }

                // =================================================
                // VERİTABANINI GÜNCELLE
                // =================================================

                using (SqlConnection baglanti =
                       Veritabani.BaglantiOlustur())
                {
                    string sorgu = @"
                        UPDATE urunler
                        SET
                            urun_adi = @urun_adi,
                            kategori_id = @kategori_id,
                            fiyat = @fiyat,
                            aciklama = @aciklama,
                            stokta = @stokta,
                            aktif = @aktif,
                            stok_durumu = @stok_durumu,
                            resim = @resim
                        WHERE urun_id = @urun_id";

                    using (SqlCommand komut =
                           new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@urun_adi",
                            txtUrunAdi.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@kategori_id",
                            Convert.ToInt32(
                                cmbKategori.SelectedValue));

                        komut.Parameters.AddWithValue(
                            "@fiyat",
                            fiyat);

                        komut.Parameters.AddWithValue(
                            "@aciklama",
                            txtAciklama.Text.Trim());

                        komut.Parameters.AddWithValue(
                            "@stokta",
                            chkStokta.Checked);

                        komut.Parameters.AddWithValue(
                            "@aktif",
                            chkAktif.Checked);

                        komut.Parameters.AddWithValue(
                            "@stok_durumu",
                            chkStokta.Checked);

                        komut.Parameters.AddWithValue(
                            "@resim",
                            string.IsNullOrWhiteSpace(yeniResimAdi)
                                ? (object)DBNull.Value
                                : yeniResimAdi);

                        komut.Parameters.AddWithValue(
                            "@urun_id",
                            urunId);

                        baglanti.Open();

                        int etkilenenSatir =
                            komut.ExecuteNonQuery();

                        if (etkilenenSatir <= 0)
                        {
                            throw new Exception(
                                "Güncellenecek ürün bulunamadı.");
                        }
                    }
                }

                // =================================================
                // YENİ RESİM BAŞARIYLA KAYDEDİLDİYSE
                // ESKİ RESMİ İKİ YERDEN DE SİL
                // =================================================

                if (yeniResimKopyalandi &&
                    !string.IsNullOrWhiteSpace(mevcutResimAdi) &&
                    mevcutResimAdi != yeniResimAdi)
                {
                    string eskiGarsonResimYolu =
                        Path.Combine(
                            UygulamaAyarlari.GarsonResimKlasoru,
                            mevcutResimAdi);

                    if (File.Exists(eskiGarsonResimYolu))
                    {
                        try
                        {
                            File.Delete(eskiGarsonResimYolu);
                        }
                        catch
                        {
                        }
                    }

                    // yeniResimKopyalandi true ise qrResimKlasoru
                    // doğrulanmış web resim klasörüdür.
                    string eskiQrResimYolu =
                        Path.Combine(
                            qrResimKlasoru,
                            mevcutResimAdi);

                    if (File.Exists(eskiQrResimYolu))
                    {
                        try
                        {
                            File.Delete(eskiQrResimYolu);
                        }
                        catch
                        {
                        }
                    }
                }

                MessageBox.Show(
                    "Ürün başarıyla güncellendi.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                // Hata olursa yeni kopyalanan resimleri sil
                if (yeniResimKopyalandi)
                {
                    try
                    {
                        if (!string.IsNullOrWhiteSpace(
                            yeniGarsonResimYolu) &&
                            File.Exists(yeniGarsonResimYolu))
                        {
                            File.Delete(yeniGarsonResimYolu);
                        }

                        if (!string.IsNullOrWhiteSpace(
                            yeniQrResimYolu) &&
                            File.Exists(yeniQrResimYolu))
                        {
                            File.Delete(yeniQrResimYolu);
                        }
                    }
                    catch
                    {
                    }
                }

                MessageBox.Show(
                    "Ürün güncellenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // İPTAL
        // =========================================================

        private void btnIptal_Click(
            object sender,
            EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void FrmUrunGuncelle_Load_1(
            object sender,
            EventArgs e)
        {
        }
    }
}