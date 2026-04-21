
create PROCEDURE [dbo].[Qms_ChoKham_Danhsach_Goilai]
	@maphongkham NVARCHAR(50),
	@makhoakcb NVARCHAR(50)
AS
BEGIN
	DECLARE @NgayHienTai DATETIME 
	SET @NgayHienTai = dbo.trunc(GETDATE())
	SELECT qck.id_kham,
	       qck.id_benhnhan,
	       qck.ma_luotkham,
	       qck.ngay_kham,
	       qck.id_phongkham,
	       qck.trang_thai,
	       format(convert(int,qck.So_Kham),'000')  AS So_Kham,
		   (CASE WHEN  qck.trang_thai = 2 THEN N'Đã gọi loa'
		   WHEN trang_thai = 2 THEN N'Danh sách nhỡ'
		   when Hien_Thi = 1 and qck.trang_thai = 0 THEN N'Chưa khám' else '' end) AS TEN_TRANGTHAI, 
	       qck.uu_tien,
	       qck.ma_khoa,
	       qck.MA_PHONG_STT,
	       qck.Ma_CoSo,
	       qck.Hien_Thi,
	       qck.ten_benhnhan + '-' + convert(nvarchar(10), year (qck.ngay_kham) -  year ( qck.ngay_sinh))  +N'- Tuổi'  AS ten_bn,
	       qck.ngay_sinh,
	       qck.gioi_tinh
	FROM kcb_qms_chokham AS qck 
	WHERE  qck.ngay_kham >= @NgayHienTai 
		   AND qck.MA_PHONG_STT = @maphongkham  
		   AND qck.ma_khoa = @makhoakcb 
END
