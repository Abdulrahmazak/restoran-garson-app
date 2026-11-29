using System;
using System.Collections.Generic;
using System.Globalization;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // ÖDEME HESAPLARI
    // =========================================================
    // Kurallar:
    //  - Fiyatlar KDV dahildir; uygulama KDV hesaplamaz.
    //  - Tüm hesaplar decimal ile yapılır.
    //  - Yuvarlama: 2 hane, MidpointRounding.AwayFromZero.
    // =========================================================

    public static class OdemeHesaplayici
    {
        public const decimal AzamiAlinanTutar = 1000000m;

        public static decimal Yuvarla(decimal tutar)
        {
            return Math.Round(
                tutar,
                2,
                MidpointRounding.AwayFromZero);
        }

        // Sipariş tutarlarını toplar (her kalem ve sonuç 2 haneye yuvarlanır).
        public static decimal ToplamHesapla(
            IEnumerable<decimal> kalemler)
        {
            decimal toplam = 0m;

            if (kalemler == null)
            {
                return toplam;
            }

            foreach (decimal kalem in kalemler)
            {
                toplam += Yuvarla(kalem);
            }

            return Yuvarla(toplam);
        }

        public static decimal ParaUstuHesapla(
            decimal toplam,
            decimal alinanTutar)
        {
            return Yuvarla(
                Yuvarla(alinanTutar) - Yuvarla(toplam));
        }

        // =====================================================
        // ALINAN TUTAR GİRİŞİ
        // =====================================================
        // FiyatYardimcisi ile aynı kurallar: nokta veya virgül
        // ondalık ayırıcı, en fazla 2 kuruş hanesi, binlik ayırıcı
        // yok, kültürden bağımsız.

        public static bool AlinanTutarCozumle(
            string girilen,
            out decimal tutar,
            out string hataMesaji)
        {
            tutar = 0m;
            hataMesaji = "";

            string metin =
                (girilen ?? "").Trim();

            if (metin.Length == 0)
            {
                hataMesaji =
                    "Lütfen alınan tutarı giriniz.";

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
                        "Alınan tutar yalnızca rakam ve tek bir ondalık " +
                        "ayırıcı (nokta veya virgül) içerebilir. Örnek: 150,50";

                    return false;
                }
            }

            if (ayiriciSayisi > 1)
            {
                hataMesaji =
                    "Alınan tutarda yalnızca bir ondalık ayırıcı olabilir. " +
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
                        "Alınan tutar geçersiz. Ayırıcıdan önce en az bir, " +
                        "sonra 1 veya 2 hane olmalıdır. Örnek: 150,50";

                    return false;
                }
            }

            decimal sonuc;

            if (!decimal.TryParse(
                    metin.Replace(',', '.'),
                    NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture,
                    out sonuc))
            {
                hataMesaji =
                    "Lütfen geçerli bir tutar giriniz.";

                return false;
            }

            if (sonuc <= 0m)
            {
                hataMesaji =
                    "Alınan tutar 0'dan büyük olmalıdır.";

                return false;
            }

            if (sonuc > AzamiAlinanTutar)
            {
                hataMesaji =
                    "Alınan tutar çok büyük, lütfen kontrol edin.";

                return false;
            }

            tutar = sonuc;

            return true;
        }

        // Ekranda göstermek için: 1234,50 ₺ (kültürden bağımsız, tr-TR biçimi).
        public static string TutarYazisi(decimal tutar)
        {
            return Yuvarla(tutar).ToString(
                "N2",
                CultureInfo.GetCultureInfo("tr-TR")) + " ₺";
        }
    }
}
