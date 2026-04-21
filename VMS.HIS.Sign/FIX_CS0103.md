# Khắc phục lỗi CS0103 - "The name 'FileRepository' does not exist"

## Nguyên nhân

File `.cs` có trong folder nhưng **chưa được include vào project** (`.csproj`).

## Giải pháp 1 - Include via Visual Studio (khuyên dùng)

1. Mở **Solution Explorer**
2. Click icon **"Show All Files"** (icon 2 tờ giấy chồng nhau) ở toolbar trên cùng Solution Explorer
3. Sẽ thấy 3 file hiện với biểu tượng **mờ/xám**:
   - `FileRepository.cs`
   - `FileService.cs`
   - `PrintPreviewController.cs`
4. Click phải từng file → **Include In Project**
5. **Build → Rebuild Solution** (Ctrl+Shift+B)

## Giải pháp 2 - Add Existing Item

1. Click phải project **VMS.HIS.Sign** → **Add → Existing Item...** (Shift+Alt+A)
2. Chọn tất cả file:
   - `FileRepository.cs`
   - `FileService.cs`
   - `PrintPreviewController.cs`
   - `SignMethodDialog.cs`
   - `PasswordPromptDialog.cs`
   - `PdfSigner.cs`
   - `VnptSmartCASigner.cs`
   - `AdminRegisterDialog.cs`
3. **Add**
4. Rebuild

## Giải pháp 3 - Replace csproj

Đóng Visual Studio trước khi làm!

1. Copy file `VMS.HIS.Sign.csproj` từ ZIP tôi gửi
2. Thay thế file `.csproj` hiện tại trong project
3. Mở lại Visual Studio → load solution
4. Rebuild

## Kiểm tra thành công

Sau khi fix, Error List sẽ trống hoặc còn 0-2 error khác (nếu có, gửi lại message để tôi fix tiếp).

## Các file cần có trong project (total 22 file .cs)

```
VMS.HIS.Sign/
├── AdminRegisterDialog.cs
├── AuditLogger.cs
├── AuditLogViewer.cs
├── CryptoHelper.cs
├── FileRepository.cs           ← MỚI - PHẢI INCLUDE
├── FileService.cs              ← MỚI - PHẢI INCLUDE
├── frm_Preview_Sign.cs
├── frm_Preview_Sign.Designer.cs
├── LoginDialog.cs
├── MultiSignerDialog.cs
├── PasswordPromptDialog.cs     ← MỚI - PHẢI INCLUDE
├── PdfSigner.cs                ← MỚI - PHẢI INCLUDE
├── PrintPreviewController.cs   ← MỚI - PHẢI INCLUDE
├── Program.cs
├── SessionCache.cs
├── SignatureAreaOverlay.cs
├── SignatureAreaSelector.cs
├── SignatureImageDialog.cs
├── SignMethodDialog.cs         ← MỚI - PHẢI INCLUDE
├── UserRepository.cs
├── VnptSmartCASigner.cs        ← MỚI - PHẢI INCLUDE
└── Properties/AssemblyInfo.cs
```
