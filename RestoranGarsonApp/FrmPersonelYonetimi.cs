using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // PERSONEL YÖNETİMİ
    // =========================================================
    // Yalnızca yönetici. Form hangi yoldan açılırsa açılsın,
    // yönetici olmayan kullanıcı için veri yüklenmeden kapanır
    // (Ürün Yönetimi ile aynı). Asıl yetki kararı her okuma ve
    // yazmada veritabanından verilir (PersonelIslemleri).
    //
    // Listede şifre hash'i, tuzu veya iterasyonu yer almaz.
    // =========================================================

    public class FrmPersonelYonetimi : Form
    {
        private readonly DataGridView dgvPersonel;
        private readonly Button btnDuzenle;
        private readonly Button btnSifreSifirla;
        private readonly Button btnAktiflik;

        public FrmPersonelYonetimi()
        {
            Text = "Personel Yönetimi";
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(780, 480);
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = new Label
            {
                Text = "PERSONEL YÖNETİMİ",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(201, 168, 76),
                AutoSize = true,
                Location = new Point(20, 15)
            };
            Controls.Add(baslik);

            dgvPersonel = new DataGridView
            {
                Location = new Point(20, 55),
                Size = new Size(740, 340),
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.FromArgb(45, 43, 49),
                ForeColor = Color.Black
            };
            dgvPersonel.Columns.Add("AdSoyad", "Ad Soyad");
            dgvPersonel.Columns.Add("KullaniciAdi", "Kullanıcı Adı");
            dgvPersonel.Columns.Add("Rol", "Rol");
            dgvPersonel.Columns.Add("Durum", "Durum");
            Controls.Add(dgvPersonel);

            Button btnYeni = YeniDugme("YENİ PERSONEL", 20, Color.SeaGreen);
            btnYeni.Click += Yeni_Click;

            btnDuzenle = YeniDugme("DÜZENLE", 170, Color.SteelBlue);
            btnDuzenle.Click += Duzenle_Click;

            btnSifreSifirla = YeniDugme("ŞİFRE SIFIRLA", 320, Color.DarkGoldenrod);
            btnSifreSifirla.Click += SifreSifirla_Click;

            btnAktiflik = YeniDugme("PASİFE AL", 470, Color.Firebrick);
            btnAktiflik.Click += Aktiflik_Click;

            Button btnKapat = YeniDugme("KAPAT", 620, Color.DimGray);
            btnKapat.DialogResult = DialogResult.Cancel;
            CancelButton = btnKapat;

            // Düğmeler oluşturulduktan sonra bağlanır.
            dgvPersonel.SelectionChanged += (s, e) => DugmeleriGuncelle();
            dgvPersonel.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0)
                {
                    Duzenle_Click(s, e);
                }
            };

            DugmeleriGuncelle();
        }

        // =====================================================
        // YETKİ: YALNIZCA YÖNETİCİ
        // =====================================================

        protected override void OnLoad(EventArgs e)
        {
            if (!Yetki.YoneticiMiKontrolEt(null))
            {
                DialogResult = DialogResult.Cancel;
                Close();

                return;
            }

            base.OnLoad(e);

            Yenile(null);
        }

        // =====================================================
        // LİSTE
        // =====================================================

        private void Yenile(
            int? seciliPersonelId)
        {
            List<PersonelBilgisi> liste;
            PersonelSonucu sonuc;

            try
            {
                sonuc = PersonelIslemleri.Listele(out liste);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "Personel listesi alınırken hata oluştu:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            if (sonuc != PersonelSonucu.Basarili)
            {
                SonucuGoster(sonuc);
                Close();

                return;
            }

            dgvPersonel.Rows.Clear();

            foreach (PersonelBilgisi p in liste)
            {
                int satir =
                    dgvPersonel.Rows.Add(
                        p.AdSoyad,
                        p.KullaniciAdi,
                        Roller.GorunenAd(p.Rol),
                        p.Aktif ? "Aktif" : "Pasif");

                dgvPersonel.Rows[satir].Tag = p;

                if (!p.Aktif)
                {
                    dgvPersonel.Rows[satir].DefaultCellStyle.ForeColor =
                        Color.Gray;
                }
            }

            dgvPersonel.ClearSelection();

            foreach (DataGridViewRow r in dgvPersonel.Rows)
            {
                PersonelBilgisi p = r.Tag as PersonelBilgisi;

                if (p != null &&
                    seciliPersonelId.HasValue &&
                    p.PersonelId == seciliPersonelId.Value)
                {
                    r.Selected = true;
                    dgvPersonel.CurrentCell = r.Cells[0];
                }
            }

            DugmeleriGuncelle();
        }

        private PersonelBilgisi SeciliPersonel()
        {
            if (dgvPersonel.SelectedRows.Count == 0)
            {
                return null;
            }

            return dgvPersonel.SelectedRows[0].Tag as PersonelBilgisi;
        }

        private void DugmeleriGuncelle()
        {
            PersonelBilgisi p = SeciliPersonel();

            btnDuzenle.Enabled = p != null;

            // Kendi şifresi için "Şifremi Değiştir" kullanılır
            // (eski şifre doğrulanarak).
            btnSifreSifirla.Enabled =
                p != null &&
                p.PersonelId != Oturum.PersonelId;

            // Kendi hesabını pasife alma düğmesi baştan kapalıdır;
            // kural veritabanında ayrıca uygulanır.
            btnAktiflik.Enabled =
                p != null &&
                !(p.Aktif && p.PersonelId == Oturum.PersonelId);

            bool pasifeAl = p == null || p.Aktif;

            btnAktiflik.Text = pasifeAl ? "PASİFE AL" : "AKTİF ET";
            btnAktiflik.BackColor = pasifeAl ? Color.Firebrick : Color.SeaGreen;
        }

        // =====================================================
        // DÜZENLE (ad soyad, rol)
        // =====================================================

        private void Duzenle_Click(
            object sender,
            EventArgs e)
        {
            PersonelBilgisi p = SeciliPersonel();

            if (p == null)
            {
                return;
            }

            using (FrmPersonelDuzenle frm =
                new FrmPersonelDuzenle(p))
            {
                frm.ShowDialog(this);
            }

            Yenile(p.PersonelId);
        }

        // =====================================================
        // ŞİFRE SIFIRLA
        // =====================================================

        private void SifreSifirla_Click(
            object sender,
            EventArgs e)
        {
            PersonelBilgisi p = SeciliPersonel();

            if (p == null)
            {
                return;
            }

            if (p.PersonelId == Oturum.PersonelId)
            {
                SonucuGoster(PersonelSonucu.KendiHesabi);

                return;
            }

            DialogResult sonuc;

            using (FrmSifreBelirle frm =
                new FrmSifreBelirle(p))
            {
                sonuc = frm.ShowDialog(this);
            }

            // Yetki kaybı veya personel silinmişse liste güncellensin.
            if (sonuc != DialogResult.OK)
            {
                Yenile(p.PersonelId);
            }
        }

        // =====================================================
        // PASİFE AL / AKTİF ET
        // =====================================================
        // Gerçek silme yoktur; pasif personel giriş yapamaz.

        private void Aktiflik_Click(
            object sender,
            EventArgs e)
        {
            PersonelBilgisi p = SeciliPersonel();

            if (p == null)
            {
                return;
            }

            bool yeniAktif = !p.Aktif;

            string soru = yeniAktif
                ? "\"" + p.AdSoyad + "\" (" + p.KullaniciAdi + ") tekrar " +
                  "aktif edilsin mi?\n\nPersonel yeniden giriş yapabilir."
                : "\"" + p.AdSoyad + "\" (" + p.KullaniciAdi + ") pasife " +
                  "alınsın mı?\n\nPersonel silinmez; geçmiş siparişler ve " +
                  "ödemeler korunur. Pasif personel giriş yapamaz. Şu an " +
                  "açık olan oturumu uygulama kapanana kadar sürer.";

            if (MessageBox.Show(
                    this,
                    soru,
                    yeniAktif ? "Aktif Et" : "Pasife Al",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            PersonelSonucu sonuc;

            try
            {
                Cursor = Cursors.WaitCursor;

                sonuc = PersonelIslemleri.AktiflikDegistir(
                    p.PersonelId,
                    yeniAktif);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    this,
                    "İşlem sırasında hata oluştu, hiçbir değişiklik " +
                    "kaydedilmedi:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }
            finally
            {
                Cursor = Cursors.Default;
            }

            if (sonuc != PersonelSonucu.Basarili)
            {
                SonucuGoster(sonuc);
            }

            Yenile(p.PersonelId);
        }

        // =====================================================
        // YENİ PERSONEL
        // =====================================================

        private void Yeni_Click(
            object sender,
            EventArgs e)
        {
            using (FrmPersonelDuzenle frm =
                new FrmPersonelDuzenle())
            {
                frm.ShowDialog(this);
            }

            // Eklenmese de liste güncel kalsın (ör. yetki değiştiyse
            // Yenile pencereyi kapatır).
            Yenile(SeciliPersonel()?.PersonelId);
        }

        // =====================================================
        // YARDIMCILAR
        // =====================================================

        private void SonucuGoster(
            PersonelSonucu sonuc)
        {
            MessageBox.Show(
                this,
                PersonelKurallari.SonucMesaji(sonuc),
                "Personel Yönetimi",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }

        private Button YeniDugme(
            string metin,
            int x,
            Color renk)
        {
            Button dugme = new Button
            {
                Text = metin,
                Location = new Point(x, 415),
                Size = new Size(140, 40),
                BackColor = renk,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Controls.Add(dugme);

            return dugme;
        }
    }
}
