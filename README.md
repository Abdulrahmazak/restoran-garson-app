# RestoranGarsonApp — Maison Doré

Maison Doré restoranı için garson ve yönetici masaüstü uygulaması (C# WinForms, .NET Framework 4.7.2).

Uygulama, web QR sipariş uygulamasıyla (**RestoranProjesi**, ayrı bir depoda) aynı SQL Server veritabanını kullanır. Müşterinin QR ile verdiği siparişler `kaynak = 'qr'` ve `durum = 'onay_bekliyor'` olarak gelir. Garson bu siparişi masaüstünden **onaylar** (`bekliyor`) ya da bir neden seçerek **reddeder** (`iptal`).

## Özellikler

- **Masalar:** Boş masa, müşteri sayısı girilerek açılır (masa `dolu` olur, `aktif` bir oturum açılır). Bir masada aynı anda yalnızca bir aktif oturum bulunabilir. `rezerve` durumundaki masa uygulamadan açılamaz.
- **Sipariş alma:** Kategori ve ürün seçilir, sepet oluşturulur, not eklenebilir. Garsonun girdiği sipariş `bekliyor` durumunda başlar.
- **Sipariş durumları:** `onay_bekliyor` (yalnızca QR) → `bekliyor` → `hazirlaniyor` → `hazir` → `servis_edildi`. Hesap kapanınca durum `odendi`, iptal edilince `iptal` olur. Durum değişikliği, sipariş beklenen önceki durumdaysa yapılır.
- **QR sipariş onayı/reddi:** Yalnızca masa oturumu hâlâ aktifse yapılır. Ret de bir iptaldir: neden, reddeden personel ve tarih kaydedilir.
- **Hesap ve ödeme:** Açık siparişi (`onay_bekliyor`, `bekliyor`, `hazirlaniyor`, `hazir`) olan hesap kapatılamaz; önce tamamlanmalı veya iptal edilmelidir. Hesaba yalnızca onaylanmış siparişler girer. Fiyatlar KDV dahildir. Şu an yalnızca **nakit** ödeme vardır: alınan tutar girilir, para üstü hesaplanır ve ödeme `odemeler` tablosuna yazılır. Masa boşaltma, ödeme kaydı ve sipariş durumları tek transaction içinde güncellenir.
- **Sipariş iptali:** İptal için neden seçmek zorunludur.
  - **Garson:** `onay_bekliyor` ve `bekliyor` durumundaki siparişleri iptal edebilir.
  - **Yönetici:** Bunlara ek olarak `hazirlaniyor`, `hazir` ve `servis_edildi` durumundakileri de iptal edebilir.
  - `odendi` ve `iptal` durumundaki siparişleri kimse iptal edemez.
- **Ürün yönetimi (yönetici):** Ürün eklenir ve güncellenir; ürün resmi de eklenebilir. "Menüden kaldırma" ürünü silmez, `urunler.aktif = 0` yapar. Ürün, Güncelle ekranındaki "Aktif" kutusuyla menüye geri alınır.
- **Personel yönetimi (yönetici):** Personel listelenir, eklenir, ad soyadı ve rolü düzenlenir, pasife alınır veya yeniden aktif edilir, şifresi sıfırlanır.
  - Gerçek silme yoktur; pasif personel giriş yapamaz.
  - Son aktif yönetici pasife alınamaz ve rolü düşürülemez.
  - Şifreleri yalnızca yönetici değiştirir. Yönetici kendi şifresini "Şifremi Değiştir" ile, mevcut şifresini doğrulayarak değiştirir.
- **Roller:** `yonetici` ve `garson` giriş yapabilir. `kasiyer` ve `mutfak` rolleri tanımlıdır ama **şu an giriş yapamaz**.

## Gereksinimler

- Windows
- Visual Studio: `.slnx` çözüm biçimini açabilen bir sürüm, ".NET masaüstü geliştirme" iş yüküyle
- .NET Framework 4.7.2 (Developer Pack / targeting pack)
- SQL Server: veritabanı adı `RestoranProje`, Windows kimlik doğrulaması
- NuGet paketleri (`packages.config`; `packages/` klasörü depoda yok, derlemede geri yüklenir):
  - `Microsoft.Data.SqlClient` 7.0.2
  - `Krypton.Toolkit` 105.26.7.201

## Kurulum

```text
git clone <depo-adresi>
RestoranGarsonApp.slnx dosyasını Visual Studio ile açın
NuGet paketlerini geri yükleyin (Restore NuGet Packages)
RestoranGarsonApp projesini Debug olarak derleyin
RestoranGarsonApp\bin\Debug\RestoranGarsonApp.exe dosyasını çalıştırın
```

**Bağlantı dizesi koda gömülüdür**, `App.config` dosyasında değildir: `RestoranGarsonApp/Data/veritabani.cs` (`Veritabani.connectionString`). Yerel varsayılan SQL Server örneğine (`Server=.`), `RestoranProje` veritabanına Windows kimlik doğrulamasıyla bağlanır. Farklı bir sunucu için bu satırı değiştirip yeniden derlemek gerekir.

### Ürün resim klasörü (yerel ayar)

Ürün resimleri hem uygulamanın `bin\...\UrunResimleri` klasörüne hem de web projesinin `wwwroot\UrunResimleri` klasörüne kopyalanır. Web klasörünün yolu depoda tutulmaz; her bilgisayarda git'e girmeyen yerel bir dosyaya yazılır.

1. `RestoranGarsonApp\App.Local.config.example` dosyasını aynı klasöre `App.Local.config` adıyla kopyalayın.
2. `WebResimKlasoru` değerine web projenizin resim klasörünün tam yolunu yazın, örneğin: `C:\Yol\RestoranProjesi\wwwroot\UrunResimleri`
3. Klasörün var olduğundan emin olun (uygulama bu klasörü oluşturmaz).
4. Projeyi yeniden derleyin (Rebuild). Dosya derlemede `bin\Debug` klasörüne kopyalanır; değeri her değiştirdiğinizde yeniden derleyin.

`App.Local.config` `.gitignore`'dadır; commit etmeyin. Dosya yoksa, değer boşsa ya da klasör bulunamazsa uygulama açılmaya devam eder: resim seçildiğinde bir uyarı gösterir, yeni üründe ürünü resimsiz kaydeder, güncellemede ürünün mevcut resmini korur.

## Veritabanı betikleri (`Database/`)

İlk şema `Database/sema.sql` dosyasındadır: `personel`, `masalar`, `masa_oturumlari`, `siparisler`, `siparis_detay`, `urunler`, `kategoriler` ve `odemeler` tablolarını oluşturur. Diğer betikler, `sema.sql`'den önce kurulmuş eski bir veritabanını güncellemek içindir.

### Yeni makinede veritabanı kurulumu

1. SQL Server'da boş bir `RestoranProje` veritabanı oluşturun (SSMS > New Database veya `CREATE DATABASE RestoranProje;`). Dosya konumu ve ayarlar sunucunun varsayılanı kalabilir.
2. `Database/sema.sql` betiğini bu veritabanında bir kez çalıştırın. Betik 8 tabloyu, indeksleri, varsayılan değerleri, yabancı anahtarları ve CHECK kısıtlarını oluşturur. Veri eklemez. Veritabanı `RestoranProje` değilse veya içinde tablo varsa hiçbir şey yapmadan durur.
3. `sema.sql` aşağıdaki betiklerin değişikliklerini **zaten içerir**; yeni kurulumda çalıştırmanız gerekmez: `odemeler.sql`, `k2_sifre_hash.sql`, `k7_tek_aktif_oturum.sql`, `siparis_iptal.sql` ve web projesindeki `web_istek_kimligi.sql`, `web_indeksler.sql`. Hepsi "yoksa ekle" biçiminde yazıldığı için yanlışlıkla çalıştırılırsa yalnızca "zaten var" mesajı verir, hiçbir şeyi değiştirmez.
4. İlk yönetici: `personel` tablosuna `rol = 'yonetici'` ve `aktif = 1` olan bir satır ekleyin ve `sifre` kolonuna **geçici** bir şifre yazın. Ardından hemen `SifreGecisAraci.exe --onayla` çalıştırın: araç şifreyi hash'ler ve `sifre` kolonundaki düz metni siler (NULL yapar).
   > **Uyarı:** Düz metin şifre veritabanında yalnızca bu iki adım arasında durur; aracı ekledikten hemen sonra çalıştırın ve `sifre` kolonunun NULL olduğunu kontrol edin. Geçici şifreyi hiçbir yere (betik, depo, not) kaydetmeyin ve **ilk girişte "Şifremi Değiştir" ile hemen değiştirin.**
5. Masa (`masalar`) ve kategori (`kategoriler`) tanımları uygulamadan yönetilmediği için bunları veritabanına elle ekleyin. Ürünler uygulamadaki Ürün Yönetimi'nden eklenir.

### Eski veritabanını güncelleme

Ben betikleri **SSMS'te, önce veritabanı yedeği alıp elle** çalıştırıyorum. Her betik tek transaction içinde çalışır ve tekrar çalıştırıldığında zaten yapılmış adımları atlar. Önerilen sıra:

1. `odemeler.sql`: `odemeler` tablosunu oluşturur. Oturum başına bir ödeme yazılır, tutar 0'dan büyük olmalıdır ve yalnızca `nakit` kabul edilir. Bu tablo yokken tutarı 0'dan büyük bir hesap kapatılamaz.
2. `k2_sifre_hash.sql`: `personel` tablosuna `sifre_hash`, `sifre_tuz` ve `sifre_iterasyon` kolonlarını ve bunlar için bir CHECK kısıtını ekler. Eski düz metin `sifre` kolonunu NULL olabilir yapar. **Ardından `SifreGecisAraci` çalıştırılır** (aşağıda).
3. `k7_tek_aktif_oturum.sql`: Aynı masada birden fazla aktif oturum olup olmadığına bakar. Varsa listeler ve durur. Yoksa `masa_oturumlari(masa_id) WHERE durum = 'aktif'` üzerinde filtreli benzersiz indeks oluşturur.
4. `siparis_iptal.sql`: `siparisler` tablosuna `iptal_nedeni`, `iptal_eden_personel_id` (FK → `personel`) ve `iptal_tarihi` kolonlarını ekler. Önce `CK_siparisler_durum` kısıtının `'iptal'` değerini kabul ettiğini doğrular.

Betikler birbirine bağlı değildir; sıra, depoya eklenme sırasıdır. Ancak `k2` ve geçiş aracı ilk girişten önce çalıştırılmış olmalıdır: giriş yalnızca hash'li şifreyle yapılır.

## İlk giriş ve şifreler

İlk yönetici hesabı uygulamadan değil, **veritabanında** oluşturulur. Bu depoda bunu yapan bir betik yoktur. Şifreler PBKDF2 (HMAC-SHA256) ile hash'lenir: her kullanıcıya rastgele bir tuz üretilir, iterasyon sayısı kayıtla birlikte saklanır. Uygulamaya girildikten sonra diğer personel Personel Yönetimi'nden eklenir.

**`Araclar/SifreGecisAraci`**, `personel.sifre` kolonundaki eski düz metin şifreleri hash'e geçiren tek seferlik bir konsol aracıdır. Uygulamayla aynı `SifreHasher.cs` dosyasını derler. `k2_sifre_hash.sql` betiğinden sonra, düz metin şifresi olan satırlar varken çalıştırılır.

```text
SifreGecisAraci.exe              (kuru çalıştırma: yalnızca sayar, hiçbir şey yazmaz)
SifreGecisAraci.exe --onayla     (gerçek geçiş: hash yazılır, sifre kolonu NULL yapılır)
```

Araç ekrana şifre veya kullanıcı adı yazmaz, yalnızca sayıları yazar. Bağlantıyı da kendi koduna gömülü dizeden alır; istenirse `--baglanti=` parametresiyle değiştirilebilir.

## Proje yapısı

```text
RestoranGarsonApp.slnx         Çözüm (uygulama + geçiş aracı)
RestoranGarsonApp/             WinForms uygulaması
  Program.cs                   Giriş formu -> Oturum.Baslat -> Dashboard
  Form1                        Giriş ekranı
  DashboardFrm                 Ana ekran: sayaçlar ve tüm ekranlara geçiş
  FrmMasalar, FrmMasaAc        Masa listesi, masa açma
  FrmSiparis                   Sipariş alma
  FrmAktifSiparisler           Durum değiştirme, iptal
  FrmQrSiparisler              QR onay/ret
  FrmHesap, FrmOdeme           Hesap kapatma, nakit ödeme
  FrmUrun*                     Ürün yönetimi (yönetici)
  FrmPersonel*, FrmSifreBelirle  Personel ve şifre işlemleri
  Data/veritabani.cs           Bağlantı dizesi
  Yardimcilar/
    Oturum.cs                  Roller, giriş yapan personel, Yetki kontrolü
    SifreHasher.cs             PBKDF2 hash ve sabit zamanlı doğrulama
    OdemeHesaplayici.cs        Toplam, para üstü, tutar girişi (decimal)
    FiyatYardimcisi.cs         Kültürden bağımsız fiyat girişi
    SiparisIptali.cs           İptal kuralları ve iptal transaction'ı
    PersonelKurallari.cs       Personel doğrulama kuralları ve sonuç mesajları
    PersonelIslemleri.cs       Personel veritabanı işlemleri
    UygulamaAyarlari.cs        appSettings okuma, ürün resim klasörleri
  App.Local.config.example     Yerel ayar dosyası örneği (App.Local.config git'e girmez)
Araclar/SifreGecisAraci/       Düz metin -> hash geçiş aracı
Database/                      Başlangıç şeması (sema.sql) ve şema değişikliği betikleri
```

## Güvenlik notları

- Şifreler düz metin saklanmaz. Hash, tuz ve iterasyon birlikte saklanır, doğrulama sabit zamanlı yapılır. Kullanıcı bulunamadığında da girişte aynı süre harcanır.
- Ekrandaki gizleme tek başına yetki sayılmaz. Personel işlemlerinde ve sipariş iptalinde, işlemi yapanın rolü ve aktifliği transaction içinde **veritabanından yeniden okunur**. Yönetici ekranları açılırken de rol ayrıca kontrol edilir.
- Depoda hiçbir şifre, kullanıcı bilgisi veya bağlantı sırrı bulunmamalıdır. Bugünkü bağlantı dizesi Windows kimlik doğrulaması kullanır ve şifre içermez; bu korunmalıdır.
- Gerçek parola, bağlantı bilgisi, IP adresi ve QR token'ları depoya eklenmemelidir; yerel yapılandırma dosyaları .gitignore'dadır.

## Bilinen eksikler / yapılacaklar

- Bağlantı dizesi koda gömülü; bir yapılandırma dosyasına (`App.config`) taşınmalı. Aynısı `SifreGecisAraci` için de geçerli.
- Ürün resimleri web projesinin `wwwroot\UrunResimleri` klasörüne de kopyalanıyor. Bu klasörün yolu artık koda gömülü değil, her bilgisayarda git'e girmeyen `App.Local.config` dosyasından okunuyor (bkz. Kurulum > Ürün resim klasörü). Web projesi aynı bilgisayarda ya da erişilebilir bir ağ paylaşımında olmalıdır.
- Otomatik yenileme yok: ekranlar açılınca ve işlemden sonra yenilenir, yeni QR siparişleri kendiliğinden gelmez.
- Yazıcı, adisyon ya da mutfak fişi çıktısı yok.
- Yalnızca nakit ödeme var; kart ödemesi için `CK_odemeler_odeme_yontemi` kısıtı da genişletilmeli.
- `kasiyer` ve `mutfak` rolleri için giriş ve ekran yok.
- Masa, kategori ve rezervasyon tanımları uygulamadan yönetilmiyor.
- Örnek veri betiği depoda yok (ilk yönetici, masa ve kategoriler elle eklenir; bkz. Yeni makinede veritabanı kurulumu).
- Otomatik test projesi yok.
- İsteğe bağlı son adım: geçiş tamamlandıktan sonra `personel.sifre` kolonu kaldırılabilir (`k2_sifre_hash.sql` sonundaki nota bakın). Kaldırılırsa geçiş aracı artık kullanılamaz.
