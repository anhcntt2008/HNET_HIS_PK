

create PROCEDURE [dbo].[Dmuc_dungchung_MaDoiTuong_KCB]
	@LOAI NVARCHAR(20),
	@MOTA_THEM NVARCHAR(200),
	@MA NVARCHAR(200)
AS
BEGIN
	SET NOCOUNT ON 
	SET DEADLOCK_PRIORITY NORMAL
	--SET @dungchung 
	SELECT d.MA,
	       d.LOAI,
	       d.TEN,
	       d.STT_HTHI,
	       d.TRANG_THAI,
	       d.TRANGTHAI_MACDINH,
	       d.MOTA_THEM,
	       d.NGUOI_TAO,
	       d.NGAY_TAO,
	       d.NGUOI_SUA,
	       d.NGAY_SUA
	FROM   dbo.dmuc_chung           AS d 
	       LEFT JOIN dmuc_kieudmuc   AS dk
	            ON  d.LOAI = dk.MA_LOAI
	WHERE  (@LOAI = 'ALL' OR d.LOAI = @LOAI)
	    	     and (@MOTA_THEM = '-1' or d.MOTA_THEM = @MOTA_THEM)
				 and (@MA = '-1' or d.MA = @MA)
END
	