
create PROCEDURE [dbo].[Donthuoc_Laythongtin_donthuocngoai] 
@ma_luotkham nvarchar(20) = '22006649', 
@id_benhnhan bigint = 22286, 
@Pres_ID BIGINT  = -1
AS 

DECLARE @ChanDoan NVARCHAR(500)
    DECLARE @mabenhphu NVARCHAR(100)
	DECLARE @mabenhchinh NVARCHAR(100) 
	DECLARE @loidan NVARCHAR(500) 
	SET  @loidan =    STUFF(
                          (
                              SELECT ',' +  kl.chedo_dinhduong 
                              FROM kcb_chandoan_ketluan kl
                              WHERE     kl.ma_luotkham = @ma_luotkham and kl.id_benhnhan = @id_benhnhan --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
                      )
	set  @mabenhphu = STUFF(
                          (
                              SELECT ',' +  kl.mabenh_phu 
                              FROM kcb_chandoan_ketluan kl
                              WHERE     kl.ma_luotkham = @ma_luotkham  and kl.id_benhnhan = @id_benhnhan --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
                      ) 
					  set @mabenhchinh =    STUFF(
                          (
                              SELECT ',' +  kl.mabenh_chinh 
                              FROM kcb_chandoan_ketluan kl
                              WHERE    kl.ma_luotkham = @ma_luotkham and kl.id_benhnhan = @id_benhnhan --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
	)
		Declare @ChanDoanphu nvarchar(500)			  
	SET @ChanDoanphu =  STUFF(
                          (
                              SELECT ',' +  kl.ten_benh 
                              FROM dmuc_benh kl  INNER JOIN  (select t.MA, T.stt from dbo.fromStringintoStringTable_STT( @mabenhphu) as t) AS t 
                            on t.Ma =  kl.ma_benh ORDER BY t.stt
							   --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
                      )  
					  	Declare @ChanDoansobo nvarchar(500)			  
	SET @ChanDoansobo =  isnull(STUFF(
                          (
                              SELECT ',' +  kl.chandoan_kemtheo + ',' + kl.chandoan
                              FROM kcb_chandoan_ketluan kl
                              WHERE    kl.ma_luotkham = @ma_luotkham and kl.id_benhnhan = @id_benhnhan --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
                      ) ,'')
	Declare @ChanDoanchinh nvarchar(500)			  
	SET @ChanDoanchinh =  isnull (STUFF(
                          (
                              SELECT ',' +  kl.mota_benhchinh 
                              FROM kcb_chandoan_ketluan kl
                              WHERE    kl.ma_luotkham = @ma_luotkham and kl.id_benhnhan = @id_benhnhan --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
	), STUFF(
                          (
                              SELECT ',' +  kl.ten_benh 
                              FROM dmuc_benh kl  INNER JOIN  (select t.MA, T.stt from dbo.fromStringintoStringTable_STT( @mabenhchinh) as t) AS t 
                            on t.Ma =  kl.ma_benh ORDER BY t.stt
							   --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
                      ) ) 
					  Declare @ket_luan as nvarchar(255) 

		set @ket_luan =    STUFF(
                          (
                              SELECT ',' +  isnull(kl.KPL6 ,'')
                              FROM kcb_chandoan_ketluan kl
                              WHERE    kl.ma_luotkham = @ma_luotkham --Order by kl.id_kham desc 
                                     FOR 
                                         XML PATH('')
                          ),
                          1,
                          1,
                          ''
	)
	Print @ket_luan
	PRINT @mabenhchinh 
	PRINT @ChanDoanchinh 
	PRINT @ChanDoanphu 
	PRINT @ChanDoansobo
	
SET  @ChanDoan =   ( case when ltrim(rtrim(@ChanDoanphu)) = '' or  @ChanDoanphu is null   then @ChanDoanchinh + ';' + @ChanDoansobo else @ChanDoanchinh + ';' + @ChanDoanphu + ';' + @ChanDoansobo end )
	select c.ten_thuoc, 
	       C.so_luong, 
		   C.cach_dung,  
		   C.ma_luotkham, 
		   C.id_benhhan, 
		   c.id_benhhan as id_donthuoc,
		   C.donvi_tinh AS ten_donvitinh,
	       @mabenhchinh AS  mabenh_chinh,
	       @mabenhphu AS  mabenh_phu, 
	      replace ( replace(  ( case when  ltrim(rtrim(@ChanDoan)) = ',;,' or ltrim(rtrim(@ChanDoan)) = ',,,' or @ChanDoan = ', ,,' or  @ChanDoan = ',' or @ChanDoan = ';' then @ket_luan else isnull(@ChanDoan,'') + '/' + isnull(@ket_luan,'') end ), ';,', ''   ) , ',,' , '' )  AS chan_doan,
	        ( case when ltrim(rtrim(@mabenhphu)) = '' or  @mabenhphu is null   
			then @mabenhchinh else @mabenhchinh + ',' + @mabenhphu end )     AS ma_icd,
	       --(CASE WHEN   isnull(p.loidan_bacsi,'') = ''  THEN @loidan ELSE p.loidan_bacsi END) 
		   ''  AS loidan_bacsi ,
	       --p.TAI_KHAM,
	       --CONVERT(VARCHAR(10), p.ngay_taikham, 103) AS 
		   '' AS  sngay_taikham,
	       tpe.id_doituong_kcb,
	       (
	           SELECT TOP 1 ten_doituong_kcb
	           FROM   dmuc_doituongkcb
	           WHERE  id_doituong_kcb = tpe.id_doituong_kcb
	       ) AS ObjectType_Name,
		    (SELECT TOP 1 kck.cannang
	          FROM kcb_chandoan_ketluan AS kck WHERE kck.ma_luotkham = @ma_luotkham AND kck.id_benhnhan = tpe.id_benhnhan) AS  cannang,
	       tpe.gioi_tinh,
	       tpe.ten_benhnhan,
	       tpe. dia_chi,
	       tpe. nam_sinh, 
		   tpe.trieu_chung,
		   tpe.tuoi, 
		   tpe.dien_thoai,
	       (CASE WHEN tpe.loai_tuoi =0  THEN N'Tuổi' 
	             WHEN tpe.loai_tuoi =1  THEN N'Tháng'
	             WHEN tpe.loai_tuoi =2  THEN N'Tuần'
	             ELSE 'Tuổi' end ) AS loai_tuoi, 
	       tpe. ngay_tiepdon,
	       (tpe.mathe_bhyt + tpe.ma_noicap_bhyt + tpe.ma_kcbbd) AS Insurance_Num,
	       CONVERT(NVARCHAR(10), ngay_sinh, 103) AS sngay_sinh,
	       CONVERT(VARCHAR(10), tpe.ngay_tiepdon, 103) AS sngay_tiepdon, tpe.nguoi_lienhe ,
		   N'ĐƠN THUỐC' as ReportTitle, 
		      '' as ten_kho, 
			 0  don_gia, 
			  (0 * so_luong ) as thanhtien, 
			   '' as ten_phongkham
	FROM kcb_donthuoc_ngoai as  c
	       INNER JOIN v_kcb_luotkham AS tpe
	            ON  tpe.id_benhnhan = c.id_benhhan
	            AND tpe.ma_luotkham = c.ma_luotkham 
 WHERE tpe.ma_luotkham = @ma_luotkham AND tpe.id_benhnhan = @id_benhnhan
	ORDER BY
	       c.stt_in ASC