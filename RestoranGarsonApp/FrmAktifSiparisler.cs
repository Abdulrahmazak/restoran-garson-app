using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class FrmAktifSiparisler : Form
    {
        private int? filtreOturumId;

        // =====================================================
        // DASHBOARD'DAN AÇILIR
        // SADECE AKTİF SİPARİŞLER
        // =====================================================

        public FrmAktifSiparisler()
        {
            InitializeComponent();

            filtreOturumId = null;
        }

        // =====================================================
        // HESAP EKRANINDAN AÇILIR
        // SADECE SEÇİLEN OTURUMUN SİPARİŞLERİ
        // SERVİS EDİLENLER DAHİL
        // =====================================================

        public FrmAktifSiparisler(int oturumId)
        {
            InitializeComponent();

            filtreOturumId = oturumId;
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        private void FrmAktifSiparisler_Load(
            object sender,
            EventArgs e)
        {
            AyarlariYap();

            AktifSiparisleriGetir();
        }

        // =====================================================
        // FLOWLAYOUT AYARLARI
        // =====================================================

        private void AyarlariYap()
        {
            flpAktifSiparisler.FlowDirection =
                FlowDirection.TopDown;

            flpAktifSiparisler.WrapContents =
                false;

            flpAktifSiparisler.AutoScroll =
                true;

            flpAktifSiparisler.Padding =
                new Padding(20);

            flpAktifSiparisler.BackColor =
                Color.FromArgb(
                    15,
                    14,
                    12);
        }

        // =====================================================
        // AKTİF / OTURUM SİPARİŞLERİNİ GETİR
        // =====================================================

        private void AktifSiparisleriGetir()
        {
            flpAktifSiparisler.Controls.Clear();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            s.siparis_id,
                            s.oturum_id,
                            s.kaynak,
                            s.siparis_tarihi,
                            s.durum,
                            s.toplam_tutar,
                            s.notlar,
                            m.masa_no
                        FROM siparisler s
                        INNER JOIN masa_oturumlari o
                            ON s.oturum_id = o.oturum_id
                        INNER JOIN masalar m
                            ON o.masa_id = m.masa_id
                        WHERE
                        -- Sadece hâlâ aktif olan oturumların siparişleri.
                        -- 'odendi' durumu (hesap kapatılırken FrmHesap
                        -- yazar) aşağıdaki iki listede de yoktur; ödenmiş
                        -- siparişler hiçbir aktif listede görünmez.
                        o.durum = 'aktif'
                        AND o.kapanis_tarihi IS NULL
                        AND
                        (
                            -- =====================================
                            -- DASHBOARD
                            -- SADECE AKTİF SİPARİŞLER
                            -- =====================================
                            (
                                @oturumId IS NULL
                                AND s.durum IN
                                (
                                    'bekliyor',
                                    'hazirlaniyor',
                                    'hazir'
                                )
                            )

                            OR

                            -- =====================================
                            -- HESAP
                            -- SEÇİLEN OTURUMUN ONAYLANMIŞ SİPARİŞLERİ
                            -- onay_bekliyor, iptal ve odendi HARİÇ
                            -- =====================================
                            (
                                @oturumId IS NOT NULL
                                AND s.oturum_id = @oturumId
                                AND s.durum IN
                                (
                                    'bekliyor',
                                    'hazirlaniyor',
                                    'hazir',
                                    'servis_edildi'
                                )
                            )
                        )
                        ORDER BY
                            s.siparis_id ASC";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@oturumId",
                            filtreOturumId.HasValue
                                ? (object)filtreOturumId.Value
                                : DBNull.Value);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                int siparisId =
                                    Convert.ToInt32(
                                        okuyucu[
                                            "siparis_id"]);

                                int oturumId =
                                    Convert.ToInt32(
                                        okuyucu[
                                            "oturum_id"]);

                                string masaNo =
                                    okuyucu[
                                        "masa_no"]
                                    .ToString() ?? "";

                                string kaynak =
                                    okuyucu[
                                        "kaynak"]
                                    .ToString() ?? "";

                                DateTime tarih =
                                    Convert.ToDateTime(
                                        okuyucu[
                                            "siparis_tarihi"]);

                                string durum =
                                    okuyucu[
                                        "durum"]
                                    .ToString() ?? "";

                                decimal toplam =
                                    Convert.ToDecimal(
                                        okuyucu[
                                            "toplam_tutar"]);

                                string notlar =
                                    okuyucu[
                                        "notlar"] ==
                                    DBNull.Value
                                        ? ""
                                        : okuyucu[
                                            "notlar"]
                                            .ToString();

                                SiparisKartiOlustur(
                                    siparisId,
                                    oturumId,
                                    masaNo,
                                    kaynak,
                                    tarih,
                                    durum,
                                    toplam,
                                    notlar);
                            }
                        }
                    }
                }

                if (flpAktifSiparisler.Controls.Count == 0)
                {
                    Label bilgi =
                        new Label();

                    bilgi.Text =
                        filtreOturumId.HasValue
                            ? "Bu masaya ait sipariş bulunmuyor."
                            : "Aktif sipariş bulunmuyor.";

                    bilgi.AutoSize =
                        true;

                    bilgi.Font =
                        new Font(
                            "Segoe UI",
                            14,
                            FontStyle.Bold);

                    bilgi.ForeColor =
                        Color.White;

                    bilgi.Margin =
                        new Padding(20);

                    flpAktifSiparisler.Controls.Add(
                        bilgi);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Siparişler alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SİPARİŞ KARTI
        // =====================================================

        private void SiparisKartiOlustur(
            int siparisId,
            int oturumId,
            string masaNo,
            string kaynak,
            DateTime tarih,
            string durum,
            decimal toplam,
            string notlar)
        {
            List<SiparisUrunu> urunler =
                UrunleriGetir(
                    siparisId);

            int urunYuksekligi =
                Math.Max(
                    50,
                    urunler.Count * 35 + 10);

            Panel kart =
                new Panel();

            kart.Width =
                flpAktifSiparisler.ClientSize.Width - 60;

            if (kart.Width < 700)
            {
                kart.Width = 700;
            }

            kart.Height =
                245 +
                urunYuksekligi;

            kart.Margin =
                new Padding(
                    10,
                    10,
                    10,
                    15);

            kart.BackColor =
                Color.FromArgb(
                    35,
                    35,
                    35);

            kart.BorderStyle =
                BorderStyle.FixedSingle;

            // =================================================
            // SİPARİŞ NO
            // =================================================

            Label baslik =
                new Label();

            baslik.Text =
                "SİPARİŞ #" +
                siparisId;

            baslik.AutoSize =
                true;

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
                    12);

            kart.Controls.Add(
                baslik);

            // =================================================
            // MASA
            // =================================================

            Label masa =
                new Label();

            masa.Text =
                "Masa: " +
                masaNo;

            masa.AutoSize =
                true;

            masa.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            masa.ForeColor =
                Color.White;

            masa.Location =
                new Point(
                    15,
                    48);

            kart.Controls.Add(
                masa);

            // =================================================
            // KAYNAK
            // =================================================

            Label kaynakLabel =
                new Label();

            kaynakLabel.Text =
                "Kaynak: " +
                (
                    kaynak == "qr"
                        ? "QR"
                        : "GARSON"
                );

            kaynakLabel.AutoSize =
                true;

            kaynakLabel.Font =
                new Font(
                    "Segoe UI",
                    9,
                    FontStyle.Bold);

            kaynakLabel.ForeColor =
                kaynak == "qr"
                    ? Color.LightSkyBlue
                    : Color.LightGreen;

            kaynakLabel.Location =
                new Point(
                    15,
                    75);

            kart.Controls.Add(
                kaynakLabel);

            // =================================================
            // DURUM
            // =================================================

            Label durumLabel =
                new Label();

            durumLabel.Text =
                "Durum: " +
                DurumGoster(
                    durum);

            durumLabel.AutoSize =
                true;

            durumLabel.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            durumLabel.ForeColor =
                DurumRengi(
                    durum);

            durumLabel.Location =
                new Point(
                    15,
                    102);

            kart.Controls.Add(
                durumLabel);

            // =================================================
            // TARİH
            // =================================================

            Label tarihLabel =
                new Label();

            tarihLabel.Text =
                "Tarih: " +
                tarih.ToString(
                    "dd.MM.yyyy HH:mm");

            tarihLabel.AutoSize =
                true;

            tarihLabel.Font =
                new Font(
                    "Segoe UI",
                    9);

            tarihLabel.ForeColor =
                Color.Silver;

            tarihLabel.Location =
                new Point(
                    260,
                    104);

            kart.Controls.Add(
                tarihLabel);

            // =================================================
            // ÜRÜNLER
            // =================================================

            Panel urunPanel =
                new Panel();

            urunPanel.Location =
                new Point(
                    15,
                    132);

            urunPanel.Width =
                kart.Width - 30;

            urunPanel.Height =
                urunYuksekligi;

            urunPanel.BackColor =
                Color.FromArgb(
                    27,
                    27,
                    27);

            urunPanel.BorderStyle =
                BorderStyle.FixedSingle;

            int y = 6;

            foreach (SiparisUrunu siparisUrunu
                in urunler)
            {
                Label urunLabel =
                    new Label();

                urunLabel.Text =
                    siparisUrunu.UrunAdi +
                    " x" +
                    siparisUrunu.Adet +
                    "   " +
                    siparisUrunu.AraToplam
                        .ToString(
                            "0.00") +
                    " ₺";

                urunLabel.AutoSize =
                    false;

                urunLabel.Width =
                    urunPanel.Width - 20;

                urunLabel.Height =
                    27;

                urunLabel.Location =
                    new Point(
                        10,
                        y);

                urunLabel.Font =
                    new Font(
                        "Segoe UI",
                        9,
                        FontStyle.Bold);

                urunLabel.ForeColor =
                    Color.White;

                urunPanel.Controls.Add(
                    urunLabel);

                y += 35;
            }

            kart.Controls.Add(
                urunPanel);

            // =================================================
            // NOT
            // =================================================

            Label notLabel =
                new Label();

            notLabel.Text =
                string.IsNullOrWhiteSpace(
                    notlar)
                    ? "Not: Yok"
                    : "Not: " +
                      notlar;

            notLabel.AutoSize =
                false;

            notLabel.Width =
                kart.Width - 30;

            notLabel.Height =
                30;

            notLabel.Font =
                new Font(
                    "Segoe UI",
                    9);

            notLabel.ForeColor =
                Color.Silver;

            notLabel.Location =
                new Point(
                    15,
                    142 +
                    urunYuksekligi);

            kart.Controls.Add(
                notLabel);

            // =================================================
            // TOPLAM
            // =================================================

            Label toplamLabel =
                new Label();

            toplamLabel.Text =
                "Toplam: " +
                toplam.ToString(
                    "0.00") +
                " ₺";

            toplamLabel.AutoSize =
                true;

            toplamLabel.Font =
                new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Bold);

            toplamLabel.ForeColor =
                Color.FromArgb(
                    201,
                    168,
                    76);

            toplamLabel.Location =
                new Point(
                    15,
                    180 +
                    urunYuksekligi);

            kart.Controls.Add(
                toplamLabel);

            // =================================================
            // BEKLİYOR
            // =================================================

            if (durum == "bekliyor")
            {
                Button hazirlaniyor =
                    new Button();

                hazirlaniyor.Text =
                    "HAZIRLANIYOR";

                hazirlaniyor.Width =
                    145;

                hazirlaniyor.Height =
                    38;

                hazirlaniyor.Location =
                    new Point(
                        kart.Width - 340,
                        175 +
                        urunYuksekligi);

                hazirlaniyor.BackColor =
                    Color.DarkOrange;

                hazirlaniyor.ForeColor =
                    Color.White;

                hazirlaniyor.FlatStyle =
                    FlatStyle.Flat;

                hazirlaniyor.Cursor =
                    Cursors.Hand;

                // Kartın ekrana çizildiği andaki durum da
                // taşınır (K8: bayat ekran koruması).
                hazirlaniyor.Tag =
                    new SiparisButonBilgisi
                    {
                        SiparisId = siparisId,
                        MevcutDurum = durum
                    };

                hazirlaniyor.Click +=
                    Hazirlaniyor_Click;

                kart.Controls.Add(
                    hazirlaniyor);


                Button hazir =
                    new Button();

                hazir.Text =
                    "HAZIR";

                hazir.Width =
                    100;

                hazir.Height =
                    38;

                hazir.Location =
                    new Point(
                        kart.Width - 180,
                        175 +
                        urunYuksekligi);

                hazir.BackColor =
                    Color.SeaGreen;

                hazir.ForeColor =
                    Color.White;

                hazir.FlatStyle =
                    FlatStyle.Flat;

                hazir.Cursor =
                    Cursors.Hand;

                hazir.Tag =
                    new SiparisButonBilgisi
                    {
                        SiparisId = siparisId,
                        MevcutDurum = durum
                    };

                hazir.Click +=
                    Hazir_Click;

                kart.Controls.Add(
                    hazir);
            }

            // =================================================
            // HAZIRLANIYOR
            // =================================================

            else if (durum == "hazirlaniyor")
            {
                Button hazir =
                    new Button();

                hazir.Text =
                    "HAZIR";

                hazir.Width =
                    100;

                hazir.Height =
                    38;

                hazir.Location =
                    new Point(
                        kart.Width - 180,
                        175 +
                        urunYuksekligi);

                hazir.BackColor =
                    Color.SeaGreen;

                hazir.ForeColor =
                    Color.White;

                hazir.FlatStyle =
                    FlatStyle.Flat;

                hazir.Cursor =
                    Cursors.Hand;

                hazir.Tag =
                    new SiparisButonBilgisi
                    {
                        SiparisId = siparisId,
                        MevcutDurum = durum
                    };

                hazir.Click +=
                    Hazir_Click;

                kart.Controls.Add(
                    hazir);
            }

            // =================================================
            // HAZIR
            // =================================================

            else if (durum == "hazir")
            {
                Button servisEdildi =
                    new Button();

                servisEdildi.Text =
                    "SERVİS EDİLDİ";

                servisEdildi.Width =
                    135;

                servisEdildi.Height =
                    38;

                servisEdildi.Location =
                    new Point(
                        kart.Width - 200,
                        175 +
                        urunYuksekligi);

                servisEdildi.BackColor =
                    Color.SteelBlue;

                servisEdildi.ForeColor =
                    Color.White;

                servisEdildi.FlatStyle =
                    FlatStyle.Flat;

                servisEdildi.Cursor =
                    Cursors.Hand;

                servisEdildi.Tag =
                    siparisId;

                servisEdildi.Click +=
                    ServisEdildi_Click;

                kart.Controls.Add(
                    servisEdildi);
            }

            // =================================================
            // SERVİS EDİLDİ
            // =================================================
            // Sadece Hesap ekranından açıldığında görülebilir.
            // Dashboard'da servis_edildi sorguya dahil edilmez.

            else if (durum == "servis_edildi")
            {
                if (filtreOturumId.HasValue)
                {
                    Label servisLabel =
                        new Label();

                    servisLabel.Text =
                        "SERVİS EDİLDİ";

                    servisLabel.AutoSize =
                        true;

                    servisLabel.Font =
                        new Font(
                            "Segoe UI",
                            10,
                            FontStyle.Bold);

                    servisLabel.ForeColor =
                        Color.SteelBlue;

                    servisLabel.Location =
                        new Point(
                            kart.Width - 200,
                            183 +
                            urunYuksekligi);

                    kart.Controls.Add(
                        servisLabel);
                }
            }

            // =================================================
            // İPTAL ET
            // =================================================
            // Sadece giriş yapanın rolü bu durumu iptal
            // edebiliyorsa gösterilir (garson: bekliyor;
            // yönetici: bekliyor, hazirlaniyor, hazir,
            // servis_edildi). Asıl kontrol tıklamada ve
            // UPDATE'ten önce SiparisIptali içinde yapılır.

            if (SiparisIptali.GirisYapanIptalEdebilir(
                    durum))
            {
                Button iptalEt =
                    new Button();

                iptalEt.Text =
                    "İPTAL ET";

                iptalEt.Width =
                    115;

                iptalEt.Height =
                    38;

                iptalEt.Location =
                    new Point(
                        kart.Width - 470,
                        175 +
                        urunYuksekligi);

                iptalEt.BackColor =
                    Color.Firebrick;

                iptalEt.ForeColor =
                    Color.White;

                iptalEt.FlatStyle =
                    FlatStyle.Flat;

                iptalEt.Cursor =
                    Cursors.Hand;

                iptalEt.Tag =
                    new SiparisButonBilgisi
                    {
                        SiparisId = siparisId,
                        MevcutDurum = durum
                    };

                iptalEt.Click +=
                    IptalEt_Click;

                kart.Controls.Add(
                    iptalEt);
            }

            flpAktifSiparisler.Controls.Add(
                kart);
        }

        // =====================================================
        // ÜRÜNLERİ GETİR
        // =====================================================

        private List<SiparisUrunu> UrunleriGetir(
            int siparisId)
        {
            List<SiparisUrunu> liste =
                new List<SiparisUrunu>();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            d.detay_id,
                            u.urun_adi,
                            d.adet,
                            d.birim_fiyat,
                            d.mutfak_durumu
                        FROM siparis_detay d
                        INNER JOIN urunler u
                            ON d.urun_id = u.urun_id
                        WHERE d.siparis_id = @siparisId
                        ORDER BY d.detay_id";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@siparisId",
                            siparisId);

                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                SiparisUrunu siparisUrunu =
                                    new SiparisUrunu();

                                siparisUrunu.DetayId =
                                    Convert.ToInt32(
                                        okuyucu[
                                            "detay_id"]);

                                siparisUrunu.UrunAdi =
                                    okuyucu[
                                        "urun_adi"]
                                    .ToString() ?? "";

                                siparisUrunu.Adet =
                                    Convert.ToInt32(
                                        okuyucu[
                                            "adet"]);

                                siparisUrunu.BirimFiyat =
                                    Convert.ToDecimal(
                                        okuyucu[
                                            "birim_fiyat"]);

                                siparisUrunu.MutfakDurumu =
                                    okuyucu[
                                        "mutfak_durumu"]
                                    .ToString() ?? "";

                                siparisUrunu.AraToplam =
                                    siparisUrunu.Adet *
                                    siparisUrunu.BirimFiyat;

                                liste.Add(
                                    siparisUrunu);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş ürünleri alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }

            return liste;
        }

        // =====================================================
        // HAZIRLANIYOR
        // =====================================================

        private void Hazirlaniyor_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            SiparisButonBilgisi bilgi =
                buton.Tag as SiparisButonBilgisi;

            if (bilgi == null)
            {
                return;
            }

            SiparisDurumunuGuncelle(
                bilgi.SiparisId,
                bilgi.MevcutDurum,
                "hazirlaniyor");
        }

        // =====================================================
        // HAZIR
        // =====================================================

        private void Hazir_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            SiparisButonBilgisi bilgi =
                buton.Tag as SiparisButonBilgisi;

            if (bilgi == null)
            {
                return;
            }

            SiparisDurumunuGuncelle(
                bilgi.SiparisId,
                bilgi.MevcutDurum,
                "hazir");
        }

        // =====================================================
        // SERVİS EDİLDİ
        // =====================================================

        private void ServisEdildi_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            int siparisId =
                Convert.ToInt32(
                    buton.Tag);

            DialogResult cevap =
                MessageBox.Show(
                    "Bu sipariş müşteriye servis edildi mi?",
                    "Servis Edildi",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

            if (cevap != DialogResult.Yes)
            {
                return;
            }

            SiparisiServisEdildiYap(
                siparisId);
        }

        // =====================================================
        // İPTAL ET
        // =====================================================

        private void IptalEt_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            SiparisButonBilgisi bilgi =
                buton.Tag as SiparisButonBilgisi;

            if (bilgi == null)
            {
                return;
            }

            // Rol + durum ön kontrolü, neden penceresi, iptal ve
            // sonuç mesajı SiparisIptali içindedir.
            bool yenile =
                SiparisIptali.EkrandanIptalEt(
                    this,
                    bilgi.SiparisId,
                    bilgi.MevcutDurum);

            if (yenile)
            {
                AktifSiparisleriGetir();
            }
        }

        // =====================================================
        // SİPARİŞİ SERVİS EDİLDİ YAP
        // =====================================================

        private void SiparisiServisEdildiYap(
            int siparisId)
        {
            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE siparisler
                        SET durum = 'servis_edildi'
                        WHERE siparis_id = @siparisId
                          AND durum = 'hazir'";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@siparisId",
                            siparisId);

                        int etkilenenSatir =
                            komut.ExecuteNonQuery();

                        if (etkilenenSatir == 0)
                        {
                            MessageBox.Show(
                                "Sipariş durumu değiştirilemedi.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }
                    }
                }

                AktifSiparisleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş servis edildi olarak işaretlenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SİPARİŞ DURUMUNU GÜNCELLE
        // =====================================================

        private void SiparisDurumunuGuncelle(
            int siparisId,
            string beklenenOncekiDurum,
            string yeniDurum)
        {
            try
            {
                bool durumDegismis = false;

                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    using (SqlTransaction transaction =
                        baglanti.BeginTransaction())
                    {
                        try
                        {
                            // =========================================
                            // SİPARİŞİN ANA DURUMU
                            // =========================================

                            // Sadece sipariş hâlâ ekranda görülen
                            // durumdaysa güncellenir. Başka biri
                            // durumu değiştirdiyse 0 satır etkilenir.
                            string siparisSorgu = @"
                                UPDATE siparisler
                                SET durum = @durum
                                WHERE siparis_id = @siparisId
                                  AND durum = @beklenenOncekiDurum";

                            int etkilenenSatir;

                            using (SqlCommand komut =
                                new SqlCommand(
                                    siparisSorgu,
                                    baglanti,
                                    transaction))
                            {
                                komut.Parameters.AddWithValue(
                                    "@durum",
                                    yeniDurum);

                                komut.Parameters.AddWithValue(
                                    "@siparisId",
                                    siparisId);

                                komut.Parameters.AddWithValue(
                                    "@beklenenOncekiDurum",
                                    beklenenOncekiDurum);

                                etkilenenSatir =
                                    komut.ExecuteNonQuery();
                            }

                            if (etkilenenSatir == 0)
                            {
                                transaction.Rollback();

                                durumDegismis = true;
                            }
                            else
                            {
                                // =========================================
                                // MUTFAK DURUMU
                                // =========================================
                                // BEKLİYOR / HAZIRLANIYOR / HAZIR
                                // aşamalarında sipariş detayları da
                                // birlikte güncellenir.
                                // =========================================

                                string detaySorgu = @"
                                    UPDATE siparis_detay
                                    SET mutfak_durumu = @durum
                                    WHERE siparis_id = @siparisId";

                                using (SqlCommand komut =
                                    new SqlCommand(
                                        detaySorgu,
                                        baglanti,
                                        transaction))
                                {
                                    komut.Parameters.AddWithValue(
                                        "@durum",
                                        yeniDurum);

                                    komut.Parameters.AddWithValue(
                                        "@siparisId",
                                        siparisId);

                                    komut.ExecuteNonQuery();
                                }

                                transaction.Commit();
                            }
                        }
                        catch
                        {
                            transaction.Rollback();

                            throw;
                        }
                    }
                }

                if (durumDegismis)
                {
                    MessageBox.Show(
                        "Sipariş durumu başka biri tarafından değiştirilmiş, ekranı yenileyin.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }

                AktifSiparisleriGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Sipariş durumu güncellenirken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // DURUM YAZISI
        // =====================================================

        private string DurumGoster(
            string durum)
        {
            switch (durum)
            {
                case "bekliyor":
                    return "BEKLİYOR";

                case "hazirlaniyor":
                    return "HAZIRLANIYOR";

                case "hazir":
                    return "HAZIR";

                case "servis_edildi":
                    return "SERVİS EDİLDİ";

                case "iptal":
                    return "İPTAL";

                // Veritabanındaki değerle birebir aynı:
                // CK_siparisler_durum kısıtında 'odendi' olarak tanımlı,
                // FrmHesap hesap kapatırken bu değeri yazar.
                case "odendi":
                    return "ÖDENDİ";

                default:
                    return durum.ToUpper();
            }
        }

        // =====================================================
        // DURUM RENGİ
        // =====================================================

        private Color DurumRengi(
            string durum)
        {
            switch (durum)
            {
                case "bekliyor":
                    return Color.Gold;

                case "hazirlaniyor":
                    return Color.DarkOrange;

                case "hazir":
                    return Color.SeaGreen;

                case "servis_edildi":
                    return Color.SteelBlue;

                case "iptal":
                    return Color.Firebrick;

                case "odendi":
                    return Color.Gray;

                default:
                    return Color.White;
            }
        }
    }

    // =========================================================
    // SİPARİŞ ÜRÜNÜ
    // =========================================================

    public class SiparisUrunu
    {
        public int DetayId { get; set; }

        public string UrunAdi { get; set; }

        public int Adet { get; set; }

        public decimal BirimFiyat { get; set; }

        public decimal AraToplam { get; set; }

        public string MutfakDurumu { get; set; }
    }

    // =========================================================
    // DURUM BUTONU BİLGİSİ
    // =========================================================
    // Butonun bağlı olduğu sipariş ve kartın çizildiği andaki
    // durum. Güncellemede "beklenen önceki durum" olarak kullanılır.

    public class SiparisButonBilgisi
    {
        public int SiparisId { get; set; }

        public string MevcutDurum { get; set; }
    }
}