Drop table dmuc_coso
go 
CREATE TABLE [dbo].dmuc_coso(
	[ma_coso] [nvarchar](10) NOT NULL,
	[ten_coso] [nvarchar](50) NOT NULL, 
    [dia_chi] [nvarchar](200) NOT NULL, 
    [dien_thoai] [nvarchar](200) NOT NULL, 
    [logo]  image,
	[stt_hienthi] [smallint] NULL,
	[ghi_chu] [nvarchar](255) NULL,
	[hien_thi] [bit] NULL,
	[tructuyen] [bit] NULL,
 CONSTRAINT [PK_dmuc_coso] PRIMARY KEY CLUSTERED 
(
	[ma_coso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].dmuc_coso ADD  CONSTRAINT [DF_dmuc_coso_Hien_Thi]  DEFAULT ((1)) FOR [Hien_Thi]
GO

ALTER TABLE [dbo].dmuc_coso ADD  CONSTRAINT [DF__dmuc_coso__VIBank__17D3CE7F]  DEFAULT ((0)) FOR [TrucTuyen]
GO


