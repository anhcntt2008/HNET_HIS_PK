drop table kcb_thongtin_file 
go

CREATE TABLE [dbo].[kcb_thongtin_file](
	[id_file] [bigint] IDENTITY(1,1) NOT NULL,
	[ma_luotkham] [nvarchar](20) NOT NULL,
	[report_code] [nvarchar](50) NOT NULL,
	[report_name] [nvarchar](50) NOT NULL,
	[id_phieu] [nvarchar](255) NULL,
	[ma_phieu] [nvarchar](255) NULL,
	[duong_dan] [nvarchar](255) NULL,
	[da_ky] [tinyint] NULL,
	[nguoi_ky] [nvarchar](50) NULL,
	[ngay_ky] [datetime] NULL,
	[duongdan_daky] [nvarchar](255) NULL,
	[trang_thai] [tinyint] NULL,
	[nguoi_tao] [nvarchar](50) NOT NULL,
	[ngay_tao] [datetime] NULL,
	[mota_them] [nvarchar](255) NULL,
 CONSTRAINT [PK_kcb_thongtin_file] PRIMARY KEY CLUSTERED 
(
	[id_file] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[kcb_thongtin_file] ADD  CONSTRAINT [DF_kcb_thongtin_file_trang_thai]  DEFAULT ((0)) FOR [trang_thai]
GO


