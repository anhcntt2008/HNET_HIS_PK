using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Newtonsoft.Json;
using NLog;
using SubSonic;
using VNS.HIS.DAL;
using VNS.Libs;

namespace VMS.API.Binding.Class
{
    public class FileBusiness
    {
        private  Logger _log;
        public FileBusiness()
        {
            _log = LogManager.GetLogger("FileWebPath");
            _log.Trace("Load URL FileWebPath = " + globalVariables.FileWebPath);
            if (string.IsNullOrEmpty(globalVariables.FileWebPath))
            {
                var objWebPath = new Select().From(SysWebServicePath.Schema)
                  .Where(SysWebServicePath.Columns.WebPathCode).IsEqualTo(globalVariables.FileWebCode)
                  .ExecuteSingle<SysWebServicePath>();
                if (objWebPath != null)
                    globalVariables.FileWebPath = objWebPath.WebPathName;
            }
        }

        public FileDetail GetFileServer(FileData objFileData, ref string eMessage)
        {
            FileDetail objFileDetail = new FileDetail();
            try
            {
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/GetFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objFileData);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                //log.Trace(result);
                byte[] bytesFile = null;
                if (!string.IsNullOrEmpty(result))
                {
                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null)
                    {
                        objFileDetail = JsonConvert.DeserializeObject<FileDetail>(response.data.ToString());
                    }
                }
                else
                {
                    _log.Trace("result is null or empty");
                }
                return objFileDetail;
            }
            catch (Exception ex)
            {
                return objFileDetail;
            }
        }
        public bool WriteFileServer(FileData objInfo, ref string eMessage)
        {
            try
            {
                _log = LogManager.GetLogger("WriteFileServer");
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/WriteFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objInfo);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                //_log.Trace("result: " + result);
                if (!string.IsNullOrEmpty(result))
                {

                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null && response.IsSuccess)
                    {
                        eMessage = objInfo.FilePath;
                        return true;
                    }
                    else
                    {
                        if (response != null) eMessage = response.Messge;
                        return false;
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                eMessage = ex.Message;
                _log.Trace(ex.Message);
                return false;
            }
        }
        public bool DeleteFileServer(FileData objFileData, ref string eMessage)
        {
            try
            {
                string url = globalVariables.FileWebPath;
                string apiLink = url + "/api/File/DeleteFileResult";
                const string contentType = "application/json";
                const string meThod = "POST";
                string stringData = JsonConvert.SerializeObject(objFileData);
                string result = CreateRequest.WebRequest(apiLink, stringData, "", meThod, contentType);
                if (!string.IsNullOrEmpty(result))
                {
                    var response = JsonConvert.DeserializeObject<ResponseFile>(result);
                    if (response != null && response.IsSuccess)
                    {
                        eMessage = objFileData.FilePath;
                        return true;
                    }
                    else
                    {
                        if (response != null) eMessage = response.Messge;
                        return false;
                    }
                }
                else
                {
                    _log.Trace("result is null ");
                    return false;
                }

            }
            catch (Exception ex)
            {
                _log.Trace(ex.Message);
                return false;
            }
        }
    } 
    public class ResponseFile
    {
        public bool IsSuccess { get; set; }
        public string Messge { get; set; }
        public object data { get; set; }
    }

}
