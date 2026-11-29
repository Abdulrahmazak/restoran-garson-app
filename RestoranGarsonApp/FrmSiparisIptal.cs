using System;
using System.Drawing;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    // =========================================================
    // SİPARİŞ İPTAL NEDENİ EKRANI
    // =========================================================
    // Neden seçimi zorunludur; "Diğer" seçilirse kısa açıklama da
    // zorunludur. Geçerli giriş yapılmadan "İPTAL ET" düğmesi
    // çalışmaz. Veritabanına bir şey yazmaz; seçilen nedeni
    // (IptalNedeni) çağıran ekrana döndürür.
    // =========================================================

    public class FrmSiparisIptal : Form
    {
        // "Diğer: " öneki dahil toplam 200 karakteri aşmasın.
        private const int AciklamaAzamiUzunluk = 150;

        private readonly ComboBox cmbNeden;
        private readonly TextBox txtAciklama;
        private readonly Label lblAciklama;
        private readonly Label lblHata;
        private readonly Button btnOnayla;

        public string IptalNedeni { get; private set; }

        public FrmSiparisIptal(
            int siparisId)
        {
            Text = "Sipariş İptali - #" + siparisId;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(440, 330);
            BackColor = Color.FromArgb(35, 35, 35);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10);

            Label baslik = YeniEtiket(
                "SİPARİŞ #" + siparisId + " İPTAL EDİLECEK",
                new Font("Segoe UI", 14, FontStyle.Bold),
                20);
            baslik.ForeColor = Color.FromArgb(201, 168, 76);

            YeniEtiket(
                "İptal edilen sipariş hesaba girmez. Bu işlem geri alınamaz.",
                new Font("Segoe UI", 9),
                55).ForeColor = Color.Silver;

            YeniEtiket(
                "İptal nedeni:",
                new Font("Segoe UI", 10),
                85);

            cmbNeden = new ComboBox
            {
                Location = new Point(20, 110),
                Width = 260,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbNeden.Items.AddRange(SiparisIptali.Nedenler);
            cmbNeden.SelectedIndexChanged += (s, e) => GirisiGuncelle();
            Controls.Add(cmbNeden);

            lblAciklama = YeniEtiket(
                "Açıklama (\"Diğer\" için zorunlu):",
                new Font("Segoe UI", 10),
                150);

            txtAciklama = new TextBox
            {
                Location = new Point(20, 175),
                Width = 400,
                MaxLength = AciklamaAzamiUzunluk,
                Enabled = false
            };
            txtAciklama.TextChanged += (s, e) => GirisiGuncelle();
            Controls.Add(txtAciklama);

            lblHata = YeniEtiket(
                "",
                new Font("Segoe UI", 9),
                215);
            lblHata.ForeColor = Color.IndianRed;
            lblHata.AutoSize = false;
            lblHata.Size = new Size(400, 36);

            btnOnayla = new Button
            {
                Text = "İPTAL ET",
                Location = new Point(20, 275),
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
                Location = new Point(240, 275),
                Size = new Size(180, 36),
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };
            Controls.Add(btnVazgec);

            // Enter ile yanlışlıkla iptal edilmesin diye
            // AcceptButton atanmaz; Esc vazgeçer.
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

        private string SecilenNeden()
        {
            return cmbNeden.SelectedItem as string ?? "";
        }

        private void GirisiGuncelle()
        {
            bool digerSecili =
                SecilenNeden() == SiparisIptali.DigerNedeni;

            txtAciklama.Enabled = digerSecili;
            lblAciklama.ForeColor =
                digerSecili ? Color.White : Color.Gray;

            string hata;

            string metin =
                SiparisIptali.NedenMetniOlustur(
                    SecilenNeden(),
                    txtAciklama.Text,
                    out hata);

            btnOnayla.Enabled = metin != null;

            // Henüz hiçbir şey seçilmemişken hata gösterme.
            lblHata.Text =
                cmbNeden.SelectedIndex < 0 ? "" : hata;
        }

        private void Onayla_Click(
            object sender,
            EventArgs e)
        {
            string hata;

            string metin =
                SiparisIptali.NedenMetniOlustur(
                    SecilenNeden(),
                    txtAciklama.Text,
                    out hata);

            if (metin == null)
            {
                lblHata.Text = hata;

                return;
            }

            IptalNedeni = metin;

            DialogResult = DialogResult.OK;
        }
    }
}
