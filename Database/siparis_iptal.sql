/* =====================================================================
   Sipariş iptali: iptal nedeni, iptal eden personel ve iptal tarihi
   =====================================================================
   NE YAPAR:
     - siparisler tablosuna üç kolon ekler (hepsi NULL olabilir):
         iptal_nedeni            NVARCHAR(200) NULL
         iptal_eden_personel_id  INT           NULL  -> personel(personel_id)
         iptal_tarihi            DATETIME      NULL
     - iptal_eden_personel_id için yabancı anahtar ekler
       (FK_siparisler_iptal_eden_personel).
     - CK_siparisler_durum kısıtının 'iptal' değerini kabul ettiğini
       doğrular. Kabul etmiyorsa (veya kısıt yoksa) hiçbir şey
       değiştirmeden hata verir; kısıtı elle ele almak gerekir.
       (Geliştirme veritabanında kısıt 'iptal' değerini zaten içeriyor;
       QR reddi bugüne kadar bu değeri yazıyordu.)

   NE YAPMAZ:
     - Mevcut satırlara dokunmaz. Daha önce QR reddiyle 'iptal' olmuş
       siparişlerin yeni kolonları NULL kalır (nedeni bilinmiyor).
     - Kolonlar arasında "iptal ise doluysa" türünde bir CHECK kısıtı
       eklemez; eski 'iptal' satırları bu kuralı sağlamadığı için kısıt
       eklenemez ya da WITH NOCHECK gerektirirdi.
     - siparis_detay.mutfak_durumu kısıtına dokunmaz ('iptal' değeri
       orada yok; uygulama iptalde detay satırlarını değiştirmez).

   SIRA:
     1) RestoranProje veritabanının YEDEĞİ.
     2) Bu betik.
     3) Yeni masaüstü uygulaması (fix/siparis-iptali).
     Betik çalışmadan yeni sürümde "İptal Et" / "Reddet" denenirse
     UPDATE "Invalid column name" hatasıyla tümüyle geri alınır,
     sipariş değişmez.

   Tekrar çalıştırılırsa var olan kolon/kısıtları atlar.
   Tamamı tek transaction'dır: bir adım hata verirse hiçbiri kalmaz.
   ===================================================================== */

USE RestoranProje;
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- -----------------------------------------------------------------
    -- 1) DURUM KISITI 'iptal' DEĞERİNİ KABUL EDİYOR MU?
    -- -----------------------------------------------------------------
    -- Kısıt tanımı SQL Server tarafından ([durum]='iptal' OR ...)
    -- biçiminde saklanır.

    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.check_constraints
        WHERE parent_object_id = OBJECT_ID(N'dbo.siparisler')
          AND name = N'CK_siparisler_durum'
          AND definition LIKE N'%''iptal''%'
    )
    BEGIN
        ;THROW 50010,
            N'CK_siparisler_durum bulunamadı veya ''iptal'' değerini içermiyor. Hiçbir şey değiştirilmedi. Kısıtı kontrol edin (SELECT definition FROM sys.check_constraints WHERE name = ''CK_siparisler_durum'').',
            1;
    END

    -- -----------------------------------------------------------------
    -- 2) KOLONLAR
    -- -----------------------------------------------------------------
    -- Yeni kolonlara aynı batch içinde başvurulabilsin diye
    -- DDL komutları dinamik SQL ile çalıştırılır.

    IF COL_LENGTH(N'dbo.siparisler', N'iptal_nedeni') IS NULL
        EXEC (N'ALTER TABLE dbo.siparisler ADD iptal_nedeni NVARCHAR(200) NULL;');

    IF COL_LENGTH(N'dbo.siparisler', N'iptal_eden_personel_id') IS NULL
        EXEC (N'ALTER TABLE dbo.siparisler ADD iptal_eden_personel_id INT NULL;');

    IF COL_LENGTH(N'dbo.siparisler', N'iptal_tarihi') IS NULL
        EXEC (N'ALTER TABLE dbo.siparisler ADD iptal_tarihi DATETIME NULL;');

    -- -----------------------------------------------------------------
    -- 3) YABANCI ANAHTAR
    -- -----------------------------------------------------------------
    -- Kolon yeni eklendiğinde tüm satırlar NULL olduğundan kontrol
    -- mevcut veriyle çakışmaz.

    IF OBJECT_ID(N'dbo.FK_siparisler_iptal_eden_personel', N'F') IS NULL
        EXEC (N'
            ALTER TABLE dbo.siparisler
            ADD CONSTRAINT FK_siparisler_iptal_eden_personel
            FOREIGN KEY (iptal_eden_personel_id)
            REFERENCES dbo.personel (personel_id);');

    COMMIT TRANSACTION;

    PRINT 'Sipariş iptal kolonları hazır.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

/* ---------------------------------------------------------------------
   KONTROL (betikten sonra):

   SELECT name, is_nullable
   FROM sys.columns
   WHERE object_id = OBJECT_ID(N'dbo.siparisler')
     AND name IN (N'iptal_nedeni', N'iptal_eden_personel_id', N'iptal_tarihi');

   İptal edilen siparişler:
   SELECT siparis_id, durum, iptal_nedeni, iptal_eden_personel_id, iptal_tarihi
   FROM dbo.siparisler
   WHERE durum = 'iptal'
   ORDER BY siparis_id DESC;
   --------------------------------------------------------------------- */
