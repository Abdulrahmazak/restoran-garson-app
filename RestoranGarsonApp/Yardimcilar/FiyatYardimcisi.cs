using System.Globalization;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // FİYAT GİRİŞİ AYRIŞTIRMA
    // =========================================================
    // Kurallar:
    //  - Ondalık ayırıcı olarak hem nokta hem virgül kabul edilir:
    //    "12.50" ve "12,50" ikisi de 12,50 olur.
    //  - En fazla bir ayırıcı ve en fazla 2 kuruş hanesi olabilir.
    //  - Binlik ayırıcı kabul edilmez ("1.250,00" reddedilir),
    //    çünkü "1.250" hem 1,25 hem 1250 anlamına gelebilir.
    //  - Fiyat 0'dan büyük ve AzamiFiyat'tan küçük/eşit olmalıdır.
    //  - Bilgisayarın kültür ayarından bağımsız çalışır.
    // =========================================================

    public static class FiyatYardimcisi
    {
        public const decimal AzamiFiyat = 100000m;

        public static bool FiyatCozumle(
            string girilen,
            out decimal fiyat,
            out string hataMesaji)
        {
            fiyat = 0;
            hataMesaji = "";

            string metin =
                (girilen ?? "").Trim();

            if (metin.Length == 0)
            {
                hataMesaji =
                    "Lütfen fiyat giriniz.";

                return false;
            }

            int ayiriciSayisi = 0;
            int ayiriciKonumu = -1;

            for (int i = 0; i < metin.Length; i++)
            {
                char c = metin[i];

                if (c == '.' || c == ',')
                {
                    ayiriciSayisi++;
                    ayiriciKonumu = i;
                }
                else if (c < '0' || c > '9')
                {
                    hataMesaji =
                        "Fiyat yalnızca rakam ve tek bir ondalık ayırıcı " +
                        "(nokta veya virgül) içerebilir. Örnek: 12,50";

                    return false;
                }
            }

            if (ayiriciSayisi > 1)
            {
                hataMesaji =
                    "Fiyatta yalnızca bir ondalık ayırıcı olabilir. " +
                    "Binlik ayırıcı kullanmayın. Örnek: 1250,50";

                return false;
            }

            if (ayiriciSayisi == 1)
            {
                int kurusHanesi =
                    metin.Length - ayiriciKonumu - 1;

                if (ayiriciKonumu == 0 ||
                    kurusHanesi == 0 ||
                    kurusHanesi > 2)
                {
                    hataMesaji =
                        "Fiyat geçersiz. Ayırıcıdan önce en az bir, " +
                        "sonra 1 veya 2 hane olmalıdır. Örnek: 12,50";

                    return false;
                }
            }

            string normal =
                metin.Replace(',', '.');

            decimal sonuc;

            if (!decimal.TryParse(
                    normal,
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out sonuc))
            {
                hataMesaji =
                    "Lütfen geçerli bir fiyat giriniz.";

                return false;
            }

            if (sonuc <= 0)
            {
                hataMesaji =
                    "Fiyat 0'dan büyük olmalıdır.";

                return false;
            }

            if (sonuc > AzamiFiyat)
            {
                hataMesaji =
                    "Fiyat en fazla " +
                    AzamiFiyat.ToString("N0", CultureInfo.GetCultureInfo("tr-TR")) +
                    " ₺ olabilir.";

                return false;
            }

            fiyat = sonuc;

            return true;
        }
    }
}
