
/****** Object:  Table [dbo].[kcb_qms_chokham]    Script Date: 29/05/2024 10:19:35 AM ******/
DROP TABLE [dbo].[kcb_qms_chokham]
GO

/****** Object:  Table [dbo].[kcb_qms_chokham]    Script Date: 29/05/2024 10:19:35 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[kcb_qms_chokham](
	[id_kham] [int] NOT NULL,
	[so_kham] [nvarchar](20) NOT NULL,
	[loai_qms] [nvarchar](20) NOT NULL,
	[id_benhnhan] [int] NOT NULL,
	[ma_luotkham] [nvarchar](20) NOT NULL,
	[ten_benhnhan] [nvarchar](50) NULL,
	[ngay_sinh] [nvarchar](20) NULL,
	[gioi_tinh] [nvarchar](20) NULL,
	[ngay_kham] [datetime] NULL,
	[id_phongkham] [int] NULL,
	[ten_phongkham] [nvarchar](50) NULL,
	[trang_thai] [tinyint] NULL,
	[uu_tien] [tinyint] NULL,
	[ma_khoa] [nvarchar](20) NULL,
	[ma_phong_stt] [nvarchar](20) NULL,
	[hien_thi] [tinyint] NULL,
	[ma_coso] [nvarchar](20) NULL,
 CONSTRAINT [PK_kcb_qms_chokham] PRIMARY KEY CLUSTERED 
(
	[id_kham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


