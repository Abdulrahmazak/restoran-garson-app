using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // PERSONEL EKLE
    // =========================================================
    // Girişler PersonelKurallari ile doğrulanır; kayıt
    // PersonelIslemleri ile yapılır (yetki veritabanından).
    // Şifre yalnızca hash hesabına parametre olarak gider;
    // pencere kapanınca şifre kutuları temizlenir.
    // =========================================================

    public class FrmPersonelDuzenle : Form
    {
        private readonly TextBox txtAdSoyad;
        private readonly TextBox txtKullaniciAdi;
        private readonly ComboBox cmbRol;
        private readonly Label lblRolNotu;
        private readonly TextBox txtSifre;
        private readonly TextBox txtSifreTekrar;
        private readonly Label lblHata;
        private readonly Button btnKaydet;

        private int y = 20;

        public FrmPersonelDuzenle()
        {
            Text = "Yeni Personel";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = Etiket(
                "YENİ PERSONEL",
                new Font("Segoe UI", 14, FontStyle.Bold));
            baslik.ForeColor = Color.FromArgb(201, 168, 76);
            y += 45;

            Etiket("Ad soyad:", Font);
            y += 25;
            txtAdSoyad = Kutu(PersonelKurallari.AdSoyadAzamiUzunluk);

            Etiket("Kullanıcı adı:", Font);
            y += 25;
            txtKullaniciAdi = Kutu(PersonelKurallari.KullaniciAdiAzamiUzunluk);
            y -= 8;
            Etiket(
                "a-z, 0-9, nokta (.) ve alt çizgi (_); " +
                PersonelKurallari.KullaniciAdiAsgariUzunluk + "-" +
                PersonelKurallari.KullaniciAdiAzamiUzunluk + " karakter. " +
                "Sonradan değiştirilemez.",
                new Font("Segoe UI", 8)).ForeColor = Color.Silver;
            y += 25;

            Etiket("Rol:", Font);
            y += 25;
            cmbRol = new ComboBox
            {
                Location = new Point(20, y),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (string rol in Roller.Tumu)
            {
                cmbRol.Items.Add(Roller.GorunenAd(rol));
            }
            cmbRol.SelectedIndex = Array.IndexOf(Roller.Tumu, Roller.Garson);
            cmbRol.SelectedIndexChanged += (s, e) => RolNotunuGuncelle();
            Controls.Add(cmbRol);
            y += 32;

            lblRolNotu = Etiket(
                "Not: Kasiyer ve mutfak rolleri şu an masaüstü " +
                "uygulamasına giriş yapamaz.",
                new Font("Segoe UI", 8));
            lblRolNotu.ForeColor = Color.Goldenrod;
            y += 25;

            Etiket(
                "Şifre (en az " + PersonelKurallari.SifreAsgariUzunluk +
                " karakter):",
                Font);
            y += 25;
            txtSifre = SifreKutusu();

            Etiket("Şifre tekrar:", Font);
            y += 25;
            txtSifreTekrar = SifreKutusu();

            lblHata = Etiket("", new Font("Segoe UI", 9));
            lblHata.ForeColor = Color.IndianRed;
            lblHata.AutoSize = false;
            lblHata.Size = new Size(400, 40);
            y += 45;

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

            RolNotunuGuncelle();

            // Pencere nasıl kapanırsa kapansın şifre kutuları boşalır.
            FormClosed += (s, e) => SifreKutulariniTemizle();
        }

        // =====================================================
        // KAYDET
        // =====================================================

        private void Kaydet_Click(
            object sender,
            EventArgs e)
        {
            string hata;

            string adSoyad =
                PersonelKurallari.AdSoyadDogrula(txtAdSoyad.Text, out hata);

            if (adSoyad == null)
            {
                lblHata.Text = hata;

                return;
            }

            string kullaniciAdi =
                PersonelKurallari.KullaniciAdiDogrula(txtKullaniciAdi.Text, out hata);

            if (kullaniciAdi == null)
            {
                lblHata.Text = hata;

                return;
            }

            if (!PersonelKurallari.SifreDogrula(
                    txtSifre.Text,
                    txtSifreTekrar.Text,
                    out hata))
            {
                lblHata.Text = hata;

                return;
            }

            lblHata.Text = "";

            PersonelSonucu sonuc;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnKaydet.Enabled = false;

                sonuc = PersonelIslemleri.Ekle(
                    adSoyad,
                    kullaniciAdi,
                    SecilenRol(),
                    txtSifre.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Personel eklenirken hata oluştu, hiçbir değişiklik " +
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

            SonucuIsle(
                sonuc,
                "\"" + kullaniciAdi + "\" kullanıcı adıyla personel eklendi.");
        }

        private void SonucuIsle(
            PersonelSonucu sonuc,
            string basariMesaji)
        {
            if (sonuc == PersonelSonucu.Basarili)
            {
                SifreKutulariniTemizle();

                MessageBox.Show(
                    this,
                    basariMesaji,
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
                    PersonelKurallari.SonucMesaji(sonuc),
                    "Yetkisiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DialogResult = DialogResult.Cancel;

                return;
            }

            // Kullanıcı düzeltebilsin diye pencere açık kalır.
            lblHata.Text = PersonelKurallari.SonucMesaji(sonuc);
        }

        // =====================================================
        // YARDIMCILAR
        // =====================================================

        private string SecilenRol()
        {
            return cmbRol.SelectedIndex >= 0
                ? Roller.Tumu[cmbRol.SelectedIndex]
                : Roller.Garson;
        }

        private void RolNotunuGuncelle()
        {
            lblRolNotu.Visible =
                !Roller.GirisYapabilir(SecilenRol());
        }

        private void SifreKutulariniTemizle()
        {
            txtSifre.Clear();
            txtSifreTekrar.Clear();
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

        private TextBox Kutu(
            int azamiUzunluk)
        {
            TextBox kutu = new TextBox
            {
                Location = new Point(20, y),
                Width = 400,
                MaxLength = azamiUzunluk
            };

            Controls.Add(kutu);
            y += 38;

            return kutu;
        }

        private TextBox SifreKutusu()
        {
            TextBox kutu = Kutu(PersonelKurallari.SifreAzamiUzunluk);

            kutu.UseSystemPasswordChar = true;

            return kutu;
        }
    }
}
