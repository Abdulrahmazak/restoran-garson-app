using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using RestoranGarsonApp.Yardimcilar;

namespace SifreGecisAraci
{
    // =========================================================
    // K2: TEK SEFERLİK ŞİFRE GEÇİŞ ARACI
    // =========================================================
    // personel.sifre kolonunda düz metin şifresi olan her satır için:
    //   - kullanıcıya özel rastgele tuz üretir,
    //   - PBKDF2-SHA256 hash'i hesaplar (uygulamayla aynı SifreHasher),
    //   - hash'i, tuzu ve iterasyonu yazar ve sifre kolonunu NULL yapar.
    // Hepsi tek transaction içindedir: bir satırda hata olursa hiçbir
    // satır değişmez.
    //
    // Güvenlik:
    //   - Şifreleri, kullanıcı adlarını veya hash'leri ekrana, loga ya da
    //     dosyaya yazmaz; yalnızca sayıları yazar.
    //   - Satır silmez, personel_id değiştirmez.
    //   - "--onayla" verilmezse kuru çalışır: sayar, hiçbir şey yazmaz.
    //
    // Şifre sıfırlama: Bir personelin sifre kolonuna (geçici) yeni bir düz
    // metin yazıp aracı tekrar çalıştırmak o personelin hash'ini yeniler.
    //
    // Kullanım:
    //   SifreGecisAraci.exe                 (kuru çalıştırma)
    //   SifreGecisAraci.exe --onayla        (gerçek geçiş)
    //   İsteğe bağlı: --baglanti="Server=...;Database=...;..."
    // =========================================================

    internal static class Program
    {
        private const string VarsayilanBaglanti =
            "Server=.;Database=RestoranProje;Trusted_Connection=True;TrustServerCertificate=True;";

        private static int Main(string[] args)
        {
            bool onayla = false;
            string baglantiMetni = VarsayilanBaglanti;

            foreach (string arg in args)
            {
                if (arg == "--onayla")
                {
                    onayla = true;
                }
                else if (arg.StartsWith("--baglanti=", StringComparison.Ordinal))
                {
                    baglantiMetni = arg.Substring("--baglanti=".Length);
                }
                else
                {
                    Console.WriteLine("Bilinmeyen parametre. Kullanım: SifreGecisAraci.exe [--onayla] [--baglanti=...]");
                    return 1;
                }
            }

            Console.WriteLine(onayla
                ? "GERÇEK GEÇİŞ: şifreler hash'lenecek ve düz metin silinecek."
                : "KURU ÇALIŞTIRMA: hiçbir şey yazılmayacak. Geçiş için --onayla ekleyin.");

            try
            {
                using (SqlConnection baglanti = new SqlConnection(baglantiMetni))
                {
                    baglanti.Open();

                    if (!KolonlarVarMi(baglanti))
                    {
                        Console.WriteLine("HATA: personel tablosunda sifre_hash / sifre_tuz / sifre_iterasyon " +
                                          "kolonları yok. Önce Database/k2_sifre_hash.sql betiğini çalıştırın.");
                        return 2;
                    }

                    using (SqlTransaction tx = baglanti.BeginTransaction(IsolationLevel.Serializable))
                    {
                        try
                        {
                            Sonuc sonuc = Gecir(baglanti, tx, onayla);

                            if (onayla)
                            {
                                tx.Commit();
                            }
                            else
                            {
                                tx.Rollback();
                            }

                            Console.WriteLine();
                            Console.WriteLine("Düz metin şifresi olan satır      : " + sonuc.Toplam);
                            Console.WriteLine("  - ilk kez hash'lenen             : " + sonuc.Yeni);
                            Console.WriteLine("  - hash'i yenilenen (sıfırlama)   : " + sonuc.Yenilenen);
                            Console.WriteLine("  - boş şifre, atlandı             : " + sonuc.Bos);
                            Console.WriteLine("Hash'i olan, düz metni olmayan     : " + sonuc.ZatenHashli);

                            if (!onayla)
                            {
                                Console.WriteLine();
                                Console.WriteLine("Kuru çalıştırma bitti, hiçbir şey değişmedi.");
                                return 0;
                            }
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }

                    int kalan = DuzMetinKalanSayisi(baglanti);

                    Console.WriteLine();
                    Console.WriteLine("Geçiş tamamlandı. Düz metin şifresi kalan satır: " + kalan +
                                      (kalan > 0 ? " (boş şifreli satırlar; giriş yapamazlar)" : ""));
                    return 0;
                }
            }
            catch (Exception ex)
            {
                // Hata mesajında şifre bulunmaz (değerler parametre olarak gönderilir).
                Console.WriteLine();
                Console.WriteLine("HATA: işlem geri alındı, hiçbir satır değişmedi.");
                Console.WriteLine(ex.GetType().Name + ": " + ex.Message);
                return 3;
            }
        }

        private sealed class Sonuc
        {
            public int Toplam;
            public int Yeni;
            public int Yenilenen;
            public int Bos;
            public int ZatenHashli;
        }

        private sealed class Satir
        {
            public int PersonelId;
            public string Sifre;
            public bool HashVardi;
        }

        private static bool KolonlarVarMi(SqlConnection baglanti)
        {
            const string sorgu = @"
                SELECT
                    CASE WHEN COL_LENGTH(N'dbo.personel', N'sifre_hash') IS NOT NULL
                          AND COL_LENGTH(N'dbo.personel', N'sifre_tuz') IS NOT NULL
                          AND COL_LENGTH(N'dbo.personel', N'sifre_iterasyon') IS NOT NULL
                         THEN 1 ELSE 0 END";

            using (SqlCommand komut = new SqlCommand(sorgu, baglanti))
            {
                return Convert.ToInt32(komut.ExecuteScalar()) == 1;
            }
        }

        private static Sonuc Gecir(SqlConnection baglanti, SqlTransaction tx, bool yaz)
        {
            Sonuc sonuc = new Sonuc();
            List<Satir> satirlar = new List<Satir>();

            const string okuSorgu = @"
                SELECT personel_id, sifre, sifre_hash
                FROM dbo.personel WITH (UPDLOCK, HOLDLOCK)";

            using (SqlCommand komut = new SqlCommand(okuSorgu, baglanti, tx))
            using (SqlDataReader okuyucu = komut.ExecuteReader())
            {
                while (okuyucu.Read())
                {
                    bool hashVar = okuyucu["sifre_hash"] != DBNull.Value;

                    if (okuyucu["sifre"] == DBNull.Value)
                    {
                        if (hashVar)
                        {
                            sonuc.ZatenHashli++;
                        }

                        continue;
                    }

                    satirlar.Add(new Satir
                    {
                        PersonelId = Convert.ToInt32(okuyucu["personel_id"]),
                        Sifre = (string)okuyucu["sifre"],
                        HashVardi = hashVar
                    });
                }
            }

            const string yazSorgu = @"
                UPDATE dbo.personel
                SET
                    sifre_hash = @hash,
                    sifre_tuz = @tuz,
                    sifre_iterasyon = @iterasyon,
                    sifre = NULL
                WHERE personel_id = @personelId
                  AND sifre IS NOT NULL";

            foreach (Satir satir in satirlar)
            {
                sonuc.Toplam++;

                // Uygulama boş/boşluk şifreyle girişe izin vermez;
                // bu satırlar hash'lenmez, olduğu gibi bırakılır.
                if (string.IsNullOrWhiteSpace(satir.Sifre))
                {
                    sonuc.Bos++;
                    continue;
                }

                if (satir.HashVardi)
                {
                    sonuc.Yenilenen++;
                }
                else
                {
                    sonuc.Yeni++;
                }

                if (!yaz)
                {
                    continue;
                }

                byte[] tuz = SifreHasher.TuzUret();
                byte[] hash = SifreHasher.HashHesapla(satir.Sifre, tuz, SifreHasher.Iterasyon);

                // Yazmadan önce, uygulamanın kullanacağı doğrulama ile kontrol et.
                if (!SifreHasher.Dogrula(satir.Sifre, hash, tuz, SifreHasher.Iterasyon))
                {
                    throw new InvalidOperationException(
                        "Hash doğrulaması başarısız (personel_id " + satir.PersonelId + ").");
                }

                using (SqlCommand komut = new SqlCommand(yazSorgu, baglanti, tx))
                {
                    komut.Parameters.Add("@hash", SqlDbType.VarBinary, SifreHasher.HashUzunlugu).Value = hash;
                    komut.Parameters.Add("@tuz", SqlDbType.VarBinary, SifreHasher.TuzUzunlugu).Value = tuz;
                    komut.Parameters.Add("@iterasyon", SqlDbType.Int).Value = SifreHasher.Iterasyon;
                    komut.Parameters.Add("@personelId", SqlDbType.Int).Value = satir.PersonelId;

                    if (komut.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException(
                            "Beklenmeyen güncelleme sonucu (personel_id " + satir.PersonelId + ").");
                    }
                }

                satir.Sifre = null;
            }

            return sonuc;
        }

        private static int DuzMetinKalanSayisi(SqlConnection baglanti)
        {
            using (SqlCommand komut = new SqlCommand(
                "SELECT COUNT(*) FROM dbo.personel WHERE sifre IS NOT NULL", baglanti))
            {
                return Convert.ToInt32(komut.ExecuteScalar());
            }
        }
    }
}
