
Drop table thongtu_donthuoc 
go
CREATE TABLE [dbo].[thongtu_donthuoc](
	[id_donthuoc_tt] [bigint] IDENTITY(1,1) NOT NULL,
	[ma_luotkham] [nvarchar](20) NOT NULL,
	[id_benhnhan] [bigint] NOT NULL,
	[id_donthuoc] [bigint] NOT NULL,
	[ghi_chu] [nvarchar](255) NULL,
	[trang_thai] [tinyint] NOT NULL,
	[nguoi_tao] [nvarchar](30) NOT NULL,
	[ngay_tao] [datetime] NULL,
	[nguoi_gui] [nvarchar](30) NULL,
	[ngay_gui] [datetime] NULL,
	[trangthai_huy] [tinyint] NULL,
	[ip_maytao] [nvarchar](30) NULL,
	[ip_maygui] [nvarchar](30) NULL,
	[json_data] [nvarchar](max) NULL,
	[json_messga] [nvarchar](max) NULL,
 CONSTRAINT [PK_thongtu_donthuoc] PRIMARY KEY CLUSTERED 
(
	[id_donthuoc_tt] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[thongtu_donthuoc] ADD  CONSTRAINT [DF_thongtu_donthuoc_trang_thai]  DEFAULT ((0)) FOR [trang_thai]
GO


