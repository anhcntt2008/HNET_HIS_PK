/************************************************************
 * Code formatted by SoftTree SQL Assistant © v7.5.502
 * Time: 22/04/2019 2:20:17 PM
 ************************************************************/

ALTER PROC thanhtoan_update_phanbo_sotien 
@paymentId BIGINT,
@idHinhThuc INT, 
@idNganhang INT,
@tienMat DECIMAL(18, 3) ,
@tienCathe  DECIMAL(18, 3) , 
@tienCno  DECIMAL(18, 3) ,
@username NVARCHAR(30) ,
@ngaySua DATETIME,
@trangThai INT 
AS 
BEGIN
	-- update b?ng thanh toán 
	UPDATE T_Payment
	SET    HT_THANHTOAN = @idHinhThuc, 
	       id_nganhang = @idNganhang,
	       Modify_By = @username,
	       Modify_Date = @ngaySua
	WHERE  Payment_ID = @paymentId
	
	UPDATE T_PHIEUTHU
	SET    Tien_Mat       = @tienMat,
	       Tien_CaThe     = @tienCathe,
	       Tien_CNo       = @tienCno,
	       NGUOI_SUA      = @username,
	       NGAY_SUA       = @ngaySua
	WHERE  Payment_ID     = @paymentId
END
