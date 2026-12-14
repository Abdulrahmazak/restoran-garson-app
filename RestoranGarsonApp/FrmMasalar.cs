using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;

namespace RestoranGarsonApp
{
    public partial class FrmMasalar : Form
    {
        private int personelId;

        // Designer için
        public FrmMasalar()
        {
            InitializeComponent();
        }

        // Uygulama tarafından kullanılacak
        public FrmMasalar(int personelId)
        {
            InitializeComponent();

            this.personelId = personelId;
        }

        // Designer'da Load olayı:
        // FrmMasalar_Load
        private void FrmMasalar_Load(object sender, EventArgs e)
        {
            MasalariGetir();
        }

        private void MasalariGetir()
        {
            flowMasalar.Controls.Clear();

            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        SELECT
                            masa_id,
                            masa_no,
                            durum
                        FROM masalar
                        ORDER BY masa_id";

                    using (SqlCommand komut =
                        new SqlCommand(sorgu, baglanti))
                    {
                        using (SqlDataReader okuyucu =
                            komut.ExecuteReader())
                        {
                            while (okuyucu.Read())
                            {
                                int masaId =
                                    Convert.ToInt32(
                                        okuyucu["masa_id"]);

                                string masaNo =
                                    okuyucu["masa_no"] == DBNull.Value
                                        ? ""
                                        : okuyucu["masa_no"].ToString();

                                string durum =
                                    okuyucu["durum"] == DBNull.Value
                                        ? ""
                                        : okuyucu["durum"].ToString();

                                Button masaButonu =
                                    new Button();

                                masaButonu.Width = 150;
                                masaButonu.Height = 100;

                                masaButonu.Margin =
                                    new Padding(10);

                                masaButonu.Font =
                                    new Font(
                                        "Segoe UI",
                                        11,
                                        FontStyle.Bold);

                                masaButonu.Text =
                                    masaNo +
                                    Environment.NewLine +
                                    MasaDurumYazisi(durum);

                                masaButonu.Tag =
                                    masaId;

                                masaButonu.FlatStyle =
                                    FlatStyle.Flat;

                                masaButonu.FlatAppearance
                                    .BorderSize = 1;

                                masaButonu.ForeColor =
                                    Color.White;

                                if (durum == "bos")
                                {
                                    masaButonu.BackColor =
                                        Color.SeaGreen;
                                }
                                else if (durum == "dolu")
                                {
                                    masaButonu.BackColor =
                                        Color.Firebrick;
                                }
                                else if (durum == "rezerve")
                                {
                                    masaButonu.BackColor =
                                        Color.DarkGoldenrod;
                                }
                                else
                                {
                                    masaButonu.BackColor =
                                        Color.DimGray;
                                }

                                masaButonu.Cursor =
                                    Cursors.Hand;

                                masaButonu.Click +=
                                    MasaButonu_Click;

                                flowMasalar.Controls.Add(
                                    masaButonu);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Masalar alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // MASA DURUM YAZISI (yalnızca ekranda görünen metin)
        // =====================================================
        // Veritabanındaki değer 'bos' olarak kalır; ToUpper() "BOS"
        // üretir, Türkçe "BOŞ" için ayrı eşleme gerekir. Diğer
        // durumlar eskisi gibi ToUpper() ile gösterilir.
        // MasaButonu_Click bu yazıyı ToLower() ile okur: "BOŞ" ->
        // "boş" olur, "dolu"/"rezerve" ile eşleşmez ve eskiden
        // "bos" için olduğu gibi boş masa akışına düşer.

        private static string MasaDurumYazisi(
            string durum)
        {
            switch (durum)
            {
                case "bos":
                    return "BOŞ";

                default:
                    return durum.ToUpper();
            }
        }

        private void MasaButonu_Click(
            object sender,
            EventArgs e)
        {
            Button buton =
                sender as Button;

            if (buton == null)
            {
                return;
            }

            int masaId =
                Convert.ToInt32(buton.Tag);

            string[] bilgiler =
                buton.Text.Split(
                    new string[]
                    {
                        Environment.NewLine
                    },
                    StringSplitOptions.None);

            string masaNo =
                bilgiler.Length > 0
                    ? bilgiler[0]
                    : "";

            string durum =
                bilgiler.Length > 1
                    ? bilgiler[1].ToLower()
                    : "";

            // =========================================
            // DOLU MASA
            // =========================================

            if (durum == "dolu")
            {
                FrmSiparis frmSiparis =
                    new FrmSiparis(
                        masaId,
                        masaNo,
                        personelId);

                frmSiparis.ShowDialog();

                MasalariGetir();

                return;
            }

            // =========================================
            // REZERVE MASA
            // =========================================

            if (durum == "rezerve")
            {
                MessageBox.Show(
                    masaNo +
                    " şu anda rezerve durumda.",
                    "Masa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            // =========================================
            // BOŞ MASA
            // =========================================

            int musteriSayisi;

            using (FrmMasaAc masaAc =
                new FrmMasaAc(
                    masaId,
                    masaNo))
            {
                DialogResult sonuc =
                    masaAc.ShowDialog();

                if (sonuc != DialogResult.OK)
                {
                    return;
                }

                musteriSayisi =
                    masaAc.MusteriSayisi;
            }

            // =========================================
            // MASA OTURUMU AÇ (K7)
            // =========================================
            // Tek transaction:
            //  1) Masa yalnızca hâlâ 'bos' ise 'dolu' yapılır. Etkilenen
            //     satır 0 ise masayı başka biri açmıştır: geri alınır.
            //  2) Aynı masada aktif oturum yoksa yeni oturum eklenir.
            // Herhangi bir adım başarısız olursa hepsi geri alınır.
            // Veritabanındaki filtreli benzersiz indeks
            // (Database/k7_tek_aktif_oturum.sql) ikinci aktif oturumu
            // ayrıca engeller.

            bool masaBaskasindaAcik = false;
            bool aktifOturumVar = false;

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
                            // =========================
                            // 1) MASAYI DOLU YAP
                            // =========================

                            string masaGuncelleSorgu = @"
                                UPDATE masalar
                                SET durum = 'dolu'
                                WHERE masa_id = @masaId
                                  AND durum = 'bos'";

                            int guncellenen;

                            using (SqlCommand masaKomut =
                                new SqlCommand(
                                    masaGuncelleSorgu,
                                    baglanti,
                                    transaction))
                            {
                                masaKomut.Parameters.AddWithValue(
                                    "@masaId",
                                    masaId);

                                guncellenen =
                                    masaKomut.ExecuteNonQuery();
                            }

                            if (guncellenen == 0)
                            {
                                transaction.Rollback();

                                masaBaskasindaAcik = true;
                            }
                            else
                            {
                                // =========================
                                // AKTİF OTURUM KONTROLÜ
                                // =========================
                                // Masa satırı kilitliyken yapılır.

                                string kontrolSorgu = @"
                                    SELECT COUNT(*)
                                    FROM masa_oturumlari WITH (UPDLOCK, HOLDLOCK)
                                    WHERE masa_id = @masaId
                                      AND durum = 'aktif'";

                                using (SqlCommand kontrolKomut =
                                    new SqlCommand(
                                        kontrolSorgu,
                                        baglanti,
                                        transaction))
                                {
                                    kontrolKomut.Parameters.AddWithValue(
                                        "@masaId",
                                        masaId);

                                    aktifOturumVar =
                                        Convert.ToInt32(
                                            kontrolKomut.ExecuteScalar()) > 0;
                                }

                                if (aktifOturumVar)
                                {
                                    transaction.Rollback();
                                }
                                else
                                {
                                    // =========================
                                    // 2) OTURUMU EKLE
                                    // =========================

                                    string oturumSorgu = @"
                                        INSERT INTO masa_oturumlari
                                        (
                                            masa_id,
                                            acilis_tarihi,
                                            kapanis_tarihi,
                                            musteri_sayisi,
                                            durum
                                        )
                                        VALUES
                                        (
                                            @masaId,
                                            GETDATE(),
                                            NULL,
                                            @musteriSayisi,
                                            'aktif'
                                        )";

                                    using (SqlCommand oturumKomut =
                                        new SqlCommand(
                                            oturumSorgu,
                                            baglanti,
                                            transaction))
                                    {
                                        oturumKomut.Parameters.AddWithValue(
                                            "@masaId",
                                            masaId);

                                        oturumKomut.Parameters.AddWithValue(
                                            "@musteriSayisi",
                                            musteriSayisi);

                                        oturumKomut.ExecuteNonQuery();
                                    }

                                    transaction.Commit();
                                }
                            }
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                if (masaBaskasindaAcik)
                {
                    MessageBox.Show(
                        "Masa başka bir garson tarafından açılmış, ekranı yenileyin.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    MasalariGetir();

                    return;
                }

                if (aktifOturumVar)
                {
                    MessageBox.Show(
                        "Bu masada zaten aktif bir oturum var, ekranı yenileyin.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    MasalariGetir();

                    return;
                }

                MessageBox.Show(
                    masaNo +
                    " başarıyla açıldı.",
                    "Masa Açıldı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                MasalariGetir();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // Benzersiz indeks ihlali: aynı anda başka biri bu masaya
                // oturum açtı. Transaction zaten geri alındı.
                MessageBox.Show(
                    "Masa başka bir garson tarafından açılmış, ekranı yenileyin.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                MasalariGetir();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Masa açılırken hata oluştu, hiçbir değişiklik kaydedilmedi:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}