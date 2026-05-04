using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Transactions;
using System.Windows.Forms;
using SubSonic;
using System.IO;
using VNS.Libs;
using VNS.HIS.DAL;
using NLog;
using VNS.Properties;

namespace VNS.HIS.BusRule.Classes
{
   public class KCB_HinhAnh
   {
       private Logger _log;
       public KCB_HinhAnh()
       {
           _log = LogManager.GetCurrentClassLogger();
       }
    
       /// <summary>
       /// ham thực hiện việc cạp nhập thông tin của update
       /// </summary>
       /// <param name="objChidinhclsChitiet"></param>
       /// <param name="AceeptStatus"></param>
       /// <returns></returns>
       public ActionResult PerformActionUpdate(KcbChidinhclsChitiet objChidinhclsChitiet)
       {
           try
           {
               using (var scope = new TransactionScope())
               {
                   using (var sp = new SharedDbConnectionScope())
                   {
                            new Update(KcbChidinhclsChitiet.Schema)
                           .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(objChidinhclsChitiet.TrangThai)
                           .Set(KcbChidinhclsChitiet.Columns.KetQua).EqualTo(objChidinhclsChitiet.KetQua)
                           .Set(KcbChidinhclsChitiet.Columns.ImgPath1).EqualTo(objChidinhclsChitiet.ImgPath1)
                           .Set(KcbChidinhclsChitiet.Columns.ImgPath2).EqualTo(objChidinhclsChitiet.ImgPath2)
                           .Set(KcbChidinhclsChitiet.Columns.ImgPath3).EqualTo(objChidinhclsChitiet.ImgPath3)
                           .Set(KcbChidinhclsChitiet.Columns.ImgPath4).EqualTo(objChidinhclsChitiet.ImgPath4)
                           .Set(KcbChidinhclsChitiet.Columns.FTPImage).EqualTo(objChidinhclsChitiet.FTPImage)
                           .Set(KcbChidinhclsChitiet.Columns.IdKhoaThuchien).EqualTo(objChidinhclsChitiet.IdKhoaThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.IdPhongThuchien).EqualTo(objChidinhclsChitiet.IdPhongThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.IdBacsiThuchien).EqualTo(objChidinhclsChitiet.IdBacsiThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.TenMaytao).EqualTo(objChidinhclsChitiet.TenMaytao)
                           .Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(objChidinhclsChitiet.NgayThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(objChidinhclsChitiet.NguoiThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.NgaySua).EqualTo(objChidinhclsChitiet.NgayThuchien)
                           .Set(KcbChidinhclsChitiet.Columns.NguoiSua).EqualTo(objChidinhclsChitiet.NguoiThuchien)
                           .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(objChidinhclsChitiet.IdChitietchidinh).
                           Execute();
                   }
                   scope.Complete();
                   return ActionResult.Success;
               }
           }
           catch (Exception exception)
           {
               _log.Trace(exception.Message);
               return ActionResult.Error;
           }

       }
       public ActionResult UpdateXacNhanDaThucHien(int idChitietchidinh, int trangThai)
       {
           try
           {
               using (var scope = new TransactionScope())
               {
                   using (var sps = new SharedDbConnectionScope())
                   {
                       if (trangThai == 2)
                           new Update(KcbChidinhclsChitiet.Schema)
                            .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(trangThai)
                            //.Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(globalVariables.SysDate)
                            //.Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(globalVariables.UserName)
                            .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(idChitietchidinh).
                            And(KcbChidinhclsChitiet.Columns.TrangThai).IsEqualTo(2).//Chỉ update khi trạng thái mới chuyển cls
                            Execute();
                       else//3 hoặc 4
                           new Update(KcbChidinhclsChitiet.Schema)
                                .Set(KcbChidinhclsChitiet.Columns.TrangThai).EqualTo(trangThai)
                                .Set(KcbChidinhclsChitiet.Columns.NgayThuchien).EqualTo(globalVariables.SysDate)
                                .Set(KcbChidinhclsChitiet.Columns.NguoiThuchien).EqualTo(globalVariables.UserName)
                                .Where(KcbChidinhclsChitiet.Columns.IdChitietchidinh).IsEqualTo(idChitietchidinh).
                                Execute();
                   }
                   scope.Complete();
                   return ActionResult.Success;
               }
           }
           catch (Exception exception)
           {
               return ActionResult.Error;
           }

       }

       string path = Application.StartupPath;
       /// <summary>
       /// hmf thực hiện trả lại thông tin của đường dẫn
       /// </summary>
       /// <param name="vPatientCode"></param>
       /// <param name="vPatientId"></param>
       /// <returns></returns>
       public string GetPathImageRadio(string vPatientCode,string vPatientId)
       {
           string serverPath = GetImageServerPath();
           serverPath +="\\"+vPatientId+"\\" + vPatientCode;

           return serverPath;
       }

       public bool FtpTranfer(FTPProperties objFtpProperties, string pathFile, string fileName)
       {
           try
           {
               string ftpAddress = objFtpProperties.IPAddress;
               string username = objFtpProperties.UID;
               string password = objFtpProperties.PWD;

               using (StreamReader stream = new StreamReader(pathFile))
               {
                   byte[] buffer = Encoding.Default.GetBytes(stream.ReadToEnd());
                   WebRequest request = WebRequest.Create("ftp://" + ftpAddress  + "/" + fileName);
                   request.Method = WebRequestMethods.Ftp.UploadFile;
                   request.Credentials = new NetworkCredential(username, password);
                   Stream reqStream = request.GetRequestStream();
                   reqStream.Write(buffer, 0, buffer.Length);
                   reqStream.Close();
               }
               return true;
           }
           catch (Exception ex)
           {
               _log.Trace(ex.ToString());
               return false;
           }
       }
       public string GetPathOpenFile(int fileOrder)
       {
           string sPathName =path+@"\Path\ImgPath.txt";
           string sPath = "C:";
           if (File.Exists(sPathName))
           {
             sPath = System.IO.File.ReadAllLines(sPathName)[fileOrder];
           }
           return sPath;
       }
       public void SavePathOpenFile1(string sPathFile)
       {
           string sPathName = path+@"\Path\ImgPath.txt";
           //string FileOpen = "";
           string sPath1 = "C:";
           if (File.Exists(sPathName))
           {
               sPath1 = System.IO.File.ReadAllLines(sPathName)[1];
           }
           string[] lines = {sPathFile, sPath1};
           //System.IO.File.WriteAllLines(@"C:\Users\Public\TestFolder\WriteLines.txt", lines);
           if (File.Exists(sPathName))
           {
               System.IO.File.WriteAllLines(sPathName, lines);
           }
           else
           {
               System.IO.File.WriteAllLines(sPathName, lines);
           }
       }
       /// <summary>
       /// hàm thực hiện ghi thông tin vào file text
       /// </summary>
       /// <param name="sPathFile"></param>
       public void SavePathOpenFile2(string sPathFile)
       {
           string sPathName =path+@"\Path\ImgPath.txt";
           //string FileOpen = "";
           string sPath1 = "C:";
           if(File.Exists(sPathName))
           {
               sPath1=System.IO.File.ReadAllLines(sPathName)[0];
           }
           string[] lines = { sPath1,sPathFile };
           //System.IO.File.WriteAllLines(@"C:\Users\Public\TestFolder\WriteLines.txt", lines);
           if (File.Exists(sPathName))
           {
               System.IO.File.WriteAllLines(sPathName, lines);  
           }
           else
           {
               System.IO.File.WriteAllLines(sPathName, lines);
           }
       }

       public string GetImageServerPath()
       {
           SysConfigRadio objConfigRadio = SysConfigRadio.FetchByID(1);
           string ServerPath = "";
           if(objConfigRadio!=null)
           {
               //string sPathName 
               ServerPath= objConfigRadio.PathUNC;

           }
           else
           {
               Utility.ShowMsg("Bạn phải chưa khởi tạo Config, Bạn phải cấu hình hệ thống", "Thông báo");
               ServerPath = "";
           }
           return ServerPath;

       }
         
       //public ActionResult InsertHinhanhFile (idChitiet, filePath, fileName, fileType, linkUrl, nguoiTao)
       // {
       //     try
       //     {
       //         using (var scope = new TransactionScope())
       //         {
       //             using (var sp = new SharedDbConnectionScope())
       //             {
                        
       //             }
       //             scope.Complete();
       //             return ActionResult.Success;
       //         }
       //     }
       //     catch (Exception exception)
       //     {
       //         return ActionResult.Error;
       //     }
       // }
       public ActionResult UpdateSysConfigRadio(SysConfigRadio objConfigRadio)
       {
            try
           {
               using (var scope = new TransactionScope())
               {
                   using (var sp = new SharedDbConnectionScope())
                   {
                       SqlQuery q =
                           new SqlQuery().From(SysConfigRadio.Schema).Where(SysConfigRadio.Columns.SysId).IsEqualTo(1);
                       if(q.GetRecordCount()<=0)
                       {
                           objConfigRadio.IsNew = true;
                           objConfigRadio.Save();
                       }else
                       {
                           new Update(SysConfigRadio.Schema)
                               .Set(SysConfigRadio.PassWordColumn).EqualTo(objConfigRadio.PassWord)
                               .Set(SysConfigRadio.UserNameColumn).EqualTo(objConfigRadio.UserName)
                               .Set(SysConfigRadio.DomainColumn).EqualTo(objConfigRadio.Domain)
                               .Set(SysConfigRadio.PathUNCColumn).EqualTo(objConfigRadio.PathUNC)
                               .Where(SysConfigRadio.SysIdColumn).IsEqualTo(1).Execute();
                       }
                   }
                   scope.Complete();
                   return ActionResult.Success;
               }
           }
           catch (Exception exception)
            {
                return ActionResult.Error;
            }
       }

       public ActionResult InsertEkipThuchien(List<KcbKetquaEkip> lstEkips, ref string eMessage)
       {
           try
           {
               using (var scope = new TransactionScope())
               {
                   using (var sp = new SharedDbConnectionScope())
                   {
                       new Delete().From(KcbKetquaEkip.Schema)
                           .Where(KcbKetquaEkip.Columns.IdChitietchidinh)
                           .IsEqualTo(lstEkips[0].IdChitietchidinh)
                           .Execute();
                       foreach (KcbKetquaEkip objEkip in lstEkips)
                       {
                           if (objEkip.IdEkip <= 0)
                           {
                               objEkip.IsNew = true; 
                               objEkip.Save(); 
                            
                           }
                           else
                           {
                               objEkip.MarkOld();
                               objEkip.Save();
                           }
                       } 
                   }
                   scope.Complete();
                   eMessage = "Thêm mới thành công";
                   return ActionResult.Success;
               }
           }
           catch (Exception ex)
           {
               eMessage = ex.Message;
               _log.Trace(ex.Message);
               return ActionResult.Error;
           }
       }
   }
}
