-- ============================================================
-- TÍCH HỢP KÝ SỐ VỚI BẢNG dmuc_nhanvien CÓ SẴN
-- ============================================================
-- YÊU CẦU SCHEMA:
--   dmuc_nhanvien.user_name   VARCHAR(50)        - username login
--   dmuc_nhanvien.sign_pass   NVARCHAR(256)      - "saltBase64:hashBase64"
--   dmuc_nhanvien.sign_user   NVARCHAR(MAX)      - JSON chứa key + cert
--   dmuc_nhanvien.sign_image  IMAGE              - PNG chữ ký
-- ============================================================

-- ============================================================
-- 1. AUDIT LOG TABLE
-- ============================================================
IF OBJECT_ID('dbo.SignAuditLog', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.SignAuditLog
    (
        LogId               BIGINT IDENTITY(1,1) PRIMARY KEY,
        EventTime           DATETIME NOT NULL DEFAULT GETDATE(),
        EventType           NVARCHAR(50) NOT NULL,
        UserId              INT NULL,
        Username            NVARCHAR(100) NULL,
        FileName            NVARCHAR(500) NULL,
        FileHash            NVARCHAR(128) NULL,
        OutputPath          NVARCHAR(500) NULL,
        Reason              NVARCHAR(500) NULL,
        SignLocation        NVARCHAR(200) NULL,
        PageNumber          INT NULL,
        SignatureFieldName  NVARCHAR(100) NULL,
        MachineName         NVARCHAR(100) NULL,
        WindowsUser         NVARCHAR(100) NULL,
        IpAddress           NVARCHAR(50) NULL,
        IsSuccess           BIT NOT NULL DEFAULT 1,
        ErrorMessage        NVARCHAR(MAX) NULL,
        DurationMs          INT NULL,
        BatchId             NVARCHAR(50) NULL,
        BatchStep           INT NULL
    );
    CREATE INDEX IX_SignAuditLog_EventTime ON dbo.SignAuditLog(EventTime DESC);
    CREATE INDEX IX_SignAuditLog_UserId    ON dbo.SignAuditLog(UserId, EventTime DESC);
    CREATE INDEX IX_SignAuditLog_EventType ON dbo.SignAuditLog(EventType, EventTime DESC);
    PRINT N'✓ Tạo bảng SignAuditLog';
END
ELSE
    PRINT N'✓ Bảng SignAuditLog đã tồn tại';
GO

-- ============================================================
-- 2. SP_Sign_User_GetSalt
-- Lấy salt của user để client hash password trước khi gửi lên
-- Trả về salt giả nếu user không tồn tại (tránh user enumeration)
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_GetSalt
    @Username VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @SignPass NVARCHAR(256);
    SELECT TOP 1 @SignPass = sign_pass
    FROM dbo.dmuc_nhanvien
    WHERE user_name = @Username AND ISNULL(trang_thai, 1) = 1;

    IF @SignPass IS NULL OR CHARINDEX(':', @SignPass) = 0
    BEGIN
        -- User chưa đăng ký hoặc không tồn tại → trả salt giả (deterministic)
        SELECT CONVERT(NVARCHAR(256),
            CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', @Username + '_fake_salt'), 2)) AS SaltBase64,
            CAST(0 AS BIT) AS IsRegistered;
    END
    ELSE
    BEGIN
        SELECT
            LEFT(@SignPass, CHARINDEX(':', @SignPass) - 1) AS SaltBase64,
            CAST(1 AS BIT) AS IsRegistered;
    END
END
GO

-- ============================================================
-- 3. SP_Sign_User_Login
-- Xác thực và trả về đầy đủ thông tin user để ký
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_Login
    @Username     VARCHAR(50),
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserId SMALLINT, @StoredPass NVARCHAR(256), @StoredHash NVARCHAR(256);

    SELECT TOP 1
        @UserId     = id_nhanvien,
        @StoredPass = sign_pass
    FROM dbo.dmuc_nhanvien
    WHERE user_name = @Username AND ISNULL(trang_thai, 1) = 1;

    IF @UserId IS NULL
    BEGIN
        RAISERROR(N'Sai tên đăng nhập hoặc mật khẩu', 16, 1);
        RETURN;
    END

    IF @StoredPass IS NULL OR CHARINDEX(':', @StoredPass) = 0
    BEGIN
        RAISERROR(N'User chưa đăng ký chức năng ký số. Liên hệ quản trị viên.', 16, 1);
        RETURN;
    END

    SET @StoredHash = SUBSTRING(@StoredPass, CHARINDEX(':', @StoredPass) + 1, 256);

    IF @StoredHash <> @PasswordHash
    BEGIN
        RAISERROR(N'Sai tên đăng nhập hoặc mật khẩu', 16, 1);
        RETURN;
    END

    SELECT
        id_nhanvien      AS UserId,
        user_name        AS Username,
        ten_nhanvien     AS FullName,
        sign_user        AS SignKeyData,
        sign_image       AS SignatureImage,
        ma_nhanvien      AS EmployeeCode,
        ma_chungchi      AS CCHN,
        dien_thoai       AS Phone
    FROM dbo.dmuc_nhanvien
    WHERE id_nhanvien = @UserId;
END
GO

-- ============================================================
-- 4. SP_Sign_User_Register
-- Đăng ký ký số cho nhân viên đã có trong dmuc_nhanvien
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_Register
    @Username       VARCHAR(50),
    @PasswordSalt   NVARCHAR(256),
    @PasswordHash   NVARCHAR(256),
    @SignKeyData    NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserId SMALLINT;
    SELECT @UserId = id_nhanvien FROM dbo.dmuc_nhanvien WHERE user_name = @Username;

    IF @UserId IS NULL
    BEGIN
        RAISERROR(N'Không tìm thấy nhân viên có user_name này', 16, 1);
        RETURN;
    END

    UPDATE dbo.dmuc_nhanvien
    SET sign_pass = @PasswordSalt + ':' + @PasswordHash,
        sign_user = @SignKeyData,
        ngay_sua  = GETDATE(),
        nguoi_sua = SUSER_SNAME()
    WHERE id_nhanvien = @UserId;

    SELECT @UserId AS UserId;
END
GO

-- ============================================================
-- 5. SP_Sign_User_ChangePassword
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_ChangePassword
    @UserId            SMALLINT,
    @OldPasswordHash   NVARCHAR(256),
    @NewPasswordSalt   NVARCHAR(256),
    @NewPasswordHash   NVARCHAR(256),
    @NewSignKeyData    NVARCHAR(MAX)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StoredPass NVARCHAR(256), @StoredHash NVARCHAR(256);
    SELECT @StoredPass = sign_pass FROM dbo.dmuc_nhanvien WHERE id_nhanvien = @UserId;

    IF @StoredPass IS NULL OR CHARINDEX(':', @StoredPass) = 0
    BEGIN
        RAISERROR(N'User chưa đăng ký ký số', 16, 1);
        RETURN;
    END

    SET @StoredHash = SUBSTRING(@StoredPass, CHARINDEX(':', @StoredPass) + 1, 256);
    IF @StoredHash <> @OldPasswordHash
    BEGIN
        RAISERROR(N'Mật khẩu cũ không đúng', 16, 1);
        RETURN;
    END

    UPDATE dbo.dmuc_nhanvien
    SET sign_pass = @NewPasswordSalt + ':' + @NewPasswordHash,
        sign_user = @NewSignKeyData,
        ngay_sua  = GETDATE()
    WHERE id_nhanvien = @UserId;
END
GO

-- ============================================================
-- 6. SP update/delete ảnh chữ ký
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_UpdateSignatureImage
    @UserId         SMALLINT,
    @PasswordHash   NVARCHAR(256),
    @SignatureImage IMAGE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StoredPass NVARCHAR(256), @StoredHash NVARCHAR(256);
    SELECT @StoredPass = sign_pass FROM dbo.dmuc_nhanvien WHERE id_nhanvien = @UserId;

    IF @StoredPass IS NULL OR CHARINDEX(':', @StoredPass) = 0
    BEGIN
        RAISERROR(N'User chưa đăng ký ký số', 16, 1);
        RETURN;
    END

    SET @StoredHash = SUBSTRING(@StoredPass, CHARINDEX(':', @StoredPass) + 1, 256);
    IF @StoredHash <> @PasswordHash
    BEGIN
        RAISERROR(N'Mật khẩu không đúng', 16, 1);
        RETURN;
    END

    UPDATE dbo.dmuc_nhanvien
    SET sign_image = @SignatureImage,
        ngay_sua   = GETDATE()
    WHERE id_nhanvien = @UserId;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_DeleteSignatureImage
    @UserId       SMALLINT,
    @PasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @StoredPass NVARCHAR(256), @StoredHash NVARCHAR(256);
    SELECT @StoredPass = sign_pass FROM dbo.dmuc_nhanvien WHERE id_nhanvien = @UserId;

    IF @StoredPass IS NULL OR CHARINDEX(':', @StoredPass) = 0 OR
       SUBSTRING(@StoredPass, CHARINDEX(':', @StoredPass) + 1, 256) <> @PasswordHash
    BEGIN
        RAISERROR(N'Mật khẩu không đúng', 16, 1);
        RETURN;
    END

    UPDATE dbo.dmuc_nhanvien
    SET sign_image = NULL, ngay_sua = GETDATE()
    WHERE id_nhanvien = @UserId;
END
GO

-- ============================================================
-- 7. SP_Sign_User_List - user ĐÃ đăng ký ký số
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_List
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        id_nhanvien    AS UserId,
        user_name      AS Username,
        ten_nhanvien   AS FullName,
        ma_nhanvien    AS EmployeeCode
    FROM dbo.dmuc_nhanvien
    WHERE ISNULL(trang_thai, 1) = 1
      AND sign_pass IS NOT NULL
      AND CHARINDEX(':', sign_pass) > 0
      AND user_name IS NOT NULL
    ORDER BY ten_nhanvien;
END
GO

-- ============================================================
-- 8. SP_Sign_User_ListAll - tất cả nhân viên (cho admin)
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_Sign_User_ListAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        id_nhanvien    AS UserId,
        user_name      AS Username,
        ten_nhanvien   AS FullName,
        ma_nhanvien    AS EmployeeCode,
        CASE WHEN sign_pass IS NOT NULL AND CHARINDEX(':', sign_pass) > 0
             THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS IsRegistered,
        CASE WHEN sign_image IS NOT NULL THEN CAST(1 AS BIT) ELSE CAST(0 AS BIT) END AS HasImage
    FROM dbo.dmuc_nhanvien
    WHERE ISNULL(trang_thai, 1) = 1
      AND user_name IS NOT NULL
    ORDER BY ten_nhanvien;
END
GO

-- ============================================================
-- 9. Audit log SPs
-- ============================================================
CREATE OR ALTER PROCEDURE dbo.SP_AuditLog_Insert
    @EventType          NVARCHAR(50),
    @UserId             INT = NULL,
    @Username           NVARCHAR(100) = NULL,
    @FileName           NVARCHAR(500) = NULL,
    @FileHash           NVARCHAR(128) = NULL,
    @OutputPath         NVARCHAR(500) = NULL,
    @Reason             NVARCHAR(500) = NULL,
    @SignLocation       NVARCHAR(200) = NULL,
    @PageNumber         INT = NULL,
    @SignatureFieldName NVARCHAR(100) = NULL,
    @MachineName        NVARCHAR(100) = NULL,
    @WindowsUser        NVARCHAR(100) = NULL,
    @IpAddress          NVARCHAR(50)  = NULL,
    @IsSuccess          BIT = 1,
    @ErrorMessage       NVARCHAR(MAX) = NULL,
    @DurationMs         INT = NULL,
    @BatchId            NVARCHAR(50)  = NULL,
    @BatchStep          INT = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.SignAuditLog
        (EventType, UserId, Username, FileName, FileHash, OutputPath,
         Reason, SignLocation, PageNumber, SignatureFieldName,
         MachineName, WindowsUser, IpAddress,
         IsSuccess, ErrorMessage, DurationMs, BatchId, BatchStep)
    VALUES
        (@EventType, @UserId, @Username, @FileName, @FileHash, @OutputPath,
         @Reason, @SignLocation, @PageNumber, @SignatureFieldName,
         @MachineName, @WindowsUser, @IpAddress,
         @IsSuccess, @ErrorMessage, @DurationMs, @BatchId, @BatchStep);
    SELECT SCOPE_IDENTITY() AS LogId;
END
GO

CREATE OR ALTER PROCEDURE dbo.SP_AuditLog_Query
    @FromDate    DATETIME = NULL,
    @ToDate      DATETIME = NULL,
    @UserId      INT = NULL,
    @Username    NVARCHAR(100) = NULL,
    @EventType   NVARCHAR(50) = NULL,
    @FileName    NVARCHAR(500) = NULL,
    @OnlyFailed  BIT = 0,
    @BatchId     NVARCHAR(50) = NULL,
    @Top         INT = 500
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP (@Top)
        LogId, EventTime, EventType, UserId, Username,
        FileName, FileHash, OutputPath,
        Reason, SignLocation, PageNumber, SignatureFieldName,
        MachineName, WindowsUser, IpAddress,
        IsSuccess, ErrorMessage, DurationMs, BatchId, BatchStep
    FROM dbo.SignAuditLog
    WHERE (@FromDate   IS NULL OR EventTime >= @FromDate)
      AND (@ToDate     IS NULL OR EventTime <= @ToDate)
      AND (@UserId     IS NULL OR UserId = @UserId)
      AND (@Username   IS NULL OR Username = @Username)
      AND (@EventType  IS NULL OR EventType = @EventType)
      AND (@FileName   IS NULL OR FileName LIKE '%' + @FileName + '%')
      AND (@OnlyFailed = 0 OR IsSuccess = 0)
      AND (@BatchId    IS NULL OR BatchId = @BatchId)
    ORDER BY EventTime DESC;
END
GO

PRINT N'=========================================================';
PRINT N'✓ Migration hoàn tất. Các SP đã sẵn sàng:';
PRINT N'   - SP_Sign_User_GetSalt';
PRINT N'   - SP_Sign_User_Login';
PRINT N'   - SP_Sign_User_Register';
PRINT N'   - SP_Sign_User_ChangePassword';
PRINT N'   - SP_Sign_User_UpdateSignatureImage';
PRINT N'   - SP_Sign_User_DeleteSignatureImage';
PRINT N'   - SP_Sign_User_List';
PRINT N'   - SP_Sign_User_ListAll';
PRINT N'   - SP_AuditLog_Insert';
PRINT N'   - SP_AuditLog_Query';
PRINT N'=========================================================';
PRINT N'Bước tiếp theo: Mở ứng dụng → Menu Công cụ → Quản lý đăng ký ký số (Ctrl+R)';
PRINT N'Chọn nhân viên → bấm "Đăng ký ký số" → hệ thống tự sinh cặp khóa';
GO
