using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // PERSONEL EKLE / DÜZENLE
    // =========================================================
    // Ekleme: ad soyad, kullanıcı adı, rol, şifre + tekrar.
    // Düzenleme: yalnızca ad soyad ve rol; kullanıcı adı
    // değiştirilemez, şifre alanları yoktur (şifre için
    // "Şifre Sıfırla").
    // Girişler PersonelKurallari ile doğrulanır; kayıt
    // PersonelIslemleri ile yapılır (yetki ve yönetici koruma
    // kuralı veritabanında, transaction içinde).
    // Şifre yalnızca hash hesabına parametre olarak gider;
    // pencere kapanınca şifre kutuları temizlenir.
    // =========================================================

    public class FrmPersonelDuzenle : Form
    {
        // null ise ekleme modu.
        private readonly PersonelBilgisi duzenlenen;

        private readonly TextBox txtAdSoyad;
        private readonly TextBox txtKullaniciAdi;
        private readonly ComboBox cmbRol;
        private readonly Label lblRolNotu;
        private readonly TextBox txtSifre;
        private readonly TextBox txtSifreTekrar;
        private readonly Label lblHata;
        private readonly Button btnKaydet;

        private int y = 20;

        private bool DuzenlemeModu
        {
            get { return duzenlenen != null; }
        }

        public FrmPersonelDuzenle()
            : this(null)
        {
        }

        public FrmPersonelDuzenle(
            PersonelBilgisi duzenlenen)
        {
            this.duzenlenen = duzenlenen;

            bool kendisi =
                DuzenlemeModu &&
                duzenlenen.PersonelId == Oturum.PersonelId;

            Text = DuzenlemeModu ? "Personeli Düzenle" : "Yeni Personel";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = Etiket(
                DuzenlemeModu ? "PERSONELİ DÜZENLE" : "YENİ PERSONEL",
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

            if (DuzenlemeModu)
            {
                txtAdSoyad.Text = duzenlenen.AdSoyad;
                txtKullaniciAdi.Text = duzenlenen.KullaniciAdi;
                txtKullaniciAdi.ReadOnly = true;
                txtKullaniciAdi.TabStop = false;
            }

            Etiket(
                DuzenlemeModu
                    ? "Kullanıcı adı değiştirilemez."
                    : "a-z, 0-9, nokta (.) ve alt çizgi (_); " +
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
            cmbRol.SelectedIndex =
                Array.IndexOf(
                    Roller.Tumu,
                    DuzenlemeModu ? duzenlenen.Rol : Roller.Garson);
            cmbRol.SelectedIndexChanged += (s, e) => RolNotunuGuncelle();
            Controls.Add(cmbRol);

            // Kendi rolünü düşüremez (veritabanında da kontrol edilir).
            cmbRol.Enabled = !kendisi;

            if (kendisi)
            {
                Etiket(
                    "Kendi rolünüzü değiştiremezsiniz.",
                    new Font("Segoe UI", 8)).Location = new Point(230, y + 4);
            }

            y += 32;

            lblRolNotu = Etiket(
                "Not: Kasiyer ve mutfak rolleri şu an masaüstü " +
                "uygulamasına giriş yapamaz.",
                new Font("Segoe UI", 8));
            lblRolNotu.ForeColor = Color.Goldenrod;
            y += 25;

            if (!DuzenlemeModu)
            {
                Etiket(
                    "Şifre (en az " + PersonelKurallari.SifreAsgariUzunluk +
                    " karakter):",
                    Font);
                y += 25;
                txtSifre = SifreKutusu();

                Etiket("Şifre tekrar:", Font);
                y += 25;
                txtSifreTekrar = SifreKutusu();
            }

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

            string rol = SecilenRol();

            if (rol == null)
            {
                lblHata.Text = "Rol seçiniz.";

                return;
            }

            if (DuzenlemeModu)
            {
                Guncelle(adSoyad, rol);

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
                    rol,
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

        private void Guncelle(
            string adSoyad,
            string rol)
        {
            lblHata.Text = "";

            PersonelSonucu sonuc;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnKaydet.Enabled = false;

                sonuc = PersonelIslemleri.Guncelle(
                    duzenlenen.PersonelId,
                    adSoyad,
                    rol);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Personel güncellenirken hata oluştu, hiçbir değişiklik " +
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
                "\"" + duzenlenen.KullaniciAdi + "\" güncellendi.");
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

        // Seçim yoksa null (ör. veritabanında listede olmayan bir rol);
        // böylece rol sessizce başka bir değere çevrilmez.
        private string SecilenRol()
        {
            return cmbRol.SelectedIndex >= 0
                ? Roller.Tumu[cmbRol.SelectedIndex]
                : null;
        }

        private void RolNotunuGuncelle()
        {
            string rol = SecilenRol();

            lblRolNotu.Visible =
                rol != null && !Roller.GirisYapabilir(rol);
        }

        // Düzenleme modunda şifre kutuları yoktur.
        private void SifreKutulariniTemizle()
        {
            txtSifre?.Clear();
            txtSifreTekrar?.Clear();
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
