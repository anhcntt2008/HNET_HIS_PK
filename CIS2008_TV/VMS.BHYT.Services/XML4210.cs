using System;
using System.Globalization;
using System.IO;
using System.ServiceProcess;
using System.Timers;
using System.Xml;
using NLog;
using NLog.Config;
using NLog.Targets;
using SubSonic;
using Timer = System.Timers.Timer;

namespace VMS.BHYT.Services
{
    public partial class XML4210 : ServiceBase
    {
        int _interval = 600000;
        private static Logger _log;
        private System.Timers.Timer timer;
        public XML4210()
        {
            InitializeComponent();
            this.ServiceName = "XML_BHYT";
            LogConfig();
            _log = LogManager.GetCurrentClassLogger();
            string urlConfig = AppDomain.CurrentDomain.BaseDirectory;
            InitSubSonic(GetConnectionString(urlConfig), "ORM");
            string intervalFile = AppDomain.CurrentDomain.BaseDirectory + @"\timerInterval.txt";
            if (File.Exists(intervalFile))
            {
                _interval = Convert.ToInt32(File.ReadAllText(intervalFile));

            }
            else
            {
                File.WriteAllText(intervalFile, _interval.ToString(CultureInfo.InvariantCulture));
            }
            _log.Trace(_interval);
            timer = new Timer();
            PerformOperations();
            timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
            timer.Interval = _interval;
            timer.Enabled = true;  
        }
        private void OnElapsedTime(object source, ElapsedEventArgs e)
        {
            PerformOperations();
        }  
        protected override void OnStart(string[] args)
        {
            _log.Debug("______________Start_________________");
            try
            {
                PerformOperations();
                timer.Elapsed += new ElapsedEventHandler(OnElapsedTime);
                timer.Interval = _interval;
                timer.Enabled = true;
            }
            catch (Exception ex)
            {
                _log.Error(ex.Message);
            }
        }
        
        protected override void OnStop()
        {
            this.timer.Stop();
            this.timer = null;
            _log.Debug("______________Stop_________________");
        }
        private void PerformOperations()
        {
            //new CovidGetData(_log).GetListCovid();
        }
        #region Ham chung 
        private static string GetConnectionString(string configDir)
        {
            string _defaultConnString = "workstation id=covid.bacninh.vn; Data Source=covid.bacninh.vn; Initial catalog=VMS_COVID;uid=sa;pwd=cdc2020@";
            try
            {
                if (configDir.Trim() == "") configDir = AppDomain.CurrentDomain.BaseDirectory;
                string filePath = configDir + @"\Servers.xml";
                if (File.Exists(filePath))
                {
                    var xmLdoc = new XmlDocument();
                    xmLdoc.Load(filePath);
                    XmlNode xmlNode = xmLdoc.SelectSingleNode(@"NewDataSet/SQLSERVER/CONNECTSTRING");
                    if (xmlNode != null)
                        return xmlNode.InnerText;
                }
                _log.Trace(_defaultConnString);
                return _defaultConnString;
            }
            catch
            {
                _log.Trace(_defaultConnString);
                return _defaultConnString;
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
        public static void LogConfig()
        {

            var config = new LoggingConfiguration();
            var fileTarget = new FileTarget();
            config.AddTarget("file", fileTarget);
            fileTarget.FileName =
                "${basedir}/Mylogs/${date:format=yyyy}/${date:format=MM}/${date:format=dd}/${logger}.log";
            fileTarget.Layout = "${date:format=HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}";
            config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
            LogManager.Configuration = config;

                //var config = new LoggingConfiguration();
                //var fileTarget = new FileTarget
                //{
                //    FileName =
                //        "${basedir}/Mylogs/${date:format=yyyy}/{date:format=MM}/{date:format=dd}/${logger}.log",
                //    Layout =
                //        "${date:format=dd/MM/yyy HH\\:mm\\:ss}|${threadid}|${level}|${logger}|${message}",
                //    ArchiveAboveSize = 5242880
                //};
                //config.AddTarget("file", fileTarget);
                //config.LoggingRules.Add(new LoggingRule("*", LogLevel.Trace, fileTarget));
                //LogManager.Configuration = config;
        }
        #endregion 
    }
}
