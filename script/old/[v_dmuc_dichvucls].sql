






ALTER VIEW [dbo].[v_dmuc_dichvucls]
AS
SELECT p.*,
       0 AS CHON,
       c.MA AS ma_loaidichvu,
       c.MOTA_THEM AS NHOM_CLS,
       ISNULL(
           (
               SELECT TEN
               FROM   dmuc_chung
               WHERE  MA = p.nhom_baocao
                      AND LOAI = 'NHOMBAOCAOCLS'
           ),
           'XN'
       ) AS ten_nhombaocao_dichvu,
       '' AS ten_vungkhaosat,
       ISNULL(
           (
               SELECT TEN
               FROM   dmuc_chung
               WHERE  MA = p.nhom_in_cls
                      AND LOAI = 'NHOM_INPHIEU_CLS'
           ),
           N'PHIẾU CHỈ ÐỊNH CẬN LÂM SÀNG'
       ) AS ten_nhominphieucls,
       ISNULL(
           (
               SELECT TEN
               FROM   dmuc_chung
               WHERE  MA = p.ma_donvichitieu
                      AND LOAI = 'DONVITINH'
           ),
           N'Unknown'
       ) AS ten_donvichitieu,
       ISNULL(
           (
               SELECT TEN
               FROM   dmuc_chung
               WHERE  MA = p.ma_quychuan_sosanh
                      AND LOAI = 'QUYCHUAN'
           ),
           N'Unknown'
       ) AS ten_quychuan_sosanh,
       ISNULL(
           (
               SELECT stt_hthi
               FROM   dmuc_chung
               WHERE  MA = p.nhom_in_cls
                      AND LOAI = 'NHOM_INPHIEU_CLS'
           ),
           0
       ) AS stt_hthi_nhominphieucls,
       c.TEN AS ten_loaidichvu,
       c.mota_them AS mota_them_loaidvu,
       c.stt_hthi AS stt_hthi_loaidvu,
       (
           SELECT ten_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_khoa_thuchien
       ) AS ten_khoa_thuchien,
       (
           SELECT ma_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_khoa_thuchien
       ) AS ma_khoa_thuchien,
       (
           SELECT ten_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_phong_thuchien
       ) AS ten_phong_thuchien,
       (
           SELECT ma_khoaphong
           FROM   dmuc_khoaphong
           WHERE  id_khoaphong = p.id_phong_thuchien
       ) AS ma_phong_thuchien
FROM   dmuc_dichvucls p
       LEFT JOIN (
                SELECT *
                FROM   dmuc_chung
                WHERE  LOAI = 'LOAIDICHVUCLS'
            ) AS c
            ON  p.id_loaidichvu = c.MA

































GO


