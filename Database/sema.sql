/* =====================================================================
   RestoranProje başlangıç şeması
   =====================================================================
   SSMS "Generate Scripts" > "Schema only" çıktısıdır: yalnızca tablolar,
   indeksler, varsayılan değerler, yabancı anahtarlar ve CHECK
   kısıtları. Veri (INSERT) yoktur.

   ÖNCE: Veritabanını elle oluşturun (SSMS > New Database, ad:
         RestoranProje, ya da: CREATE DATABASE RestoranProje;).
         Dosya konumu, boyut ve kurtarma modeli sunucunun varsayılanı
         kalabilir. Orijinal çıktıdaki CREATE DATABASE / ALTER DATABASE
         satırları makineye özel olduğu için bu dosyadan çıkarıldı.

   SONRA: Bu betiği BOŞ RestoranProje veritabanında bir kez çalıştırın.

   Tekrar çalıştırılabilir DEĞİLDİR: veritabanı RestoranProje değilse
   veya içinde kullanıcı tablosu varsa hiçbir şey yapmadan durur.

   Bu şema Database/ klasöründeki odemeler.sql, k2_sifre_hash.sql,
   k7_tek_aktif_oturum.sql, siparis_iptal.sql ve web projesindeki
   web_istek_kimligi.sql, web_indeksler.sql değişikliklerini zaten
   içerir; yeni kurulumda onları çalıştırmak gerekmez.
   ===================================================================== */

USE RestoranProje;
GO

IF DB_NAME() <> N'RestoranProje'
   OR EXISTS (SELECT 1 FROM sys.tables WHERE is_ms_shipped = 0)
BEGIN
    RAISERROR(N'Bu betik yalnızca boş RestoranProje veritabanında çalışır. Hiçbir şey yapılmadı.', 16, 1);
    SET NOEXEC ON;
END
GO

-- Filtreli indeksler için gerekli oturum ayarları:
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET ANSI_PADDING ON;
SET ANSI_WARNINGS ON;
SET ARITHABORT ON;
SET CONCAT_NULL_YIELDS_NULL ON;
SET NUMERIC_ROUNDABORT OFF;
GO

/****** Object:  Table [dbo].[kategoriler]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[kategoriler](
	[kategori_id] [int] IDENTITY(1,1) NOT NULL,
	[kategori_adi] [nvarchar](100) NOT NULL,
	[aciklama] [nvarchar](250) NULL,
	[aktif] [bit] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[kategori_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[masa_oturumlari]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[masa_oturumlari](
	[oturum_id] [int] IDENTITY(1,1) NOT NULL,
	[masa_id] [int] NOT NULL,
	[acilis_tarihi] [datetime] NOT NULL,
	[kapanis_tarihi] [datetime] NULL,
	[musteri_sayisi] [int] NULL,
	[durum] [nvarchar](20) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[oturum_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[masalar]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[masalar](
	[masa_id] [int] IDENTITY(1,1) NOT NULL,
	[masa_no] [nvarchar](20) NOT NULL,
	[kapasite] [int] NOT NULL,
	[durum] [nvarchar](20) NOT NULL,
	[aktif] [bit] NOT NULL,
	[qr_token] [uniqueidentifier] NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[masa_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[masa_no] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_masalar_qr_token] UNIQUE NONCLUSTERED 
(
	[qr_token] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[odemeler]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[odemeler](
	[odeme_id] [int] IDENTITY(1,1) NOT NULL,
	[oturum_id] [int] NOT NULL,
	[toplam_tutar] [decimal](10, 2) NOT NULL,
	[odeme_yontemi] [nvarchar](20) NOT NULL,
	[alinan_tutar] [decimal](10, 2) NULL,
	[para_ustu] [decimal](10, 2) NULL,
	[personel_id] [int] NOT NULL,
	[odeme_tarihi] [datetime] NOT NULL,
 CONSTRAINT [PK_odemeler] PRIMARY KEY CLUSTERED 
(
	[odeme_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
 CONSTRAINT [UQ_odemeler_oturum_id] UNIQUE NONCLUSTERED 
(
	[oturum_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[personel]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[personel](
	[personel_id] [int] IDENTITY(1,1) NOT NULL,
	[ad_soyad] [nvarchar](100) NOT NULL,
	[telefon] [nvarchar](20) NULL,
	[rol] [nvarchar](20) NOT NULL,
	[kullanici_adi] [nvarchar](50) NOT NULL,
	[sifre] [nvarchar](255) NULL,
	[aktif] [bit] NOT NULL,
	[sifre_hash] [varbinary](32) NULL,
	[sifre_tuz] [varbinary](16) NULL,
	[sifre_iterasyon] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[personel_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY],
UNIQUE NONCLUSTERED 
(
	[kullanici_adi] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[siparis_detay]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[siparis_detay](
	[detay_id] [int] IDENTITY(1,1) NOT NULL,
	[siparis_id] [int] NOT NULL,
	[urun_id] [int] NOT NULL,
	[adet] [int] NOT NULL,
	[birim_fiyat] [decimal](10, 2) NOT NULL,
	[notlar] [nvarchar](300) NULL,
	[mutfak_durumu] [nvarchar](30) NOT NULL,
PRIMARY KEY CLUSTERED 
(
	[detay_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[siparisler]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[siparisler](
	[siparis_id] [int] IDENTITY(1,1) NOT NULL,
	[oturum_id] [int] NOT NULL,
	[personel_id] [int] NULL,
	[kaynak] [nvarchar](20) NOT NULL,
	[siparis_tarihi] [datetime] NOT NULL,
	[durum] [nvarchar](30) NOT NULL,
	[toplam_tutar] [decimal](10, 2) NOT NULL,
	[notlar] [nvarchar](500) NULL,
	[onay_tarihi] [datetime] NULL,
	[iptal_nedeni] [nvarchar](200) NULL,
	[iptal_eden_personel_id] [int] NULL,
	[iptal_tarihi] [datetime] NULL,
	[istek_kimligi] [uniqueidentifier] NULL,
PRIMARY KEY CLUSTERED 
(
	[siparis_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[urunler]    Script Date: 14.12.2026 21:53:17 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[urunler](
	[urun_id] [int] IDENTITY(1,1) NOT NULL,
	[urun_adi] [nvarchar](150) NOT NULL,
	[kategori_id] [int] NOT NULL,
	[fiyat] [decimal](10, 2) NOT NULL,
	[aciklama] [nvarchar](500) NULL,
	[resim_url] [nvarchar](500) NULL,
	[stokta] [bit] NOT NULL,
	[aktif] [bit] NOT NULL,
	[stok_durumu] [bit] NOT NULL,
	[resim] [nvarchar](255) NULL,
PRIMARY KEY CLUSTERED 
(
	[urun_id] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Index [UX_masa_oturumlari_masa_aktif]    Script Date: 14.12.2026 21:53:17 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_masa_oturumlari_masa_aktif] ON [dbo].[masa_oturumlari]
(
	[masa_id] ASC
)
WHERE ([durum]='aktif')
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_siparis_detay_siparis_id]    Script Date: 14.12.2026 21:53:17 ******/
CREATE NONCLUSTERED INDEX [IX_siparis_detay_siparis_id] ON [dbo].[siparis_detay]
(
	[siparis_id] ASC
)
INCLUDE([detay_id],[urun_id],[adet],[birim_fiyat],[mutfak_durumu]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [IX_siparisler_oturum_id]    Script Date: 14.12.2026 21:53:17 ******/
CREATE NONCLUSTERED INDEX [IX_siparisler_oturum_id] ON [dbo].[siparisler]
(
	[oturum_id] ASC
)
INCLUDE([siparis_id],[durum],[kaynak],[toplam_tutar],[siparis_tarihi]) WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
/****** Object:  Index [UX_siparisler_istek_kimligi]    Script Date: 14.12.2026 21:53:17 ******/
CREATE UNIQUE NONCLUSTERED INDEX [UX_siparisler_istek_kimligi] ON [dbo].[siparisler]
(
	[istek_kimligi] ASC
)
INCLUDE([oturum_id],[toplam_tutar]) 
WHERE ([istek_kimligi] IS NOT NULL)
WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, DROP_EXISTING = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
GO
ALTER TABLE [dbo].[kategoriler] ADD  DEFAULT ((1)) FOR [aktif]
GO
ALTER TABLE [dbo].[masa_oturumlari] ADD  DEFAULT (getdate()) FOR [acilis_tarihi]
GO
ALTER TABLE [dbo].[masa_oturumlari] ADD  DEFAULT ('aktif') FOR [durum]
GO
ALTER TABLE [dbo].[masalar] ADD  DEFAULT ((4)) FOR [kapasite]
GO
ALTER TABLE [dbo].[masalar] ADD  DEFAULT ('bos') FOR [durum]
GO
ALTER TABLE [dbo].[masalar] ADD  DEFAULT ((1)) FOR [aktif]
GO
ALTER TABLE [dbo].[masalar] ADD  DEFAULT (newid()) FOR [qr_token]
GO
ALTER TABLE [dbo].[odemeler] ADD  CONSTRAINT [DF_odemeler_odeme_yontemi]  DEFAULT (N'nakit') FOR [odeme_yontemi]
GO
ALTER TABLE [dbo].[odemeler] ADD  CONSTRAINT [DF_odemeler_odeme_tarihi]  DEFAULT (getdate()) FOR [odeme_tarihi]
GO
ALTER TABLE [dbo].[personel] ADD  DEFAULT ((1)) FOR [aktif]
GO
ALTER TABLE [dbo].[siparis_detay] ADD  DEFAULT ((1)) FOR [adet]
GO
ALTER TABLE [dbo].[siparis_detay] ADD  DEFAULT ('bekliyor') FOR [mutfak_durumu]
GO
ALTER TABLE [dbo].[siparisler] ADD  DEFAULT ('garson') FOR [kaynak]
GO
ALTER TABLE [dbo].[siparisler] ADD  DEFAULT (getdate()) FOR [siparis_tarihi]
GO
ALTER TABLE [dbo].[siparisler] ADD  DEFAULT ('bekliyor') FOR [durum]
GO
ALTER TABLE [dbo].[siparisler] ADD  DEFAULT ((0)) FOR [toplam_tutar]
GO
ALTER TABLE [dbo].[urunler] ADD  DEFAULT ((1)) FOR [stokta]
GO
ALTER TABLE [dbo].[urunler] ADD  DEFAULT ((1)) FOR [aktif]
GO
ALTER TABLE [dbo].[urunler] ADD  DEFAULT ((1)) FOR [stok_durumu]
GO
ALTER TABLE [dbo].[masa_oturumlari]  WITH CHECK ADD  CONSTRAINT [FK_masa_oturumlari_masalar] FOREIGN KEY([masa_id])
REFERENCES [dbo].[masalar] ([masa_id])
GO
ALTER TABLE [dbo].[masa_oturumlari] CHECK CONSTRAINT [FK_masa_oturumlari_masalar]
GO
ALTER TABLE [dbo].[odemeler]  WITH CHECK ADD  CONSTRAINT [FK_odemeler_masa_oturumlari] FOREIGN KEY([oturum_id])
REFERENCES [dbo].[masa_oturumlari] ([oturum_id])
GO
ALTER TABLE [dbo].[odemeler] CHECK CONSTRAINT [FK_odemeler_masa_oturumlari]
GO
ALTER TABLE [dbo].[odemeler]  WITH CHECK ADD  CONSTRAINT [FK_odemeler_personel] FOREIGN KEY([personel_id])
REFERENCES [dbo].[personel] ([personel_id])
GO
ALTER TABLE [dbo].[odemeler] CHECK CONSTRAINT [FK_odemeler_personel]
GO
ALTER TABLE [dbo].[siparis_detay]  WITH CHECK ADD  CONSTRAINT [FK_siparis_detay_siparis] FOREIGN KEY([siparis_id])
REFERENCES [dbo].[siparisler] ([siparis_id])
ON DELETE CASCADE
GO
ALTER TABLE [dbo].[siparis_detay] CHECK CONSTRAINT [FK_siparis_detay_siparis]
GO
ALTER TABLE [dbo].[siparis_detay]  WITH CHECK ADD  CONSTRAINT [FK_siparis_detay_urun] FOREIGN KEY([urun_id])
REFERENCES [dbo].[urunler] ([urun_id])
GO
ALTER TABLE [dbo].[siparis_detay] CHECK CONSTRAINT [FK_siparis_detay_urun]
GO
ALTER TABLE [dbo].[siparisler]  WITH CHECK ADD  CONSTRAINT [FK_siparisler_iptal_eden_personel] FOREIGN KEY([iptal_eden_personel_id])
REFERENCES [dbo].[personel] ([personel_id])
GO
ALTER TABLE [dbo].[siparisler] CHECK CONSTRAINT [FK_siparisler_iptal_eden_personel]
GO
ALTER TABLE [dbo].[siparisler]  WITH CHECK ADD  CONSTRAINT [FK_siparisler_oturumlar] FOREIGN KEY([oturum_id])
REFERENCES [dbo].[masa_oturumlari] ([oturum_id])
GO
ALTER TABLE [dbo].[siparisler] CHECK CONSTRAINT [FK_siparisler_oturumlar]
GO
ALTER TABLE [dbo].[siparisler]  WITH CHECK ADD  CONSTRAINT [FK_siparisler_personel] FOREIGN KEY([personel_id])
REFERENCES [dbo].[personel] ([personel_id])
GO
ALTER TABLE [dbo].[siparisler] CHECK CONSTRAINT [FK_siparisler_personel]
GO
ALTER TABLE [dbo].[urunler]  WITH CHECK ADD  CONSTRAINT [FK_urunler_kategoriler] FOREIGN KEY([kategori_id])
REFERENCES [dbo].[kategoriler] ([kategori_id])
GO
ALTER TABLE [dbo].[urunler] CHECK CONSTRAINT [FK_urunler_kategoriler]
GO
ALTER TABLE [dbo].[masa_oturumlari]  WITH CHECK ADD  CONSTRAINT [CK_masa_oturumlari_durum] CHECK  (([durum]='iptal' OR [durum]='kapandi' OR [durum]='aktif'))
GO
ALTER TABLE [dbo].[masa_oturumlari] CHECK CONSTRAINT [CK_masa_oturumlari_durum]
GO
ALTER TABLE [dbo].[masalar]  WITH CHECK ADD  CONSTRAINT [CK_masalar_durum] CHECK  (([durum]='rezerve' OR [durum]='dolu' OR [durum]='bos'))
GO
ALTER TABLE [dbo].[masalar] CHECK CONSTRAINT [CK_masalar_durum]
GO
ALTER TABLE [dbo].[odemeler]  WITH CHECK ADD  CONSTRAINT [CK_odemeler_nakit] CHECK  (([odeme_yontemi]<>N'nakit' OR [alinan_tutar] IS NOT NULL AND [para_ustu] IS NOT NULL AND [alinan_tutar]>=[toplam_tutar] AND [para_ustu]=([alinan_tutar]-[toplam_tutar])))
GO
ALTER TABLE [dbo].[odemeler] CHECK CONSTRAINT [CK_odemeler_nakit]
GO
ALTER TABLE [dbo].[odemeler]  WITH CHECK ADD  CONSTRAINT [CK_odemeler_odeme_yontemi] CHECK  (([odeme_yontemi]=N'nakit'))
GO
ALTER TABLE [dbo].[odemeler] CHECK CONSTRAINT [CK_odemeler_odeme_yontemi]
GO
ALTER TABLE [dbo].[odemeler]  WITH CHECK ADD  CONSTRAINT [CK_odemeler_toplam_tutar] CHECK  (([toplam_tutar]>(0)))
GO
ALTER TABLE [dbo].[odemeler] CHECK CONSTRAINT [CK_odemeler_toplam_tutar]
GO
ALTER TABLE [dbo].[personel]  WITH CHECK ADD  CONSTRAINT [CK_personel_rol] CHECK  (([rol]='mutfak' OR [rol]='kasiyer' OR [rol]='garson' OR [rol]='yonetici'))
GO
ALTER TABLE [dbo].[personel] CHECK CONSTRAINT [CK_personel_rol]
GO
ALTER TABLE [dbo].[personel]  WITH CHECK ADD  CONSTRAINT [CK_personel_sifre_hash] CHECK  (([sifre_hash] IS NULL AND [sifre_tuz] IS NULL AND [sifre_iterasyon] IS NULL OR [sifre_hash] IS NOT NULL AND datalength([sifre_hash])=(32) AND [sifre_tuz] IS NOT NULL AND datalength([sifre_tuz])=(16) AND [sifre_iterasyon]>=(100000)))
GO
ALTER TABLE [dbo].[personel] CHECK CONSTRAINT [CK_personel_sifre_hash]
GO
ALTER TABLE [dbo].[siparis_detay]  WITH CHECK ADD  CONSTRAINT [CK_siparis_detay_adet] CHECK  (([adet]>(0)))
GO
ALTER TABLE [dbo].[siparis_detay] CHECK CONSTRAINT [CK_siparis_detay_adet]
GO
ALTER TABLE [dbo].[siparis_detay]  WITH CHECK ADD  CONSTRAINT [CK_siparis_detay_mutfak_durumu] CHECK  (([mutfak_durumu]='teslim_edildi' OR [mutfak_durumu]='hazir' OR [mutfak_durumu]='hazirlaniyor' OR [mutfak_durumu]='bekliyor'))
GO
ALTER TABLE [dbo].[siparis_detay] CHECK CONSTRAINT [CK_siparis_detay_mutfak_durumu]
GO
ALTER TABLE [dbo].[siparisler]  WITH CHECK ADD  CONSTRAINT [CK_siparisler_durum] CHECK  (([durum]='odendi' OR [durum]='iptal' OR [durum]='servis_edildi' OR [durum]='hazir' OR [durum]='hazirlaniyor' OR [durum]='onay_bekliyor' OR [durum]='bekliyor'))
GO
ALTER TABLE [dbo].[siparisler] CHECK CONSTRAINT [CK_siparisler_durum]
GO
ALTER TABLE [dbo].[siparisler]  WITH CHECK ADD  CONSTRAINT [CK_siparisler_kaynak] CHECK  (([kaynak]='garson' OR [kaynak]='qr'))
GO
ALTER TABLE [dbo].[siparisler] CHECK CONSTRAINT [CK_siparisler_kaynak]
GO

SET NOEXEC OFF;
GO
