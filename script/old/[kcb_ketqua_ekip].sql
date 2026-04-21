

CREATE TABLE [dbo].[kcb_ketqua_ekip](
	[id_ekip] [int] IDENTITY(1,1) NOT NULL,
	[id_chitietchidinh] [int] NOT NULL,
	[id_nhanvien] [int] NULL,
	[ten_nhanvien] [nvarchar](100) NULL,
	[ma_cchn] [nvarchar](50) NULL,
	[vitri_thuchien] [nvarchar](50) NULL,
	[ten_vitri] [nvarchar](50) NULL,
	[stt_thuchien] [int] NULL,
	[nguoi_tao] [nvarchar](30) NULL,
	[ngay_tao] [datetime] NULL,
	[nguoi_sua] [nvarchar](30) NULL,
	[ngay_sua] [datetime] NULL,
 CONSTRAINT [PK_kcb_ketqua_ekip] PRIMARY KEY CLUSTERED 
(
	[id_ekip] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


