
CREATE TABLE [dbo].[goikham_quanly](
	[id_qly] [int] identity(1,1) not null,
	[id_goikham] [int] not null,
	[id_benhnhan] [int] not null,
	[hieuluc_tungay] [datetime] null,
	[hieuluc_denngay] [datetime] null,
	[ngay_tao] [datetime] not null,
	[nguoi_tao] [varchar](20) not null,
	[dathanhtoan] [bit] not null,
	[dakichhoat] [bit] not null,
	[solo] [varchar](50) null,
	[tien_goi] [decimal](18, 0) null,
	[chiet_khau] [decimal](18, 0) null,
	[giamtru_bhyt] [decimal](18, 0) null,
	[ngay_kichhoat] [datetime] null,
	[ghi_chu] [nvarchar](500) null,
	[trangthai_huy] [bit] null,
	[ngay_huy] [datetime] null,
	[nguoi_huy] [nvarchar](20) null,
	[lydo_huy] [nvarchar](100) null,
	[daketthuc] [int] null,
	[ngay_ketthuc] [datetime] null,

 CONSTRAINT [PK_goikham_quanly] PRIMARY KEY CLUSTERED 
(
	[ID_QLY] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO

ALTER TABLE [dbo].[goikham_quanly] ADD  DEFAULT ((0)) FOR [DaKetThuc]
GO


