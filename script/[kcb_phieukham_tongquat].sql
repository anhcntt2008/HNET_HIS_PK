Drop table kcb_phieukham_tongquat 
go 

CREATE TABLE [dbo].[kcb_phieukham_tongquat](
	[id_phieukham] [int] IDENTITY(1,1) NOT NULL,
	[ma_luotkham] [nvarchar](20) NULL,
	[id_benhnhan] [int] NULL,
	[lydo_denkham] [nvarchar](512) NULL,
	[tiensu_banthan] [nvarchar](512) NULL,
	[tiensu_giadinh] [nvarchar](512) NULL,
	[kham_toanthan] [nvarchar](512) NULL,
	[kham_mach] [nvarchar](50) NULL,
	[kham_nhietdo] [nvarchar](50) NULL,
	[kham_nhiptho] [nvarchar](50) NULL,
	[kham_huyetap] [nvarchar](50) NULL,
	[kham_cannang] [nvarchar](50) NULL,
	[kham_chieucao] [nvarchar](50) NULL,
	[kham_bmi] [nvarchar](50) NULL,
	[kham_thankinh] [nvarchar](512) NULL,
	[kham_timmach] [nvarchar](50) NULL,
	[kham_hohap] [nvarchar](50) NULL,
	[kham_tieuhoa] [nvarchar](50) NULL,
	[kham_tietnieu] [nvarchar](50) NULL,
	[kham_coquankhac] [nvarchar](50) NULL,
	[ketqua_sieuam] [nvarchar](512) NULL,
	[ketqua_xetnghiem] [nvarchar](512) NULL,
	[ket_luan] [nvarchar](512) NULL,
	[ketluan_loikhuyen] [nvarchar](512) NULL,
	[ketluan_ngaytaikham] [datetime] NULL,
	[nguoi_tao] [nvarchar](50) NULL,
	[ngay_tao] [datetime] NULL,
	[nguoi_sua] [nvarchar](50) NULL,
	[ngay_sua] [datetime] NULL,
	[id_maytao] [nvarchar](50) NULL,
	[ip_maysua] [nvarchar](50) NULL,
 CONSTRAINT [PK_kcb_phieukham_tongqua] PRIMARY KEY CLUSTERED 
(
	[id_phieukham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


