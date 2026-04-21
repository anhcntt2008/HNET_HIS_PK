# VMS HIS Sign - Ký số PDF tích hợp

Module ký số PDF cho hệ thống VMS HIS, hỗ trợ **3 phương thức ký** và tích hợp trực tiếp với Crystal Report + File Server API.

## Tính năng chính

### 3 phương thức ký

| Phương thức | Mô tả | Trường hợp dùng |
|---|---|---|
| **🔐 Ký điện tử** | Cặp khóa RSA lưu trong DB (`dmuc_nhanvien.sign_user`), giải mã bằng password user | Ký nội bộ, không cần pháp lý tối đa |
| **🔑 USB Token** | Cert từ Windows Store (VNPT-CA, Viettel-CA, FPT-CA, CKCA) | Ký pháp lý với CA công cộng |
| **🌐 VNPT SmartCA** | Remote signing qua API, user xác nhận trên app | Không mang USB Token, pháp lý tối đa |

### Tích hợp với VMS HIS

- **Tự động tìm file đã ký** trước khi ký → tránh ký trùng
- **Sinh file mới từ Crystal Report** nếu chưa có
- **Upload lên file server** qua API có sẵn (`/api/File/WriteFileResult`)
- **Cập nhật DB** `KcbThongtinFile` đầy đủ
- **Ký lại** - xóa file cũ, tạo mới

---

## Cài đặt

### 1. Chạy SQL migration

```bash
sqlcmd -S <server> -d <db> -i 00_Integration_dmuc_nhanvien.sql
```

### 2. Cấu hình App.config

```xml
<add key="SessionTimeoutMinutes" value="30"/>
<add key="SignApi.Endpoint" value="https://rmgateway.vnptit.vn"/>
<add key="SignApi.AppId" value="your_client_id"/>
<add key="SignApi.AppSecret" value="your_client_secret"/>
<add key="SignApi.UserId" value=""/>
```

### 3. Build x64

---

## Cách dùng

### A. Tích hợp vào code cũ

Thay `frmPrintPreview` cũ bằng `frm_Preview_Sign`:

```csharp
// Cách cũ:
// var frm = new frmPrintPreview("Title", rptDoc, true, true, objLuotkham, soPhieu, true);

// Cách mới - 1 dòng:
var frm = new VMS.HIS.Sign.frm_Preview_Sign(
    rptDoc: RptDoc,
    objLuotkham: objLuotkham,
    objReport: _objReport,
    reportCode: mv_sReportCode,
    soPhieu: _soPhieu,
    formTitle: "Phiếu khám bệnh"
);
frm.ShowDialog();
```

Form tự động:
1. **Load**: query `KcbThongtinFile` → tải file đã ký, hoặc export Crystal → file mới
2. **Ký**: user bấm "Ký 1 người" → dialog chọn phương thức → chọn vùng → ký
3. **Upload**: push file đã ký lên server, update DB
4. **Ký lại**: nút 🔄 trên toolbar

### B. Đăng ký user ký số

1. Menu **Công cụ → 👥 Quản lý đăng ký ký số** (Ctrl+R)
2. Chọn nhân viên từ `dmuc_nhanvien` → bấm "Đăng ký"
3. Password auto-gen → giao cho nhân viên

### C. Upload ảnh chữ ký

1. Nhân viên login → banner hiện tên
2. Menu **🖼 Chữ ký hình ảnh...** (Ctrl+I) → chọn file PNG/JPG → lưu

---

## Kiến trúc

```
frm_Preview_Sign (UI)
    ↓ khi user bấm "Ký"
SignMethodDialog (chọn 1/3 cách)
    ↓
┌───────────────┬───────────────┬──────────────┐
ElectronicSigner  UsbTokenSigner  VnptSmartCASigner
(user/pass DB)    (Windows Store) (Remote API)
    ↓ tất cả implement IPdfSigner
PdfSignerCore (iTextSharp - vẽ + ký)
    ↓
PrintPreviewController.SignAndUpload()
    ↓                     ↓
FileService              FileRepository
(upload server)          (update KcbThongtinFile)
```

## Cấu trúc file

| File | Vai trò |
|---|---|
| `frm_Preview_Sign.cs` | Form chính - 3 constructors |
| `PrintPreviewController.cs` | Orchestration: load/ký/upload/resign |
| `PdfSigner.cs` | `IPdfSigner` + `ElectronicSigner` + `UsbTokenSigner` |
| `VnptSmartCASigner.cs` | VNPT SmartCA (2-step signing) |
| `SignMethodDialog.cs` | Dialog chọn phương thức |
| `FileService.cs` | Wrapper API file server |
| `FileRepository.cs` | SubSonic query `KcbThongtinFile` |
| `UserRepository.cs` | Login/register với `dmuc_nhanvien` |
| `AdminRegisterDialog.cs` | Admin đăng ký ký số cho nhân viên |
| `CryptoHelper.cs` | RSA + AES + PBKDF2 |
| `SessionCache.cs` | Cache session |
| `AuditLogger.cs` | Audit log |

## So sánh với code cũ

| Bước | Code cũ `frmPrintPreview.cs` | Code mới |
|---|---|---|
| Load file | ~80 dòng inline trong `_Load` | 1 dòng: `_controller.EnsureLocalFile()` |
| Ký | Double-click + cmdPrint (~100 dòng) | `SignMethodDialog` + `IPdfSigner.SignPdf()` |
| Upload | Inline trong `FormClosing` | `FileService.WriteFile()` tự động |
| Ký lại | `cmdKySolai_Click` ~80 dòng | `_controller.ResignFlow()` 1 dòng |
| Ký điện tử | ❌ | ✅ |
| Ký API | ❌ | ✅ VNPT SmartCA |
| Ký USB Token | ✅ (basic) | ✅ (cải tiến) |
| Audit log | ❌ | ✅ Đầy đủ |
| Ký nhiều người | ❌ | ✅ |
| Ảnh chữ ký | ✅ (từ DB) | ✅ (từ `dmuc_nhanvien.sign_image`) |
| Font tiếng Việt | ⚠️ (arial) | ✅ (fallback nhiều font) |

---

## Lưu ý VNPT SmartCA

Code implement đầy đủ pattern 2-step signing + OAuth2, nhưng **endpoint cụ thể có thể cần điều chỉnh** theo tài liệu VNPT:

- `/oauth2/v1/token` - lấy access token
- `/signature/v1/sign/hash` - gửi hash cần ký
- `/signature/v1/sign/status/{transactionId}` - poll kết quả

Các provider khác (CMC TrustCA, CA2...) có pattern tương tự → chỉ cần override 3 endpoint này.
