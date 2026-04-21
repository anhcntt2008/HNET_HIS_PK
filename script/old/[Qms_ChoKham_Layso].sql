--select (FORMAT(MIN(1), '00'))

create PROCEDURE [dbo].[Qms_ChoKham_Layso]
	@maphongkham NVARCHAR(50),
	@makhoakcb NVARCHAR(50),
	@regId int, 
	@soqms INT OUTPUT,
	@tongso INT OUTPUT,
	@id_kham INT OUTPUT,
	@isUuTien INT OUTPUT,
	@ten_bn NVARCHAR(50) OUTPUT
AS
BEGIN 
if @regId >0
 begin 
     SELECT TOP 1 @soqms = ISNULL(FORMAT(MIN(convert(int,qck.So_Kham)), '00'), 0),
	       @id_kham        = qck.id_kham,
	       @isUuTien     = qck.uu_tien,
	       @ten_bn       = ( qck.ten_benhnhan + ' ' + CONVERT(NVARCHAR(10),  YEAR(qck.ngay_kham) -YEAR(qck.ngay_sinh) ) + N' tuổi')
	FROM   kcb_qms_chokham AS qck
	WHERE  qck.MA_PHONG_STT = @maphongkham
	       AND qck.ma_khoa = @makhoakcb
	       AND qck.ngay_kham >= dbo.trunc(GETDATE())
	       AND qck.trang_thai in (0,1)
	       AND qck.id_kham = @regId
	       
	GROUP BY
	       qck.id_kham,
	       qck.uu_tien,
	       qck.ten_benhnhan,
	       ngay_kham,
	       ngay_sinh 
		   
	SELECT @tongso = MAX(qck.So_Kham)
	FROM   kcb_qms_chokham AS qck
	WHERE  qck.MA_PHONG_STT = @maphongkham
	       AND qck.ma_khoa = @makhoakcb
	       AND qck.ngay_kham >= dbo.trunc(GETDATE())  

	-- update trang thái đang được gọi  
	UPDATE kcb_qms_chokham
	SET    trang_thai    = 1
	WHERE   id_kham      = @regId 
	       and trang_thai != 3 
	       --AND qck.[Status] =0


 end 
 else 
 begin  

  SELECT TOP 1 @soqms = ISNULL(FORMAT(MIN(convert(int,qck.So_Kham)), '00'), 0),
	       @id_kham        = qck.id_kham,
	       @isUuTien     = qck.uu_tien,
	       @ten_bn       = ( qck.ten_benhnhan + ' ' + CONVERT(NVARCHAR(10), YEAR(qck.ngay_kham) -YEAR(qck.ngay_sinh)) + N' tuổi'
	       )
	FROM   kcb_qms_chokham AS qck
	WHERE  qck.MA_PHONG_STT = @maphongkham
	       AND qck.ma_khoa = @makhoakcb
	       AND qck.ngay_kham >= dbo.trunc(GETDATE())
	       AND qck.trang_thai in (0,1)
	       --AND qck.Hien_Thi = 1
	       
	GROUP BY
	       qck.id_kham,
	       qck.uu_tien,
	       qck.ten_benhnhan,
	       ngay_kham,
	       ngay_sinh
	Print @id_kham
	
	SELECT @tongso = MAX(qck.So_Kham)
	FROM   kcb_qms_chokham AS qck
	WHERE  qck.MA_PHONG_STT = @maphongkham
	       AND qck.ma_khoa = @makhoakcb
	       AND qck.ngay_kham >= dbo.trunc(GETDATE()) 
		   
	-- update trang thái đang được gọi  
	UPDATE kcb_qms_chokham
	SET    trang_thai    = 1
	WHERE   id_kham      = @id_kham 
	       and trang_thai != 3 
	       --AND qck.[Status] =0
 end 
 
 end