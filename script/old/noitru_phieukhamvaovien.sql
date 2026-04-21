Drop table noitru_phieukhamvaovien
go 

CREATE TABLE [dbo].[noitru_phieukhamvaovien](
	[id_phieu_vaovien] [int] IDENTITY(1,1) NOT FOR REPLICATION NOT NULL,
	[ma_luotkham] [nvarchar](50) NOT NULL,
	[id_benhnhan] [int] NOT NULL,
	[id_kham] [int] NULL,
	[ma_loai_kcb] [nvarchar](5) NULL,
	[id_khoanoitru] [int] NULL,  

	[id_bacsydieutri] [int] NULL, 
	[lydo_vaovien] [ntext] NULL, 
	[nguoi_baotin] [nvarchar](100) NULL,
	[dienthoai_baotin] [nvarchar](30) NULL,
	[diachi_baotin] [nvarchar](255) NULL,
	[ghi_chu] [nvarchar](1000) NULL,
	[chandoan_tuyenduoi] [ntext] NULL,
	[chandoan_vaovien] [ntext] NULL,
	[tsu_ban_than] [ntext] NULL,
	[tsu_gia_dinh] [ntext] NULL,
	[benh_su] [ntext] NULL,
	[xu_tri] [ntext] NULL,
	[chedo_theodoi] [nvarchar](1000) NULL,
	[chu_y] [nvarchar](500) NULL,
	[dauhieu_lamsang] [ntext] NULL,
	[thuoc_dadung] [nvarchar](max) NULL,
	[quatrinh_benhly] [ntext] NULL,
	[the_trang] [ntext] NULL,

	[chiso_bmi] [nvarchar](10) NULL,
	[chiso_cannang] [nvarchar](5) NULL, 
    [chiso_chieucao] [nvarchar](5) NULL,
	[chiso_nhiptim] [nvarchar](10) NULL, 
	[chiso_nhiptho] [nvarchar](10) NULL,
	[chiso_mach] [nvarchar](10) NULL,
	[chiso_huyetap] [nvarchar](10) NULL,
	[chiso_nhietdo] [nvarchar](10) NULL, 

	[tainan_thuontich] [ntext] NULL,
	[kham_toan_than] [ntext] NULL,
	[kham_phu_khoa] [ntext] NULL,
	[kham_phoi] [nvarchar](300) NULL,
	[kham_bung] [nvarchar](300) NULL,
	[kham_gan] [nvarchar](300) NULL,
	[phanxa_ganxuong] [nvarchar](300) NULL,
	[kham_mat] [nvarchar](300) NULL,
	[kham_bophan] [ntext] NULL,
	[ketqua_xetnghiem] [nvarchar](2000) NULL,
	[ketqua_lamsang] [nvarchar](500) NULL,
	[da_xuly] [nvarchar](500) NULL,
	[hach_ngoaivi] [nvarchar](300) NULL,
	[tuyen_Giap] [nvarchar](300) NULL,
	[ngay_tao] [datetime] NULL,
	[nguoi_tao] [nvarchar](50) NULL,
 CONSTRAINT [PK_noitru_phieukhamvaovien] PRIMARY KEY CLUSTERED 
(
	[id_phieu_vaovien] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO


