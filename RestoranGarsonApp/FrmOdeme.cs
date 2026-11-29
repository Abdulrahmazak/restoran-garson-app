using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // NAKİT ÖDEME EKRANI
    // =========================================================
    // Toplamı ve içindeki KDV'yi gösterir, alınan tutarı ister,
    // para üstünü hesaplar. Alınan tutar toplamdan küçükse
    // onay düğmesi çalışmaz. Veritabanına bir şey yazmaz;
    // sonucu FrmHesap'a döndürür.
    // =========================================================

    public class FrmOdeme : Form
    {
        private readonly decimal toplam;

        private readonly TextBox txtAlinan;
        private readonly Label lblParaUstu;
        private readonly Label lblHata;
        private readonly Button btnOnayla;

        public decimal AlinanTutar { get; private set; }

        public decimal ParaUstu { get; private set; }

        public FrmOdeme(
            string masaNo,
            decimal toplam,
            decimal kdvOrani,
            decimal kdvTutari)
        {
            this.toplam = toplam;

            Text = "Ödeme Al - Masa " + masaNo;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(420, 330);
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = YeniEtiket(
                "MASA " + masaNo + " - NAKİT ÖDEME",
                new Font("Segoe UI", 14, FontStyle.Bold),
                20);
            baslik.ForeColor = Color.FromArgb(201, 168, 76);

            Label lblToplam = YeniEtiket(
                "Toplam (KDV dahil): " + OdemeHesaplayici.TutarYazisi(toplam),
                new Font("Segoe UI", 13, FontStyle.Bold),
                65);

            Label lblKdv = YeniEtiket(
                "İçindeki KDV (%" + kdvOrani.ToString("0.##") + "): " +
                OdemeHesaplayici.TutarYazisi(kdvTutari),
                new Font("Segoe UI", 10),
                100);
            lblKdv.ForeColor = Color.Silver;

            YeniEtiket(
                "Alınan tutar (ör. 200 veya 200,50):",
                new Font("Segoe UI", 10),
                140);

            txtAlinan = new TextBox
            {
                Location = new Point(20, 165),
                Width = 200,
                Font = new Font("Segoe UI", 13)
            };
            txtAlinan.TextChanged += (s, e) => ParaUstunuGuncelle();
            Controls.Add(txtAlinan);

            lblParaUstu = YeniEtiket(
                "Para üstü: -",
                new Font("Segoe UI", 13, FontStyle.Bold),
                205);

            lblHata = YeniEtiket(
                "",
                new Font("Segoe UI", 9),
                240);
            lblHata.ForeColor = Color.IndianRed;
            lblHata.AutoSize = false;
            lblHata.Size = new Size(380, 36);

            btnOnayla = new Button
            {
                Text = "ÖDEMEYİ AL VE KAPAT",
                Location = new Point(20, 280),
                Size = new Size(200, 36),
                BackColor = Color.Firebrick,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false
            };
            btnOnayla.Click += Onayla_Click;
            Controls.Add(btnOnayla);

            Button btnVazgec = new Button
            {
                Text = "VAZGEÇ",
                Location = new Point(240, 280),
                Size = new Size(160, 36),
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(btnVazgec);

            AcceptButton = btnOnayla;
            CancelButton = btnVazgec;
        }

        private Label YeniEtiket(
            string metin,
            Font yazi,
            int y)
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

        // Geçerli ve yeterli bir tutar girildiyse true döner.
        private bool GirisiDenetle(
            out decimal alinan,
            out string hata)
        {
            if (!OdemeHesaplayici.AlinanTutarCozumle(
                    txtAlinan.Text,
                    out alinan,
                    out hata))
            {
                return false;
            }

            if (alinan < toplam)
            {
                hata =
                    "Alınan tutar toplamdan küçük olamaz. Eksik: " +
                    OdemeHesaplayici.TutarYazisi(toplam - alinan);

                return false;
            }

            return true;
        }

        private void ParaUstunuGuncelle()
        {
            decimal alinan;
            string hata;

            bool gecerli =
                GirisiDenetle(out alinan, out hata);

            btnOnayla.Enabled = gecerli;

            lblParaUstu.Text =
                gecerli
                    ? "Para üstü: " + OdemeHesaplayici.TutarYazisi(
                        OdemeHesaplayici.ParaUstuHesapla(toplam, alinan))
                    : "Para üstü: -";

            // Kutu boşken hata gösterme.
            lblHata.Text =
                txtAlinan.Text.Trim().Length == 0 ? "" : hata;
        }

        private void Onayla_Click(
            object sender,
            EventArgs e)
        {
            decimal alinan;
            string hata;

            if (!GirisiDenetle(out alinan, out hata))
            {
                lblHata.Text = hata;

                return;
            }

            AlinanTutar = alinan;
            ParaUstu = OdemeHesaplayici.ParaUstuHesapla(toplam, alinan);

            DialogResult = DialogResult.OK;
        }
    }
}
