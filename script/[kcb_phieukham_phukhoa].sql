Drop table kcb_phieukham_phukhoa 
go 

CREATE TABLE [dbo].[kcb_phieukham_phukhoa](
	[id_phieukham] [int] IDENTITY(1,1) NOT NULL,
	[ma_luotkham] [nvarchar](20) NULL,
	[id_benhnhan] [int] NULL,
	[lydo_denkham] [nvarchar](512) NULL,
	[tiensu_banthan] [nvarchar](512) NULL,
	[tiensu_benh] [nvarchar](512) NULL,
	[tiensu_giadinh] [nvarchar](512) NULL,
	[tiensu_sankhoa] [nvarchar](512) NULL,
	[kham_toanthan] [nvarchar](512) NULL,
	[kham_mach] [nvarchar](50) NULL,
	[kham_nhietdo] [nvarchar](50) NULL,
	[kham_nhiptho] [nvarchar](50) NULL,
	[kham_huyetap] [nvarchar](50) NULL,
	[kham_cannang] [nvarchar](50) NULL,
	[kham_chieucao] [nvarchar](50) NULL,
	[kham_bmi] [nvarchar](50) NULL,
	[kham_amho] [nvarchar](512) NULL,
	[kham_cotucung] [nvarchar](50) NULL,
	[kham_amdao] [nvarchar](50) NULL,
	[kham_tucung] [nvarchar](50) NULL,
	[kham_kichthuoc] [nvarchar](50) NULL,
	[kham_phanphutrai] [nvarchar](50) NULL,
	[kham_phanphuphai] [nvarchar](512) NULL,
	[kham_coquankhac] [nvarchar](512) NULL,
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
 CONSTRAINT [PK_kcb_phieukham_phukhoa] PRIMARY KEY CLUSTERED 
(
	[id_phieukham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


