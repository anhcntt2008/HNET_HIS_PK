

ALTER VIEW [dbo].[v_dmuc_diachinh]
AS
select p.ma_diachinh, 
       p.ten_diachinh, 
	   p.ma_cha, 
	   p.stt_hthi, 
	   p.loai_diachinh, 
	   p.mota_them, 
	   p.ma_code, 
(case p.loai_diachinh when 0 then N'Các Tỉnh/Thành phố' else isnull((select TOP 1 ten_diachinh from dmuc_diachinh where ma_diachinh=p.ma_cha),'') end) as ten_diachinh_captren,
(case p.loai_diachinh when 0 then N'Tỉnh/TP' when 1 then N'Quận/huyện' else N'Xã/Phường' end) as ten_loaidiachinh
from dmuc_diachinh p 
GO


