using System;
using System.Windows.Forms;
using RestoranGarsonApp.Yardimcilar;

namespace RestoranGarsonApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Uygulamanın yaşam döngüsü tek yerden yönetilir:
            // 1) Giriş formu modal açılır; başarılı girişte OK döner.
            //    X ile kapatılırsa (Cancel) uygulama hiç başlamadan biter.
            // 2) Giriş formu tamamen kapatılıp atılır (gizli form kalmaz).
            // 3) Dashboard ana form olarak çalışır; nasıl kapatılırsa
            //    kapatılsın (X, Alt+F4, Çıkış düğmesi, görev çubuğu)
            //    Application.Run döner ve süreç sona erer.
            int personelId;
            string adSoyad;

            using (Form1 giris = new Form1())
            {
                if (giris.ShowDialog() != DialogResult.OK)
                {
                    return;
                }

                personelId = giris.GirisYapanPersonelId;
                adSoyad = giris.GirisYapanAdSoyad;

                // Rol dahil giriş bilgisi tek yerde tutulur;
                // yetki kontrolleri Oturum'dan okur.
                Oturum.Baslat(
                    personelId,
                    adSoyad,
                    giris.GirisYapanRol);
            }

            Application.Run(new DashboardFrm(personelId, adSoyad));
        }
    }
}
