using System;
using System.Data;
using SubSonic;
using VietBaIT;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VNS.Core.Classes
{
    public class LoginService
    {
        private static readonly Encrypt ObjEncrypt = new Encrypt(globalVariables.gv_sSymmetricAlgorithmName);

        public DateTime GetSysDateTime()
        {
            var dataTable = new DataTable();
            var dt = new DateTime();
            dt = DateTime.Now;
            //dataTable = SPs.GetSYSDateTime().GetDataSet().Tables[0];
            var dateTime = new InlineQuery().ExecuteScalar<DateTime>("select getdate()");

            return dateTime;
        }

        public bool KiemTraUserName_Admin(string userName)
        {
            SqlQuery sqlQuery =
                new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName);
            if (sqlQuery.GetRecordCount() > 0) return true;
            return false;
        }

        public bool KiemTraPassword_Admin(string userName, string password)
        {
            SqlQuery sqlQuery =
                new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName)
                    .And(SysAdministrator.Columns.SPWD)
                    .IsEqualTo(ObjEncrypt.Mahoa(password));
            if (sqlQuery.GetRecordCount() > 0) return true;
            return false;
        }

        public bool KiemTraCoso_Admin(string userName)
        {
            SqlQuery sqlQuery =
                new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName);
            if (sqlQuery.GetRecordCount() > 0) return true;
            return false;
        }
        public bool KiemTraUserName(string userName)
        {
            SqlQuery sqlQuery = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(userName);
            if (sqlQuery.GetRecordCount() > 0) return true;
            return KiemTraUserName_Admin(userName);
        }

        public bool KiemTraPassword(string userName, string password)
        {
            SqlQuery sqlQuery =
                new Select().From(SysUser.Schema)
                    .Where(SysUser.Columns.PkSuid)
                    .IsEqualTo(userName)
                    .And(SysUser.Columns.SPwd)
                    .IsEqualTo(ObjEncrypt.Mahoa(password));
            if (sqlQuery.GetRecordCount() > 0) return true;
            return KiemTraPassword_Admin(userName, password);
        }
        public bool KiemTraCoso(string userName, string maCoso)
        {
            bool kt = false;
            SqlQuery sqlQuery =
                new Select().From(QheNhanvienCoso.Schema)
                    .Where(QheNhanvienCoso.Columns.UserName)
                    .IsEqualTo(userName)
                    .And(QheNhanvienCoso.Columns.MaCoso)
                    .IsEqualTo(maCoso);
            if (sqlQuery.GetRecordCount() > 0) kt = true;
            SqlQuery sqlQueryUnit = new Select().From(DmucCoso.Schema).Where(DmucCoso.Columns.MaCoso).IsEqualTo(maCoso);
            var objcoso = sqlQueryUnit.ExecuteSingle<DmucCoso>();
            if (objcoso != null)
            {
                globalVariables.MA_COSO = maCoso;
                globalVariables.Branch_Address = objcoso.DiaChi;
                globalVariables.Branch_Name = objcoso.TenCoso;
                globalVariables.Branch_Email = objcoso.Email;
                globalVariables.Branch_Phone = objcoso.DienThoai;
                globalVariables.ParentBranch_Name = objcoso.DonviCaptren;
                globalVariables.Branch_Website = objcoso.Website;
                globalVariables._NumberofBrlink = 3;
                globalVariables.SysLogo = objcoso.Logo;
            }
            return kt;
        }

        public bool IsAdmin(string userName)
        {
            bool success;
            var admin =
                new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName)
                    .ExecuteSingle<SysAdministrator>();

            if (admin != null)
            {
                success = true;
            }
            else
            {
                success = false;
            }
            return success;
        }

        public bool IsAdmin(string userName, string password)
        {
            bool success;
            var admin =
                new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName)
                    .And(SysAdministrator.Columns.SPWD)
                    .IsEqualTo(ObjEncrypt.Mahoa(password))
                    .ExecuteSingle<SysAdministrator>();

            if (admin != null)
            {
                globalVariables.LoginSuceess = true;
                globalVariables.UserName = admin.PkSAdminID;
                globalVariables.IsAdmin = true;
                success = true;
            }
            else
            {
                success = false;
            }
            if (!success) return false;

            SqlQuery sqlQueryUnit =
                new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo(
                    admin.FpSBranchID);
            var objManagementUnit = sqlQueryUnit.ExecuteSingle<SysManagementUnit>();
            if (objManagementUnit != null)
            {
                globalVariables.Branch_ID = objManagementUnit.PkSBranchID;
                globalVariables.Branch_Address = objManagementUnit.SAddress;
                globalVariables.Branch_Name = objManagementUnit.SName;
                globalVariables.Branch_Email = objManagementUnit.SEMAIL;
                globalVariables.Branch_Phone = objManagementUnit.SPhone;
                globalVariables.ParentBranch_Name = objManagementUnit.SParentBranchName;
                globalVariables.Branch_Website = objManagementUnit.Website;
                globalVariables._NumberofBrlink = 3;
                globalVariables.SysLogo = objManagementUnit.Logo;
            }
            return true;
        }
        /// <summary>
        ///     hàm thực hiện việc cho phép thông tin đăng nhập thông tin
        /// </summary>
        /// <param name="userName"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        public bool DangNhap(string userName, string password)
        {
            bool success;
            SysUser objUser = null;
            globalVariables.IsAdmin = false;
            var admin = new Select().From(SysAdministrator.Schema)
                    .Where(SysAdministrator.Columns.PkSAdminID)
                    .IsEqualTo(userName)
                    .And(SysAdministrator.Columns.SPWD)
                    .IsEqualTo(ObjEncrypt.Mahoa(password))
                    .ExecuteSingle<SysAdministrator>();

            if (admin != null)
            {
                globalVariables.LoginSuceess = true;
                globalVariables.UserName = admin.PkSAdminID;
                globalVariables.IsAdmin = true;
                success = true;
            }
            else
            {
                objUser = new Select().From(SysUser.Schema).Where(SysUser.Columns.PkSuid).IsEqualTo(userName)
                    .And(SysUser.Columns.SPwd).IsEqualTo(ObjEncrypt.Mahoa(password)).ExecuteSingle<SysUser>();
                if (objUser != null)
                {
                    globalVariables._NumberofBrlink = 1;
                    globalVariables.LoginSuceess = true;
                    globalVariables.IsAdmin = objUser.ISecurityLevel == 1;
                    globalVariables.UserName = objUser.PkSuid;
                    success = true;
                }
                else
                    success = false;
            }
            if (!success) return false;

            if (objUser != null)
            {
                
                SqlQuery sqlQueryUnit =
                    new Select().From(SysManagementUnit.Schema).Where(SysManagementUnit.Columns.PkSBranchID).IsEqualTo(
                        objUser.FpSBranchID);
                var objManagementUnit = sqlQueryUnit.ExecuteSingle<SysManagementUnit>();
                if (objManagementUnit != null)
                {
                    globalVariables.Branch_Address = objManagementUnit.SAddress;
                    globalVariables.Branch_Name = objManagementUnit.SName;
                    globalVariables.Branch_Email = objManagementUnit.SEMAIL;
                    globalVariables.Branch_Phone = objManagementUnit.SPhone;
                    globalVariables.ParentBranch_Name = objManagementUnit.SParentBranchName;
                    globalVariables.Branch_Website = objManagementUnit.Website;
                    globalVariables._NumberofBrlink = 3;
                    globalVariables.SysLogo = objManagementUnit.Logo;
                }
            }
            return true;
        }

        public bool CheckExistUserPass(string userName, string password)
        {
            SqlQuery sqlQuery = new Select().From(SysUser.Schema)
                .Where(SysUser.Columns.PkSuid).IsEqualTo(globalVariables.UserName)
                .And(SysUser.Columns.SPwd).IsEqualTo(ObjEncrypt.Mahoa(password));
            if (sqlQuery.GetRecordCount() <= 0) return false;
            return true;
        }

        public static int UpdatePass(string password)
        {
            int record = -1;
            if (globalVariables.IsAdmin)
            {
                record = new Update(SysAdministrator.Schema)
                    .Set(SysAdministrator.Columns.SPWD).EqualTo(ObjEncrypt.Mahoa(password))
                    .Where(SysAdministrator.Columns.PkSAdminID).IsEqualTo(globalVariables.UserName).Execute();
            }
            else
            {
                record = new Update(SysUser.Schema)
                    .Set(SysUser.Columns.SPwd).EqualTo(ObjEncrypt.Mahoa(password))
                    .Where(SysUser.Columns.PkSuid).IsEqualTo(globalVariables.UserName).Execute();
            }
            return record;
        }
    }
}