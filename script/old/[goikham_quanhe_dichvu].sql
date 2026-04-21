

CREATE TABLE[dbo].[goikham_quanhe_dichvu](
	[id_qhe] [int] identity(1,1) not null,
	[id_qly] [int] not null,
	[id_goikham] [int] not null,
	[id_dichvu] [int] not null,
	[id_chitiet_dichvu] [int] not null,
	[ten_dichvu] [nvarchar](200) not null,
	[so_luong] decimal(18,2) null,
	[loai_dichvu] [smallint] null,
	[don_gia] [decimal](18, 3) null,
	[trang_thai] [tinyint] null,
	[soluong_dung] [decimal](10, 2) null,
	[miengiam] [decimal](18, 2) null,

 CONSTRAINT [PK_goikham_quanhe_dichvu] PRIMARY KEY CLUSTERED 
(
	[ID_QHE] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


