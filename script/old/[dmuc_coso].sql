

ALTER TABLE [dbo].[dmuc_coso] DROP CONSTRAINT [DF__dmuc_coso__VIBank__17D3CE7F]
GO

ALTER TABLE [dbo].[dmuc_coso] DROP CONSTRAINT [DF_dmuc_coso_Hien_Thi]
GO

/****** Object:  Table [dbo].[dmuc_coso]    Script Date: 20/06/2023 22:07:47 PM ******/
DROP TABLE [dbo].[dmuc_coso]
GO

/****** Object:  Table [dbo].[dmuc_coso]    Script Date: 20/06/2023 22:07:47 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

CREATE TABLE [dbo].[dmuc_coso](
	[ma_coso] [nvarchar](10) NOT NULL,
	[ten_coso] [nvarchar](50) NOT NULL,
	[dia_chi] [nvarchar](200) NOT NULL,
	[dien_thoai] [nvarchar](200) NOT NULL,
	[email] [nvarchar](100) NULL,
	[donvi_captren] [nvarchar](100) NULL,
	[website] [nvarchar](100) NULL,
	[logo] [image] NULL,
	[stt_hienthi] [smallint] NULL,
	[ghi_chu] [nvarchar](255) NULL,
	[hien_thi] [bit] NULL,
	[tructuyen] [bit] NULL,
 CONSTRAINT [PK_dmuc_coso] PRIMARY KEY CLUSTERED 
(
	[ma_coso] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON) ON [PRIMARY]
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]
GO

ALTER TABLE [dbo].[dmuc_coso] ADD  CONSTRAINT [DF_dmuc_coso_Hien_Thi]  DEFAULT ((1)) FOR [hien_thi]
GO

ALTER TABLE [dbo].[dmuc_coso] ADD  CONSTRAINT [DF__dmuc_coso__VIBank__17D3CE7F]  DEFAULT ((0)) FOR [tructuyen]
GO


insert into dmuc_coso
( 
ma_coso, 
ten_coso, 
dia_chi, 
dien_thoai, 
email, 
donvi_captren, 
website, 
logo, 
stt_hienthi,
hien_thi
) 
select top 1 'BV01', 
       sName, 
	   sAddress, 
	   sPhone, 
	   sEMAIL,
	   sParentBranchName, 
	   website, 
	   logo, 
	   1, 
	   1
From Sys_ManagementUnit