create PROC [dbo].[sp_XML_ThongTuBHYT_130_GetData]
@ma_luotkham AS NVARCHAR(20) = '17000015'
AS 
SELECT * FROM XML_QD130_1 x WHERE x.MA_LK = @ma_luotkham 
SELECT * FROM XML_QD130_2 x WHERE x.MA_LK = @ma_luotkham
SELECT * FROM XML_QD130_3 x WHERE x.MA_LK = @ma_luotkham
SELECT * FROM XML_QD130_4 x WHERE x.ma_lk = @ma_luotkham
SELECT * FROM XML_QD130_5 x WHERE x.MA_LK = @ma_luotkham 
SELECT * FROM XML_QD130_6 x WHERE x.MA_LK = @ma_luotkham
SELECT * FROM XML_QD130_11 x WHERE x.MA_LK = @ma_luotkham