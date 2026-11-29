/* =====================================================================
   K7: Bir masada aynı anda en fazla bir aktif oturum
   =====================================================================
   NE YAPAR:
     1) Aynı masada birden fazla 'aktif' oturum var mı diye bakar.
        Varsa listeyi gösterir, İNDEKSİ OLUŞTURMAZ ve hata verir.
     2) Yoksa masa_oturumlari(masa_id) üzerinde WHERE durum = 'aktif'
        filtreli benzersiz indeks oluşturur.

   Tekrar çalıştırılırsa indeks zaten varsa hiçbir şey yapmaz.
   Tek transaction'dır. Satır silmez veya değiştirmez.

   ÇİFT AKTİF OTURUM ÇIKARSA NE YAPILMALI (elle, yedekten sonra):
     - Listelenen her masa için hangi oturumun gerçek olduğuna karar
       verin (genellikle siparişi/ödemesi olan veya en son açılan).
     - Diğer oturumların siparişi var mı bakın:
           SELECT oturum_id, COUNT(*) FROM siparisler
           WHERE oturum_id IN (...) GROUP BY oturum_id;
     - Siparişi OLMAYAN fazlalık oturumu kapatın, silmeyin:
           UPDATE masa_oturumlari
           SET durum = 'iptal', kapanis_tarihi = GETDATE()
           WHERE oturum_id = <fazla_oturum_id> AND durum = 'aktif';
     - Siparişi OLAN birden fazla aktif oturum varsa hesapları önce
       uygulamadan kapatın (ödeme kaydı için) veya bana danışın;
       siparişleri başka oturuma taşımak ayrı bir karardır.
     - Sonra bu betiği tekrar çalıştırın.
   ===================================================================== */

USE RestoranProje;
GO

SET XACT_ABORT ON;
SET NOCOUNT ON;
-- Filtreli indeks oluşturmak için gerekli oturum ayarları:
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- -----------------------------------------------------------------
    -- 1) KONTROL: aynı masada birden fazla aktif oturum
    -- -----------------------------------------------------------------
    IF EXISTS
    (
        SELECT masa_id
        FROM dbo.masa_oturumlari WITH (UPDLOCK, HOLDLOCK)
        WHERE durum = 'aktif'
        GROUP BY masa_id
        HAVING COUNT(*) > 1
    )
    BEGIN
        SELECT
            o.masa_id,
            m.masa_no,
            o.oturum_id,
            o.acilis_tarihi,
            o.musteri_sayisi,
            (SELECT COUNT(*) FROM dbo.siparisler s
             WHERE s.oturum_id = o.oturum_id) AS siparis_sayisi
        FROM dbo.masa_oturumlari o
        INNER JOIN dbo.masalar m
            ON m.masa_id = o.masa_id
        WHERE o.durum = 'aktif'
          AND o.masa_id IN
          (
              SELECT masa_id
              FROM dbo.masa_oturumlari
              WHERE durum = 'aktif'
              GROUP BY masa_id
              HAVING COUNT(*) > 1
          )
        ORDER BY o.masa_id, o.acilis_tarihi;

        ;THROW 50007,
            N'Aynı masada birden fazla aktif oturum var (liste yukarıda). İndeks oluşturulmadı. Betiğin başındaki açıklamaya göre düzeltip tekrar çalıştırın.',
            1;
    END

    -- -----------------------------------------------------------------
    -- 2) FİLTRELİ BENZERSİZ İNDEKS
    -- -----------------------------------------------------------------
    IF NOT EXISTS
    (
        SELECT 1
        FROM sys.indexes
        WHERE object_id = OBJECT_ID(N'dbo.masa_oturumlari')
          AND name = N'UX_masa_oturumlari_masa_aktif'
    )
    BEGIN
        CREATE UNIQUE NONCLUSTERED INDEX UX_masa_oturumlari_masa_aktif
            ON dbo.masa_oturumlari (masa_id)
            WHERE durum = 'aktif';

        PRINT 'UX_masa_oturumlari_masa_aktif oluşturuldu.';
    END
    ELSE
    BEGIN
        PRINT 'UX_masa_oturumlari_masa_aktif zaten var, değişiklik yapılmadı.';
    END

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;
END CATCH;
GO
