# Các lỗi đã fix - Compatibility .NET 4.0 / C# 4.0 / SubSonic 2.2

## Tổng quan

Package này đã được điều chỉnh để tương thích **100% với .NET Framework 4.0, C# 4.0, SubSonic 2.2**.

Tất cả pattern C# 6+ (auto-property initializer, null-conditional `?.`, string interpolation, `nameof()`, expression-bodied members) đã được loại bỏ.

---

## Fix list chi tiết

### 1. `PrintPreviewController.cs` — REWRITE HOÀN TOÀN

**Các lỗi đã sửa:**

| # | Lỗi | Fix |
|---|---|---|
| 1 | `public long FileId { get; private set; } = -1;` (C# 6+ auto-property initializer) | Backing field `_fileId = -1` + manual property |
| 2 | `_localPdfPath.ToLower().Replace(".pdf", "_signed.pdf")` có thể lỗi nếu filename không có đuôi | `.Substring(0, len-4) + "_signed.pdf"` |
| 3 | `_objReport.IsSign == 1` - không an toàn nếu là int? | Helper `IsReportRequiresSign()` với `int.TryParse` |
| 4 | Truy cập `MaLuotkham`, `MaBaocao` không check null | Helper `GetMaLuotkham()`, `GetMaBaocao()` |
| 5 | Thiếu error handling cho `ExportToDisk`, `WriteAllBytes`... | Try-catch chi tiết từng block |

**Public API giữ nguyên:**
```csharp
string EnsureLocalFile();
string SignAndUpload(IPdfSigner signer, SignatureAreaResult area);
string ResignFlow();
void Cleanup();

// Properties:
string LocalPdfPath { get; }
string RelativePath { get; }
long FileId { get; }
bool IsAlreadySigned { get; }
```

---

### 2. `FileRepository.cs` — REWRITE HOÀN TOÀN

**Các lỗi đã sửa:**

| # | Lỗi | Fix |
|---|---|---|
| 1 | Object initializer `new KcbThongtinFile { MaLuotkham = ... }` | Setter explicit từng property |
| 2 | `f.DaKy ?? 0` - SubSonic 2.2 có thể trả về `object` từ DB | `int.TryParse(raw.ToString())` |
| 3 | Method `FetchById(long)` chưa có | Thêm method mới gọi `KcbThongtinFile.FetchByID(idFile)` |
| 4 | Thiếu `f.IsNew = true` (SubSonic 2.2 CẦN để insert) | Đã thêm lại |
| 5 | `.FirstOrDefault()` trên List → OK nhưng tốt hơn dùng `list[0]` | Check `Count > 0` rồi index [0] |

**Syntax SubSonic 2.2 đã verify:**
```csharp
// Query
new Select().From(Schema).Where(Col).IsEqualTo(val).ExecuteSingle<T>()
new Query(Schema).WHERE(Col, val).ExecuteSingle<T>()

// Update
new Update(Schema).Set(Col).EqualTo(val).Where(Col).IsEqualTo(val).Execute()

// Delete
new Delete().From(Schema).Where(Col).IsEqualTo(val).Execute()

// Insert
T obj = new T();
obj.Prop = val;
obj.IsNew = true;  // ← BẮT BUỘC với SubSonic 2.2
obj.Save();

// SP call
SPs.MySP(params).ExecuteTypedList<T>()
```

---

### 3. `FileService.cs`

**Fix:**
- `new SubSonic.Select()` → `new Select()` + thêm `using SubSonic;`
- Thêm `using VNS.HIS.DAL;` cho `SysWebServicePath`

---

### 4. `SessionCache.cs`

**Fix:**
```csharp
// TRƯỚC (C# 6+):
public static int TimeoutMinutes { get; set; } = 30;

// SAU (C# 4.0 compatible):
private static int _timeoutMinutes = 30;
public static int TimeoutMinutes
{
    get { return _timeoutMinutes; }
    set { _timeoutMinutes = value; }
}

// + static constructor đọc App.config
static SessionCache()
{
    try
    {
        string v = ConfigurationManager.AppSettings["SessionTimeoutMinutes"];
        int t;
        if (!string.IsNullOrEmpty(v) && int.TryParse(v, out t) && t > 0)
            _timeoutMinutes = t;
    }
    catch { }
}
```

---

### 5. `UserRepository.cs`

**Fix:**
```csharp
// TRƯỚC:
public static string ConnectionString { get; set; } =
    globalVariables.SqlConnectionString;

// SAU - lazy init trong getter:
private static string _connectionString;
public static string ConnectionString
{
    get
    {
        if (string.IsNullOrEmpty(_connectionString))
        {
            try { _connectionString = globalVariables.SqlConnectionString; }
            catch { }
        }
        return _connectionString;
    }
    set { _connectionString = value; }
}
```

---

### 6. `SignatureAreaOverlay.cs`

**Fix:**
```csharp
// TRƯỚC (C# 6+ null-conditional):
typeof(Label).GetMethod("SetStyle", flags)
    ?.Invoke(label, new object[] { ... });

// SAU:
MethodInfo setStyleMethod = typeof(Label).GetMethod("SetStyle", flags);
if (setStyleMethod != null)
{
    setStyleMethod.Invoke(label, new object[] { ... });
}
```

---

## Verified từ code gốc `frmPrintPreview.cs` của bạn

Các API sau đã được verify có sẵn trong codebase hiện tại:

### globalVariables (VNS.Libs)
- `globalVariables.UserName` - string
- `globalVariables.SysDate` - DateTime
- `globalVariables.FileWebPath` - string (URL file server)
- `globalVariables.FileWebCode` - string
- `globalVariables.SqlConnectionString` - string
- `globalVariables.gv_strTenNhanvien` - string (tên nhân viên login)

### Utility methods (VNS.Libs)
- `Utility.sDbnull(object, string)` - safe string conversion
- `Utility.Int64Dbnull(object)` - safe long conversion
- `Utility.ShowMsg(string)` - MessageBox helper
- `Utility.FreeMemory(ReportDocument)` - Crystal Report cleanup
- `Utility.SetVisualStyle(Form)` - theming

### API file server
- `POST /api/File/WriteFileResult` - upload
- `POST /api/File/GetFileResult` - download
- `POST /api/File/DeleteFileResult` - delete

### SPs + DAL classes
- `SPs.FileLaythongtinFile(maLuotkham, reportCode, reportName, soPhieu)` - stored procedure
- `SPs.SysGetReportByReportCode(code)` - stored procedure
- `KcbThongtinFile` - SubSonic 2.2 class, PK = IdFile (long)
- `KcbThongtinFile.FetchByID(long)` - static method
- `KcbLuotkham` - có property MaLuotkham (string), NgayTiepdon (DateTime)
- `SysReport` - có property MaBaocao (string), FileChuan, FileRieng, IsSign (int)
- `SysWebServicePath` - lookup table cho FileWebPath

---

## Các class bạn có thể cần thay đổi nếu schema khác

Nếu compile lỗi `CS0117` (property không tồn tại), kiểm tra:

### `KcbThongtinFile` properties
Cần có: `IdFile`, `MaLuotkham`, `ReportCode`, `ReportName`, `IdPhieu`, `MaPhieu`,
`DuongDan`, `DuongdanDaky`, `TrangThai`, `DaKy`, `NguoiKy`, `NgayKy`,
`NguoiTao`, `NgayTao`, `MotaThem`, `IsNew`

### `KcbThongtinFile.Columns` constants
Cần có: `.IdFile`, `.MaLuotkham`, `.ReportCode`, `.ReportName`, `.IdPhieu`,
`.DuongDan`, `.DuongdanDaky`, `.TrangThai`, `.DaKy`, `.NguoiKy`, `.NgayKy`

### `SysReport` properties
Cần có: `MaBaocao`, `FileChuan`, `FileRieng`, `IsSign`

Nếu tên khác (VD: `Mabaocao` thay vì `MaBaocao`) → cần sửa tương ứng trong:
- `PrintPreviewController.cs` - dòng dùng `_objReport.XXX`
- `FileRepository.cs` - dòng dùng `Columns.XXX`

---

## Test checklist

Sau khi build thành công, test các flow sau:

### 1. Ký điện tử lần đầu (không cache)
- [ ] Mở form → load file PDF thành công (export từ Crystal)
- [ ] Record KcbThongtinFile mới được tạo trong DB (trường `IdFile > 0`)
- [ ] Bấm "Ký 1 người" → hiện dialog chọn phương thức
- [ ] Chọn "Ký điện tử" → hiện dialog password
- [ ] Nhập đúng pass → dialog đóng, chuyển sang chế độ chọn vùng
- [ ] Kéo chuột chọn vùng → Enter
- [ ] File `_signed.pdf` được tạo local
- [ ] File upload lên server thành công
- [ ] Record DB được update: `DaKy=1`, `DuongdanDaky`, `NguoiKy`, `NgayKy`
- [ ] Audit log có record event `SIGN`

### 2. Ký tiếp (cache còn)
- [ ] Mở form khác trong 30 phút → bấm Ký → KHÔNG hỏi lại password

### 3. Mở file đã ký
- [ ] Mở form với file đã có `DuongdanDaky` → tự động download file đã ký từ server
- [ ] Status bar hiển thị "File đã được ký số trước đó"

### 4. Ký lại
- [ ] Bấm "Ký lại" trên toolbar → xác nhận
- [ ] File cũ bị xóa trên server (`DuongdanDaky`, `DuongDan`)
- [ ] Record DB bị xóa
- [ ] File mới được tạo từ Crystal
- [ ] Sau đó bấm Ký như flow 1

### 5. USB Token
- [ ] Cắm USB Token (VNPT-CA/Viettel-CA...)
- [ ] Bấm Ký → chọn "USB Token" → hiện dialog Windows Certificate Store
- [ ] Chọn cert → nhập PIN USB → ký thành công

### 6. VNPT SmartCA (nếu config)
- [ ] Config AppId/AppSecret/Endpoint trong App.config
- [ ] Bấm Ký → chọn "VNPT SmartCA" → hiện thông báo check điện thoại
- [ ] Mở app SmartCA trên điện thoại → xác nhận bằng PIN/vân tay
- [ ] File được ký thành công

---

## Fixed files - checksum list

```
PrintPreviewController.cs  ~14KB  - REWRITE
FileRepository.cs          ~5KB   - REWRITE  
FileService.cs             ~6KB   - MINOR FIX
SessionCache.cs            ~6KB   - auto-property fix
UserRepository.cs          ~15KB  - auto-property fix
SignatureAreaOverlay.cs    ~13KB  - null-conditional fix
```
