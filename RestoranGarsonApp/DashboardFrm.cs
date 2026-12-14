using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class DashboardFrm : Form
    {
        private int personelId;
        private string adSoyad;

        // =====================================================
        // DESIGNER İÇİN PARAMETRESİZ CONSTRUCTOR
        // =====================================================

        public DashboardFrm()
        {
            InitializeComponent();
        }

        // =====================================================
        // LOGIN EKRANINDAN KULLANILACAK CONSTRUCTOR
        // =====================================================

        public DashboardFrm(
            int personelId,
            string adSoyad)
        {
            InitializeComponent();

            this.personelId = personelId;
            this.adSoyad = adSoyad;
        }

        // =====================================================
        // FORM LOAD
        // =====================================================

        private void DashboardFrm_Load(
            object sender,
            EventArgs e)
        {
            lblGarson.Text =
                adSoyad;

            // Ürün Yönetimi yalnızca yöneticiye görünür.
            btnUrunYonetimi.Visible =
                Oturum.YoneticiMi;

            // Personel Yönetimi de yalnızca yöneticiye görünür.
            btnPersonelYonetimi.Visible =
                Oturum.YoneticiMi;

            // Şifreleri yalnızca yönetici değiştirir: Şifremi Değiştir
            // de yalnızca yöneticiye görünür.
            btnSifremiDegistir.Visible =
                Oturum.YoneticiMi;

            SayilariGetir();
        }

        // =====================================================
        // DASHBOARD SAYILARINI SQL'DEN GETİR
        // =====================================================

        private void SayilariGetir()
        {
            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    // =================================================
                    // 1. BEKLEYEN QR SİPARİŞLER
                    // =================================================

                    // Kapanmış oturumlara ait siparişler sayılmaz
                    // (QR ve aktif sipariş listelerindeki filtrenin aynısı).
                    string qrSorgu = @"
                        SELECT COUNT(*)
                        FROM siparisler s
                        INNER JOIN masa_oturumlari o
                            ON s.oturum_id = o.oturum_id
                        WHERE s.kaynak = 'qr'
                          AND s.durum = 'onay_bekliyor'
                          AND o.durum = 'aktif'
                          AND o.kapanis_tarihi IS NULL";

                    using (SqlCommand qrKomut =
                        new SqlCommand(
                            qrSorgu,
                            baglanti))
                    {
                        int qrSayisi =
                            Convert.ToInt32(
                                qrKomut.ExecuteScalar());

                        lblQrSayi.Text =
                            qrSayisi.ToString();
                    }

                    // =================================================
                    // 2. AKTİF MASALAR
                    // =================================================

                    string aktifMasaSorgu = @"
                        SELECT COUNT(*)
                        FROM masalar
                        WHERE durum = 'dolu'";

                    using (SqlCommand aktifMasaKomut =
                        new SqlCommand(
                            aktifMasaSorgu,
                            baglanti))
                    {
                        int aktifMasaSayisi =
                            Convert.ToInt32(
                                aktifMasaKomut.ExecuteScalar());

                        lblAktifSayi.Text =
                            aktifMasaSayisi.ToString();
                    }

                    // =================================================
                    // 3. BOŞ MASALAR
                    // =================================================

                    string bosMasaSorgu = @"
                        SELECT COUNT(*)
                        FROM masalar
                        WHERE durum = 'bos'";

                    using (SqlCommand bosMasaKomut =
                        new SqlCommand(
                            bosMasaSorgu,
                            baglanti))
                    {
                        int bosMasaSayisi =
                            Convert.ToInt32(
                                bosMasaKomut.ExecuteScalar());

                        lblBosSayi.Text =
                            bosMasaSayisi.ToString();
                    }

                    // =================================================
                    // 4. HAZIR SİPARİŞLER
                    // =================================================
                    // Her sipariş 1 kez sayılır.
                    // Ürün/detay sayısı dikkate alınmaz.
                    // SERVİS EDİLDİ olanlar sayılmaz.
                    // Kapanmış oturumlara ait siparişler sayılmaz.
                    // =================================================

                    string hazirSorgu = @"
                        SELECT COUNT(*)
                        FROM siparisler s
                        INNER JOIN masa_oturumlari o
                            ON s.oturum_id = o.oturum_id
                        WHERE s.durum = 'hazir'
                          AND o.durum = 'aktif'
                          AND o.kapanis_tarihi IS NULL";

                    using (SqlCommand hazirKomut =
                        new SqlCommand(
                            hazirSorgu,
                            baglanti))
                    {
                        int hazirSayisi =
                            Convert.ToInt32(
                                hazirKomut.ExecuteScalar());

                        lblHazirSayi.Text =
                            hazirSayisi.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dashboard bilgileri alınırken hata oluştu:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // ÇIKIŞ
        // =====================================================

        private void btnCikis_Click(
            object sender,
            EventArgs e)
        {
            // Dashboard ana formdur (Program.Main);
            // kapanması uygulamayı sonlandırır. X ile kapatmakla
            // aynı yoldan geçsin diye Application.Exit yerine Close.
            this.Close();
        }

        // =====================================================
        // ÜRÜN YÖNETİMİ - BUTTON
        // =====================================================
        // Yalnızca yönetici. Düğme garson için gizlidir; ayrıca burada
        // ve FrmUrunYonetimi açılırken de kontrol edilir.

        private void btnUrunYonetimi_Click(
            object sender,
            EventArgs e)
        {
            if (!Yetki.YoneticiMiKontrolEt(this))
            {
                return;
            }

            using (FrmUrunYonetimi frm =
                new FrmUrunYonetimi())
            {
                frm.ShowDialog();
            }

            SayilariGetir();
        }

        // =====================================================
        // PERSONEL YÖNETİMİ - BUTTON
        // =====================================================
        // Ürün Yönetimi ile aynı: düğme garson için gizlidir; burada
        // ve FrmPersonelYonetimi açılırken de kontrol edilir. Her
        // okuma/yazma ayrıca rolü veritabanından yeniden okur.

        private void btnPersonelYonetimi_Click(
            object sender,
            EventArgs e)
        {
            if (!Yetki.YoneticiMiKontrolEt(this))
            {
                return;
            }

            using (FrmPersonelYonetimi frm =
                new FrmPersonelYonetimi())
            {
                frm.ShowDialog(this);
            }
        }

        // =====================================================
        // ŞİFREMİ DEĞİŞTİR - BUTTON
        // =====================================================
        // Yalnızca yönetici, kendi şifresini mevcut şifresini
        // doğrulayarak değiştirir. Personel Yönetimi ile aynı: düğme
        // diğer roller için gizlidir; burada ve FrmSifreBelirle
        // açılırken de kontrol edilir. Kayıt sırasında rol ayrıca
        // veritabanından yeniden okunur.

        private void btnSifremiDegistir_Click(
            object sender,
            EventArgs e)
        {
            if (!Yetki.YoneticiMiKontrolEt(this))
            {
                return;
            }

            using (FrmSifreBelirle frm =
                new FrmSifreBelirle())
            {
                frm.ShowDialog(this);
            }
        }

        // =====================================================
        // MASALAR - PANEL
        // =====================================================

        private void pnlMasalar_Click(
            object sender,
            EventArgs e)
        {
            FrmMasalar frmMasalar =
                new FrmMasalar(
                    personelId);

            frmMasalar.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // QR SİPARİŞLER - PANEL
        // =====================================================

        private void pnlQrSiparisler_Click(
            object sender,
            EventArgs e)
        {
            FrmQrSiparisler frmQrSiparisler =
                new FrmQrSiparisler();

            frmQrSiparisler.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // AKTİF SİPARİŞLER - PANEL
        // =====================================================

        private void pnlSiparisler_Click(
            object sender,
            EventArgs e)
        {
            FrmAktifSiparisler frm =
                new FrmAktifSiparisler();

            frm.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // HESAP - PANEL
        // =====================================================

        private void pnlHesap_Click(
            object sender,
            EventArgs e)
        {
            FrmHesap frmHesap =
                new FrmHesap(
                    personelId);

            frmHesap.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // DESIGNER EVENTLERİ
        // =====================================================

        private void groupBox1_Enter(
            object sender,
            EventArgs e)
        {
        }

        private void lblAktifSayi_Click(
            object sender,
            EventArgs e)
        {
        }

        private void lblHazirSayi_Click(
            object sender,
            EventArgs e)
        {
        }

        private void pnlMasalar_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        private void lblQrBaslik_Click(
            object sender,
            EventArgs e)
        {
        }

        private void pnlHesap_Paint(
            object sender,
            PaintEventArgs e)
        {
        }

        // =====================================================
        // MASALAR - BUTTON
        // =====================================================

        private void btnMasalar_Click(
            object sender,
            EventArgs e)
        {
            FrmMasalar frm =
                new FrmMasalar(
                    personelId);

            frm.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // SİPARİŞLER - BUTTON
        // =====================================================

        private void btnSiparisler_Click(
            object sender,
            EventArgs e)
        {
            FrmAktifSiparisler frm =
                new FrmAktifSiparisler();

            frm.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // QR SİPARİŞLER - BUTTON
        // =====================================================

        private void btnQrSiparisler_Click(
            object sender,
            EventArgs e)
        {
            FrmQrSiparisler frm =
                new FrmQrSiparisler();

            frm.ShowDialog();

            SayilariGetir();
        }

        // =====================================================
        // HESAP - BUTTON
        // =====================================================

        private void btnHesap_Click(
            object sender,
            EventArgs e)
        {
            FrmHesap frm =
                new FrmHesap(
                    personelId);

            frm.ShowDialog();

            SayilariGetir();
        }
    }
}