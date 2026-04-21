
/****** Object:  Index [PK_kcb_thanhtoan_phanbotheoPTTT]    Script Date: 26/05/2023 4:48:59 PM ******/
ALTER TABLE [dbo].[kcb_thanhtoan_phanbotheoPTTT] DROP CONSTRAINT [PK_kcb_thanhtoan_phanbotheoPTTT] WITH ( ONLINE = OFF )
GO

SET ANSI_PADDING ON
GO

/****** Object:  Index [PK_kcb_thanhtoan_phanbotheoPTTT]    Script Date: 26/05/2023 4:48:59 PM ******/
ALTER TABLE [dbo].[kcb_thanhtoan_phanbotheoPTTT] ADD  CONSTRAINT [PK_kcb_thanhtoan_phanbotheoPTTT] PRIMARY KEY CLUSTERED 
(
	[id_thanhtoan] ASC,
	[ma_pttt] ASC,
	[loai_phanbo] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, SORT_IN_TEMPDB = OFF, IGNORE_DUP_KEY = OFF, ONLINE = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
GO


