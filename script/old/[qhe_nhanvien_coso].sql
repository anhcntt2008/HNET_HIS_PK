
CREATE TABLE [dbo].[qhe_nhanvien_coso](
	[user_name] [nvarchar](30) NOT NULL,
	[ma_coso] [nvarchar](10) NOT NULL,
	[id_nhanvien] [int] NULL,
 CONSTRAINT [PK_qhe_nhanvien_coso] PRIMARY KEY CLUSTERED 
(
	[user_name] ASC,
	[ma_coso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


