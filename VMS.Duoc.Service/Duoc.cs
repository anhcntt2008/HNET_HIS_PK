using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;

namespace VMS.Duoc.Service
{
    public partial class Duoc : ServiceBase
    {
        public Duoc()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
        }

        private static string GetConnectionString(string configDir)
        {
            string defaultConnString = "workstation id=127.0.0.1; Data Source=127.0.0.1; Initial catalog=HISLINK;uid=sa;pwd=123456";
            try
            {
                DataSet dsConfigXml = new DataSet();
                if (configDir.Trim() == "") configDir = @"C:\VMS\HISconfig";
                string filePath = configDir + @"\Servers.xml";
                if (File.Exists(filePath))
                {

                    //dsConfigXml.ReadXml(filePath);
                    //if (dsConfigXml.Tables[0].Rows.Count > 0)
                    //{
                    //    string serverName = dsConfigXml.Tables[0].Rows[0]["SERVERADDRESS"].ToString();
                    //    string userName = dsConfigXml.Tables[0].Rows[0]["USERNAME"].ToString();
                    //    string passWord = dsConfigXml.Tables[0].Rows[0]["PASSWORD"].ToString();
                    //    string dataBase = dsConfigXml.Tables[0].Rows[0]["DATABASE_ID"].ToString();
                    //    //globalValues.TimeInterval = Utility.Int32Dbnull(dsConfigXml.Tables[0].Rows[0]["TIME_INTERVAL"], 10000);
                    //    //_log.Trace(" globalValues._timeInterval: " + globalValues.TimeInterval);
                    //    //globalValues.AutoSign = dsConfigXml.Tables[0].Rows[0]["AUTO_SIGN"].ToString().ToUpper() == "TRUE";
                    //    //_log.Trace(" globalValues.autoSign: " + dsConfigXml.Tables[0].Rows[0]["AUTO_SIGN"].ToString().ToUpper());
                    //    //globalValues.Role = dsConfigXml.Tables[0].Rows[0]["ROLE"].ToString();
                    //    //_log.Trace(" globalValues.Role: " + globalValues.Role);
                    //    //globalValues.WebPath = dsConfigXml.Tables[0].Rows[0]["WEB_PATH"].ToString();
                    //    //_log.Trace("globalValues.webPath: " + globalValues.WebPath);
                    //    //if (serverName.Equals(".")) serverName = "127.0.0.1";
                    //    //defaultConnString =
                    //    //    string.Format(
                    //    //        "workstation id= {0}; Data Source={0}; Initial catalog={1};uid={2};pwd={3}",
                    //    //        serverName, dataBase, userName, passWord);
                    //    //_log.Trace(defaultConnString);
                    //}
                    //else
                    //{
                    //    _log.Trace("Khong tim thay File Server.xml");

                    //}
                }
                return defaultConnString;
            }
            catch
            {
                return defaultConnString;
            }
        }
     
        public static void LogConfig()
        {
            try
            {
                var config = new LoggingConfiguration();
                var fileTarget = new FileTarget
                {
                    FileName =
                      "${basedir}/MyLog/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log",
                    Layout =
                        "${date:format=dd/MM/yyyy HH\\:mm\\:ss\\.fff}|${threadid}|${level}|${logger}|${message}",
                    ArchiveAboveSize = 5242880,
                    Encoding = Encoding.UTF8
                };
                config.AddTarget("file", fileTarget);
                config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
                LogManager.Configuration = config;
            }
            catch (Exception ex)
            {

            }
        }
        internal class CustomSqlProvider : SqlDataProvider
        {
            public CustomSqlProvider(string connectionString)
            {
                DefaultConnectionString = connectionString;
            }

            public override string Name
            {
                get { return "ORM"; }
            }
        }

        public static void InitSubSonic(string sqlConnstr, string providerName)
        {
            DataService.Providers = new DataProviderCollection();
            var myProvider = new CustomSqlProvider(sqlConnstr);
            if (DataService.Providers[providerName] == null)
            {
                DataService.Providers.Add(myProvider);
                DataService.Provider = myProvider;
            }
            else
            {
                DataService.Provider.DefaultConnectionString = sqlConnstr;
            }
        } 
        protected override void OnStop()
        {
        }
    }
     
}
