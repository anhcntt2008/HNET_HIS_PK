using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VMS.Key_Demo;

namespace VMS.Key
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Frm_Encrypt_MD5());
        }
    }
}
