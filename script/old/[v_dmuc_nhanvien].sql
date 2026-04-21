


ALTER VIEW [dbo].[v_dmuc_nhanvien]
AS
SELECT p.*,
       0 AS CHON,
       ISNULL(
           (
               SELECT TOP 1 ten
               FROM   dmuc_chung
               WHERE  MA = p.ma_loainhanvien
                      AND LOAI = 'LOAINHANVIEN'
           ),
           ''
       ) AS ten_loainhanvien,
       (
           SELECT TOP 1 ten_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_khoa
       ) AS ten_khoa_bv,
       (
           SELECT TOP 1 ten_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_phong
       ) AS ten_phong
from dmuc_nhanvien p 








GO


