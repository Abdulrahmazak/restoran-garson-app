using System;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // ROLLER
    // =========================================================
    // Değerler veritabanındaki CK_personel_rol kısıtıyla aynıdır:
    // 'garson', 'yonetici', 'kasiyer', 'mutfak'.
    // Masaüstü uygulamasına sadece garson ve yönetici giriş yapabilir.
    // =========================================================

    public static class Roller
    {
        public const string Garson = "garson";

        public const string Yonetici = "yonetici";

        public const string Kasiyer = "kasiyer";

        public const string Mutfak = "mutfak";

        // CK_personel_rol kısıtındaki değerlerin tamamı, ekranda
        // gösterilecek sırayla.
        public static readonly string[] Tumu =
        {
            Garson,
            Yonetici,
            Kasiyer,
            Mutfak
        };

        public static bool GirisYapabilir(string rol)
        {
            return rol == Garson || rol == Yonetici;
        }

        public static bool GecerliMi(string rol)
        {
            return Array.IndexOf(Tumu, rol) >= 0;
        }

        // Yalnızca ekranda gösterilen ad; veritabanına yazılmaz.
        public static string GorunenAd(string rol)
        {
            switch (rol)
            {
                case Garson:
                    return "Garson";

                case Yonetici:
                    return "Yönetici";

                case Kasiyer:
                    return "Kasiyer";

                case Mutfak:
                    return "Mutfak";

                default:
                    return rol ?? "";
            }
        }
    }

    // =========================================================
    // GİRİŞ YAPAN PERSONEL
    // =========================================================
    // Başarılı girişten sonra Program.Main tarafından bir kez
    // doldurulur. Yetki kontrolleri (ör. Ürün Yönetimi) buradan okur;
    // böylece bir form hangi yoldan açılırsa açılsın aynı bilgiyi görür.
    // =========================================================

    public static class Oturum
    {
        public static int PersonelId { get; private set; }

        public static string AdSoyad { get; private set; } = "";

        public static string Rol { get; private set; } = "";

        public static bool Acik
        {
            get { return PersonelId > 0; }
        }

        public static bool YoneticiMi
        {
            get { return Acik && Rol == Roller.Yonetici; }
        }

        public static void Baslat(
            int personelId,
            string adSoyad,
            string rol)
        {
            if (Acik)
            {
                throw new InvalidOperationException(
                    "Oturum zaten başlatılmış.");
            }

            if (personelId <= 0 || !Roller.GirisYapabilir(rol))
            {
                throw new ArgumentException(
                    "Geçersiz personel veya rol.");
            }

            PersonelId = personelId;
            AdSoyad = adSoyad ?? "";
            Rol = rol;
        }
    }

    // =========================================================
    // YETKİ KONTROLÜ
    // =========================================================

    public static class Yetki
    {
        // Yönetici değilse uyarı gösterir ve false döner.
        // Ürün Yönetimi formları açılırken çağrılır; böylece form
        // Dashboard düğmesi dışında bir yoldan açılsa da korunur.
        public static bool YoneticiMiKontrolEt(
            System.Windows.Forms.IWin32Window sahip)
        {
            if (Oturum.YoneticiMi)
            {
                return true;
            }

            System.Windows.Forms.MessageBox.Show(
                sahip,
                "Bu ekran yalnızca yönetici rolüne açıktır.",
                "Yetkisiz Erişim",
                System.Windows.Forms.MessageBoxButtons.OK,
                System.Windows.Forms.MessageBoxIcon.Warning);

            return false;
        }
    }
}
