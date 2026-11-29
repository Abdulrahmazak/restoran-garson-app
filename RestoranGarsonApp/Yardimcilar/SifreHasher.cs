using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // ŞİFRE HASH'LEME (PBKDF2)
    // =========================================================
    //  - Algoritma: PBKDF2 / Rfc2898DeriveBytes, HMAC-SHA256
    //    (.NET Framework 4.7.2'nin kendi sınıfı, ek paket yok).
    //  - Her kullanıcıya özel 16 baytlık kriptografik rastgele tuz.
    //  - Hash uzunluğu 32 bayt.
    //  - İterasyon sayısı kayıtla birlikte saklanır; ileride artırılırsa
    //    eski kayıtlar kendi iterasyon sayılarıyla doğrulanmaya devam eder.
    //  - Doğrulama sabit zamanlı karşılaştırma ile yapılır.
    //
    // Bu dosya tek seferlik geçiş aracında da (Araclar/SifreGecisAraci)
    // aynen derlenir; iki tarafın aynı algoritmayı kullanması bu yüzden
    // garantidir.
    // =========================================================

    public static class SifreHasher
    {
        public const int TuzUzunlugu = 16;

        public const int HashUzunlugu = 32;

        public const int Iterasyon = 210000;

        public const int AsgariIterasyon = 100000;

        // Kullanıcı bulunamadığında da aynı süre harcansın diye
        // kullanılan sabit tuz (gizli değildir, sadece zamanlama içindir).
        private static readonly byte[] SahteTuz =
            new byte[TuzUzunlugu];

        public static byte[] TuzUret()
        {
            byte[] tuz = new byte[TuzUzunlugu];

            using (RandomNumberGenerator rng =
                RandomNumberGenerator.Create())
            {
                rng.GetBytes(tuz);
            }

            return tuz;
        }

        public static byte[] HashHesapla(
            string sifre,
            byte[] tuz,
            int iterasyon)
        {
            if (sifre == null)
            {
                throw new ArgumentNullException(nameof(sifre));
            }

            if (tuz == null || tuz.Length != TuzUzunlugu)
            {
                throw new ArgumentException(
                    "Tuz " + TuzUzunlugu + " bayt olmalıdır.",
                    nameof(tuz));
            }

            if (iterasyon < AsgariIterasyon)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(iterasyon),
                    "İterasyon en az " + AsgariIterasyon + " olmalıdır.");
            }

            using (Rfc2898DeriveBytes pbkdf2 =
                new Rfc2898DeriveBytes(
                    sifre,
                    tuz,
                    iterasyon,
                    HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashUzunlugu);
            }
        }

        // Girilen şifre kayıtlı hash ile eşleşiyor mu?
        // Kayıt eksik veya bozuksa false döner (hata fırlatmaz).
        public static bool Dogrula(
            string sifre,
            byte[] kayitliHash,
            byte[] tuz,
            int iterasyon)
        {
            if (sifre == null ||
                kayitliHash == null ||
                kayitliHash.Length != HashUzunlugu ||
                tuz == null ||
                tuz.Length != TuzUzunlugu ||
                iterasyon < AsgariIterasyon)
            {
                SahteDogrula(sifre);

                return false;
            }

            byte[] hesaplanan =
                HashHesapla(sifre, tuz, iterasyon);

            return SabitZamanliEsit(
                hesaplanan,
                kayitliHash);
        }

        // Kullanıcı bulunamadığında çağrılır: gerçek doğrulama ile
        // yaklaşık aynı süreyi harcar, böylece yanıt süresinden
        // kullanıcı adının var olup olmadığı anlaşılmaz.
        public static void SahteDogrula(string sifre)
        {
            HashHesapla(
                sifre ?? "",
                SahteTuz,
                Iterasyon);
        }

        // Sabit zamanlı karşılaştırma: ilk farklı baytta erken
        // çıkmaz, tüm baytları dolaşır. Uzunluk gizli bir bilgi
        // olmadığı için (hash hep 32 bayt) uzunluk farkında hemen döner.
        [MethodImpl(
            MethodImplOptions.NoInlining |
            MethodImplOptions.NoOptimization)]
        public static bool SabitZamanliEsit(
            byte[] a,
            byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int fark = 0;

            for (int i = 0; i < a.Length; i++)
            {
                fark |= a[i] ^ b[i];
            }

            return fark == 0;
        }
    }
}
