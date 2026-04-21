using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Transactions;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using NLog;
using SubSonic;
using VNS.HIS.BusRule.Classes;
using VNS.HIS.DAL;
using VNS.Libs;
using VNS.Properties;
using IsolationLevel = System.Transactions.IsolationLevel;

namespace VMS.HIS.KSK.Classess
{
    public class BussinessKsk
    {
        public delegate void OnDoing(int value);

        private  Logger log;

        public BussinessKsk()
        {
            log = LogManager.GetCurrentClassLogger();
        }

        public void InKetQuaKham(DataTable mDtReport, DateTime ngayin, bool isQuick, bool isPdf, string fileName)
        {
            try
            {
                Utility.UpdateLogotoDatatable(ref mDtReport);
                Utility.CreateBarcodeData(ref mDtReport, Utility.sDbnull(mDtReport.Rows[0]["Barcode"]));
                string reportCode = "KSK_PHIEUKETQUA_KHAM";
                THU_VIEN_CHUNG.CreateXML(mDtReport, reportCode + ".XML");
                string tieude = "", reportname = "";
                var crpt = Utility.GetReport("KSK_PHIEUKETQUA_KHAM", ref tieude, ref reportname);
                try
                {
                    var objForm = new frmPrintPreview("PHIẾU KẾT QUẢ KHÁM SỨC KHỎE", crpt, true, true);
                    crpt.SetDataSource(mDtReport);
                    objForm.crptViewer.ReportSource = crpt;
                    objForm.mv_sReportFileName = Path.GetFileName(reportname);
                    objForm.mv_sReportCode = reportCode;
                    crpt.SetParameterValue("ParentBranchName", globalVariables.ParentBranch_Name);
                    crpt.SetParameterValue("BranchName", globalVariables.Branch_Name);
                    Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                    crpt.SetParameterValue("Phone", globalVariables.Branch_Phone);
                    crpt.SetParameterValue("Address", globalVariables.Branch_Address);
                    crpt.SetParameterValue("email", globalVariables.Branch_Email);
                    crpt.SetParameterValue("CurrentDate", Utility.FormatDateTimeWithThanhPho(ngayin));
                    Utility.SetParameterValue(crpt, "txtTrinhky", Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                    objForm.crptViewer.ReportSource = crpt;
                    if (!isQuick)
                    {
                        objForm.ShowDialog();
                    }
                    else
                    {
                        if (isPdf)
                        {
                            crpt.ExportToDisk(ExportFormatType.PortableDocFormat, string.Format(fileName));
                            Utility.FreeMemory(crpt);
                        }
                        else
                        {
                            crpt.PrintOptions.PrinterName = Utility.GetDefaultPrinter();
                            crpt.PrintToPrinter(0, true, 0, 0);
                            crpt.Dispose();
                            Utility.CleanTemporaryFolders();
                        }

                    }

                    objForm.Dispose();
                    crpt.Close();
                    crpt.Dispose();
                }
                catch (Exception ex)
                {

                    Utility.ShowMsg("Lỗi:" + ex.Message);
                }
                finally
                {
                    Utility.FreeMemory(crpt);
                }

            }
            catch (Exception)
            {
                
            }
        }
        public void InPhieuThongTu14(DataTable dt, DateTime ngayIn)
        {
            string tieude2 = "", reportname2 = "";
            string tieude = "", reportname = "";
            var crpt = Utility.GetReport("KSK_THONGTU_14_TO1", ref tieude, ref reportname);
            var crpt2 = Utility.GetReport("KSK_THONGTU_14_TO2", ref tieude2, ref reportname2);
            try
            {
             
               
                var objForm = new frmPrintPreview(tieude, crpt, true, dt.Rows.Count > 0);
                crpt.SetDataSource(dt);
                objForm.mv_sReportFileName = Path.GetFileName(reportname);
                objForm.mv_sReportCode = "KSK_THONGTU_14_TO1";
                Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
                Utility.SetParameterValue(crpt, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm.crptViewer.ReportSource = crpt;
                objForm.ShowDialog();
               
              
                var objForm2 = new frmPrintPreview(tieude2, crpt2, true, dt.Rows.Count > 0);
                crpt2.SetDataSource(dt);
                objForm2.mv_sReportFileName = Path.GetFileName(reportname2);
                objForm2.mv_sReportCode = "KSK_THONGTU_14_TO2";
                Utility.SetParameterValue(crpt2, "ParentBranchName", globalVariables.ParentBranch_Name);
                Utility.SetParameterValue(crpt2, "BranchName", globalVariables.Branch_Name);
                Utility.SetParameterValue(crpt2, "sCurrentDate", Utility.FormatDateTimeWithThanhPho(ngayIn));
                Utility.SetParameterValue(crpt2, "sTitleReport", tieude);
                Utility.SetParameterValue(crpt2, "BottomCondition", THU_VIEN_CHUNG.BottomCondition());
                Utility.SetParameterValue(crpt2, "txtTrinhky",
                    Utility.getTrinhky(objForm.mv_sReportFileName, globalVariables.SysDate));
                objForm2.crptViewer.ReportSource = crpt2;
                objForm2.ShowDialog();
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
            }
            finally
            {
                Utility.FreeMemory(crpt);
                Utility.FreeMemory(crpt2);
            }
        }


        public ActionResult CapNhapKsKthongtu14(KskThongtu14 objThongtu14, ref string errMsg, ref  int sttRec)
        {
            if (errMsg == null) throw new ArgumentNullException("errMsg");
            try
            {
                var option = new TransactionOptions
                {IsolationLevel = IsolationLevel.Snapshot, Timeout = TimeSpan.FromMinutes(5)};
                using (var trans = new TransactionScope())
                {
                    using (var shs = new SharedDbConnectionScope())
                    {
                        SqlQuery objQuery = new Select().From(KskThongtu14.Schema)
                          .Where(KskThongtu14.Columns.SttRec).IsEqualTo(objThongtu14.SttRec);
                        if (objQuery.GetRecordCount() > 0)
                        {
                            objThongtu14.NguoiSua = globalVariables.UserName;
                            objThongtu14.NgaySua = THU_VIEN_CHUNG.GetSysDateTime(); 
                            objThongtu14.MarkOld();
                            objThongtu14.Save();
                            //if (Utility.sDbnull(objThongtu14.SieuamKetqua, "") != "")
                            //{
                            //    KskKetluanXn objKetluanXn = new KskKetluanXn();
                            //    objKetluanXn.MaLuotkham = objThongtu14.MaLuotkham;
                            //    objKetluanXn.KetLuan = objThongtu14.SieuamKetqua;
                            //    objKetluanXn.LoaiXn = "SA";
                            //    objKetluanXn.TenChiso = "Siêu âm tổng quát";
                            //    objKetluanXn.LaLoai = 0;
                            //    objKetluanXn.Barcode = "";
                            //    objKetluanXn.IsNew = true;
                            //    objKetluanXn.Save();
                            //}
                            //else
                            //{
                            //    new Delete().From(KskKetluanXn.Schema).Where(KskKetluanXn.)
                            //}
                          //new Update(KskThongtu14.Schema)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)
                          //    .Set(KskThongtu14.Columns.TiensuBanthan).EqualTo(objThongtu14.TiensuBanthan)

                          //  //
                        }
                        else
                        {
                           
                            objThongtu14.Save();
                        }

                        sttRec = objThongtu14.SttRec;
                    }
                    trans.Complete();
                    log.Trace("Cập nhập thông tin ksk theo thông tư 14 thành công:  " + objThongtu14.MaLuotkham +" vào hệ thống thành công");
                    errMsg = @"Thêm mới thành công bệnh nhân";
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                errMsg = "Lỗi cập nhập : " + ex.Message;
                log.Error(ex.Message);
                return ActionResult.Error;
            }
        }

        public DataTable Ksklaydanhsachbenhnhantheosolo(string solo)
        {
            return SPs.KskLayThongTinBenhNhanTheoSoLo(solo).GetDataSet().Tables[0];
        }
        public DataSet TimkiemDanhsach(DateTime tungay, DateTime denngay, int iddoanhnghiep, string solo)
        {
            try
            {
                DataSet ds =
                    SPs.KskLaydanhsachBenhnhan(tungay, denngay, Utility.sDbnull(iddoanhnghiep), solo).GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
        }
        public DataSet BaocaoTongHop(DateTime tungay, DateTime denngay, int iddoanhnghiep, string solo)
        {
            try
            {
                DataSet ds = SPs.KskBaocaoTonghop(tungay, denngay, Utility.sDbnull(iddoanhnghiep), solo).GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
        }

        public DataSet baocao_danhgia_ketqua(DateTime tungay, DateTime denngay, int iddoanhnghiep, string solo)
        {
            try
            {
                DataSet ds =
                    SPs.KskBaocaoDanhgia(tungay, denngay, Utility.sDbnull(iddoanhnghiep), solo).GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
        }
        public DataSet Timkiemdanhsachketqua(DateTime tungay, DateTime denngay, int iddoanhnghiep, string solo)
        {
            try
            {
                DataSet ds =
                    SPs.KskBaocaoKetquakham(tungay, denngay, Utility.sDbnull(iddoanhnghiep), solo).GetDataSet();
                return ds;
            }
            catch (Exception ex)
            {
                log.Trace(ex.Message);
                return null;
            }
        }


        public event OnDoing _OnDoing;
        public ActionResult Thembenhnhan(KcbDanhsachBenhnhan objdanhsachbenhnhan, KcbLuotkham objluotkham,
            KcbChidinhcl objchidinh, KcbDangkyKcb objDangkyKcb,
            KcbChidinhclsChitiet[] objchidinhchitiet, KskKhamBenhnghe [] objKhamBenhnghes,
            ref string errMsg)
        {
            try
            {
                var option = new TransactionOptions
                {IsolationLevel = IsolationLevel.Snapshot, Timeout = TimeSpan.FromMinutes(5)};
                using (var trans = new TransactionScope())
                {
                    using (var shs = new SharedDbConnectionScope())
                    {
                        log.Trace("1.Bắt đầu thêm mới bệnh nhân " + objdanhsachbenhnhan.TenBenhnhan + "");
                    // ReSharper disable once InconsistentNaming
                        string PatientCode = THU_VIEN_CHUNG.KCB_SINH_MALANKHAM((byte) (Utility.Int16Dbnull(objdanhsachbenhnhan.KieuBenhnhan, 1)));

                        // Them moi thong tin benh nhan
                        SqlQuery objdbenhnhan = new Select().From(KcbDanhsachBenhnhan.Schema)
                            .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan).IsEqualTo(objdanhsachbenhnhan.IdBenhnhan);
                        if (objdbenhnhan.GetRecordCount() > 0)
                        {
                            objdanhsachbenhnhan.MarkOld();
                            objdanhsachbenhnhan.IsLoaded = true;
                        }
                        else
                        {
                            objdanhsachbenhnhan.IsNew = true;
                        }
                        objdanhsachbenhnhan.Save();
                        log.Trace("2. Đã thêm mới Bệnh nhân");
                        // them moi lan kham cho benh nhan
                        objluotkham.MaLuotkham = Utility.sDbnull(PatientCode, "");
                        SqlQuery sqlPatientExam = new Select().From(KcbLuotkham.Schema).Where(
                            KcbLuotkham.Columns.MaLuotkham)
                            .IsEqualTo(objluotkham.MaLuotkham);
                        if (sqlPatientExam.GetRecordCount() > 0)
                        {
                            objluotkham.MarkOld();
                            objluotkham.IsLoaded = true;
                        }
                        else
                        {
                            objluotkham.IsNew = true;
                            objluotkham.MaLuotkham = PatientCode;
                            objluotkham.IdBenhnhan = objdanhsachbenhnhan.IdBenhnhan;
                        }

                        objluotkham.Save();

                        log.Trace("3. Đã thêm mới Lượt khám Bệnh nhân");
                        DataTable dtCheck =
                            SPs.SpKcbKiemtraTrungMaLuotkham(objluotkham.IdBenhnhan, objluotkham.MaLuotkham).
                                GetDataSet().Tables[0];
                        if (dtCheck != null && dtCheck.Rows.Count > 0)
                        {
                            log.Trace("3.1 Đã phát hiện trùng mã Bệnh nhân-->Lấy lại mã mới");
                            string patientCode =
                                THU_VIEN_CHUNG.KCB_SINH_MALANKHAM(
                                    (byte) (Utility.Int16Dbnull(objdanhsachbenhnhan.KieuBenhnhan, 1)));
                            SPs.SpKcbCapnhatLuotkhamMaluotkham(patientCode, objluotkham.MaLuotkham,
                                objluotkham.IdBenhnhan).Execute();
                            log.Trace("3.2 Cập  nhập mã lượt khám này được sử dụng rồi");
                            //  SPs.SpKcbCapnhatMaluotkhamLichsudoituongKcb(patientCode, objLichsuKcb.IdLichsuDoituongKcb).Execute();
                            //  log.Trace("3.2 Đã Cập nhật lại mã lượt khám mới");
                            objluotkham.MaLuotkham = patientCode;
                        }
                        SPs.SpKcbCapnhatDmucLuotkham(objluotkham.MaLuotkham,
                            (byte) (Utility.Int16Dbnull(objdanhsachbenhnhan.KieuBenhnhan, 1)), 1, 2,
                            globalVariables.UserName).Execute();

                        log.Trace("4. Đã đánh dấu mã lượt khám đã được sử dụng trong hệ thống");
                        // Them moi thong tin chi dinh cho benh nhan 
                        if (objDangkyKcb != null)
                        {
                            SqlQuery sqldangkykcb = new Select().From(KcbDangkyKcb.Schema).Where(
                                KcbDangkyKcb.Columns.IdKham)
                                .IsEqualTo(Utility.Int64Dbnull(objDangkyKcb.IdKham, -1));
                            if (sqldangkykcb.GetRecordCount() > 0)
                            {
                                objDangkyKcb.MarkOld();
                                objDangkyKcb.IsLoaded = true;
                            }
                            else
                            {
                                objDangkyKcb.IsNew = true;
                                objDangkyKcb.MaLuotkham = PatientCode;
                                objDangkyKcb.IdBenhnhan = objdanhsachbenhnhan.IdBenhnhan;
                            }
                            objDangkyKcb.Save();
                        }
                        if (objchidinh != null)
                        {
                            SqlQuery sqlAssignInfo = new Select().From(KcbChidinhcl.Schema)
                           .Where(KcbChidinhcl.Columns.IdChidinh).IsEqualTo(objchidinh.IdChidinh);
                            if (objDangkyKcb != null) objchidinh.IdKham = objDangkyKcb.IdKham;
                            if (sqlAssignInfo.GetRecordCount() > 0)
                            {
                                objchidinh.MarkOld();
                                objchidinh.IsLoaded = true;
                            }
                            else
                            {
                                objchidinh.IsNew = true;
                                objchidinh.MaChidinh = THU_VIEN_CHUNG.SinhMaChidinhCLSKSK();
                            }
                            objchidinh.IdBenhnhan = objluotkham.IdBenhnhan;
                            objchidinh.MaLuotkham = objluotkham.MaLuotkham;
                            objchidinh.NguoiSua = globalVariables.UserName;
                            objchidinh.NgaySua = DateTime.Now;
                            if (string.IsNullOrEmpty(objchidinh.MaKhoaChidinh))
                                objchidinh.MaKhoaChidinh = Utility.sDbnull(objluotkham.MaKhoaThuchien);
                            objchidinh.Save();
                            log.Trace("5. Đã thêm mới phiếu chỉ định cho bệnh nhân");
                            if (Utility.Int32Dbnull(objchidinh.IdChidinh) > 0)
                            {
                                foreach (KcbChidinhclsChitiet objAssignDetail in objchidinhchitiet)
                                {
                                    // Them chi tiet chi dinh cho benh nhan 
                                    SqlQuery sqlAssignDetail = new Select().From(KcbChidinhclsChitiet.Schema)
                                        .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(
                                            objAssignDetail.IdChitietchidinh);
                                    if (sqlAssignDetail.GetRecordCount() > 0)
                                    {
                                        objAssignDetail.MarkOld();
                                        objAssignDetail.IsLoaded = true;
                                    }
                                    else
                                    {
                                        objAssignDetail.IsNew = true;
                                    }

                                    objAssignDetail.IdDoituongKcb = Utility.Int16Dbnull(objluotkham.IdDoituongKcb);
                                    objAssignDetail.MaLuotkham = objchidinh.MaLuotkham;
                                    objAssignDetail.IdBenhnhan = objchidinh.IdBenhnhan;
                                    objAssignDetail.IdKham = objchidinh.IdKham;
                                    objAssignDetail.IdChidinh = Utility.Int32Dbnull(objchidinh.IdChidinh);
                                    objAssignDetail.IpMaytao = globalVariables.gv_strIPAddress;
                                    objAssignDetail.PtramBhyt = Utility.DecimaltoDbnull(objluotkham.PtramBhyt);
                                    objAssignDetail.IdBacsiThuchien = -1;
                                    objAssignDetail.Save();
                                    log.Info(
                                        "Them moi thong tin cua phieu chi dinh chi tiet voi ma phieu Assign_ID=" +
                                        objchidinh.IdChidinh);
                                }
                                log.Trace("6. Đã thêm mới chi tiết phiếu chỉ định cho bệnh nhân");
                            }
                            else
                            {
                                log.Trace("7. Lỗi thêm bệnh nhân vào hệ thống");
                                return ActionResult.Error;
                            }
                        }
                       
                        if (objKhamBenhnghes != null)
                        {
                            foreach (KskKhamBenhnghe objKhamBenhnghe in objKhamBenhnghes)
                            {
                                SqlQuery sqlBenhngheDetail = new Select().From(KskKhamBenhnghe.Schema)
                                  .Where(KskKhamBenhnghe.Columns.Id).IsEqualTo(objKhamBenhnghe.Id);
                                if (sqlBenhngheDetail.GetRecordCount() > 0)
                                {
                                    objKhamBenhnghe.MarkOld();
                                    objKhamBenhnghe.IsLoaded = true;
                                }
                                else
                                {
                                    objKhamBenhnghe.IsNew = true;
                                }
                                objKhamBenhnghe.Save();
                                 log.Info("Them moi  thong tin cua benh nghe nghiep chi tiet voi benh nhan =" +
                                    objKhamBenhnghe.MaLuotkham + " voi ma nghe la: " + objKhamBenhnghe.MaNghenghiep);
                            }

                        }
                    }

                    trans.Complete();
                    log.Trace("8. Thêm bệnh nhân có ID_Benhnhan " + objdanhsachbenhnhan.IdBenhnhan +
                              " vào hệ thống thành công");
                    errMsg = @"Thêm mới thành công bệnh nhân";
                    return ActionResult.Success;
                }
            }
            catch (Exception ex)
            {
                errMsg = "Lỗi thêm mới bệnh nhân : " + ex.Message;
                log.Error(ex.Message);
                return ActionResult.Error;
            }
        }
        public static bool InphieuChidinhClsKsk(int idBenhnhan, string maLuotkham, int vAssignId, string vAssignCode, string nhomincls, int selectedIndex, bool inTach, ref string mayin)
        {
            try
            {
                mayin = "";
                DataTable dt =
                    new KCB_THAMKHAM().KcbThamkhamLaydulieuInphieuCls(idBenhnhan, maLuotkham, vAssignCode,
                        nhomincls).Tables[0];
                if (dt == null || dt.Rows.Count <= 0)
                {
                    // Utility.ShowMsg("Không có dữ liệu in. Mời bạn kiểm tra lại");
                    return false;
                }
                THU_VIEN_CHUNG.CreateXML(dt, "Thamkham_InphieuCLS.XML");
                Utility.UpdateLogotoDatatable(ref dt);
                string vMachidinh = vAssignCode;
                if (THU_VIEN_CHUNG.Laygiatrithamsohethong("CHIDINH_BODAUCHAM_TRENMAVACH", "0", true) == "1")
                {
                    vMachidinh = vAssignCode.Replace(".", "");
                }
                Utility.CreateBarcodeData(ref dt, vMachidinh);
                string reportCode;
                string khoGiay = "A5";
                bool inchung = false;
                string tieude = "", reportname = "";
                if (PropertyLib._MayInProperties.CoGiayInCLS == Papersize.A4) khoGiay = "A4";
                if (khoGiay == "A5")
                    if (inTach) //Nếu in riêng mà chọn tất
                    {
                        if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
                        {
                            switch (selectedIndex)
                            {
                                case 0:
                                    reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
                                    break;
                                case 1:
                                    reportCode = "thamkham_InphieuXetNghiem_A5";
                                    break;
                                case 2:
                                    reportCode = "thamkham_InphieuSieuAm_A5";
                                    break;
                                case 3:
                                    reportCode = "thamkham_InphieuXQuang_A5";
                                    break;
                                case 5:
                                    reportCode = "thamkham_InphieuNoiSoi_A5";
                                    break;
                                case 6:
                                    reportCode = "thamkham_InphieuDienTim_A5";
                                    break;
                                default:
                                    reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
                                    break;
                            }
                        }
                        else
                        {
                            reportCode = "thamkham_InphieuchidinhCLS_RIENG_A5";
                        }
                    }
                    else
                    {
                        inchung = true;
                        reportCode = "thamkham_InphieuchidinhCLS_A5";
                    }
                else //Khổ giấy A4
                    if (inTach && selectedIndex == 0)
                    {
                        if (PropertyLib._ThamKhamProperties.ChophepintachCLSKhacPhieu)
                        {
                            switch (selectedIndex)
                            {
                                case 0:
                                    reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
                                    break;
                                case 1:
                                    reportCode = "thamkham_InphieuXetNghiem_A4";
                                    break;
                                case 2:
                                    reportCode = "thamkham_InphieuSieuAm_A4";
                                    break;
                                case 3:
                                    reportCode = "thamkham_InphieuXQuang_A4";
                                    break;
                                case 5:
                                    reportCode = "thamkham_InphieuNoiSoi_A4";
                                    break;
                                case 6:
                                    reportCode = "thamkham_InphieuDienTim_A4";
                                    break;
                                default:
                                    reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
                                    break;
                            }
                        }
                        else
                        {
                            reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
                        }
                    } //Nếu in riêng mà chọn tất-->Gọi báo cáo nhóm theo nhóm in
                    //  _reportCode = "thamkham_InphieuchidinhCLS_RIENG_A4";
                    else
                    {
                        inchung = true;

                        reportCode = "thamkham_InphieuchidinhCLS_A4";
                    }
                ReportDocument crpt = Utility.GetReport(reportCode, ref tieude, ref reportname);
                if (crpt == null) return false;
                if (inchung)
                {
                    List<string> lstNhominCls = (from p in dt.AsEnumerable()
                                                 where
                                                     Utility.DoTrim(
                                                         Utility.sDbnull(p.Field<string>("nhom_in_cls"))) != ""
                                                 select p.Field<string>("nhom_in_cls")
                        ).Distinct().ToList();
                    if (lstNhominCls.Count > 1)
                    {
                        string tenphieuchidinh = THU_VIEN_CHUNG.Laygiatrithamsohethong("CLS_TENPHIEU_INCHUNG",
                            "PHIẾU CHỈ ĐỊNH CẬN LÂM SÀNG",
                            true);
                        foreach (DataRow dr in dt.Rows)
                            dr["ten_nhominphieucls"] = tenphieuchidinh;
                    }
                }
                var objForm = new frmPrintPreview("IN PHIẾU CHỈ ĐỊNH", crpt, true, true)
                {
                    mv_sReportFileName = Path.GetFileName(reportname),
                    mv_sReportCode = reportCode
                };
                try
                {
                    crpt.Database.Tables[0].SetDataSource(dt);
                    //crpt.SetDataSource(dt);
                    Utility.SetParameterValue(crpt, "ParentBranchName", globalVariables.ParentBranch_Name);
                    Utility.SetParameterValue(crpt, "BranchName", globalVariables.Branch_Name);
                    Utility.SetParameterValue(crpt, "Address", globalVariables.Branch_Address);
                    Utility.SetParameterValue(crpt, "txtTrinhky",
                        Utility.getTrinhky(objForm.mv_sReportFileName,
                            globalVariables.SysDate));
                    if (!inTach && selectedIndex == 0)
                    {
                        foreach (DataRow dr in dt.Rows)
                            dr[VKcbChidinhcl.Columns.TenNhominphieucls] =
                                THU_VIEN_CHUNG.Laygiatrithamsohethong("TIEUDE_PHIEUCHIDNHCLS_INCHUNG",
                                    "PHIẾU CHỈ ĐỊNH", true);
                    }
                    else
                    {
                        Utility.SetParameterValue(crpt, "TitleReport", tieude);
                    }
                    Utility.SetParameterValue(crpt, "CurrentDate",
                        Utility.FormatDateTimeWithLocation(globalVariables.SysDate,
                            globalVariables.gv_strDiadiem));
                    objForm.crptViewer.ReportSource = crpt;
                    if (Utility.isPrintPreview(PropertyLib._MayInProperties.TenMayInBienlai,  PropertyLib._MayInProperties.PreviewInCLS))
                    {
                        objForm.SetDefaultPrinter(PropertyLib._MayInProperties.TenMayInBienlai, 0);
                        objForm.ShowDialog();
                        mayin = PropertyLib._MayInProperties.TenMayInBienlai;
                    }
                    else
                    {
                        objForm.addTrinhKy_OnFormLoad();
                        crpt.PrintOptions.PrinterName = PropertyLib._MayInProperties.TenMayInBienlai;
                        mayin = PropertyLib._MayInProperties.TenMayInBienlai;
                        crpt.PrintToPrinter(1, false, 0, 0);
                    }
                }
                catch (Exception ex)
                {
                    Utility.ShowMsg("Lỗi:" + ex.Message);
                    return false;
                    // Utility.DefaultNow(this);
                }
                finally
                {
                    Utility.FreeMemory(crpt);
                }
            }
            catch (Exception ex)
            {
                Utility.ShowMsg("Lỗi:" + ex.Message);
            }
            finally
            {
                GC.Collect();
            }
            return true;
        }
        public bool DeleteData(List<int> lstId, bool checkassignstatus, ref string eMessage)
        {
            Logger log = LogManager.GetCurrentClassLogger();
            try
            {
                int value = 0;
                using (var trans = new TransactionScope())
                {
                    using (var shs = new SharedDbConnectionScope())
                    {
                        foreach (int _id in lstId)
                        {
                            bool allowdeleted = true;
                            if (checkassignstatus)
                            {
                                var lst =
                                    new Select().From(KcbChidinhclsChitiet.Schema).Where(
                                        KcbChidinhclsChitiet.Columns.TrangThai).IsGreaterThan(1).And(
                                            KcbChidinhclsChitiet.Columns.IdChidinh).In(
                                                new Select(KcbChidinhcl.Columns.IdChidinh).From(KcbChidinhcl.Schema)
                                                    .Where(
                                                        KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(_id))
                                        .ExecuteAsCollection
                                        <KcbChidinhclsChitietCollection>();
                                allowdeleted = lst.Count <= 0;
                            }
                            if (allowdeleted)
                            {
                                new Delete().From(KcbChidinhclsChitiet.Schema)
                                    .Where(KcbChidinhclsChitiet.Columns.IdChidinh)
                                    .In(new Select(KcbChidinhcl.Columns.IdChidinh).From(KcbChidinhcl.Schema)
                                        .Where(KcbChidinhcl.Columns.IdBenhnhan).IsEqualTo(_id)).Execute();
                                new Delete().From(KcbChidinhcl.Schema)
                                    .Where(KcbChidinhcl.Columns.IdBenhnhan)
                                    .IsEqualTo(_id)
                                    .Execute();
                                new Delete().From(KcbDangkyKcb.Schema)
                                    .Where(KcbDangkyKcb.Columns.IdBenhnhan)
                                    .IsEqualTo(_id)
                                    .Execute();
                                new Delete().From(KskKhamBenhnghe.Schema)
                                   .Where(KskKhamBenhnghe.Columns.IdBenhnhan)
                                   .IsEqualTo(_id).Execute();
                                new Delete().From(KcbLuotkham.Schema)
                                    .Where(KcbLuotkham.Columns.IdBenhnhan)
                                    .IsEqualTo(_id)
                                    .Execute();
                                new Delete().From(KcbDanhsachBenhnhan.Schema)
                                    .Where(KcbDanhsachBenhnhan.Columns.IdBenhnhan)
                                    .IsEqualTo(_id)
                                    .Execute();
                               
                            }
                            value += 1;
                            _OnDoing(value);
                        }
                    }
                    trans.Complete();
                }
            }
            catch (Exception ex)
            {
                log.Error(ex.Message);
                return false;
            }
            return true;
        }
    }
}