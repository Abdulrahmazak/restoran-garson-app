using System;
using System.Globalization;
using System.Text;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // PERSONEL KURALLARI (veritabanı kullanmaz)
    // =========================================================
    // Giriş doğrulamaları ve yönetici koruma kuralı burada, saf
    // fonksiyonlar olarak durur; PersonelIslemleri bunları
    // transaction içinde, kilitli veriyle çağırır.
    //
    // Sınırlar personel tablosuyla aynıdır:
    //   ad_soyad      NVARCHAR(100) NOT NULL
    //   kullanici_adi NVARCHAR(50)  NOT NULL, benzersiz
    //                 (uygulama 3-30 ASCII karakterle sınırlar)
    //   rol           CK_personel_rol (Roller.Tumu)
    // =========================================================

    public static class PersonelKurallari
    {
        public const int AdSoyadAzamiUzunluk = 100;

        public const int KullaniciAdiAsgariUzunluk = 3;

        public const int KullaniciAdiAzamiUzunluk = 30;

        public const int SifreAsgariUzunluk = 8;

        public const int SifreAzamiUzunluk = 128;

        // -------------------------------------------------
        // AD SOYAD
        // -------------------------------------------------
        // Geçerliyse kırpılmış hâlini, değilse null döner.

        public static string AdSoyadDogrula(
            string girilen,
            out string hata)
        {
            string ad = (girilen ?? "").Trim();

            if (ad.Length == 0)
            {
                hata = "Ad soyad boş bırakılamaz.";

                return null;
            }

            if (ad.Length > AdSoyadAzamiUzunluk)
            {
                hata = "Ad soyad en çok " + AdSoyadAzamiUzunluk +
                       " karakter olabilir.";

                return null;
            }

            hata = "";

            return ad;
        }

        // -------------------------------------------------
        // KULLANICI ADI
        // -------------------------------------------------
        // Yalnızca a-z, 0-9, nokta ve alt çizgi; 3-30 karakter.
        // ASCII büyük harfler (A-Z) küçültülür. Türkçe harfler
        // otomatik çevrilmez, reddedilir: ı/i dönüşümü kültüre
        // göre değiştiği için kullanıcıya sürpriz olmasın.
        // Geçerliyse kaydedilecek hâlini, değilse null döner.

        public static string KullaniciAdiDogrula(
            string girilen,
            out string hata)
        {
            string ad = (girilen ?? "").Trim();

            StringBuilder sonuc =
                new StringBuilder(ad.Length);

            foreach (char c in ad)
            {
                if (c >= 'A' && c <= 'Z')
                {
                    sonuc.Append((char)(c - 'A' + 'a'));
                }
                else if ((c >= 'a' && c <= 'z') ||
                         (c >= '0' && c <= '9') ||
                         c == '.' ||
                         c == '_')
                {
                    sonuc.Append(c);
                }
                else if ("çğıöşüÇĞİÖŞÜ".IndexOf(c) >= 0)
                {
                    hata = "Kullanıcı adında Türkçe karakter " +
                           "kullanılamaz (ç→c, ğ→g, ı→i, ö→o, ş→s, ü→u).";

                    return null;
                }
                else
                {
                    hata = "Kullanıcı adında yalnızca a-z, 0-9, " +
                           "nokta (.) ve alt çizgi (_) kullanılabilir.";

                    return null;
                }
            }

            if (sonuc.Length < KullaniciAdiAsgariUzunluk ||
                sonuc.Length > KullaniciAdiAzamiUzunluk)
            {
                hata = "Kullanıcı adı " + KullaniciAdiAsgariUzunluk +
                       "-" + KullaniciAdiAzamiUzunluk +
                       " karakter olmalıdır.";

                return null;
            }

            hata = "";

            return sonuc.ToString();
        }

        // -------------------------------------------------
        // KULLANICI ADI KATLAMA (benzersizlik karşılaştırması)
        // -------------------------------------------------
        // Veritabanı Turkish_CI_AI: büyük/küçük harfe ve harf
        // işaretlerine duyarsız. Uygulamadaki kontrol de aynı
        // şekilde davranır: "Şükrü" = "sukru", "ALI" = "ali",
        // "ılık" = "ilik". Eski (Türkçe karakterli) kullanıcı
        // adlarıyla çakışmayı da böylece yakalar.

        public static string KullaniciAdiKatla(
            string ad)
        {
            string ayrik =
                (ad ?? "").Normalize(NormalizationForm.FormD);

            StringBuilder sonuc =
                new StringBuilder(ayrik.Length);

            foreach (char c in ayrik)
            {
                // İşaretler (nokta, çengel, kesme, iki nokta) atılır:
                // İ -> I, ş -> s, ğ -> g, ç -> c, ö -> o, ü -> u.
                if (CharUnicodeInfo.GetUnicodeCategory(c) ==
                    UnicodeCategory.NonSpacingMark)
                {
                    continue;
                }

                // Noktasız ı ayrışmaz; elle i yapılır.
                char harf = c == 'ı' ? 'i' : c;

                sonuc.Append(char.ToLowerInvariant(harf));
            }

            return sonuc.ToString();
        }

        // -------------------------------------------------
        // ŞİFRE
        // -------------------------------------------------
        // En az 8, en çok 128 karakter; yalnızca boşluk olamaz
        // (giriş ekranı böyle bir şifreyi kabul etmez); tekrar
        // birebir aynı olmalı. Şifre kırpılmaz ve hata metnine
        // asla yazılmaz.

        public static bool SifreDogrula(
            string sifre,
            string tekrar,
            out string hata)
        {
            if (string.IsNullOrWhiteSpace(sifre))
            {
                hata = "Şifre boş veya yalnızca boşluk olamaz.";

                return false;
            }

            if (sifre.Length < SifreAsgariUzunluk)
            {
                hata = "Şifre en az " + SifreAsgariUzunluk +
                       " karakter olmalıdır.";

                return false;
            }

            if (sifre.Length > SifreAzamiUzunluk)
            {
                hata = "Şifre en çok " + SifreAzamiUzunluk +
                       " karakter olabilir.";

                return false;
            }

            if (!string.Equals(sifre, tekrar, StringComparison.Ordinal))
            {
                hata = "Şifre ile şifre tekrarı aynı değil.";

                return false;
            }

            hata = "";

            return true;
        }

        // -------------------------------------------------
        // SONUÇ MESAJI (ekranda gösterilen metin)
        // -------------------------------------------------

        public static string SonucMesaji(
            PersonelSonucu sonuc)
        {
            switch (sonuc)
            {
                case PersonelSonucu.Basarili:
                    return "İşlem tamamlandı.";

                case PersonelSonucu.Yetkisiz:
                    return "Bu işlem için yetkiniz yok. Yönetici rolünüz " +
                           "veya hesabınızın durumu değişmiş olabilir.";

                case PersonelSonucu.PersonelBulunamadi:
                    return "Personel bulunamadı. Listeyi yenileyin.";

                case PersonelSonucu.KullaniciAdiAlinmis:
                    return "Bu kullanıcı adı alınmış. Başka bir " +
                           "kullanıcı adı seçin.";

                case PersonelSonucu.KendiHesabi:
                    return "Kendi hesabınızı pasife alamaz, rolünüzü " +
                           "düşüremez ve şifrenizi buradan sıfırlayamazsınız. " +
                           "Kendi şifreniz için ana sayfadaki \"Şifremi " +
                           "Değiştir\" düğmesini kullanın.";

                case PersonelSonucu.SonAktifYonetici:
                    return "Sistemdeki son aktif yönetici pasife alınamaz " +
                           "ve rolü düşürülemez. Önce başka bir personeli " +
                           "aktif yönetici yapın.";

                case PersonelSonucu.EskiSifreHatali:
                    return "Mevcut şifre hatalı.";

                case PersonelSonucu.Cakisma:
                    return "İşlem başka bir değişiklikle çakıştı. " +
                           "Lütfen tekrar deneyin.";

                default:
                    return "İşlem tamamlanamadı.";
            }
        }

        // -------------------------------------------------
        // YÖNETİCİ KORUMA KURALI
        // -------------------------------------------------
        // Bir personelin aktifliği veya rolü değişirken:
        //   - Hedef şu an aktif yöneticiyse ve değişiklikten sonra
        //     aktif yönetici olmayacaksa ("yöneticiliği kaybediyor"):
        //       * hedef işlemi yapan kişinin kendisiyse -> KendiHesabi
        //       * başka aktif yönetici kalmıyorsa     -> SonAktifYonetici
        //   - Kendini pasife alma her durumda -> KendiHesabi
        // digerAktifYoneticiSayisi: hedef dışındaki aktif yöneticiler.

        public static PersonelSonucu DegisiklikIzinliMi(
            int islemYapanId,
            int hedefId,
            bool hedefSuAnAktifYonetici,
            bool yeniAktif,
            string yeniRol,
            int digerAktifYoneticiSayisi)
        {
            bool kendisi =
                islemYapanId == hedefId;

            if (kendisi && !yeniAktif)
            {
                return PersonelSonucu.KendiHesabi;
            }

            bool yoneticiligiKaybediyor =
                hedefSuAnAktifYonetici &&
                !(yeniAktif && yeniRol == Roller.Yonetici);

            if (yoneticiligiKaybediyor)
            {
                if (kendisi)
                {
                    return PersonelSonucu.KendiHesabi;
                }

                if (digerAktifYoneticiSayisi <= 0)
                {
                    return PersonelSonucu.SonAktifYonetici;
                }
            }

            return PersonelSonucu.Basarili;
        }
    }

    // =========================================================
    // PERSONEL İŞLEM SONUCU
    // =========================================================

    public enum PersonelSonucu
    {
        Basarili,

        // İşlemi yapan artık aktif yönetici değil (veya oturum yok).
        Yetkisiz,

        PersonelBulunamadi,

        KullaniciAdiAlinmis,

        // Kendi hesabını pasife alma / rolünü düşürme /
        // kendi şifresini yönetici ekranından sıfırlama.
        KendiHesabi,

        SonAktifYonetici,

        EskiSifreHatali,

        // Kilitlenme (deadlock) veya kayıt bu arada değişti.
        Cakisma
    }
}
