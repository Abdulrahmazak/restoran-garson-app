using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // ŞİFRE BELİRLE
    // =========================================================
    // Şifreleri yalnızca yönetici değiştirir; form her iki modda
    // da yalnızca yöneticiye açılır. İki kullanım:
    //  - Şifre Sıfırla (hedef verilir): yönetici, seçilen personele
    //    yeni şifre belirler; eski şifre sorulmaz, kendi hesabı için
    //    kullanılamaz.
    //  - Şifremi Değiştir (hedef null): giriş yapan yönetici kendi
    //    şifresini, mevcut şifresini doğrulayarak değiştirir.
    // Şifre yalnızca hash hesabına parametre olarak gider; mesaja
    // veya loga yazılmaz. Pencere kapanınca kutular temizlenir.
    // =========================================================

    public class FrmSifreBelirle : Form
    {
        // null ise "Şifremi Değiştir" modu.
        private readonly PersonelBilgisi hedef;

        // Yalnızca "Şifremi Değiştir" modunda vardır.
        private readonly TextBox txtEskiSifre;

        private readonly TextBox txtYeniSifre;
        private readonly TextBox txtYeniSifreTekrar;
        private readonly Label lblHata;
        private readonly Button btnKaydet;

        private int y = 20;

        private bool KendiModu
        {
            get { return hedef == null; }
        }

        // Şifremi Değiştir
        public FrmSifreBelirle()
            : this(null)
        {
        }

        public FrmSifreBelirle(
            PersonelBilgisi hedef)
        {
            this.hedef = hedef;

            Text = KendiModu ? "Şifremi Değiştir" : "Şifre Sıfırla";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = Etiket(
                KendiModu ? "ŞİFREMİ DEĞİŞTİR" : "ŞİFRE SIFIRLA",
                new Font("Segoe UI", 14, FontStyle.Bold));
            baslik.ForeColor = Color.FromArgb(201, 168, 76);
            y += 40;

            Etiket(
                KendiModu
                    ? Oturum.AdSoyad
                    : hedef.AdSoyad + " (" + hedef.KullaniciAdi + ")",
                Font).ForeColor = Color.Silver;
            y += 35;

            if (!KendiModu)
            {
                Label not = Etiket(
                    "Not: Yeni şifreyi personele güvenli bir şekilde " +
                    "(yüz yüze, başkalarının göremeyeceği biçimde) iletin. " +
                    "Personel şifresini kendisi değiştiremez; gerekirse " +
                    "şifre yine bu ekrandan sıfırlanır.",
                    new Font("Segoe UI", 9));
                not.ForeColor = Color.FromArgb(201, 168, 76);
                not.AutoSize = false;
                not.Size = new Size(400, 55);
                y += 60;
            }

            if (KendiModu)
            {
                Etiket("Mevcut şifre:", Font);
                y += 25;
                txtEskiSifre = SifreKutusu();
            }

            Etiket(
                "Yeni şifre (en az " + PersonelKurallari.SifreAsgariUzunluk +
                " karakter):",
                Font);
            y += 25;
            txtYeniSifre = SifreKutusu();

            Etiket("Yeni şifre tekrar:", Font);
            y += 25;
            txtYeniSifreTekrar = SifreKutusu();

            lblHata = Etiket("", new Font("Segoe UI", 9));
            lblHata.ForeColor = Color.IndianRed;
            lblHata.AutoSize = false;
            lblHata.Size = new Size(400, 60);
            y += 65;

            btnKaydet = new Button
            {
                Text = "KAYDET",
                Location = new Point(20, y),
                Size = new Size(200, 36),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnKaydet.Click += Kaydet_Click;
            Controls.Add(btnKaydet);

            Button btnVazgec = new Button
            {
                Text = "VAZGEÇ",
                Location = new Point(240, y),
                Size = new Size(180, 36),
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(btnVazgec);
            CancelButton = btnVazgec;

            ClientSize = new Size(440, y + 56);

            // Pencere nasıl kapanırsa kapansın şifre kutuları boşalır.
            FormClosed += (s, e) => KutulariTemizle();
        }

        // =====================================================
        // YETKİ: YALNIZCA YÖNETİCİ
        // =====================================================
        // Form Dashboard veya Personel Yönetimi dışında bir yoldan
        // açılsa da korunur. Kayıtta rol ayrıca veritabanından
        // yeniden okunur.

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

        // =====================================================
        // KAYDET
        // =====================================================

        private void Kaydet_Click(
            object sender,
            EventArgs e)
        {
            string hata;

            if (KendiModu &&
                string.IsNullOrEmpty(txtEskiSifre.Text))
            {
                lblHata.Text = "Mevcut şifrenizi giriniz.";

                return;
            }

            if (!PersonelKurallari.SifreDogrula(
                    txtYeniSifre.Text,
                    txtYeniSifreTekrar.Text,
                    out hata))
            {
                lblHata.Text = hata;

                return;
            }

            if (KendiModu &&
                string.Equals(
                    txtEskiSifre.Text,
                    txtYeniSifre.Text,
                    StringComparison.Ordinal))
            {
                lblHata.Text = "Yeni şifre mevcut şifreyle aynı olamaz.";

                return;
            }

            lblHata.Text = "";

            PersonelSonucu sonuc;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnKaydet.Enabled = false;

                sonuc = KendiModu
                    ? PersonelIslemleri.KendiSifresiniDegistir(
                        txtEskiSifre.Text,
                        txtYeniSifre.Text)
                    : PersonelIslemleri.SifreSifirla(
                        hedef.PersonelId,
                        txtYeniSifre.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Şifre kaydedilirken hata oluştu, hiçbir değişiklik " +
                    "kaydedilmedi:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            finally
            {
                Cursor = Cursors.Default;
                btnKaydet.Enabled = true;
            }

            if (sonuc == PersonelSonucu.Basarili)
            {
                KutulariTemizle();

                MessageBox.Show(
                    this,
                    KendiModu
                        ? "Şifreniz değiştirildi. Bir sonraki girişte " +
                          "yeni şifrenizi kullanın."
                        : "\"" + hedef.KullaniciAdi + "\" için yeni şifre " +
                          "kaydedildi. Yeni şifreyi personele güvenli bir " +
                          "şekilde iletin.",
                    "Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                DialogResult = DialogResult.OK;

                return;
            }

            if (sonuc == PersonelSonucu.Yetkisiz)
            {
                MessageBox.Show(
                    this,
                    KendiModu
                        ? "Şifre değiştirilemedi: şifreleri yalnızca aktif " +
                          "yönetici değiştirebilir. Yönetici rolünüz " +
                          "kaldırılmış veya hesabınız pasife alınmış " +
                          "olabilir. Hiçbir değişiklik kaydedilmedi."
                        : PersonelKurallari.SonucMesaji(sonuc),
                    "Yetkisiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DialogResult = DialogResult.Cancel;

                return;
            }

            if (sonuc == PersonelSonucu.EskiSifreHatali)
            {
                txtEskiSifre.Clear();
                txtEskiSifre.Focus();
            }

            lblHata.Text = PersonelKurallari.SonucMesaji(sonuc);
        }

        // =====================================================
        // YARDIMCILAR
        // =====================================================

        private void KutulariTemizle()
        {
            txtEskiSifre?.Clear();
            txtYeniSifre.Clear();
            txtYeniSifreTekrar.Clear();
        }

        private Label Etiket(
            string metin,
            Font yazi)
        {
            Label etiket = new Label
            {
                Text = metin,
                Font = yazi,
                AutoSize = true,
                Location = new Point(20, y)
            };

            Controls.Add(etiket);

            return etiket;
        }

        private TextBox SifreKutusu()
        {
            TextBox kutu = new TextBox
            {
                Location = new Point(20, y),
                Width = 400,
                MaxLength = PersonelKurallari.SifreAzamiUzunluk,
                UseSystemPasswordChar = true
            };

            Controls.Add(kutu);
            y += 38;

            return kutu;
        }
    }
}
