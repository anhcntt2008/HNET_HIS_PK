

ALTER VIEW [dbo].[v_dmuc_khoaphong]
AS
select 0 as chon,p.*,isnull((select TOP 1 TEN from dmuc_chung where LOAI='DONVITINH'
and MA=p.ma_donvitinh),'') as ten_donvitinh,
isnull((select TOP 1 ten_khoaphong from dmuc_khoaphong where
 id_khoaphong=p.ma_cha),N'CÁC KHOA') as ten_khoaphong_captren,
(case phong_chucnang when 0 then N'Chuyên môn' else N'Chức năng' end) as ten_loaikhoaphong,
(case kieu_khoaphong when 'KHOA' then N'Khoa' else N'Phòng' end) as ten_kieukhoaphong
from dmuc_khoaphong p 




GO


