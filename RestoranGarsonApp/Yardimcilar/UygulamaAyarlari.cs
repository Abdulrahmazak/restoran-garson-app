using System;
using System.Configuration;
using System.IO;
using System.Windows.Forms;

namespace RestoranGarsonApp.Yardimcilar
{
    // =========================================================
    // UYGULAMA AYARLARI
    // =========================================================
    // appSettings değerleri yalnızca bu sınıftan okunur.
    //
    // Bilgisayara özel değerler (ör. web projesinin resim klasörü)
    // git'e girmeyen App.Local.config dosyasına yazılır. App.config
    // bu dosyayı <appSettings file="App.Local.config"> ile birleştirir.
    // Dosya yoksa .NET onu yok sayar: uygulama yine açılır, ayar boş
    // sayılır. Kurulum adımları README'dedir.
    // =========================================================

    public static class UygulamaAyarlari
    {
        public const string WebResimKlasoruAnahtari = "WebResimKlasoru";

        private const string KurulumNotu =
            "\n\nRestoranGarsonApp klasöründeki App.Local.config dosyasında " +
            "\"" + WebResimKlasoruAnahtari + "\" değerini kontrol edin " +
            "(kurulum adımları README dosyasındadır).";

        // Garson uygulamasının kendi resim klasörü (exe'nin yanında)
        public static string GarsonResimKlasoru =>
            Path.Combine(
                Application.StartupPath,
                "UrunResimleri");

        // -----------------------------------------------------
        // WEB (QR) PROJESİNİN RESİM KLASÖRÜ
        // -----------------------------------------------------
        // Ayar boşsa, tam yol değilse, geçersizse ya da klasör yoksa
        // false döner ve kullanıcıya gösterilecek Türkçe mesajı verir.
        // Klasörü oluşturmaz; hiçbir durumda exception atmaz.

        public static bool WebResimKlasorunuAl(
            out string klasor,
            out string hataMesaji)
        {
            klasor = "";
            hataMesaji = "";

            string deger;

            try
            {
                deger =
                    ConfigurationManager.AppSettings[
                        WebResimKlasoruAnahtari];
            }
            catch (ConfigurationErrorsException ex)
            {
                hataMesaji =
                    "Uygulama ayarları okunamadı:\n\n" +
                    ex.Message +
                    KurulumNotu;

                return false;
            }

            if (string.IsNullOrWhiteSpace(deger))
            {
                hataMesaji =
                    "Web resim klasörü ayarlanmamış." +
                    KurulumNotu;

                return false;
            }

            deger = deger.Trim();

            string tamYol;

            try
            {
                if (!TamYolMu(deger))
                {
                    hataMesaji =
                        "Web resim klasörü tam yol olarak yazılmamış:\n\n" +
                        deger +
                        KurulumNotu;

                    return false;
                }

                tamYol = Path.GetFullPath(deger);
            }
            catch (Exception ex) when (
                ex is ArgumentException ||
                ex is NotSupportedException ||
                ex is PathTooLongException ||
                ex is System.Security.SecurityException)
            {
                hataMesaji =
                    "Web resim klasörü yolu geçersiz:\n\n" +
                    deger +
                    KurulumNotu;

                return false;
            }

            if (!Directory.Exists(tamYol))
            {
                hataMesaji =
                    "Web resim klasörü bulunamadı:\n\n" +
                    tamYol +
                    KurulumNotu;

                return false;
            }

            klasor = tamYol;

            return true;
        }

        // "C:\..." ya da "\\sunucu\paylasim\..." biçimi kabul edilir.
        // "klasor\alt", "\klasor" ya da "C:klasor" gibi çalışma
        // klasörüne göre çözülen yollar kabul edilmez.
        private static bool TamYolMu(string yol)
        {
            string kok = Path.GetPathRoot(yol);

            if (string.IsNullOrEmpty(kok))
                return false;

            if (kok.StartsWith(@"\\", StringComparison.Ordinal) ||
                kok.StartsWith("//", StringComparison.Ordinal))
                return true;

            return kok.Length >= 3 &&
                   kok[1] == ':' &&
                   (kok[2] == '\\' || kok[2] == '/');
        }
    }
}
