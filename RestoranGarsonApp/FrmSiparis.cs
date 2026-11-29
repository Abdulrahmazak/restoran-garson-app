using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;

namespace RestoranGarsonApp
{
    public partial class FrmSiparis : Form
    {
        private int masaId;
        private string masaNo;
        private int personelId;

        private List<SepetUrunu> sepet =
            new List<SepetUrunu>();

        public FrmSiparis(
            int masaId,
            string masaNo,
            int personelId)
        {
            InitializeComponent();

            this.masaId = masaId;
            this.masaNo = masaNo;
            this.personelId = personelId;

            lblBaslik.Text =
                "MAISON DORÉ - " + masaNo;

            lblSepetBaslik.Text =
                "SEPET";

            lblToplam.Text =
                "Toplam: 0,00 ₺";
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        private void FrmSiparis_Load(
            object sender,
            EventArgs e)
        {
            SiparisEkraniniHazirla();
        }

        // Designer'da daha önce bağlanmış Load eventi
        private void FrmSiparis_Load_1(
            object sender,
            EventArgs e)
        {
            SiparisEkraniniHazirla();
        }

        private void SiparisEkraniniHazirla()
        {
            KategorileriGetir();
            SepetiGuncelle();
        }

        // =====================================================
        // KATEGORİLERİ GETİR
        // =====================================================

        private void KategorileriGetir()
        {
            flpKategoriler.Controls.Clear();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            kategori_id,
                            kategori_adi
                        FROM kategoriler
                        WHERE aktif = 1
                        ORDER BY kategori_adi";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                int kategoriId =
                                    Convert.ToInt32(
                                        okuyucu["kategori_id"]);

                                string kategoriAdi =
                                    okuyucu["kategori_adi"]
                                        .ToString() ?? "";

                                Button kategoriButonu =
                                    new Button();

                                kategoriButonu.Width = 130;
                                kategoriButonu.Height = 45;
                                kategoriButonu.Margin =
                                    new Padding(5);

                                kategoriButonu.Text =
                                    kategoriAdi;

                                kategoriButonu.Tag =
                                    kategoriId;

                                kategoriButonu.BackColor =
                                    Color.FromArgb(
                                        201,
                                        168,
                                        76);

                                kategoriButonu.ForeColor =
                                    Color.Black;

                                kategoriButonu.FlatStyle =
                                    FlatStyle.Flat;

                                kategoriButonu.FlatAppearance
                                    .BorderSize = 0;

                                kategoriButonu.Cursor =
                                    Cursors.Hand;

                                kategoriButonu.Click +=
                                    KategoriButonu_Click;

                                flpKategoriler.Controls.Add(
                                    kategoriButonu);
                            }
                        }
                    }
                }

                if (flpKategoriler.Controls.Count > 0)
                {
                    Button ilkKategori =
                        flpKategoriler.Controls[0]
                        as Button;

                    if (ilkKategori != null)
                    {
                        int kategoriId =
                            Convert.ToInt32(
                                ilkKategori.Tag);

                        UrunleriGetir(kategoriId);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Kategoriler alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // KATEGORİ TIKLAMA
        // =====================================================

        private void KategoriButonu_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            int kategoriId =
                Convert.ToInt32(
                    buton.Tag);

            UrunleriGetir(kategoriId);
        }

        // =====================================================
        // ÜRÜNLERİ GETİR
        // =====================================================

        private void UrunleriGetir(
            int kategoriId)
        {
            flpUrunler.Controls.Clear();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            urun_id,
                            urun_adi,
                            fiyat,
                            aciklama
                        FROM urunler
                        WHERE kategori_id = @kategoriId
                          AND aktif = 1
                          AND stokta = 1
                        ORDER BY urun_adi";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@kategoriId",
                            kategoriId);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                int urunId =
                                    Convert.ToInt32(
                                        okuyucu["urun_id"]);

                                string urunAdi =
                                    okuyucu["urun_adi"]
                                        .ToString() ?? "";

                                decimal fiyat =
                                    Convert.ToDecimal(
                                        okuyucu["fiyat"]);

                                string aciklama =
                                    okuyucu["aciklama"] ==
                                    DBNull.Value
                                        ? ""
                                        : okuyucu["aciklama"]
                                            .ToString();

                                Button urunButonu =
                                    new Button();

                                urunButonu.Width = 220;
                                urunButonu.Height = 90;
                                urunButonu.Margin =
                                    new Padding(8);

                                urunButonu.Text =
                                    urunAdi +
                                    Environment.NewLine +
                                    Environment.NewLine +
                                    fiyat.ToString("0.00") +
                                    " ₺";

                                urunButonu.Tag =
                                    urunId;

                                urunButonu.TextAlign =
                                    ContentAlignment.MiddleLeft;

                                urunButonu.BackColor =
                                    Color.FromArgb(
                                        35,
                                        35,
                                        35);

                                urunButonu.ForeColor =
                                    Color.White;

                                urunButonu.FlatStyle =
                                    FlatStyle.Flat;

                                urunButonu.FlatAppearance
                                    .BorderColor =
                                    Color.FromArgb(
                                        201,
                                        168,
                                        76);

                                urunButonu.FlatAppearance
                                    .BorderSize = 1;

                                urunButonu.Cursor =
                                    Cursors.Hand;

                                urunButonu.Click +=
                                    UrunButonu_Click;

                                ToolTip bilgi =
                                    new ToolTip();

                                bilgi.SetToolTip(
                                    urunButonu,
                                    aciklama);

                                flpUrunler.Controls.Add(
                                    urunButonu);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürünler alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // ÜRÜNE TIKLAMA
        // =====================================================

        private void UrunButonu_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            int urunId =
                Convert.ToInt32(
                    buton.Tag);

            UrunuSepeteEkle(urunId);
        }

        // =====================================================
        // ÜRÜNÜ SEPETE EKLE
        // =====================================================

        private void UrunuSepeteEkle(
            int urunId)
        {
            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            urun_id,
                            urun_adi,
                            fiyat
                        FROM urunler
                        WHERE urun_id = @urunId
                          AND aktif = 1
                          AND stokta = 1";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@urunId",
                            urunId);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            if (!okuyucu.Read())
                            {
                                MessageBox.Show(
                                    "Ürün bulunamadı veya stokta değil.",
                                    "Uyarı",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Warning);

                                return;
                            }

                            string urunAdi =
                                okuyucu["urun_adi"]
                                    .ToString() ?? "";

                            decimal fiyat =
                                Convert.ToDecimal(
                                    okuyucu["fiyat"]);

                            SepetUrunu mevcutUrun =
                                sepet.Find(
                                    x =>
                                        x.UrunId == urunId);

                            if (mevcutUrun != null)
                            {
                                mevcutUrun.Adet++;
                            }
                            else
                            {
                                sepet.Add(
                                    new SepetUrunu
                                    {
                                        UrunId = urunId,
                                        UrunAdi = urunAdi,
                                        Fiyat = fiyat,
                                        Adet = 1
                                    });
                            }
                        }
                    }
                }

                SepetiGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün sepete eklenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SEPETİ GÜNCELLE
        // =====================================================

        private void SepetiGuncelle()
        {
            lstSepet.Items.Clear();

            decimal toplam = 0;

            foreach (SepetUrunu urun in sepet)
            {
                decimal araToplam =
                    urun.Fiyat *
                    urun.Adet;

                toplam += araToplam;

                lstSepet.Items.Add(
                    urun.UrunAdi +
                    " x" +
                    urun.Adet +
                    " = " +
                    araToplam.ToString("0.00") +
                    " ₺");
            }

            lblToplam.Text =
                "Toplam: " +
                toplam.ToString("0.00") +
                " ₺";

            btnSiparisGonder.Enabled =
                sepet.Count > 0;

            btnAdetAzalt.Enabled =
                sepet.Count > 0;

            btnAdetArtir.Enabled =
                sepet.Count > 0;

            btnUrunSil.Enabled =
                sepet.Count > 0;
        }

        // =====================================================
        // ADET ARTIR
        // =====================================================

        private void btnAdetArtir_Click(
            object sender,
            EventArgs e)
        {
            int seciliIndex =
                lstSepet.SelectedIndex;

            if (seciliIndex < 0)
            {
                MessageBox.Show(
                    "Lütfen bir ürün seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (seciliIndex >= sepet.Count)
            {
                return;
            }

            sepet[seciliIndex].Adet++;

            SepetiGuncelle();

            if (seciliIndex <
                lstSepet.Items.Count)
            {
                lstSepet.SelectedIndex =
                    seciliIndex;
            }
        }

        // =====================================================
        // ADET AZALT
        // =====================================================

        private void btnAdetAzalt_Click(
            object sender,
            EventArgs e)
        {
            int seciliIndex =
                lstSepet.SelectedIndex;

            if (seciliIndex < 0)
            {
                MessageBox.Show(
                    "Lütfen bir ürün seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (seciliIndex >= sepet.Count)
            {
                return;
            }

            SepetUrunu urun =
                sepet[seciliIndex];

            if (urun.Adet > 1)
            {
                urun.Adet--;
            }
            else
            {
                DialogResult cevap =
                    MessageBox.Show(
                        urun.UrunAdi +
                        " ürününü sepetten kaldırmak istiyor musunuz?",
                        "Ürün Sil",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (cevap != DialogResult.Yes)
                {
                    return;
                }

                sepet.RemoveAt(
                    seciliIndex);

                seciliIndex = -1;
            }

            SepetiGuncelle();

            if (seciliIndex >= 0 &&
                seciliIndex < lstSepet.Items.Count)
            {
                lstSepet.SelectedIndex =
                    seciliIndex;
            }
        }

        // =====================================================
        // SEPETTEN ÜRÜN SİL
        // =====================================================

        private void btnUrunSil_Click(
            object sender,
            EventArgs e)
        {
            int seciliIndex =
                lstSepet.SelectedIndex;

            if (seciliIndex < 0)
            {
                MessageBox.Show(
                    "Lütfen silmek istediğiniz ürünü seçin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (seciliIndex >= sepet.Count)
            {
                return;
            }

            SepetUrunu urun =
                sepet[seciliIndex];

            DialogResult cevap =
                MessageBox.Show(
                    urun.UrunAdi +
                    " ürününü sepetten silmek istiyor musunuz?",
                    "Ürün Sil",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            sepet.RemoveAt(
                seciliIndex);

            SepetiGuncelle();
        }

        // =====================================================
        // SİPARİŞ OLUŞTUR
        // =====================================================

        private void BtnSiparisGonder_Click(
            object sender,
            EventArgs e)
        {
            SiparisGonder();
        }

        private void btnSiparisGonder_Click_1(
            object sender,
            EventArgs e)
        {
            SiparisGonder();
        }

        private void SiparisGonder()
        {
            if (sepet.Count == 0)
            {
                MessageBox.Show(
                    "Sepet boş.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string siparisNotu =
                txtSiparisNotu.Text.Trim();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    using (SqlTransaction transaction =
                        baglanti.BeginTransaction())
                    {
                        try
                        {
                            // =====================================
                            // AKTİF OTURUMU BUL
                            // =====================================

                            int oturumId;

                            string oturumSorgu = @"
                                SELECT TOP 1
                                    oturum_id
                                FROM masa_oturumlari
                                WHERE masa_id = @masaId
                                  AND durum = 'aktif'
                                  AND kapanis_tarihi IS NULL
                                ORDER BY oturum_id DESC";

                            using (SqlCommand komut =
                                new SqlCommand(
                                    oturumSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@masaId",
                                    masaId);

                                object sonuc =
                                    komut.ExecuteScalar();

                                if (sonuc == null ||
                                    sonuc == DBNull.Value)
                                {
                                    throw new Exception(
                                        "Bu masa için aktif oturum bulunamadı.");
                                }

                                oturumId =
                                    Convert.ToInt32(
                                        sonuc);
                            }

                            // =====================================
                            // SİPARİŞ OLUŞTUR
                            // =====================================

                            int siparisId;

                            string siparisSorgu = @"
                                INSERT INTO siparisler
                                (
                                    oturum_id,
                                    personel_id,
                                    kaynak,
                                    siparis_tarihi,
                                    durum,
                                    toplam_tutar,
                                    notlar
                                )
                                VALUES
                                (
                                    @oturumId,
                                    @personelId,
                                    'garson',
                                    GETDATE(),
                                    'bekliyor',
                                    0,
                                    @notlar
                                );

                                SELECT CAST(
                                    SCOPE_IDENTITY()
                                    AS INT);";

                            using (SqlCommand komut =
                                new SqlCommand(
                                    siparisSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@oturumId",
                                    oturumId);

                                komut.Parameters.AddWithValue(
                                    "@personelId",
                                    personelId);

                                if (string.IsNullOrWhiteSpace(
                                    siparisNotu))
                                {
                                    komut.Parameters.AddWithValue(
                                        "@notlar",
                                        DBNull.Value);
                                }
                                else
                                {
                                    komut.Parameters.AddWithValue(
                                        "@notlar",
                                        siparisNotu);
                                }

                                siparisId =
                                    Convert.ToInt32(
                                        komut.ExecuteScalar());
                            }

                            // =====================================
                            // SİPARİŞ DETAYLARI
                            // =====================================

                            decimal toplamTutar = 0;

                            foreach (SepetUrunu urun in sepet)
                            {
                                decimal guncelFiyat;

                                string urunSorgu = @"
                                    SELECT
                                        fiyat,
                                        aktif,
                                        stokta
                                    FROM urunler
                                    WHERE urun_id = @urunId";

                                using (SqlCommand komut =
                                    new SqlCommand(
                                        urunSorgu,
                                        baglanti,
                                        transaction))
                                {
                                    komut.Parameters.AddWithValue(
                                        "@urunId",
                                        urun.UrunId);

                                    using (SqlDataReader okuyucu =
                                        komut.ExecuteReader())
                                    {
                                        if (!okuyucu.Read())
                                        {
                                            throw new Exception(
                                                urun.UrunAdi +
                                                " ürünü bulunamadı.");
                                        }

                                        bool aktif =
                                            Convert.ToBoolean(
                                                okuyucu["aktif"]);

                                        bool stokta =
                                            Convert.ToBoolean(
                                                okuyucu["stokta"]);

                                        if (!aktif ||
                                            !stokta)
                                        {
                                            throw new Exception(
                                                urun.UrunAdi +
                                                " artık satışta değil veya stokta yok.");
                                        }

                                        guncelFiyat =
                                            Convert.ToDecimal(
                                                okuyucu["fiyat"]);
                                    }
                                }

                                decimal araToplam =
                                    guncelFiyat *
                                    urun.Adet;

                                toplamTutar +=
                                    araToplam;

                                string detaySorgu = @"
                                    INSERT INTO siparis_detay
                                    (
                                        siparis_id,
                                        urun_id,
                                        adet,
                                        birim_fiyat,
                                        notlar,
                                        mutfak_durumu
                                    )
                                    VALUES
                                    (
                                        @siparisId,
                                        @urunId,
                                        @adet,
                                        @birimFiyat,
                                        NULL,
                                        'bekliyor'
                                    )";

                                using (SqlCommand komut =
                                    new SqlCommand(
                                        detaySorgu,
                                        baglanti,
                                        transaction))
                                {
                                    komut.Parameters.AddWithValue(
                                        "@siparisId",
                                        siparisId);

                                    komut.Parameters.AddWithValue(
                                        "@urunId",
                                        urun.UrunId);

                                    komut.Parameters.AddWithValue(
                                        "@adet",
                                        urun.Adet);

                                    komut.Parameters.AddWithValue(
                                        "@birimFiyat",
                                        guncelFiyat);

                                    komut.ExecuteNonQuery();
                                }
                            }

                            // =====================================
                            // TOPLAM TUTARI GÜNCELLE
                            // =====================================

                            string toplamSorgu = @"
                                UPDATE siparisler
                                SET toplam_tutar = @toplamTutar
                                WHERE siparis_id = @siparisId";

                            using (SqlCommand komut =
                                new SqlCommand(
                                    toplamSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@toplamTutar",
                                    toplamTutar);

                                komut.Parameters.AddWithValue(
                                    "@siparisId",
                                    siparisId);

                                komut.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            // =====================================
                            // BAŞARILI BİLDİRİM
                            // =====================================

                                MessageBox.Show(
    "Sipariş başarıyla oluşturuldu.\n\n" +
    "Sipariş No: " +
    siparisId +
    "\n" +
    "Masa: " +
    masaNo +
    "\n" +
    "Toplam: " +
    toplamTutar.ToString("0.00") +
    " ₺",
    "Sipariş Gönderildi",
                            MessageBoxButtons.OK,
                       MessageBoxIcon.Information);

                            // Sipariş oluşturulduktan sonra ekranı kapat
                            this.DialogResult = DialogResult.OK;
                            this.Close();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş kaydedilirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SİPARİŞ NOTU TEXTCHANGED
        // =====================================================

        private void txtSiparisNotu_TextChanged(
            object sender,
            EventArgs e)
        {
            // Şimdilik işlem yapılmıyor.
            // Not, Sipariş Oluştur butonuna basıldığında kaydediliyor.
        }
    }

    // =========================================================
    // SEPET ÜRÜNÜ
    // =========================================================

    public class SepetUrunu
    {
        public int UrunId { get; set; }

        public string UrunAdi { get; set; }

        public decimal Fiyat { get; set; }

        public int Adet { get; set; }
    }
}