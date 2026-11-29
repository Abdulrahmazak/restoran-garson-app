using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // SİPARİŞ İPTALİ
    // =========================================================
    // Kim hangi durumdaki siparişi iptal edebilir:
    //   garson   : onay_bekliyor, bekliyor
    //   yonetici : onay_bekliyor, bekliyor, hazirlaniyor,
    //              hazir, servis_edildi
    //   odendi ve iptal: kimse.
    //
    // Aynı kural iki yerde kullanılır:
    //   1) Ekranda düğmeyi göstermek ve tıklamada ön kontrol
    //      (Oturum'daki rol, kartın çizildiği andaki durum).
    //   2) IptalEt içinde, UPDATE'ten önce: rol veritabanından,
    //      sipariş durumu kilitlenerek yeniden okunur.
    // =========================================================

    public static class SiparisIptali
    {
        public const int NedenAzamiUzunluk = 200;

        public const string DigerNedeni = "Diğer";

        public static readonly string[] Nedenler =
        {
            "Yanlış sipariş",
            "Müşteri vazgeçti",
            "Stok bitti",
            DigerNedeni
        };

        public static bool IptalEdebilir(
            string rol,
            string siparisDurumu)
        {
            switch (siparisDurumu)
            {
                case "onay_bekliyor":
                case "bekliyor":
                    return rol == Roller.Garson ||
                           rol == Roller.Yonetici;

                case "hazirlaniyor":
                case "hazir":
                case "servis_edildi":
                    return rol == Roller.Yonetici;

                // odendi, iptal ve bilinmeyen değerler
                default:
                    return false;
            }
        }

        // Giriş yapan personelin (bellekteki rolüyle) bu durumu
        // iptal edip edemeyeceği. Sadece ekran içindir; asıl karar
        // IptalEt içinde veritabanındaki rolle verilir.
        public static bool GirisYapanIptalEdebilir(
            string siparisDurumu)
        {
            return Oturum.Acik &&
                   IptalEdebilir(
                       Oturum.Rol,
                       siparisDurumu);
        }

        // Seçilen neden ve açıklamadan veritabanına yazılacak metni
        // üretir. Geçersizse null döner ve hatayı bildirir.
        public static string NedenMetniOlustur(
            string secilenNeden,
            string aciklama,
            out string hata)
        {
            hata = "";

            if (Array.IndexOf(Nedenler, secilenNeden) < 0)
            {
                hata = "İptal nedeni seçin.";

                return null;
            }

            if (secilenNeden != DigerNedeni)
            {
                return secilenNeden;
            }

            string temiz =
                (aciklama ?? "").Trim();

            if (temiz.Length == 0)
            {
                hata = "\"Diğer\" seçildiğinde açıklama zorunludur.";

                return null;
            }

            string metin =
                DigerNedeni + ": " + temiz;

            if (metin.Length > NedenAzamiUzunluk)
            {
                hata = "Açıklama çok uzun.";

                return null;
            }

            return metin;
        }

        // =====================================================
        // İPTAL ET
        // =====================================================
        // Tek transaction:
        //  1) Personel veritabanından okunur (aktif mi, rolü ne).
        //  2) Siparişin oturumu kilitlenerek okunur (hesap kapatma
        //     ile aynı sıra: önce oturum, sonra sipariş). Oturum
        //     aktif değilse durur.
        //  3) Siparişin güncel durumu kilitlenerek okunur; ekranda
        //     görülen durumla aynı değilse durur, rol bu durumu
        //     iptal edemiyorsa durur.
        //  4) K8 biçiminde UPDATE: siparis_id + beklenen önceki durum
        //     + oturum hâlâ aktif. 0 satır etkilenirse geri alınır.
        // siparis_detay satırlarına dokunulmaz (mutfak_durumu
        // kısıtında 'iptal' değeri yok).

        public static IptalSonucu IptalEt(
            int siparisId,
            string beklenenOncekiDurum,
            string iptalNedeni)
        {
            if (!Oturum.Acik)
            {
                return IptalSonucu.Yetkisiz;
            }

            if (string.IsNullOrWhiteSpace(iptalNedeni) ||
                iptalNedeni.Length > NedenAzamiUzunluk)
            {
                throw new ArgumentException(
                    "Geçersiz iptal nedeni.");
            }

            using (SqlConnection baglanti =
                Veritabani.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlTransaction transaction =
                    baglanti.BeginTransaction())
                {
                    try
                    {
                        IptalSonucu sonuc =
                            IptalEtTransactionIcinde(
                                baglanti,
                                transaction,
                                siparisId,
                                beklenenOncekiDurum,
                                iptalNedeni);

                        if (sonuc == IptalSonucu.Basarili)
                        {
                            transaction.Commit();
                        }
                        else
                        {
                            transaction.Rollback();
                        }

                        return sonuc;
                    }
                    catch
                    {
                        transaction.Rollback();

                        throw;
                    }
                }
            }
        }

        private static IptalSonucu IptalEtTransactionIcinde(
            SqlConnection baglanti,
            SqlTransaction transaction,
            int siparisId,
            string beklenenOncekiDurum,
            string iptalNedeni)
        {
            // -------------------------------------------------
            // 1) GİRİŞ YAPAN PERSONELİN GÜNCEL ROLÜ
            // -------------------------------------------------

            string guncelRol = null;

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT rol
                      FROM personel
                      WHERE personel_id = @personelId
                        AND aktif = 1",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add(
                    "@personelId",
                    SqlDbType.Int).Value = Oturum.PersonelId;

                object deger =
                    komut.ExecuteScalar();

                if (deger != null && deger != DBNull.Value)
                {
                    guncelRol = deger.ToString();
                }
            }

            if (guncelRol == null ||
                !Roller.GirisYapabilir(guncelRol))
            {
                return IptalSonucu.Yetkisiz;
            }

            // -------------------------------------------------
            // 2) OTURUM HÂLÂ AKTİF Mİ? (kilitli)
            // -------------------------------------------------

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT COUNT(*)
                      FROM masa_oturumlari o WITH (UPDLOCK, HOLDLOCK)
                      WHERE o.oturum_id =
                            (
                                SELECT s.oturum_id
                                FROM siparisler s
                                WHERE s.siparis_id = @siparisId
                            )
                        AND o.durum = 'aktif'
                        AND o.kapanis_tarihi IS NULL",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add(
                    "@siparisId",
                    SqlDbType.Int).Value = siparisId;

                if (Convert.ToInt32(komut.ExecuteScalar()) == 0)
                {
                    return IptalSonucu.DurumDegismis;
                }
            }

            // -------------------------------------------------
            // 3) SİPARİŞİN GÜNCEL DURUMU (kilitli)
            // -------------------------------------------------

            string guncelDurum = null;

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT durum
                      FROM siparisler WITH (UPDLOCK, HOLDLOCK)
                      WHERE siparis_id = @siparisId",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add(
                    "@siparisId",
                    SqlDbType.Int).Value = siparisId;

                object deger =
                    komut.ExecuteScalar();

                if (deger != null && deger != DBNull.Value)
                {
                    guncelDurum = deger.ToString();
                }
            }

            if (guncelDurum == null ||
                guncelDurum != beklenenOncekiDurum)
            {
                return IptalSonucu.DurumDegismis;
            }

            if (!IptalEdebilir(guncelRol, guncelDurum))
            {
                return IptalSonucu.Yetkisiz;
            }

            // -------------------------------------------------
            // 4) İPTAL (K8: beklenen önceki durum + aktif oturum)
            // -------------------------------------------------

            using (SqlCommand komut =
                new SqlCommand(
                    @"UPDATE s
                      SET s.durum = 'iptal',
                          s.iptal_nedeni = @iptalNedeni,
                          s.iptal_eden_personel_id = @personelId,
                          s.iptal_tarihi = GETDATE()
                      FROM siparisler s
                      WHERE s.siparis_id = @siparisId
                        AND s.durum = @beklenenOncekiDurum
                        AND EXISTS
                        (
                            SELECT 1
                            FROM masa_oturumlari o
                            WHERE o.oturum_id = s.oturum_id
                              AND o.durum = 'aktif'
                              AND o.kapanis_tarihi IS NULL
                        )",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add(
                    "@iptalNedeni",
                    SqlDbType.NVarChar,
                    NedenAzamiUzunluk).Value = iptalNedeni;

                komut.Parameters.Add(
                    "@personelId",
                    SqlDbType.Int).Value = Oturum.PersonelId;

                komut.Parameters.Add(
                    "@siparisId",
                    SqlDbType.Int).Value = siparisId;

                komut.Parameters.Add(
                    "@beklenenOncekiDurum",
                    SqlDbType.NVarChar,
                    30).Value = beklenenOncekiDurum;

                if (komut.ExecuteNonQuery() == 0)
                {
                    return IptalSonucu.DurumDegismis;
                }
            }

            return IptalSonucu.Basarili;
        }

        // =====================================================
        // EKRAN AKIŞI
        // =====================================================
        // Düğmeye basıldığında çağrılır: ön yetki kontrolü, neden
        // penceresi, iptal ve sonuç mesajı. İptal yapıldıysa ya da
        // ekran bayatsa (yenilenmesi gerekiyorsa) true döner.

        public static bool EkrandanIptalEt(
            IWin32Window sahip,
            int siparisId,
            string ekrandakiDurum)
        {
            if (!GirisYapanIptalEdebilir(ekrandakiDurum))
            {
                YetkisizUyarisi(sahip);

                return false;
            }

            string neden;

            using (FrmSiparisIptal pencere =
                new FrmSiparisIptal(siparisId))
            {
                if (pencere.ShowDialog(sahip) != DialogResult.OK)
                {
                    return false;
                }

                neden = pencere.IptalNedeni;
            }

            IptalSonucu sonuc;

            try
            {
                sonuc =
                    IptalEt(
                        siparisId,
                        ekrandakiDurum,
                        neden);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    sahip,
                    "Sipariş iptal edilirken hata oluştu, sipariş değiştirilmedi:\n\n" +
                    ex.Message,
                    "Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }

            switch (sonuc)
            {
                case IptalSonucu.Basarili:
                    return true;

                case IptalSonucu.DurumDegismis:
                    MessageBox.Show(
                        sahip,
                        "Sipariş durumu değişmiş veya hesap kapatılmış, ekranı yenileyin.",
                        "Uyarı",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return true;

                default:
                    YetkisizUyarisi(sahip);

                    return false;
            }
        }

        private static void YetkisizUyarisi(
            IWin32Window sahip)
        {
            MessageBox.Show(
                sahip,
                "Bu siparişi iptal etme yetkiniz yok.\n\n" +
                "Garson yalnızca onay bekleyen ve bekleyen siparişleri " +
                "iptal edebilir; hazırlanan, hazır veya servis edilmiş " +
                "siparişleri yalnızca yönetici iptal edebilir.",
                "Yetkisiz İşlem",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
    }

    public enum IptalSonucu
    {
        Basarili,

        // Sipariş artık beklenen durumda değil veya oturumu
        // kapanmış: ekran bayat.
        DurumDegismis,

        // Personel pasif/bulunamadı veya rolü bu durumu
        // iptal edemiyor.
        Yetkisiz
    }
}
