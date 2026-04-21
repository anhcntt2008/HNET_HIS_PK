using System;
using System.Configuration;
using System.Windows.Forms;

namespace VMS.HIS.Sign
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Connection string
            try
            {
                UserRepository.ConnectionString =
                    ConfigurationManager.ConnectionStrings["DigiHC"].ConnectionString;
            }
            catch
            {
                UserRepository.ConnectionString =
                    "Server=.;Database=DigiHC;Integrated Security=true;";
            }

            // Session timeout
            try
            {
                string v = ConfigurationManager.AppSettings["SessionTimeoutMinutes"];
                int minutes;
                if (!string.IsNullOrEmpty(v) && int.TryParse(v, out minutes) && minutes > 0)
                    SessionCache.TimeoutMinutes = minutes;
            }
            catch { /* dùng default 30 phút */ }

            Application.Run(new frm_Preview_Sign());
        }
    }
}
