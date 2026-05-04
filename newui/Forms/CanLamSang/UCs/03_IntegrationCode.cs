// =============================================================================
// BỔ SUNG VÀO frm_quanlycacphongchucnang_html.cs
// =============================================================================
// Mục tiêu:
//  1) Scan folder {_baseDirectory}\{id_chitietchidinh} load hết ảnh + video
//     lên tab uiTabHinhanh dưới dạng thumbnail (dùng ucThumbFile).
//  2) Dùng FileSystemWatcher để tự bắt file mới khi máy siêu âm chụp thêm.
//  3) User tick tối đa 4 ảnh để gán vào pic1..pic4 (in lên phiếu kết quả).
//  4) Khi Save: upload TẤT CẢ file local lên FTP + insert vào kcb_hinhanh_file.
// =============================================================================

#region Các field cần khai báo thêm trong class (đặt gần _baseDirectory)
// -----------------------------------------------------------------------------
using System.IO;
using System.Windows.Forms;
/// <summary>Panel chứa thumbnail — tự tạo trong code hoặc kéo từ designer vào uiTabHinhanh</summary>
private FlowLayoutPanel flowThumbs;

/// <summary>Watcher theo dõi folder của id_chitietchidinh hiện tại</summary>
private FileSystemWatcher _folderWatcher;

/// <summary>Giới hạn số ảnh in lên phiếu (khớp với 4 pic sẵn có)</summary>
private const int MAX_PRINT_IMAGES = 4;

/// <summary>Kích thước thumbnail (có thể đưa vào SysConfig sau này)</summary>
private static readonly Size THUMB_SIZE = new Size(160, 120);

/// <summary>Id ca đang xem — cập nhật mỗi khi chọn bệnh nhân</summary>
private long _currentIdChitietchidinh;
#endregion


#region 1) KHỞI TẠO PANEL THUMBNAIL TRÊN uiTabHinhanh
// Gọi 1 lần trong hàm khởi tạo form (sau InitializeComponent và FlowHinhanh)
private void InitThumbPanel()
{
    flowThumbs = new FlowLayoutPanel
    {
        Dock            = DockStyle.Fill,
        AutoScroll      = true,
        WrapContents    = true,
        FlowDirection   = FlowDirection.LeftToRight,
        BackColor       = System.Drawing.SystemColors.ControlLight,
        Padding         = new Padding(6),
        Name            = "flowThumbs"
    };
    // Đưa vào tab hình ảnh — nếu tab đã có control thì tự sắp xếp lại sao cho hợp
    uiTabHinhanh.Controls.Add(flowThumbs);
    flowThumbs.BringToFront();
}
#endregion


#region 2) LOAD THUMBNAIL TỪ FOLDER THEO id_chitietchidinh
/// <summary>
/// Gọi hàm này mỗi khi người dùng chọn 1 ca khác trong grid.
/// Thường đặt trong handler chọn dòng grdList, ngay sau khi đã set txtidchidinhchitiet.Text.
/// </summary>
private void LoadFilesForCurrentCase()
{
    _currentIdChitietchidinh = Utility.Int64Dbnull(txtidchidinhchitiet.Text, 0);
    if (_currentIdChitietchidinh <= 0)
    {
        ClearThumbs();
        StopFolderWatcher();
        return;
    }

    string folder = GetCaseFolder(_currentIdChitietchidinh);
    EnsureFolderExists(folder);

    // 1. Clear UI cũ trước
    ClearThumbs();

    // 2. Load file local — chấp nhận cả ảnh + video
    var files = Directory.EnumerateFiles(folder)
        .Where(ucThumbFile.IsSupportedFile)
        .OrderBy(f => File.GetCreationTime(f)) // cũ → mới (có thể đảo nếu thích)
        .ToList();

    // 3. Load các record đã có trong DB để đồng bộ IdFile + LinkUrl
    //    (tránh insert trùng khi Save lại)
    var dbFiles = GetDbFiles(_currentIdChitietchidinh);

    foreach (string path in files)
        AddThumbFromPath(path, dbFiles);

    // 4. Khôi phục trạng thái "đã chọn in" từ pic1..pic4 (nếu có)
    RestorePrintSelectionFromPictureBoxes();

    // 5. Start watcher cho folder này
    StartFolderWatcher(folder);

    Utility.SetMsg(lblMsg, $"Đã load {files.Count} file từ {folder}", false);
}

private string GetCaseFolder(long idChitiet)
    => Path.Combine(_baseDirectory, idChitiet.ToString());

private void EnsureFolderExists(string folder)
{
    try { if (!Directory.Exists(folder)) Directory.CreateDirectory(folder); }
    catch (Exception ex) { _log.Trace("EnsureFolderExists: " + ex.Message); }
}

private void ClearThumbs()
{
    foreach (Control c in flowThumbs.Controls) c.Dispose();
    flowThumbs.Controls.Clear();
}

private void AddThumbFromPath(string path, DataTable dbFiles)
{
    // Nếu đã có thumb cho path này thì bỏ qua (chống duplicate từ watcher)
    foreach (ucThumbFile existing in flowThumbs.Controls.OfType<ucThumbFile>())
        if (string.Equals(existing.FilePath, path, StringComparison.OrdinalIgnoreCase))
            return;

    var thumb = new ucThumbFile(path, THUMB_SIZE);

    // Ghép DB info (nếu đã từng upload)
    if (dbFiles != null)
    {
        DataRow[] match = dbFiles.Select($"file_name = '{EscapeSql(thumb.FileName)}'");
        if (match.Length > 0)
        {
            thumb.IdFile  = Utility.Int64Dbnull(match[0]["id_file"], 0);
            thumb.LinkUrl = Utility.sDbnull(match[0]["link_url"], "");
        }
    }

    thumb.PrintCheckedChanged += Thumb_PrintCheckedChanged;
    thumb.DoubleClicked       += Thumb_DoubleClicked;

    flowThumbs.Controls.Add(thumb);
}

private static string EscapeSql(string s) => (s ?? "").Replace("'", "''");
#endregion


#region 3) FileSystemWatcher - tự bắt file mới khi máy siêu âm chụp thêm
private void StartFolderWatcher(string folder)
{
    StopFolderWatcher();
    if (!Directory.Exists(folder)) return;

    _folderWatcher = new FileSystemWatcher(folder)
    {
        IncludeSubdirectories = false,
        NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite | NotifyFilters.Size,
        InternalBufferSize = 64 * 1024 // max cho phép — tránh mất event khi chụp liên tục
    };
    _folderWatcher.Created += OnFileCreated;
    _folderWatcher.Deleted += OnFileDeleted;
    _folderWatcher.Renamed += OnFileRenamed;
    _folderWatcher.EnableRaisingEvents = true;
}

private void StopFolderWatcher()
{
    if (_folderWatcher == null) return;
    _folderWatcher.EnableRaisingEvents = false;
    _folderWatcher.Created -= OnFileCreated;
    _folderWatcher.Deleted -= OnFileDeleted;
    _folderWatcher.Renamed -= OnFileRenamed;
    _folderWatcher.Dispose();
    _folderWatcher = null;
}

// LƯU Ý: Event watcher chạy trên thread khác UI → phải BeginInvoke
private void OnFileCreated(object sender, FileSystemEventArgs e)
{
    if (InvokeRequired) { BeginInvoke(new Action(() => OnFileCreated(sender, e))); return; }
    if (!ucThumbFile.IsSupportedFile(e.FullPath)) return;

    // Đợi file ghi xong rồi mới load — máy chụp có thể mất vài giây ghi JPEG/video lớn
    if (!WaitForFileReady(e.FullPath, 10000)) return;

    var dbFiles = GetDbFiles(_currentIdChitietchidinh);
    AddThumbFromPath(e.FullPath, dbFiles);
}

private void OnFileDeleted(object sender, FileSystemEventArgs e)
{
    if (InvokeRequired) { BeginInvoke(new Action(() => OnFileDeleted(sender, e))); return; }
    RemoveThumbByPath(e.FullPath);
}

private void OnFileRenamed(object sender, RenamedEventArgs e)
{
    if (InvokeRequired) { BeginInvoke(new Action(() => OnFileRenamed(sender, e))); return; }
    RemoveThumbByPath(e.OldFullPath);
    if (ucThumbFile.IsSupportedFile(e.FullPath))
    {
        var dbFiles = GetDbFiles(_currentIdChitietchidinh);
        AddThumbFromPath(e.FullPath, dbFiles);
    }
}

private void RemoveThumbByPath(string path)
{
    var thumb = flowThumbs.Controls.OfType<ucThumbFile>()
        .FirstOrDefault(t => string.Equals(t.FilePath, path, StringComparison.OrdinalIgnoreCase));
    if (thumb != null)
    {
        flowThumbs.Controls.Remove(thumb);
        thumb.Dispose();
    }
}

/// <summary>Đợi file được ghi xong (không còn bị lock exclusive)</summary>
private static bool WaitForFileReady(string path, int timeoutMs)
{
    var sw = System.Diagnostics.Stopwatch.StartNew();
    while (sw.ElapsedMilliseconds < timeoutMs)
    {
        try
        {
            using (var fs = File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
                return fs.Length > 0;
        }
        catch (IOException) { System.Threading.Thread.Sleep(250); }
        catch (UnauthorizedAccessException) { System.Threading.Thread.Sleep(250); }
    }
    return false;
}
#endregion


#region 4) CHỌN TỐI ĐA 4 ẢNH ĐỂ IN — gán vào pic1..pic4
private void Thumb_PrintCheckedChanged(object sender, EventArgs e)
{
    var thumb = (ucThumbFile)sender;

    // Không cho tick video để in (hoặc bỏ check này nếu report hỗ trợ video)
    if (thumb.IsPickedForPrint && thumb.IsVideo)
    {
        thumb.IsPickedForPrint = false;
        Utility.ShowMsg("Không thể chọn video để in lên phiếu. Chỉ chọn ảnh.");
        return;
    }

    // Đếm số lượng ảnh đang chọn (không kể chính nó nếu vừa bỏ)
    var picked = flowThumbs.Controls.OfType<ucThumbFile>()
                                    .Where(t => t.IsPickedForPrint)
                                    .ToList();

    if (picked.Count > MAX_PRINT_IMAGES)
    {
        thumb.IsPickedForPrint = false;
        Utility.ShowMsg($"Chỉ được chọn tối đa {MAX_PRINT_IMAGES} ảnh để in lên phiếu.");
        return;
    }

    // Đánh số thứ tự 1..4 cho các ảnh được chọn
    for (int i = 0; i < picked.Count; i++)
        picked[i].PrintOrder = i + 1;

    // Bỏ badge cho ảnh vừa bị untick
    if (!thumb.IsPickedForPrint) thumb.PrintOrder = 0;

    // Đổ ảnh đã chọn vào pic1..pic4 (giữ nguyên logic in cũ)
    ApplyPickedImagesToPictureBoxes(picked);
}

private void ApplyPickedImagesToPictureBoxes(System.Collections.Generic.List<ucThumbFile> picked)
{
    var pics  = new[] { pic1,  pic2,  pic3,  pic4  };
    var boxes = new[] { imgBox1, imgBox2, imgBox3, imgBox4 };

    for (int i = 0; i < pics.Length; i++)
    {
        if (i < picked.Count)
        {
            pics[i].ImageLocation = picked[i].FilePath;
            pics[i].Tag           = picked[i].FilePath;
            if (boxes[i] != null) boxes[i].Tag = picked[i].FilePath;
        }
        else
        {
            pics[i].Image = null;
            pics[i].Tag   = "";
            if (boxes[i] != null) boxes[i].Tag = "";
        }
    }
    chkSaveImg.Checked = true; // báo form có thay đổi cần save
}

/// <summary>Khi load lại ca cũ, khôi phục trạng thái chọn dựa vào pic1..pic4.Tag</summary>
private void RestorePrintSelectionFromPictureBoxes()
{
    var existing = new[] { pic1.Tag, pic2.Tag, pic3.Tag, pic4.Tag }
                   .Select(o => Utility.sDbnull(o, ""))
                   .Where(s => !string.IsNullOrEmpty(s))
                   .ToList();

    int order = 1;
    foreach (string path in existing)
    {
        var thumb = flowThumbs.Controls.OfType<ucThumbFile>()
            .FirstOrDefault(t => string.Equals(Path.GetFileName(t.FilePath),
                                               Path.GetFileName(path),
                                               StringComparison.OrdinalIgnoreCase));
        if (thumb != null)
        {
            thumb.IsPickedForPrint = true;
            thumb.PrintOrder = order++;
        }
    }
}
#endregion


#region 5) DOUBLE-CLICK MỞ FILE GỐC
private void Thumb_DoubleClicked(object sender, EventArgs e)
{
    var thumb = (ucThumbFile)sender;
    try
    {
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName = thumb.FilePath,
            UseShellExecute = true
        });
    }
    catch (Exception ex) { Utility.ShowMsg("Không mở được file: " + ex.Message); }
}
#endregion


#region 6) UPLOAD TẤT CẢ FILE + INSERT vào kcb_hinhanh_file
/// <summary>
/// Gọi hàm này trong quy trình Save (sau khi PerformActionUpdate thành công).
/// Upload mọi file local chưa có LinkUrl và insert record DB.
/// </summary>
private void UploadAndRegisterAllFiles()
{
    if (_currentIdChitietchidinh <= 0) return;

    var thumbs = flowThumbs.Controls.OfType<ucThumbFile>().ToList();
    if (thumbs.Count == 0) return;

    Cursor = Cursors.WaitCursor;
    try
    {
        int done = 0, total = thumbs.Count;
        foreach (var thumb in thumbs)
        {
            // File đã có IdFile → bỏ qua (đã sync trước đó)
            if (thumb.IdFile.HasValue && thumb.IdFile.Value > 0) { done++; continue; }

            // 1) Upload lên FTP/UNC — dùng lại logic sẵn có của form
            string remoteUrl = UploadFileToStorage(thumb.FilePath, _currentIdChitietchidinh);
            if (string.IsNullOrEmpty(remoteUrl))
            {
                _log.Trace($"Upload thất bại: {thumb.FilePath}");
                continue;
            }
            thumb.LinkUrl = remoteUrl;

            // 2) Insert record vào kcb_hinhanh_file
            long newId = InsertHinhanhFileRecord(
                idChitiet: _currentIdChitietchidinh,
                filePath:  thumb.FilePath,
                fileName:  thumb.FileName,
                fileType:  GetFileType(thumb.FilePath),
                linkUrl:   remoteUrl,
                nguoiTao:  globalVariables.UserName
            );
            thumb.IdFile = newId;

            done++;
            Utility.SetMsg(lblMsg, $"Đang đồng bộ hình ảnh... {done}/{total}", false);
        }
        Utility.SetMsg(lblMsg, $"Đã đồng bộ {done}/{total} file lên server", false);
    }
    catch (Exception ex)
    {
        _log.Trace("UploadAndRegisterAllFiles: " + ex.Message);
        Utility.ShowMsg("Lỗi đồng bộ file: " + ex.Message);
    }
    finally
    {
        Cursor = Cursors.Default;
    }
}

private static string GetFileType(string path)
{
    string ext = Path.GetExtension(path).ToLowerInvariant().TrimStart('.');
    if (ucThumbFile.IsVideoFile(path)) return "VIDEO/" + ext.ToUpper();
    if (ucThumbFile.IsImageFile(path)) return "IMAGE/" + ext.ToUpper();
    return ext.ToUpper();
}

/// <summary>
/// Upload 1 file lên FTP/UNC dựa vào config sẵn có (PropertyLib._FTPProperties).
/// Trả về URL/đường dẫn remote (lưu vào link_url). Thay implementation thực tế
/// bằng hàm upload FTP đã có trong dự án của bạn.
/// </summary>
private string UploadFileToStorage(string localPath, long idChitiet)
{
    try
    {
        string fileName = Path.GetFileName(localPath);

        // --- CASE 1: dùng UNC share (đơn giản nhất, nhiều BV xài) -----------
        if (!string.IsNullOrEmpty(PropertyLib._FTPProperties.UNCPath))
        {
            string remoteDir = Path.Combine(PropertyLib._FTPProperties.UNCPath,
                                            idChitiet.ToString());
            if (!Directory.Exists(remoteDir)) Directory.CreateDirectory(remoteDir);

            string dest = Path.Combine(remoteDir, fileName);
            if (!File.Exists(dest))
                File.Copy(localPath, dest, overwrite: false);
            return dest; // link_url = đường dẫn UNC
        }

        // --- CASE 2: dùng FTP -----------------------------------------------
        // TODO: thay bằng hàm FTP của dự án (FTPclient.Upload...). Ví dụ khung:
        /*
        using (var ftp = new FTPclient(PropertyLib._FTPProperties.IPAddress,
                                       PropertyLib._FTPProperties.UID,
                                       PropertyLib._FTPProperties.PWD))
        {
            string remoteDir = $"/{idChitiet}";
            ftp.EnsureDirectory(remoteDir);
            string remotePath = $"{remoteDir}/{fileName}";
            ftp.UploadFile(localPath, remotePath);
            return $"ftp://{PropertyLib._FTPProperties.IPAddress}{remotePath}";
        }
        */

        return null;
    }
    catch (Exception ex)
    {
        _log.Trace("UploadFileToStorage: " + ex.Message);
        return null;
    }
}

/// <summary>Insert 1 record vào kcb_hinhanh_file qua stored procedure spHinhanhFile_Insert</summary>
private long InsertHinhanhFileRecord(long idChitiet, string filePath, string fileName,
                                     string fileType, string linkUrl, string nguoiTao)
{
    // ADAPT: gọi đúng cách dự án đang dùng (SubSonic / Dapper / ADO.NET...)
    // Ví dụ SubSonic (pattern thường thấy trong codebase VNS):
    /*
    using (var cmd = new SubSonic.StoredProcedure("spHinhanhFile_Insert"))
    {
        cmd.Command.AddParameter("@id_chitietchidinh", idChitiet, DbType.Int64);
        cmd.Command.AddParameter("@file_path", filePath, DbType.String);
        cmd.Command.AddParameter("@file_name", fileName, DbType.String);
        cmd.Command.AddParameter("@file_type", fileType, DbType.String);
        cmd.Command.AddParameter("@link_url",  linkUrl,  DbType.String);
        cmd.Command.AddParameter("@nguoi_tao", nguoiTao, DbType.String);
        cmd.Command.AddOutputParameter("@id_file", DbType.Int64);
        cmd.Execute();
        return Convert.ToInt64(cmd.Command.Parameters["@id_file"].ParameterValue);
    }
    */

    // Hoặc nếu bạn muốn đi qua BLL KCB_HinhAnh, thêm method trong đó rồi gọi:
    // return new KCB_HinhAnh().InsertHinhanhFile(idChitiet, filePath, fileName, fileType, linkUrl, nguoiTao);
    return 0; // placeholder — bạn nối vào DAL/BLL thực tế của dự án
}

/// <summary>Lấy danh sách file đã lưu trong DB cho ca này (match theo file_name)</summary>
private DataTable GetDbFiles(long idChitiet)
{
    if (idChitiet <= 0) return null;
    try
    {
        // ADAPT: gọi SP spHinhanhFile_GetByIdChitiet
        // Ví dụ SubSonic:
        /*
        return SPs.SpHinhanhFileGetByIdChitiet(idChitiet).GetDataSet().Tables[0];
        */
        return null; // placeholder
    }
    catch (Exception ex) { _log.Trace("GetDbFiles: " + ex.Message); return null; }
}
#endregion


#region 7) TÍCH HỢP VÀO FORM LIFECYCLE
// (A) Trong hàm khởi tạo form, sau dòng FlowHinhanh(); thêm:
//     InitThumbPanel();
//
// (B) Trong handler chọn dòng grid (nơi đang set txtidchidinhchitiet.Text),
//     thêm cuối hàm:
//     LoadFilesForCurrentCase();
//
// (C) Trong hàm SaveResult (hoặc nơi bấm Save), sau khi
//     _actionResult == ActionResult.Success, gọi:
//     UploadAndRegisterAllFiles();
//
// (D) Trong FormClosing / Dispose, gọi:
//     StopFolderWatcher();
#endregion
