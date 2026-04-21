/************************************************************
 * Code formatted by SoftTree SQL Assistant © v7.5.502
 * Time: 22/04/2019 5:36:56 PM
 ************************************************************/



ALTER PROCEDURE [dbo].[T_Payment_Insert]
(
    @PaymentId             BIGINT OUTPUT,
    @PatientCode           VARCHAR(20),
    @PatientId             INT,
    @PaymentDate           DATETIME,
    @StaffId               INT,
    @Status                INT,
    @CreatedBy             NVARCHAR(50),
    @CreatedDate           DATETIME,
    @ModifyDate            DATETIME,
    @ModifyBy              NVARCHAR(50),
    @PaymentCode           VARCHAR(50),
    @KieuThanhToan         INT,
    @DaIn                  INT,
    @NgayIn                DATETIME,
    @NgayThop              DATETIME,
    @NguoiIn               NVARCHAR(50),
    @NguoiThop             NVARCHAR(50),
    @TrongGoi              INT,
    @IP_MAY_TAO            NVARCHAR(50),
    @IP_MAC_TAO            NVARCHAR(100),
    @MA_KHOA_THIEN         NVARCHAR(50),
    @HT_THANHTOAN          INT,
    @Ma_CoSo               NVARCHAR(10),
    @SO_TIEN_THANHTOAN     DECIMAL(18, 3),
    @LY_DO_HUY             NVARCHAR(100),
    @SO_TIEN_KHTRA         DECIMAL(18, 3),
    @idNganHang            INT
)
AS
	DECLARE @AccountName NVARCHAR(50)
	DECLARE @NgayChot DATETIME
	DECLARE @MA_KIEU_TTOAN NVARCHAR(50)
	IF @StaffId < 0
	BEGIN
	    SET @StaffId = (
	            SELECT TOP 1 LS.Staff_ID
	            FROM   L_Staffs ls
	            WHERE  LS.UID = @CreatedBy
	        )
	END
	
	IF ISNULL(@HT_THANHTOAN, 0) <= 0
	BEGIN
	    SET @HT_THANHTOAN = 1
	END	   
	
	SET @PaymentCode = dbo.LAO_KHOA_PaymentCode(@PaymentDate, @MA_KHOA_THIEN, @KieuThanhToan)
	SET @MA_KIEU_TTOAN = dbo.KIEU_THANHTOAN(ISNULL(@KieuThanhToan, 0))
	INSERT INTO [dbo].[T_Payment]
	  (
	    [Patient_Code],
	    [Patient_ID],
	    [Payment_Date],
	    [Staff_ID],
	    [Status],
	    [Created_By],
	    [Created_Date],
	    [Modify_Date],
	    [Modify_By],
	    [Payment_Code],
	    [Kieu_ThanhToan],
	    [Da_In],
	    [Ngay_In],
	    [Ngay_THop],
	    [Nguoi_In],
	    [Nguoi_THop],
	    [TRONG_GOI],
	    IP_MAY_TAO,
	    IP_MAC_TAO,
	    MA_KHOA_THIEN,
	    NGAY_CHOT,
	    MA_KIEU_TTOAN,
	    HT_THANHTOAN,
	    Ma_CoSo,
	    SO_TIEN_THANHTOAN,
	    LY_DO_HUY,
	    SOTIEN_KH_TRA,
	    id_nganhang
	  )
	VALUES
	  (
	    @PatientCode,
	    @PatientId,
	    @PaymentDate,
	    @StaffId,
	    ISNULL(@Status, 0),
	    @CreatedBy,
	    @CreatedDate,
	    @ModifyDate,
	    @ModifyBy,
	    @PaymentCode,
	    ISNULL(@KieuThanhToan, 0),
	    ISNULL(@DaIn, 0),
	    @NgayIn,
	    @NgayThop,
	    @NguoiIn,
	    @NguoiThop,
	    ISNULL(@TrongGoi, 0),
	    @IP_MAY_TAO,
	    @IP_MAC_TAO,
	    @MA_KHOA_THIEN,
	    @NgayChot,
	    @MA_KIEU_TTOAN,
	    @HT_THANHTOAN,
	    @Ma_CoSo,
	    @SO_TIEN_THANHTOAN,
	    @LY_DO_HUY,
	    @SO_TIEN_KHTRA,
	    @idNganHang
	  )
	
	-- Get the identity value
	SET @PaymentId = SCOPE_IDENTITY()
	
	IF @KieuThanhToan = 1
	BEGIN
	    UPDATE T_Patient_Exam
	    SET    Hos_status         = 3
	    WHERE  Patient_Code       = @PatientCode
	           AND Patient_ID     = @PatientId
	END