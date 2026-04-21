



ALTER VIEW [dbo].[v_dmuc_thuoc]
AS
SELECT p.*,
      convert(nvarchar(255), c.ten_loaithuoc) as ten_loaithuoc ,
       c.ma_loaithuoc,
       p.ten_thuoc + (
           CASE 
                WHEN LEN(RTRIM(LTRIM(ISNULL(p.hoat_chat, '')))) > 0 THEN ' (' + 
                     RTRIM(LTRIM(ISNULL(p.hoat_chat, ''))) + ')'
                ELSE ''
           END
       ) AS tenthuoc_bietduoc,
       --  dbo.Viettat(p.ten_thuoc) AS
         '' UnSigned_thuoc,
       ISNULL(
           (
               SELECT TOP 1 1
               FROM   qhe_doituong_thuoc
               WHERE  id_thuoc = p.id_thuoc
           ),
           0
       ) AS co_qhe,
       c.ma_nhomthuoc,
       c.in_rieng,
       c.stt_hthi AS stt_hthi_loaithuoc,
       (
           SELECT TOP 1 TEN
           FROM   dmuc_chung dc
           WHERE  LOAI = 'NHOMTHUOC'
                  AND MA = c.ma_nhomthuoc
       ) AS ten_nhomthuoc,
       (
           SELECT TOP 1 TEN
           FROM   dmuc_chung dc
           WHERE  LOAI = 'DONVITINH'
                  AND MA = p.ma_donvitinh
       ) AS ten_donvitinh,
       (
           SELECT TOP 1 TEN
           FROM   dmuc_chung dc
           WHERE  LOAI = 'DONVITINH'
                  AND MA = p.ma_dvichia
       ) AS ten_donvichia,
       (
           SELECT top 1  TEN
           FROM   dmuc_chung dc
           WHERE  LOAI = 'CACHSUDUNGTHUOC'
                  AND MA = p.cach_sudung
       ) AS ten_cachsudung, 
       -1 AS id_thuockho 
FROM   dmuc_thuoc p
       INNER JOIN dmuc_loaithuoc AS c
            ON  p.id_loaithuoc = c.id_loaithuoc





GO


