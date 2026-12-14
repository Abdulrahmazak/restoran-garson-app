using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // ŞİFRE BELİRLE
    // =========================================================
    // Yönetici, seçilen personele yeni şifre belirler (eski şifre
    // sorulmaz; kendi hesabı için kullanılamaz).
    // Şifre yalnızca hash hesabına parametre olarak gider; mesaja
    // veya loga yazılmaz. Pencere kapanınca kutular temizlenir.
    // =========================================================

    public class FrmSifreBelirle : Form
    {
        private readonly PersonelBilgisi hedef;

        private readonly TextBox txtYeniSifre;
        private readonly TextBox txtYeniSifreTekrar;
        private readonly Label lblHata;
        private readonly Button btnKaydet;

        private int y = 20;

        public FrmSifreBelirle(
            PersonelBilgisi hedef)
        {
            this.hedef = hedef;

            Text = "Şifre Sıfırla";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = Etiket(
                "ŞİFRE SIFIRLA",
                new Font("Segoe UI", 14, FontStyle.Bold));
            baslik.ForeColor = Color.FromArgb(201, 168, 76);
            y += 40;

            Etiket(
                hedef.AdSoyad + " (" + hedef.KullaniciAdi + ")",
                Font).ForeColor = Color.Silver;
            y += 35;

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
        // KAYDET
        // =====================================================

        private void Kaydet_Click(
            object sender,
            EventArgs e)
        {
            string hata;

            if (!PersonelKurallari.SifreDogrula(
                    txtYeniSifre.Text,
                    txtYeniSifreTekrar.Text,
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

                sonuc = PersonelIslemleri.SifreSifirla(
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
                    "\"" + hedef.KullaniciAdi + "\" için yeni şifre " +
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
                    PersonelKurallari.SonucMesaji(sonuc),
                    "Yetkisiz",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                DialogResult = DialogResult.Cancel;

                return;
            }

            lblHata.Text = PersonelKurallari.SonucMesaji(sonuc);
        }

        // =====================================================
        // YARDIMCILAR
        // =====================================================

        private void KutulariTemizle()
        {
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
