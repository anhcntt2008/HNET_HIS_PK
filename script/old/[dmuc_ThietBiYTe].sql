--Drop table L_DanhMucThietBiYTe


CREATE TABLE [dbo].[dmuc_ThietBiYTe](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[STT] [int] NULL,
	[TEN_TB] [nvarchar](500) NOT NULL,
	[KY_HIEU] [nvarchar](500) NULL,
	[CONGTY_SX] [nvarchar](500) NULL,
	[NUOC_SX] [nvarchar](500) NULL,
	[NAM_SX] [nvarchar](4) NULL,
	[NAM_SD] [nvarchar](4) NULL,
	[MA_MAY] [nvarchar](20) NULL,
	[SO_LUU_HANH] [nvarchar](20) NULL,
	[HD_TU] [datetime] NULL,
	[HD_DEN] [datetime] NULL,
 CONSTRAINT [PK_L_DanhMucThietBiYTe] PRIMARY KEY CLUSTERED 
(
	[ID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY]
GO


