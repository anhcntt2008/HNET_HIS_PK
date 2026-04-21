using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.ServiceProcess;
using System.Text;

namespace VMS.BHYT.Services
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        static void Main()
        {
            Process pc = Process.GetCurrentProcess();
            Directory.SetCurrentDirectory(pc.MainModule.FileName.Substring(0, pc.MainModule.FileName.LastIndexOf(@"\")));
            //ServiceBase[] ServicesToRun;
            var servicesToRun = new ServiceBase[] 
            { 
                new XML4210() 
            };
            ServiceBase.Run(servicesToRun);
        }
    }
}
