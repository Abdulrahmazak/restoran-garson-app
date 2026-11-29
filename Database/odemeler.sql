/* =====================================================================
   K3: odemeler tablosu
   =====================================================================
   NE ZAMAN ÇALIŞTIRILIR:
     1) Önce RestoranProje veritabanının YEDEĞİ alınır.
     2) Sonra bu betik çalıştırılır.
     3) Ancak bundan sonra yeni masaüstü uygulaması (fix/k3-odeme)
        kullanılır. Tablo yokken yeni sürümle tutarı 0'dan büyük bir
        hesap kapatılmaya çalışılırsa işlem tümüyle geri alınır
        (hata mesajı çıkar, hiçbir şey değişmez).

   Betik tekrar çalıştırılırsa tablo zaten varsa hiçbir şey yapmaz.
   Tamamı tek transaction'dır: bir adım hata verirse hiçbiri kalmaz.
   ===================================================================== */

USE RestoranProje;
GO

SET XACT_ABORT ON;
GO

BEGIN TRANSACTION;

IF OBJECT_ID(N'dbo.odemeler', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.odemeler
    (
        odeme_id        INT IDENTITY(1,1) NOT NULL,
        oturum_id       INT            NOT NULL,
        toplam_tutar    DECIMAL(10,2)  NOT NULL,   -- KDV dahil
        kdv_orani       DECIMAL(5,2)   NOT NULL,   -- yüzde, ör. 10.00
        kdv_tutari      DECIMAL(10,2)  NOT NULL,   -- toplamın içindeki KDV
        odeme_yontemi   NVARCHAR(20)   NOT NULL
            CONSTRAINT DF_odemeler_odeme_yontemi DEFAULT (N'nakit'),
        alinan_tutar    DECIMAL(10,2)  NULL,
        para_ustu       DECIMAL(10,2)  NULL,
        personel_id     INT            NOT NULL,
        odeme_tarihi    DATETIME       NOT NULL
            CONSTRAINT DF_odemeler_odeme_tarihi DEFAULT (GETDATE()),

        CONSTRAINT PK_odemeler
            PRIMARY KEY (odeme_id),

        -- Aynı oturum için ikinci ödeme kaydı girilemez.
        CONSTRAINT UQ_odemeler_oturum_id
            UNIQUE (oturum_id),

        CONSTRAINT FK_odemeler_masa_oturumlari
            FOREIGN KEY (oturum_id)
            REFERENCES dbo.masa_oturumlari (oturum_id),

        CONSTRAINT FK_odemeler_personel
            FOREIGN KEY (personel_id)
            REFERENCES dbo.personel (personel_id),

        -- Toplamı 0 olan oturumlar için ödeme kaydı yazılmaz.
        CONSTRAINT CK_odemeler_toplam_tutar
            CHECK (toplam_tutar > 0),

        CONSTRAINT CK_odemeler_kdv_orani
            CHECK (kdv_orani >= 0 AND kdv_orani <= 100),

        CONSTRAINT CK_odemeler_kdv_tutari
            CHECK (kdv_tutari >= 0 AND kdv_tutari <= toplam_tutar),

        -- Şimdilik sadece nakit. Kart eklenirken bu kısıt genişletilir.
        CONSTRAINT CK_odemeler_odeme_yontemi
            CHECK (odeme_yontemi IN (N'nakit')),

        -- Nakit ödemede alınan tutar ve para üstü zorunludur ve tutarlıdır.
        CONSTRAINT CK_odemeler_nakit
            CHECK
            (
                odeme_yontemi <> N'nakit'
                OR
                (
                    alinan_tutar IS NOT NULL
                    AND para_ustu IS NOT NULL
                    AND alinan_tutar >= toplam_tutar
                    AND para_ustu = alinan_tutar - toplam_tutar
                )
            )
    );

    PRINT 'odemeler tablosu oluşturuldu.';
END
ELSE
BEGIN
    PRINT 'odemeler tablosu zaten var, değişiklik yapılmadı.';
END

COMMIT TRANSACTION;
GO
