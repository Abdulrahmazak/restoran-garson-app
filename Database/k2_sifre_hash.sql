/* =====================================================================
   K2: personel tablosuna şifre hash kolonları
   =====================================================================
   NE YAPAR:
     - personel tablosuna sifre_hash (32 bayt), sifre_tuz (16 bayt) ve
       sifre_iterasyon kolonlarını ekler (hepsi NULL olabilir).
     - Düz metin "sifre" kolonunu NULL olabilir hale getirir; böylece
       geçiş aracı (Araclar/SifreGecisAraci) hash'i yazdıktan sonra düz
       metni NULL yaparak temizleyebilir.
     - Üç hash kolonunun ya hep birlikte dolu ya hep birlikte boş
       olmasını ve iterasyonun en az 100.000 olmasını zorunlu kılar.

   NE YAPMAZ:
     - Hiçbir satırı silmez, personel_id değerlerine dokunmaz
       (odemeler.personel_id ve siparisler.personel_id buna bağlı).
     - Şifreleri hash'lemez. Bu iş geçiş aracındadır (bkz. sıra).
     - "sifre" kolonunu silmez. Geçiş doğrulandıktan sonra isterseniz
       ayrıca kaldırabilirsiniz (dosyanın sonundaki not).

   SIRA:
     1) Veritabanı yedeği.
     2) Bu betik.
     3) Araclar/SifreGecisAraci  (önce kuru çalıştırma, sonra --onayla).
     4) Yeni masaüstü uygulaması.

   Tekrar çalıştırılırsa var olan kolon/kısıtları atlar.
   Tamamı tek transaction'dır: bir adım hata verirse hiçbiri kalmaz.
   ===================================================================== */

USE RestoranProje;
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Yeni kolonlara aynı batch içinde başvurulabilsin diye
    -- DDL komutları dinamik SQL ile çalıştırılır.

    IF COL_LENGTH(N'dbo.personel', N'sifre_hash') IS NULL
        EXEC (N'ALTER TABLE dbo.personel ADD sifre_hash VARBINARY(32) NULL;');

    IF COL_LENGTH(N'dbo.personel', N'sifre_tuz') IS NULL
        EXEC (N'ALTER TABLE dbo.personel ADD sifre_tuz VARBINARY(16) NULL;');

    IF COL_LENGTH(N'dbo.personel', N'sifre_iterasyon') IS NULL
        EXEC (N'ALTER TABLE dbo.personel ADD sifre_iterasyon INT NULL;');

    -- Düz metin kolonu NULL olabilsin (tip aynen korunur: NVARCHAR(255)).
    IF EXISTS
    (
        SELECT 1
        FROM sys.columns
        WHERE object_id = OBJECT_ID(N'dbo.personel')
          AND name = N'sifre'
          AND is_nullable = 0
    )
        EXEC (N'ALTER TABLE dbo.personel ALTER COLUMN sifre NVARCHAR(255) NULL;');

    IF OBJECT_ID(N'dbo.CK_personel_sifre_hash', N'C') IS NULL
        EXEC (N'
            ALTER TABLE dbo.personel
            ADD CONSTRAINT CK_personel_sifre_hash
            CHECK
            (
                (sifre_hash IS NULL AND sifre_tuz IS NULL AND sifre_iterasyon IS NULL)
                OR
                (
                    sifre_hash IS NOT NULL
                    AND DATALENGTH(sifre_hash) = 32
                    AND sifre_tuz IS NOT NULL
                    AND DATALENGTH(sifre_tuz) = 16
                    AND sifre_iterasyon >= 100000
                )
            );');

    COMMIT TRANSACTION;

    PRINT 'K2 şifre hash kolonları hazır. Şimdi geçiş aracını çalıştırın.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO

/* ---------------------------------------------------------------------
   GEÇİŞTEN SONRA KONTROL (şifreleri göstermez, sadece sayar):

   SELECT
       COUNT(*)                                             AS toplam,
       SUM(CASE WHEN sifre_hash IS NOT NULL THEN 1 ELSE 0 END) AS hashli,
       SUM(CASE WHEN sifre IS NOT NULL THEN 1 ELSE 0 END)      AS duz_metin_kalan
   FROM dbo.personel;

   İSTEĞE BAĞLI, EN SON ADIM (her şey doğrulandıktan ve duz_metin_kalan = 0
   olduktan sonra, yeni bir yedekle):
       ALTER TABLE dbo.personel DROP COLUMN sifre;
   Not: Bunu yaparsanız geçiş aracı yeni eklenen personel için artık
   kullanılamaz (araç düz metni bu kolondan okur).
   --------------------------------------------------------------------- */
