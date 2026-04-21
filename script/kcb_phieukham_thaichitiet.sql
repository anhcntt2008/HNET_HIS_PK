
Drop table kcb_phieukham_thaichitiet 
go 
CREATE  TABLE [dbo].[kcb_phieukham_thaichitiet](
	[id_phieukham_chitiet] [int] IDENTITY(1,1) NOT NULL,
	[id_phieukham] [int] NOT NULL,
	[ma_luotkham] [nvarchar](20) NOT NULL,
	[id_benhnhan] [int] NOT NULL,
	[nam_tiensu] [int] NULL,
	[tien_su] [nvarchar](255) NULL,
	[ly_do] [nvarchar](255) NULL,
	[can_nang] [nvarchar](20) NULL,
	[suckhoe_be] [nvarchar](255) NULL,
 CONSTRAINT [PK_kcb_phieukham_thaichitiet] PRIMARY KEY CLUSTERED 
(
	[id_phieukham_chitiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


