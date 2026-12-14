using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using RestoranGarsonApp.Data;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // PERSONEL İŞLEMLERİ (veritabanı)
    // =========================================================
    // Yetki: Personel listesi ve tüm değişiklikler yalnızca
    // yönetici içindir. Rol, Oturum.Rol'e güvenilmeden her
    // işlemde veritabanından yeniden okunur (SiparisIptali ile
    // aynı yaklaşım). Şifreleri yalnızca yönetici değiştirir:
    // "Şifremi Değiştir" de yalnızca aktif yöneticiye açıktır.
    //
    // Yarış durumu: Yazan her işlem, transaction'ın ilk adımında
    // aktif yönetici satırlarını UPDLOCK + HOLDLOCK ile kilitler.
    // Böylece iki yönetici aynı anda birbirini pasife alamaz:
    // ikincisi birincinin bitmesini bekler ve güncel sayıyı görür.
    //
    // Şifre: Düz metin yalnızca SifreHasher.HashHesapla'ya
    // parametre olarak girer; SQL'e, mesaja veya loga yazılmaz.
    // Hash transaction açılmadan önce hesaplanır ki kilitler
    // PBKDF2 süresi boyunca tutulmasın. Kayıt hash + tuz +
    // iterasyon olarak (CK_personel_sifre_hash) birlikte yazılır.
    // =========================================================

    public class PersonelBilgisi
    {
        public int PersonelId { get; set; }

        public string AdSoyad { get; set; }

        public string KullaniciAdi { get; set; }

        public string Rol { get; set; }

        public bool Aktif { get; set; }
    }

    public static class PersonelIslemleri
    {
        // -------------------------------------------------
        // LİSTE
        // -------------------------------------------------
        // Hash, tuz, iterasyon ve eski sifre kolonu sorguya girmez.

        public static PersonelSonucu Listele(
            out List<PersonelBilgisi> liste)
        {
            liste = new List<PersonelBilgisi>();

            using (SqlConnection baglanti =
                Veritabani.BaglantiOlustur())
            {
                baglanti.Open();

                if (!GirisYapanAktifYoneticiMi(baglanti, null))
                {
                    return PersonelSonucu.Yetkisiz;
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        @"SELECT
                              personel_id,
                              ad_soyad,
                              kullanici_adi,
                              rol,
                              aktif
                          FROM personel
                          ORDER BY aktif DESC, ad_soyad",
                        baglanti))
                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        liste.Add(new PersonelBilgisi
                        {
                            PersonelId =
                                Convert.ToInt32(okuyucu["personel_id"]),
                            AdSoyad =
                                okuyucu["ad_soyad"].ToString(),
                            KullaniciAdi =
                                okuyucu["kullanici_adi"].ToString(),
                            Rol =
                                okuyucu["rol"].ToString(),
                            Aktif =
                                Convert.ToBoolean(okuyucu["aktif"])
                        });
                    }
                }
            }

            return PersonelSonucu.Basarili;
        }

        // -------------------------------------------------
        // YENİ PERSONEL
        // -------------------------------------------------
        // Parametreler PersonelKurallari ile doğrulanmış olmalı;
        // yine de burada tekrar kontrol edilir.

        public static PersonelSonucu Ekle(
            string adSoyad,
            string kullaniciAdi,
            string rol,
            string sifre)
        {
            string hata;

            adSoyad =
                PersonelKurallari.AdSoyadDogrula(adSoyad, out hata);

            kullaniciAdi =
                PersonelKurallari.KullaniciAdiDogrula(kullaniciAdi, out hata);

            if (adSoyad == null ||
                kullaniciAdi == null ||
                !Roller.GecerliMi(rol) ||
                !PersonelKurallari.SifreDogrula(sifre, sifre, out hata))
            {
                throw new ArgumentException(
                    "Personel bilgileri geçersiz.");
            }

            byte[] tuz = SifreHasher.TuzUret();

            byte[] hash =
                SifreHasher.HashHesapla(
                    sifre,
                    tuz,
                    SifreHasher.Iterasyon);

            string katlanmis =
                PersonelKurallari.KullaniciAdiKatla(kullaniciAdi);

            return TransactionIcinde((baglanti, transaction) =>
            {
                if (AktifYoneticileriKilitle(baglanti, transaction) == null)
                {
                    return PersonelSonucu.Yetkisiz;
                }

                // Benzersizlik: tüm kullanıcı adları kilitlenerek
                // okunur ve katlanmış hâlleriyle karşılaştırılır.
                // Veritabanındaki benzersiz kısıt ikinci savunmadır
                // (2601/2627 -> KullaniciAdiAlinmis).
                using (SqlCommand komut =
                    new SqlCommand(
                        @"SELECT kullanici_adi
                          FROM personel WITH (UPDLOCK, HOLDLOCK)",
                        baglanti,
                        transaction))
                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        if (PersonelKurallari.KullaniciAdiKatla(
                                okuyucu["kullanici_adi"].ToString()) ==
                            katlanmis)
                        {
                            return PersonelSonucu.KullaniciAdiAlinmis;
                        }
                    }
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        @"INSERT INTO personel
                          (
                              ad_soyad,
                              kullanici_adi,
                              rol,
                              aktif,
                              sifre_hash,
                              sifre_tuz,
                              sifre_iterasyon
                          )
                          VALUES
                          (
                              @adSoyad,
                              @kullaniciAdi,
                              @rol,
                              1,
                              @hash,
                              @tuz,
                              @iterasyon
                          )",
                        baglanti,
                        transaction))
                {
                    komut.Parameters.Add("@adSoyad", SqlDbType.NVarChar, 100).Value = adSoyad;
                    komut.Parameters.Add("@kullaniciAdi", SqlDbType.NVarChar, 50).Value = kullaniciAdi;
                    komut.Parameters.Add("@rol", SqlDbType.NVarChar, 20).Value = rol;
                    HashParametreleriniEkle(komut, hash, tuz);

                    komut.ExecuteNonQuery();
                }

                return PersonelSonucu.Basarili;
            });
        }

        // -------------------------------------------------
        // AD SOYAD / ROL GÜNCELLE
        // -------------------------------------------------
        // Kullanıcı adı değiştirilemez.

        public static PersonelSonucu Guncelle(
            int hedefId,
            string adSoyad,
            string rol)
        {
            string hata;

            adSoyad =
                PersonelKurallari.AdSoyadDogrula(adSoyad, out hata);

            if (adSoyad == null || !Roller.GecerliMi(rol))
            {
                throw new ArgumentException(
                    "Personel bilgileri geçersiz.");
            }

            return TransactionIcinde((baglanti, transaction) =>
            {
                PersonelSonucu kural =
                    KoruyarakKontrolEt(
                        baglanti,
                        transaction,
                        hedefId,
                        null,
                        rol);

                if (kural != PersonelSonucu.Basarili)
                {
                    return kural;
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        @"UPDATE personel
                          SET ad_soyad = @adSoyad,
                              rol = @rol
                          WHERE personel_id = @hedefId",
                        baglanti,
                        transaction))
                {
                    komut.Parameters.Add("@adSoyad", SqlDbType.NVarChar, 100).Value = adSoyad;
                    komut.Parameters.Add("@rol", SqlDbType.NVarChar, 20).Value = rol;
                    komut.Parameters.Add("@hedefId", SqlDbType.Int).Value = hedefId;

                    return komut.ExecuteNonQuery() == 1
                        ? PersonelSonucu.Basarili
                        : PersonelSonucu.PersonelBulunamadi;
                }
            });
        }

        // -------------------------------------------------
        // PASİFE AL / GERİ AÇ
        // -------------------------------------------------
        // Gerçek silme yoktur: siparişler ve ödemeler personel_id'ye
        // bağlıdır. Pasif personel giriş yapamaz (Form1: aktif = 1).

        public static PersonelSonucu AktiflikDegistir(
            int hedefId,
            bool yeniAktif)
        {
            return TransactionIcinde((baglanti, transaction) =>
            {
                PersonelSonucu kural =
                    KoruyarakKontrolEt(
                        baglanti,
                        transaction,
                        hedefId,
                        yeniAktif,
                        null);

                if (kural != PersonelSonucu.Basarili)
                {
                    return kural;
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        @"UPDATE personel
                          SET aktif = @aktif
                          WHERE personel_id = @hedefId",
                        baglanti,
                        transaction))
                {
                    komut.Parameters.Add("@aktif", SqlDbType.Bit).Value = yeniAktif;
                    komut.Parameters.Add("@hedefId", SqlDbType.Int).Value = hedefId;

                    return komut.ExecuteNonQuery() == 1
                        ? PersonelSonucu.Basarili
                        : PersonelSonucu.PersonelBulunamadi;
                }
            });
        }

        // -------------------------------------------------
        // ŞİFRE SIFIRLA (yönetici, başka bir personel için)
        // -------------------------------------------------
        // Yönetici kendi şifresini buradan sıfırlayamaz; eski şifreyi
        // doğrulayan "Şifremi Değiştir" kullanılır (KendiHesabi).

        public static PersonelSonucu SifreSifirla(
            int hedefId,
            string yeniSifre)
        {
            string hata;

            if (!PersonelKurallari.SifreDogrula(yeniSifre, yeniSifre, out hata))
            {
                throw new ArgumentException("Şifre geçersiz.");
            }

            if (hedefId == Oturum.PersonelId)
            {
                return PersonelSonucu.KendiHesabi;
            }

            byte[] tuz = SifreHasher.TuzUret();

            byte[] hash =
                SifreHasher.HashHesapla(
                    yeniSifre,
                    tuz,
                    SifreHasher.Iterasyon);

            return TransactionIcinde((baglanti, transaction) =>
            {
                if (AktifYoneticileriKilitle(baglanti, transaction) == null)
                {
                    return PersonelSonucu.Yetkisiz;
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        SifreGuncelleSorgusu(baglanti, transaction) +
                        " WHERE personel_id = @hedefId",
                        baglanti,
                        transaction))
                {
                    HashParametreleriniEkle(komut, hash, tuz);
                    komut.Parameters.Add("@hedefId", SqlDbType.Int).Value = hedefId;

                    return komut.ExecuteNonQuery() == 1
                        ? PersonelSonucu.Basarili
                        : PersonelSonucu.PersonelBulunamadi;
                }
            });
        }

        // -------------------------------------------------
        // ŞİFREMİ DEĞİŞTİR (giriş yapan yönetici, kendisi için)
        // -------------------------------------------------
        // Yalnızca aktif yönetici. Rol, transaction içinde aktif
        // yönetici satırları kilitlenerek veritabanından yeniden
        // okunur; işlemi yapan aktif yönetici değilse Yetkisiz döner
        // ve hiçbir şey yazılmaz.
        // Eski şifre kayıtlı hash ile doğrulanır. Güncelleme, okunan
        // hash hâlâ aynıysa yapılır; arada şifre değiştiyse Cakisma.

        public static PersonelSonucu KendiSifresiniDegistir(
            string eskiSifre,
            string yeniSifre)
        {
            string hata;

            if (!PersonelKurallari.SifreDogrula(yeniSifre, yeniSifre, out hata))
            {
                throw new ArgumentException("Şifre geçersiz.");
            }

            // Oturumdaki rol yalnızca ön kontrol; asıl kontrol
            // aşağıda transaction içindedir.
            if (!Oturum.YoneticiMi)
            {
                return PersonelSonucu.Yetkisiz;
            }

            byte[] kayitliHash = null;
            byte[] kayitliTuz = null;
            int kayitliIterasyon = 0;
            bool bulundu = false;

            using (SqlConnection baglanti =
                Veritabani.BaglantiOlustur())
            {
                baglanti.Open();

                using (SqlCommand komut =
                    new SqlCommand(
                        @"SELECT sifre_hash, sifre_tuz, sifre_iterasyon
                          FROM personel
                          WHERE personel_id = @personelId
                            AND aktif = 1",
                        baglanti))
                {
                    komut.Parameters.Add("@personelId", SqlDbType.Int).Value =
                        Oturum.PersonelId;

                    using (SqlDataReader okuyucu =
                        komut.ExecuteReader())
                    {
                        if (okuyucu.Read())
                        {
                            bulundu = true;

                            kayitliHash =
                                okuyucu["sifre_hash"] == DBNull.Value
                                    ? null
                                    : (byte[])okuyucu["sifre_hash"];

                            kayitliTuz =
                                okuyucu["sifre_tuz"] == DBNull.Value
                                    ? null
                                    : (byte[])okuyucu["sifre_tuz"];

                            kayitliIterasyon =
                                okuyucu["sifre_iterasyon"] == DBNull.Value
                                    ? 0
                                    : Convert.ToInt32(okuyucu["sifre_iterasyon"]);
                        }
                    }
                }
            }

            if (!bulundu)
            {
                // Pasife alınmış veya silinmiş: işlem yapılmaz.
                SifreHasher.SahteDogrula(eskiSifre);

                return PersonelSonucu.Yetkisiz;
            }

            if (!SifreHasher.Dogrula(
                    eskiSifre,
                    kayitliHash,
                    kayitliTuz,
                    kayitliIterasyon))
            {
                return PersonelSonucu.EskiSifreHatali;
            }

            byte[] tuz = SifreHasher.TuzUret();

            byte[] hash =
                SifreHasher.HashHesapla(
                    yeniSifre,
                    tuz,
                    SifreHasher.Iterasyon);

            return TransactionIcinde((baglanti, transaction) =>
            {
                // Rol veritabanından yeniden okunur; kilit commit'e
                // kadar tutulur, arada rol veya aktiflik değişemez.
                if (AktifYoneticileriKilitle(baglanti, transaction) == null)
                {
                    return PersonelSonucu.Yetkisiz;
                }

                using (SqlCommand komut =
                    new SqlCommand(
                        SifreGuncelleSorgusu(baglanti, transaction) +
                        @" WHERE personel_id = @personelId
                             AND aktif = 1
                             AND sifre_hash = @eskiHash",
                        baglanti,
                        transaction))
                {
                    HashParametreleriniEkle(komut, hash, tuz);
                    komut.Parameters.Add("@personelId", SqlDbType.Int).Value =
                        Oturum.PersonelId;
                    komut.Parameters.Add("@eskiHash", SqlDbType.VarBinary, 32).Value =
                        kayitliHash;

                    return komut.ExecuteNonQuery() == 1
                        ? PersonelSonucu.Basarili
                        : PersonelSonucu.Cakisma;
                }
            });
        }

        // =================================================
        // YARDIMCILAR
        // =================================================

        // Giriş yapan personel veritabanında hâlâ aktif yönetici mi?
        // (Kilitsiz; yalnızca okuma ekranları için.)
        private static bool GirisYapanAktifYoneticiMi(
            SqlConnection baglanti,
            SqlTransaction transaction)
        {
            if (!Oturum.Acik)
            {
                return false;
            }

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT COUNT(*)
                      FROM personel
                      WHERE personel_id = @personelId
                        AND aktif = 1
                        AND rol = @rol",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add("@personelId", SqlDbType.Int).Value =
                    Oturum.PersonelId;
                komut.Parameters.Add("@rol", SqlDbType.NVarChar, 20).Value =
                    Roller.Yonetici;

                return Convert.ToInt32(komut.ExecuteScalar()) > 0;
            }
        }

        // Aktif yönetici satırlarını kilitler ve id'lerini döndürür.
        // Giriş yapan personel bunların arasında değilse null döner
        // (artık yönetici değil veya pasif): işlem yapılmaz.
        private static List<int> AktifYoneticileriKilitle(
            SqlConnection baglanti,
            SqlTransaction transaction)
        {
            List<int> idler = new List<int>();

            if (!Oturum.Acik)
            {
                return null;
            }

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT personel_id
                      FROM personel WITH (UPDLOCK, HOLDLOCK)
                      WHERE rol = @rol
                        AND aktif = 1",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add("@rol", SqlDbType.NVarChar, 20).Value =
                    Roller.Yonetici;

                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    while (okuyucu.Read())
                    {
                        idler.Add(Convert.ToInt32(okuyucu["personel_id"]));
                    }
                }
            }

            return idler.Contains(Oturum.PersonelId)
                ? idler
                : null;
        }

        // Yetkiyi ve yönetici koruma kuralını kilitli veriyle uygular.
        // yeniAktif veya yeniRol null ise mevcut değer korunur.
        private static PersonelSonucu KoruyarakKontrolEt(
            SqlConnection baglanti,
            SqlTransaction transaction,
            int hedefId,
            bool? yeniAktif,
            string yeniRol)
        {
            List<int> aktifYoneticiler =
                AktifYoneticileriKilitle(baglanti, transaction);

            if (aktifYoneticiler == null)
            {
                return PersonelSonucu.Yetkisiz;
            }

            string mevcutRol;
            bool mevcutAktif;

            using (SqlCommand komut =
                new SqlCommand(
                    @"SELECT rol, aktif
                      FROM personel WITH (UPDLOCK, HOLDLOCK)
                      WHERE personel_id = @hedefId",
                    baglanti,
                    transaction))
            {
                komut.Parameters.Add("@hedefId", SqlDbType.Int).Value = hedefId;

                using (SqlDataReader okuyucu =
                    komut.ExecuteReader())
                {
                    if (!okuyucu.Read())
                    {
                        return PersonelSonucu.PersonelBulunamadi;
                    }

                    mevcutRol = okuyucu["rol"].ToString();
                    mevcutAktif = Convert.ToBoolean(okuyucu["aktif"]);
                }
            }

            bool hedefAktifYonetici =
                aktifYoneticiler.Contains(hedefId);

            int digerAktifYoneticiSayisi =
                aktifYoneticiler.Count - (hedefAktifYonetici ? 1 : 0);

            return PersonelKurallari.DegisiklikIzinliMi(
                Oturum.PersonelId,
                hedefId,
                hedefAktifYonetici,
                yeniAktif ?? mevcutAktif,
                yeniRol ?? mevcutRol,
                digerAktifYoneticiSayisi);
        }

        // Eski düz metin "sifre" kolonu hâlâ varsa NULL yapılır;
        // aksi hâlde SifreGecisAraci yeniden çalışırsa yeni hash'i
        // eski düz metinle ezebilirdi. Kolon kaldırılmışsa atlanır.
        private static string SifreGuncelleSorgusu(
            SqlConnection baglanti,
            SqlTransaction transaction)
        {
            bool sifreKolonuVar;

            using (SqlCommand komut =
                new SqlCommand(
                    "SELECT COL_LENGTH(N'dbo.personel', N'sifre')",
                    baglanti,
                    transaction))
            {
                sifreKolonuVar =
                    komut.ExecuteScalar() != DBNull.Value;
            }

            return @"UPDATE personel
                     SET sifre_hash = @hash,
                         sifre_tuz = @tuz,
                         sifre_iterasyon = @iterasyon" +
                   (sifreKolonuVar ? ", sifre = NULL" : "");
        }

        private static void HashParametreleriniEkle(
            SqlCommand komut,
            byte[] hash,
            byte[] tuz)
        {
            komut.Parameters.Add("@hash", SqlDbType.VarBinary, SifreHasher.HashUzunlugu).Value = hash;
            komut.Parameters.Add("@tuz", SqlDbType.VarBinary, SifreHasher.TuzUzunlugu).Value = tuz;
            komut.Parameters.Add("@iterasyon", SqlDbType.Int).Value = SifreHasher.Iterasyon;
        }

        // Basarili dönerse commit, aksi hâlde geri alır.
        // Benzersiz kısıt ihlali -> KullaniciAdiAlinmis,
        // kilitlenme kurbanı -> Cakisma. Diğer hatalar çağırana gider.
        private static PersonelSonucu TransactionIcinde(
            Func<SqlConnection, SqlTransaction, PersonelSonucu> islem)
        {
            try
            {
                using (SqlConnection baglanti =
                    Veritabani.BaglantiOlustur())
                {
                    baglanti.Open();

                    using (SqlTransaction transaction =
                        baglanti.BeginTransaction())
                    {
                        PersonelSonucu sonuc;

                        try
                        {
                            sonuc = islem(baglanti, transaction);
                        }
                        catch
                        {
                            GeriAl(transaction);

                            throw;
                        }

                        if (sonuc == PersonelSonucu.Basarili)
                        {
                            transaction.Commit();
                        }
                        else
                        {
                            GeriAl(transaction);
                        }

                        return sonuc;
                    }
                }
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                return PersonelSonucu.KullaniciAdiAlinmis;
            }
            catch (SqlException ex) when (ex.Number == 1205)
            {
                return PersonelSonucu.Cakisma;
            }
        }

        // Sunucu transaction'ı zaten geri aldıysa (ör. kilitlenme
        // kurbanı) Rollback InvalidOperationException fırlatır;
        // asıl hata kaybolmasın diye bu durum yutulur.
        private static void GeriAl(
            SqlTransaction transaction)
        {
            try
            {
                transaction.Rollback();
            }
            catch (InvalidOperationException)
            {
            }
        }
    }
}
