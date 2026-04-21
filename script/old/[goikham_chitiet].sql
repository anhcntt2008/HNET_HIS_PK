Drop table goikham_chitiet 
go 

CREATE TABLE [dbo].[goikham_chitiet](
	[id_chitiet] [int] IDENTITY(1,1) NOT NULL,
	[id_goikham] [int] NOT NULL,
	[id_dichvu] [int] NOT NULL,
	[id_chitiet_dichvu] [int] NOT NULL,
	[ten_dichvu] [nvarchar](200) NOT NULL,
	[loai_dichvu] [smallint] NOT NULL,
	[so_luong] decimal(18,3) NOT NULL,
	[don_gia] [decimal](18, 3) NULL,
 CONSTRAINT [PK_goikham_chitiet] PRIMARY KEY CLUSTERED 
(
	[id_chitiet] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


