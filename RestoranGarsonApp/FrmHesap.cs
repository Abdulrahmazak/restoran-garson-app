using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class FrmHesap : Form
    {
        // Ödemeyi alan personel: giriş yapan personel
        // (Form1.GirisYapanPersonelId -> DashboardFrm -> FrmHesap).
        private readonly int personelId;

        public FrmHesap(int personelId)
        {
            InitializeComponent();

            this.personelId = personelId;
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            HesaplariGetir();
        }

        // =====================================================
        // AKTİF HESAPLARI GETİR
        // =====================================================

        private void HesaplariGetir()
        {
            flpHesaplar.Controls.Clear();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            o.oturum_id,
                            o.masa_id,
                            o.acilis_tarihi,
                            o.musteri_sayisi,
                            m.masa_no,
                            ISNULL(
                                SUM(
                                    CASE
                                        -- Sadece onaylanmış siparişler hesaba girer.
                                        -- onay_bekliyor ve iptal dahil edilmez.
                                        WHEN s.durum IN
                                        (
                                            'bekliyor',
                                            'hazirlaniyor',
                                            'hazir',
                                            'servis_edildi'
                                        )
                                        THEN s.toplam_tutar
                                        ELSE 0
                                    END
                                ),
                                0
                            ) AS toplam_tutar
                        FROM masa_oturumlari o
                        INNER JOIN masalar m
                            ON o.masa_id = m.masa_id
                        LEFT JOIN siparisler s
                            ON o.oturum_id = s.oturum_id
                        WHERE o.durum = 'aktif'
                          AND o.kapanis_tarihi IS NULL
                        GROUP BY
                            o.oturum_id,
                            o.masa_id,
                            o.acilis_tarihi,
                            o.musteri_sayisi,
                            m.masa_no
                        ORDER BY
                            m.masa_no";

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
                                int oturumId =
                                    Convert.ToInt32(
                                        okuyucu["oturum_id"]);

                                int masaId =
                                    Convert.ToInt32(
                                        okuyucu["masa_id"]);

                                string masaNo =
                                    okuyucu["masa_no"]
                                        .ToString() ?? "";

                                DateTime acilisTarihi =
                                    Convert.ToDateTime(
                                        okuyucu[
                                            "acilis_tarihi"]);

                                int musteriSayisi =
                                    okuyucu[
                                        "musteri_sayisi"]
                                    == DBNull.Value
                                        ? 0
                                        : Convert.ToInt32(
                                            okuyucu[
                                                "musteri_sayisi"]);

                                decimal toplamTutar =
                                    Convert.ToDecimal(
                                        okuyucu[
                                            "toplam_tutar"]);

                                HesapKartiOlustur(
                                    oturumId,
                                    masaId,
                                    masaNo,
                                    acilisTarihi,
                                    musteriSayisi,
                                    toplamTutar);
                            }
                        }
                    }
                }

                if (flpHesaplar.Controls.Count == 0)
                {
                    Label bilgi =
                        new Label();

                    bilgi.Text =
                        "Kapatılacak aktif masa bulunmuyor.";

                    bilgi.AutoSize = true;

                    bilgi.Margin =
                        new Padding(20);

                    bilgi.Font =
                        new Font(
                            "Segoe UI",
                            14,
                            FontStyle.Bold);

                    bilgi.ForeColor =
                        Color.Gray;

                    flpHesaplar.Controls.Add(
                        bilgi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Aktif hesaplar alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // HESAP KARTI
        // =====================================================

        private void HesapKartiOlustur(
            int oturumId,
            int masaId,
            string masaNo,
            DateTime acilisTarihi,
            int musteriSayisi,
            decimal toplamTutar)
        {
            Panel kart =
                new Panel();

            kart.Width = 560;
            kart.Height = 220;

            kart.Margin =
                new Padding(10);

            kart.Padding =
                new Padding(15);

            kart.BackColor =
                Color.FromArgb(
                    35,
                    35,
                    35);

            kart.BorderStyle =
                BorderStyle.FixedSingle;

            // =================================================
            // MASA
            // =================================================

            Label baslik =
                new Label();

            baslik.Text =
                "MASA " +
                masaNo;

            baslik.AutoSize = true;

            baslik.Font =
                new Font(
                    "Segoe UI",
                    16,
                    FontStyle.Bold);

            baslik.ForeColor =
                Color.FromArgb(
                    201,
                    168,
                    76);

            baslik.Location =
                new Point(
                    15,
                    15);

            kart.Controls.Add(
                baslik);

            // =================================================
            // OTURUM
            // =================================================

            Label oturum =
                new Label();

            oturum.Text =
                "Oturum No: " +
                oturumId;

            oturum.AutoSize = true;

            oturum.Font =
                new Font(
                    "Segoe UI",
                    9);

            oturum.ForeColor =
                Color.Silver;

            oturum.Location =
                new Point(
                    15,
                    50);

            kart.Controls.Add(
                oturum);

            // =================================================
            // MÜŞTERİ
            // =================================================

            Label musteri =
                new Label();

            musteri.Text =
                "Müşteri Sayısı: " +
                musteriSayisi;

            musteri.AutoSize = true;

            musteri.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            musteri.ForeColor =
                Color.White;

            musteri.Location =
                new Point(
                    15,
                    75);

            kart.Controls.Add(
                musteri);

            // =================================================
            // AÇILIŞ
            // =================================================

            Label acilis =
                new Label();

            acilis.Text =
                "Açılış: " +
                acilisTarihi.ToString(
                    "dd.MM.yyyy HH:mm");

            acilis.AutoSize = true;

            acilis.Font =
                new Font(
                    "Segoe UI",
                    9);

            acilis.ForeColor =
                Color.Silver;

            acilis.Location =
                new Point(
                    15,
                    102);

            kart.Controls.Add(
                acilis);

            // =================================================
            // TOPLAM
            // =================================================

            Label toplam =
                new Label();

            toplam.Text =
                "TOPLAM: " +
                toplamTutar.ToString(
                    "0.00") +
                " ₺";

            toplam.AutoSize = true;

            toplam.Font =
                new Font(
                    "Segoe UI",
                    14,
                    FontStyle.Bold);

            toplam.ForeColor =
                Color.FromArgb(
                    201,
                    168,
                    76);

            toplam.Location =
                new Point(
                    15,
                    145);

            kart.Controls.Add(
                toplam);

            // =================================================
            // SİPARİŞLER
            // =================================================

            Button detay =
                new Button();

            detay.Text =
                "SİPARİŞLER";

            detay.Width =
                110;

            detay.Height =
                35;

            detay.Location =
                new Point(
                    250,
                    140);

            detay.BackColor =
                Color.DimGray;

            detay.ForeColor =
                Color.White;

            detay.FlatStyle =
                FlatStyle.Flat;

            detay.Cursor =
                Cursors.Hand;

            // Seçilen masanın OTURUM ID'sini taşıyoruz.
            detay.Tag =
                oturumId;

            detay.Click +=
                Detay_Click;

            kart.Controls.Add(
                detay);

            // =================================================
            // HESABI KAPAT
            // =================================================

            Button kapat =
                new Button();

            kapat.Text =
                "HESABI KAPAT";

            kapat.Width =
                130;

            kapat.Height =
                35;

            kapat.Location =
                new Point(
                    370,
                    140);

            kapat.BackColor =
                Color.Firebrick;

            kapat.ForeColor =
                Color.White;

            kapat.FlatStyle =
                FlatStyle.Flat;

            kapat.Cursor =
                Cursors.Hand;

            kapat.Tag =
                new HesapBilgisi
                {
                    OturumId = oturumId,
                    MasaId = masaId,
                    MasaNo = masaNo,
                    ToplamTutar = toplamTutar
                };

            kapat.Click +=
                HesapKapat_Click;

            kart.Controls.Add(
                kapat);

            flpHesaplar.Controls.Add(
                kart);
        }

        // =====================================================
        // SADECE SEÇİLEN MASANIN SİPARİŞLERİ
        // =====================================================

        private void Detay_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            int oturumId =
                Convert.ToInt32(
                    buton.Tag);

            FrmAktifSiparisler frm =
                new FrmAktifSiparisler(
                    oturumId);

            frm.ShowDialog();

            HesaplariGetir();
        }

        // =====================================================
        // HESABI KAPAT
        // =====================================================
        // Akış:
        //  1) Oturumun güncel durumu okunur (aktif mi, açık sipariş
        //     var mı, onaylı siparişlerin toplamı).
        //  2) Toplam 0 ise "masa boş olarak kapatılacak" onayı alınır;
        //     değilse nakit ödeme ekranı açılır.
        //  3) Tek transaction içinde: oturum kapatılır (K5), açık
        //     sipariş kontrolü yapılır (K6), toplam yeniden doğrulanır,
        //     onaylı siparişler 'odendi' yapılır, ödeme kaydı yazılır
        //     (toplam > 0 ise) ve masa boşaltılır. Herhangi bir adım
        //     başarısız olursa hepsi geri alınır.

        private void HesapKapat_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            HesapBilgisi bilgi =
                buton.Tag as HesapBilgisi;

            if (bilgi == null)
            {
                return;
            }

            if (personelId <= 0)
            {
                MessageBox.Show(
                    "Giriş yapan personel bilgisi bulunamadı. " +
                    "Uygulamayı kapatıp yeniden giriş yapın.",
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            try
            {
                // =============================================
                // 1) GÜNCEL DURUM
                // =============================================

                bool oturumAktif;
                string acikSiparisler;
                decimal toplam;

                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    oturumAktif =
                        OturumAktifMi(
                            baglanti,
                            bilgi.OturumId);

                    acikSiparisler =
                        AcikSiparisleriGetir(
                            baglanti,
                            null,
                            bilgi.OturumId);

                    toplam =
                        OdemeHesaplayici.ToplamHesapla(
                            OnayliSiparisTutarlariniGetir(
                                baglanti,
                                null,
                                bilgi.OturumId));
                }

                if (!oturumAktif)
                {
                    HesapZatenKapaliUyarisi();

                    return;
                }

                if (acikSiparisler.Length > 0)
                {
                    AcikSiparisUyarisi(
                        bilgi.MasaNo,
                        acikSiparisler);

                    return;
                }

                // =============================================
                // 2) ONAY / ÖDEME EKRANI
                // =============================================

                OdemeKaydi odeme = null;

                if (toplam == 0m)
                {
                    DialogResult cevap =
                        MessageBox.Show(
                            "Masa " +
                            bilgi.MasaNo +
                            " için onaylanmış sipariş yok (toplam " +
                            OdemeHesaplayici.TutarYazisi(0m) +
                            ").\n\n" +
                            "Masa boş olarak kapatılacak, ödeme kaydı " +
                            "yazılmayacak. Devam edilsin mi?",
                            "Masa Boş Olarak Kapatılacak",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                    if (cevap != DialogResult.Yes)
                    {
                        return;
                    }
                }
                else
                {
                    decimal kdvOrani;
                    string ayarHatasi;

                    if (!OdemeHesaplayici.KdvOraniniOku(
                            out kdvOrani,
                            out ayarHatasi))
                    {
                        MessageBox.Show(
                            "Hesap kapatılamıyor:\n\n" +
                            ayarHatasi,
                            "Ayar Hatası",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);

                        return;
                    }

                    decimal kdvTutari =
                        OdemeHesaplayici.KdvTutariHesapla(
                            toplam,
                            kdvOrani);

                    using (FrmOdeme frmOdeme =
                        new FrmOdeme(
                            bilgi.MasaNo,
                            toplam,
                            kdvOrani,
                            kdvTutari))
                    {
                        if (frmOdeme.ShowDialog(this) !=
                            DialogResult.OK)
                        {
                            return;
                        }

                        odeme = new OdemeKaydi
                        {
                            ToplamTutar = toplam,
                            KdvOrani = kdvOrani,
                            KdvTutari = kdvTutari,
                            AlinanTutar = frmOdeme.AlinanTutar,
                            ParaUstu = frmOdeme.ParaUstu
                        };
                    }
                }

                // =============================================
                // 3) TEK TRANSACTION
                // =============================================

                KapatmaSonucu sonuc =
                    HesabiKapat(
                        bilgi,
                        toplam,
                        odeme,
                        out acikSiparisler);

                switch (sonuc)
                {
                    case KapatmaSonucu.ZatenKapali:
                        HesapZatenKapaliUyarisi();
                        return;

                    case KapatmaSonucu.AcikSiparisVar:
                        AcikSiparisUyarisi(
                            bilgi.MasaNo,
                            acikSiparisler);
                        return;

                    case KapatmaSonucu.ToplamDegisti:
                        MessageBox.Show(
                            "Masa " +
                            bilgi.MasaNo +
                            " hesabının toplamı siz ödeme alırken değişti. " +
                            "Hiçbir değişiklik yapılmadı.\n\n" +
                            "Ekran yenilenecek, lütfen tekrar deneyin.",
                            "Toplam Değişti",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        HesaplariGetir();
                        return;
                }

                if (odeme == null)
                {
                    MessageBox.Show(
                        "Masa " +
                        bilgi.MasaNo +
                        " boş olarak kapatıldı.",
                        "Hesap Kapatıldı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "Masa " +
                        bilgi.MasaNo +
                        " başarıyla kapatıldı.\n\n" +
                        "Toplam: " +
                        OdemeHesaplayici.TutarYazisi(odeme.ToplamTutar) +
                        "\nİçindeki KDV: " +
                        OdemeHesaplayici.TutarYazisi(odeme.KdvTutari) +
                        "\nAlınan: " +
                        OdemeHesaplayici.TutarYazisi(odeme.AlinanTutar) +
                        "\nPara üstü: " +
                        OdemeHesaplayici.TutarYazisi(odeme.ParaUstu),
                        "Hesap Kapatıldı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }

                HesaplariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Hesap kapatılırken hata oluştu. " +
                    "Hiçbir değişiklik kaydedilmedi.\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // HESAP KAPATMA TRANSACTION'I
        // =====================================================

        private KapatmaSonucu HesabiKapat(
            HesapBilgisi bilgi,
            decimal beklenenToplam,
            OdemeKaydi odeme,
            out string acikSiparisler)
        {
            acikSiparisler = "";

            using (SqlConnection baglanti =
                Veritabani.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction =
                    baglanti.BeginTransaction())
                {
                    try
                    {
                        // =================================
                        // (a) OTURUMU KAPAT (K5)
                        // =================================

                        string oturumSorgu = @"
                            UPDATE masa_oturumlari
                            SET
                                durum = 'kapandi',
                                kapanis_tarihi = GETDATE()
                            WHERE oturum_id = @oturumId
                              AND durum = 'aktif'
                              AND kapanis_tarihi IS NULL";

                        int kapananOturum;

                        using (SqlCommand komut =
                            new SqlCommand(
                                oturumSorgu,
                                baglanti,
                                transaction))
                        {
                            komut.Parameters.AddWithValue(
                                "@oturumId",
                                bilgi.OturumId);

                            kapananOturum =
                                komut.ExecuteNonQuery();
                        }

                        // Oturum başka biri tarafından zaten
                        // kapatılmışsa hiçbir şeye dokunma.
                        if (kapananOturum == 0)
                        {
                            transaction.Rollback();

                            return KapatmaSonucu.ZatenKapali;
                        }

                        // =================================
                        // AÇIK SİPARİŞ KONTROLÜ (K6)
                        // =================================
                        // Oturum satırı yukarıdaki UPDATE ile
                        // kilitlendikten sonra, aynı transaction
                        // içinde kontrol edilir.

                        acikSiparisler =
                            AcikSiparisleriGetir(
                                baglanti,
                                transaction,
                                bilgi.OturumId);

                        if (acikSiparisler.Length > 0)
                        {
                            transaction.Rollback();

                            return KapatmaSonucu.AcikSiparisVar;
                        }

                        // =================================
                        // TOPLAMI YENİDEN DOĞRULA
                        // =================================
                        // Ödeme ekranında gösterilen toplam ile
                        // kayda geçecek toplam aynı olmalı.

                        List<decimal> kalemler =
                            OnayliSiparisTutarlariniGetir(
                                baglanti,
                                transaction,
                                bilgi.OturumId);

                        decimal guncelToplam =
                            OdemeHesaplayici.ToplamHesapla(
                                kalemler);

                        if (guncelToplam != beklenenToplam ||
                            (odeme == null) != (guncelToplam == 0m))
                        {
                            transaction.Rollback();

                            return KapatmaSonucu.ToplamDegisti;
                        }

                        if (odeme != null)
                        {
                            // =============================
                            // (b) SİPARİŞLER ÖDENDİ
                            // =============================

                            string siparisSorgu = @"
                                UPDATE siparisler
                                SET durum = 'odendi'
                                WHERE oturum_id = @oturumId
                                  AND durum IN
                                  (
                                      'bekliyor',
                                      'hazirlaniyor',
                                      'hazir',
                                      'servis_edildi'
                                  )";

                            using (SqlCommand komut =
                                new SqlCommand(
                                    siparisSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@oturumId",
                                    bilgi.OturumId);

                                int odenen =
                                    komut.ExecuteNonQuery();

                                if (odenen != kalemler.Count)
                                {
                                    throw new InvalidOperationException(
                                        "Ödendi yapılan sipariş sayısı (" +
                                        odenen +
                                        ") beklenenle (" +
                                        kalemler.Count +
                                        ") uyuşmuyor.");
                                }
                            }

                            // =============================
                            // (c) ÖDEME KAYDI
                            // =============================
                            // odemeler.oturum_id üzerindeki benzersiz
                            // kısıt ikinci kaydı veritabanında da engeller.

                            string odemeSorgu = @"
                                INSERT INTO odemeler
                                (
                                    oturum_id,
                                    toplam_tutar,
                                    kdv_orani,
                                    kdv_tutari,
                                    odeme_yontemi,
                                    alinan_tutar,
                                    para_ustu,
                                    personel_id
                                )
                                VALUES
                                (
                                    @oturumId,
                                    @toplamTutar,
                                    @kdvOrani,
                                    @kdvTutari,
                                    'nakit',
                                    @alinanTutar,
                                    @paraUstu,
                                    @personelId
                                )";

                            using (SqlCommand komut =
                                new SqlCommand(
                                    odemeSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@oturumId",
                                    bilgi.OturumId);

                                DecimalParametre(komut, "@toplamTutar", 10, odeme.ToplamTutar);
                                DecimalParametre(komut, "@kdvOrani", 5, odeme.KdvOrani);
                                DecimalParametre(komut, "@kdvTutari", 10, odeme.KdvTutari);
                                DecimalParametre(komut, "@alinanTutar", 10, odeme.AlinanTutar);
                                DecimalParametre(komut, "@paraUstu", 10, odeme.ParaUstu);

                                komut.Parameters.AddWithValue(
                                    "@personelId",
                                    personelId);

                                komut.ExecuteNonQuery();
                            }
                        }

                        // =================================
                        // (d) MASAYI BOŞ YAP
                        // =================================
                        // Masada hâlâ aktif bir oturum varsa
                        // (ör. yeni müşteri için açılmış)
                        // masa boşaltılmaz.

                        string masaSorgu = @"
                            UPDATE masalar
                            SET durum = 'bos'
                            WHERE masa_id = @masaId
                              AND NOT EXISTS
                              (
                                  SELECT 1
                                  FROM masa_oturumlari
                                  WHERE masa_id = @masaId
                                    AND durum = 'aktif'
                                    AND kapanis_tarihi IS NULL
                              )";

                        using (SqlCommand komut =
                            new SqlCommand(
                                masaSorgu,
                                baglanti,
                                transaction))
                        {
                            komut.Parameters.AddWithValue(
                                "@masaId",
                                bilgi.MasaId);

                            komut.ExecuteNonQuery();
                        }

                        transaction.Commit();

                        return KapatmaSonucu.Kapatildi;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        private static void DecimalParametre(
            SqlCommand komut,
            string ad,
            byte hassasiyet,
            decimal deger)
        {
            SqlParameter parametre =
                komut.Parameters.Add(
                    ad,
                    SqlDbType.Decimal);

            parametre.Precision = hassasiyet;
            parametre.Scale = 2;
            parametre.Value = deger;
        }

        // =====================================================
        // OTURUM HÂLÂ AKTİF Mİ?
        // =====================================================

        private bool OturumAktifMi(
            SqlConnection baglanti,
            int oturumId)
        {
            string sorgu = @"
                SELECT COUNT(*)
                FROM masa_oturumlari
                WHERE oturum_id = @oturumId
                  AND durum = 'aktif'
                  AND kapanis_tarihi IS NULL";

            using (SqlCommand komut =
                new SqlCommand(
                    sorgu,
                    baglanti))
            {
                komut.Parameters.AddWithValue(
                    "@oturumId",
                    oturumId);

                return Convert.ToInt32(
                    komut.ExecuteScalar()) > 0;
            }
        }

        // =====================================================
        // ONAYLI SİPARİŞ TUTARLARI
        // =====================================================
        // Hesaba sadece onaylanmış siparişler girer (K4):
        // onay_bekliyor, iptal ve odendi dahil edilmez.
        // Transaction içinde çağrıldığında satırlar kilitlenir.

        private List<decimal> OnayliSiparisTutarlariniGetir(
            SqlConnection baglanti,
            SqlTransaction transaction,
            int oturumId)
        {
            List<decimal> tutarlar =
                new List<decimal>();

            string sorgu = @"
                SELECT toplam_tutar
                FROM siparisler WITH (UPDLOCK, HOLDLOCK)
                WHERE oturum_id = @oturumId
                  AND durum IN
                  (
                      'bekliyor',
                      'hazirlaniyor',
                      'hazir',
                      'servis_edildi'
                  )";

            using (SqlCommand komut =
                new SqlCommand(
                    sorgu,
                    baglanti,
                    transaction))
            {
                komut.Parameters.AddWithValue(
                    "@oturumId",
                    oturumId);

                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        tutarlar.Add(
                            Convert.ToDecimal(
                                okuyucu["toplam_tutar"]));
                    }
                }
            }

            return tutarlar;
        }

        private void HesapZatenKapaliUyarisi()
        {
            MessageBox.Show(
                "Bu hesap zaten kapatılmış, ekranı yenileyin.",
                "Uyarı",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            HesaplariGetir();
        }

        private void AcikSiparisUyarisi(
            string masaNo,
            string acikSiparisler)
        {
            MessageBox.Show(
                "Masa " +
                masaNo +
                " hesabı kapatılamaz.\n\n" +
                "Bu masada henüz tamamlanmamış siparişler var:\n\n" +
                acikSiparisler +
                "\nSiparişleri servis edin, QR siparişlerini " +
                "onaylayın veya reddedin, ardından tekrar deneyin.",
                "Açık Sipariş Var",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        // =====================================================
        // OTURUMDAKİ AÇIK SİPARİŞLER
        // =====================================================
        // bekliyor / hazirlaniyor / hazir / onay_bekliyor
        // durumundaki siparişleri satır satır döndürür.
        // Açık sipariş yoksa boş string döner.

        private string AcikSiparisleriGetir(
            SqlConnection baglanti,
            SqlTransaction transaction,
            int oturumId)
        {
            string sonuc = "";

            string sorgu = @"
                SELECT
                    siparis_id,
                    durum,
                    siparis_tarihi
                FROM siparisler
                WHERE oturum_id = @oturumId
                  AND durum IN
                  (
                      'bekliyor',
                      'hazirlaniyor',
                      'hazir',
                      'onay_bekliyor'
                  )
                ORDER BY siparis_id";

            using (SqlCommand komut =
                new SqlCommand(
                    sorgu,
                    baglanti,
                    transaction))
            {
                komut.Parameters.AddWithValue(
                    "@oturumId",
                    oturumId);

                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        int siparisId =
                            Convert.ToInt32(
                                okuyucu["siparis_id"]);

                        string durum =
                            okuyucu["durum"].ToString() ?? "";

                        DateTime tarih =
                            Convert.ToDateTime(
                                okuyucu["siparis_tarihi"]);

                        sonuc +=
                            "• Sipariş #" +
                            siparisId +
                            " - " +
                            AcikDurumYazisi(durum) +
                            " (" +
                            tarih.ToString("HH:mm") +
                            ")" +
                            Environment.NewLine;
                    }
                }
            }

            return sonuc;
        }

        private string AcikDurumYazisi(
            string durum)
        {
            switch (durum)
            {
                case "bekliyor":
                    return "BEKLİYOR";

                case "hazirlaniyor":
                    return "HAZIRLANIYOR";

                case "hazir":
                    return "HAZIR (servis edilmedi)";

                case "onay_bekliyor":
                    return "QR - ONAY BEKLİYOR";

                default:
                    return durum.ToUpper();
            }
        }
    }

    // =========================================================
    // HESAP BİLGİSİ
    // =========================================================

    public class HesapBilgisi
    {
        public int OturumId { get; set; }

        public int MasaId { get; set; }

        public string MasaNo { get; set; }

        public decimal ToplamTutar { get; set; }
    }

    // =========================================================
    // ÖDEME KAYDI (odemeler tablosuna yazılacak değerler)
    // =========================================================

    public class OdemeKaydi
    {
        public decimal ToplamTutar { get; set; }

        public decimal KdvOrani { get; set; }

        public decimal KdvTutari { get; set; }

        public decimal AlinanTutar { get; set; }

        public decimal ParaUstu { get; set; }
    }

    public enum KapatmaSonucu
    {
        Kapatildi,
        ZatenKapali,
        AcikSiparisVar,
        ToplamDegisti
    }
}