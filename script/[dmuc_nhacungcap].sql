

ALTER TABLE [dbo].[dmuc_nhacungcap] DROP CONSTRAINT [DF_dmuc_nhacungcap_trang_thai]
GO

/****** Object:  Table [dbo].[dmuc_nhacungcap]    Script Date: 24/06/2024 14:19:59 PM ******/
DROP TABLE [dbo].[dmuc_nhacungcap]
GO

/****** Object:  Table [dbo].[dmuc_nhacungcap]    Script Date: 24/06/2024 14:19:59 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[dmuc_nhacungcap](
	[id_nhacungcap] [int] IDENTITY(1,1) NOT NULL,
	[ma_nhacungcap] [nvarchar](30) NOT NULL,
	[ten_nhacungcap] [nvarchar](255) NOT NULL,
	[dien_thoai] [nvarchar](30) NULL,
	[dia_chi] [nvarchar](255) NULL,
	[ma_sothue] [nvarchar](30) NULL,
	[dai_dien] [nvarchar](50) NULL,
	[email] [nvarchar](50) NULL,
	[fax] [nvarchar](50) NULL,
	[stt_hienthi] [int] NULL,
	[trang_thai] [tinyint] NULL,
	[mota_them] [nvarchar](255) NULL,
	[nguoi_tao] [nvarchar](30) NULL,
	[ngay_tao] [datetime] NULL,
	[nguoi_sua] [nvarchar](30) NULL,
	[ngay_sua] [datetime] NULL,
	[ip_maytao] [nvarchar](30) NULL,
	[ip_maysua] [nvarchar](30) NULL,
 CONSTRAINT [PK_dmuc_nhacungcap] PRIMARY KEY CLUSTERED 
(
	[id_nhacungcap] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[dmuc_nhacungcap] ADD  CONSTRAINT [DF_dmuc_nhacungcap_trang_thai]  DEFAULT ((0)) FOR [trang_thai]
GO


