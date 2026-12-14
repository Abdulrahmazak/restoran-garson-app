using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    public partial class FrmUrunYonetimi : Form
    {
        // =====================================================
        // YETKİ: YALNIZCA YÖNETİCİ (K2)
        // =====================================================
        // Form hangi yoldan açılırsa açılsın, yönetici olmayan
        // kullanıcı için veri yüklenmeden kapanır.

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

        public FrmUrunYonetimi()
        {
            InitializeComponent();

            this.Load += FrmUrunYonetimi_Load;
        }

        private void FrmUrunYonetimi_Load(object sender, EventArgs e)
        {
            UrunleriGetir();
        }

        private void UrunleriGetir()
        {
            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiOlustur())
                {
                    string sorgu = @"
                        SELECT
                            u.urun_id AS ID,
                            u.urun_adi AS [Ürün Adı],
                            k.kategori_adi AS Kategori,
                            u.fiyat AS Fiyat,
                            u.aciklama AS Açıklama,
                            u.stokta AS Stokta,
                            u.aktif AS Aktif,
                            u.stok_durumu AS [Stok Durumu],
                            u.resim AS Resim
                        FROM urunler u
                        INNER JOIN kategoriler k
                            ON u.kategori_id = k.kategori_id
                        ORDER BY u.urun_id DESC";

                    SqlDataAdapter da = new SqlDataAdapter(sorgu, baglanti);

                    DataTable dt = new DataTable();

                    da.Fill(dt);

                    dgvUrunler.DataSource = dt;

                    // Satır seçimi için
                    dgvUrunler.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    dgvUrunler.MultiSelect = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürünler yüklenirken hata oluştu:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            FrmUrunEkle frm = new FrmUrunEkle();

            if (frm.ShowDialog() == DialogResult.OK)
            {
                UrunleriGetir();
            }
        }

        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            // Seçili satır yoksa
            if (dgvUrunler.CurrentRow == null)
            {
                MessageBox.Show(
                    "Lütfen güncellemek istediğiniz ürünü seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                // DİKKAT:
                // SQL sorgusunda urun_id AS ID yaptığımız için
                // burada urun_id değil ID kullanıyoruz.
                int urunId = Convert.ToInt32(
                    dgvUrunler.CurrentRow.Cells["ID"].Value);

                FrmUrunGuncelle frm = new FrmUrunGuncelle(urunId);

                if (frm.ShowDialog() == DialogResult.OK)
                {
                    UrunleriGetir();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün güncelleme ekranı açılırken hata oluştu:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =====================================================
        // ÜRÜNÜ MENÜDEN KALDIR (soft delete)
        // =====================================================
        // Ürün satırı silinmez, urunler.aktif = 0 yapılır.
        // siparis_detay kayıtları ürüne referans verdiği için
        // gerçek DELETE eski siparişleri bozar veya hata verir.
        // Pasif ürün web QR menüsünde ve masaüstü sipariş
        // ekranında listelenmez (ikisi de aktif = 1 filtreler);
        // eski siparişler ürün adını göstermeye devam eder.
        // Tekrar menüye almak: Güncelle ekranındaki "Aktif" kutusu.

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dgvUrunler.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Lütfen menüden kaldırmak istediğiniz ürünü seçiniz.",
                    "Uyarı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            int urunId = Convert.ToInt32(
                dgvUrunler.SelectedRows[0].Cells["ID"].Value);

            string urunAdi = dgvUrunler.SelectedRows[0]
                .Cells["Ürün Adı"].Value.ToString();

            DialogResult sonuc = MessageBox.Show(
                "\"" + urunAdi + "\" adlı ürün menüden kaldırılsın mı?\n\n" +
                "Ürün silinmez, pasife alınır: web QR menüsünde ve " +
                "sipariş ekranında artık görünmez. Geçmiş siparişlerde " +
                "ürün adı görünmeye devam eder.\n\n" +
                "Tekrar menüye almak için ürünü Güncelle ekranında " +
                "\"Aktif\" olarak işaretleyin.",
                "Menüden Kaldırma Onayı",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (sonuc != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (SqlConnection baglanti = Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    string sorgu = @"
                        UPDATE urunler
                        SET aktif = 0
                        WHERE urun_id = @urun_id";

                    using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
                    {
                        komut.Parameters.AddWithValue("@urun_id", urunId);

                        int etkilenenSatir = komut.ExecuteNonQuery();

                        if (etkilenenSatir > 0)
                        {
                            MessageBox.Show(
                                "\"" + urunAdi + "\" menüden kaldırıldı (pasife alındı).",
                                "Başarılı",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);

                            UrunleriGetir();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Ürün bulunamadı, menüden kaldırılamadı.",
                                "Hata",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Ürün menüden kaldırılırken hata oluştu:\n\n" + ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}