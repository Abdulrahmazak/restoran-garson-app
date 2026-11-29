using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class FrmQrSiparisler : Form
    {
        public FrmQrSiparisler()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            QrSiparisleriGetir();
        }

        // =====================================================
        // QR SİPARİŞLERİNİ GETİR
        // =====================================================

        private void QrSiparisleriGetir()
        {
            flpQrSiparisler.Controls.Clear();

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
                            s.siparis_tarihi,
                            s.toplam_tutar,
                            s.notlar,
                            m.masa_no
                        FROM siparisler s
                        INNER JOIN masa_oturumlari o
                            ON s.oturum_id = o.oturum_id
                        INNER JOIN masalar m
                            ON o.masa_id = m.masa_id
                        WHERE s.kaynak = 'qr'
                          AND s.durum = 'onay_bekliyor'
                          -- Kapanmış oturumlara ait QR siparişleri listelenmez.
                          AND o.durum = 'aktif'
                          AND o.kapanis_tarihi IS NULL
                        ORDER BY s.siparis_tarihi ASC";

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
                                int siparisId =
                                    Convert.ToInt32(
                                        okuyucu["siparis_id"]);

                                string masaNo =
                                    okuyucu["masa_no"]
                                        .ToString() ?? "";

                                DateTime siparisTarihi =
                                    Convert.ToDateTime(
                                        okuyucu["siparis_tarihi"]);

                                decimal toplam =
                                    Convert.ToDecimal(
                                        okuyucu["toplam_tutar"]);

                                string notlar =
                                    okuyucu["notlar"] == DBNull.Value
                                        ? ""
                                        : okuyucu["notlar"]
                                            .ToString();

                                SiparisKartiOlustur(
                                    siparisId,
                                    masaNo,
                                    siparisTarihi,
                                    toplam,
                                    notlar);
                            }
                        }
                    }
                }

                if (flpQrSiparisler.Controls.Count == 0)
                {
                    Label bosMesaj =
                        new Label();

                    bosMesaj.Text =
                        "Bekleyen QR siparişi bulunmuyor.";

                    bosMesaj.AutoSize = true;

                    bosMesaj.Font =
                        new Font(
                            "Segoe UI",
                            14,
                            FontStyle.Bold);

                    bosMesaj.ForeColor =
                        Color.DimGray;

                    bosMesaj.Margin =
                        new Padding(20);

                    flpQrSiparisler.Controls.Add(
                        bosMesaj);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "QR siparişleri alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // SİPARİŞ KARTI OLUŞTUR
        // =====================================================

        private void SiparisKartiOlustur(
            int siparisId,
            string masaNo,
            DateTime siparisTarihi,
            decimal toplam,
            string notlar)
        {
            Panel kart =
                new Panel();

            kart.Width = 500;
            kart.Height = 250;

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
            // BAŞLIK
            // =================================================

            Label baslik =
                new Label();

            baslik.Text =
                "QR SİPARİŞ #" +
                siparisId;

            baslik.AutoSize = true;

            baslik.Font =
                new Font(
                    "Segoe UI",
                    13,
                    FontStyle.Bold);

            baslik.ForeColor =
                Color.FromArgb(
                    201,
                    168,
                    76);

            baslik.Location =
                new Point(15, 12);

            kart.Controls.Add(
                baslik);

            // =================================================
            // MASA
            // =================================================

            Label masa =
                new Label();

            masa.Text =
                "Masa: " + masaNo;

            masa.AutoSize = true;

            masa.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            masa.ForeColor =
                Color.White;

            masa.Location =
                new Point(15, 45);

            kart.Controls.Add(
                masa);

            // =================================================
            // TARİH
            // =================================================

            Label tarih =
                new Label();

            tarih.Text =
                "Tarih: " +
                siparisTarihi.ToString(
                    "dd.MM.yyyy HH:mm");

            tarih.AutoSize = true;

            tarih.Font =
                new Font(
                    "Segoe UI",
                    9);

            tarih.ForeColor =
                Color.Silver;

            tarih.Location =
                new Point(15, 70);

            kart.Controls.Add(
                tarih);

            // =================================================
            // ÜRÜNLER
            // =================================================

            Label urunler =
                new Label();

            urunler.Text =
                UrunleriGetir(siparisId);

            urunler.AutoSize = false;

            urunler.Width = 450;
            urunler.Height = 65;

            urunler.Font =
                new Font(
                    "Segoe UI",
                    9);

            urunler.ForeColor =
                Color.White;

            urunler.Location =
                new Point(15, 95);

            kart.Controls.Add(
                urunler);

            // =================================================
            // NOT
            // =================================================

            Label notLabel =
                new Label();

            notLabel.Text =
                string.IsNullOrWhiteSpace(notlar)
                    ? "Not: Yok"
                    : "Not: " + notlar;

            notLabel.AutoSize = false;

            notLabel.Width = 450;
            notLabel.Height = 30;

            notLabel.Font =
                new Font(
                    "Segoe UI",
                    8);

            notLabel.ForeColor =
                Color.Silver;

            notLabel.Location =
                new Point(15, 155);

            kart.Controls.Add(
                notLabel);

            // =================================================
            // TOPLAM
            // =================================================

            Label toplamLabel =
                new Label();

            toplamLabel.Text =
                "Toplam: " +
                toplam.ToString("0.00") +
                " ₺";

            toplamLabel.AutoSize = true;

            toplamLabel.Font =
                new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold);

            toplamLabel.ForeColor =
                Color.FromArgb(
                    201,
                    168,
                    76);

            toplamLabel.Location =
                new Point(15, 190);

            kart.Controls.Add(
                toplamLabel);

            // =================================================
            // ONAYLA
            // =================================================

            Button onayla =
                new Button();

            onayla.Text =
                "ONAYLA";

            onayla.Width = 100;
            onayla.Height = 35;

            onayla.Location =
                new Point(250, 185);

            onayla.BackColor =
                Color.SeaGreen;

            onayla.ForeColor =
                Color.White;

            onayla.FlatStyle =
                FlatStyle.Flat;

            onayla.Cursor =
                Cursors.Hand;

            onayla.Tag =
                siparisId;

            onayla.Click +=
                QrSiparisOnayla_Click;

            kart.Controls.Add(
                onayla);

            // =================================================
            // REDDET
            // =================================================

            Button reddet =
                new Button();

            reddet.Text =
                "REDDET";

            reddet.Width = 100;
            reddet.Height = 35;

            reddet.Location =
                new Point(360, 185);

            reddet.BackColor =
                Color.Firebrick;

            reddet.ForeColor =
                Color.White;

            reddet.FlatStyle =
                FlatStyle.Flat;

            reddet.Cursor =
                Cursors.Hand;

            reddet.Tag =
                siparisId;

            reddet.Click +=
                QrSiparisReddet_Click;

            kart.Controls.Add(
                reddet);

            flpQrSiparisler.Controls.Add(
                kart);
        }

        // =====================================================
        // ÜRÜNLERİ GETİR
        // =====================================================

        private string UrunleriGetir(int siparisId)
        {
            string sonuc = "";

            using (SqlConnection baglanti =
                Veritabani.BaglantiOlustur())
            {
                baglanti.Open();

                string sorgu = @"
                    SELECT
                        u.urun_adi,
                        d.adet,
                        d.birim_fiyat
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
                            string urunAdi =
                                okuyucu["urun_adi"]
                                    .ToString() ?? "";

                            int adet =
                                Convert.ToInt32(
                                    okuyucu["adet"]);

                            decimal birimFiyat =
                                Convert.ToDecimal(
                                    okuyucu["birim_fiyat"]);

                            decimal araToplam =
                                adet * birimFiyat;

                            sonuc +=
                                urunAdi +
                                " x" +
                                adet +
                                " = " +
                                araToplam.ToString(
                                    "0.00") +
                                " ₺" +
                                Environment.NewLine;
                        }
                    }
                }
            }

            return sonuc;
        }

        // =====================================================
        // QR SİPARİŞİ ONAYLA
        // =====================================================

        private void QrSiparisOnayla_Click(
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

            SiparisDurumuDegistir(
                siparisId,
                "bekliyor");
        }

        // =====================================================
        // QR SİPARİŞİ REDDET
        // =====================================================

        private void QrSiparisReddet_Click(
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

            // Ret, onay bekleyen siparişin iptalidir: aynı neden
            // penceresi ve aynı iptal sorgusu kullanılır; neden,
            // reddeden personel ve tarih kaydedilir. Bu ekranda
            // sadece 'onay_bekliyor' siparişler listelenir.
            bool yenile =
                SiparisIptali.EkrandanIptalEt(
                    this,
                    siparisId,
                    "onay_bekliyor");

            if (yenile)
            {
                QrSiparisleriGetir();
            }
        }

        // =====================================================
        // DURUM DEĞİŞTİR
        // =====================================================

        private void SiparisDurumuDegistir(
            int siparisId,
            string yeniDurum)
        {
            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // Sadece hâlâ onay bekleyen (beklenen önceki durum)
                    // ve oturumu hâlâ aktif olan QR siparişi güncellenir.
                    // Hesap kapatma oturum satırını kilitlediği için,
                    // aynı anda kapatılan bir hesapta bu sorgu kapanışı
                    // bekler ve kapanmış oturumu görüp 0 satır döner.
                    string sorgu = @"
                        UPDATE s
                        SET s.durum = @durum
                        FROM siparisler s
                        WHERE s.siparis_id = @siparisId
                          AND s.kaynak = 'qr'
                          AND s.durum = 'onay_bekliyor'
                          AND EXISTS
                          (
                              SELECT 1
                              FROM masa_oturumlari o
                              WHERE o.oturum_id = s.oturum_id
                                AND o.durum = 'aktif'
                                AND o.kapanis_tarihi IS NULL
                          )";

                    using (SqlCommand komut =
                        new SqlCommand(
                            sorgu,
                            baglanti))
                    {
                        komut.Parameters.AddWithValue(
                            "@durum",
                            yeniDurum);

                        komut.Parameters.AddWithValue(
                            "@siparisId",
                            siparisId);

                        int etkilenen =
                            komut.ExecuteNonQuery();

                        if (etkilenen == 0)
                        {
                            MessageBox.Show(
                                "Bu masanın hesabı kapatılmış veya sipariş " +
                                "durumu değişmiş, ekranı yenileyin.",
                                "Uyarı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            QrSiparisleriGetir();

                            return;
                        }
                    }
                }

                QrSiparisleriGetir();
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
    }
}