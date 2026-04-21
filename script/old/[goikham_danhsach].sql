
CREATE TABLE [dbo].[goikham_danhsach](
	[id_goikham] [int] IDENTITY(1,1) NOT NULL,
	[ma_goikham] [varchar](30) NULL,
	[ten_goikham] [nvarchar](250) NULL,
	[tien_goikham] [decimal](18, 3) NULL,
	[chiet_khau] [decimal](18, 3) NULL,
	[giamtru_bhyt] [decimal](18, 3) NULL,
	[hieuluc_tungay] [datetime] NULL,
	[hieuluc_denngay] [datetime] NULL,
	[hieu_luc] [bit] NOT NULL,
 CONSTRAINT [PK_GOI_DANHSACH] PRIMARY KEY CLUSTERED 
(
	[id_goikham] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


