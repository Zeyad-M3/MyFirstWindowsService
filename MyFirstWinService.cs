using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace MyFirstWindowsService
{
    public partial class MyFirstWinService : ServiceBase
    {
        public MyFirstWinService()
        {
            InitializeComponent();
        }

        protected override void OnStart(string[] args)
        {
            string logDirectory =@"C:\logs";
            string logfilepath = "C:\\MyFirstWinServiceLog.txt";

            if (!Directory.Exists(logDirectory))
            {
                Directory.CreateDirectory(logDirectory);
            }
            string logMessage = $"Service started at [{DateTime.Now}] Service Started\n";
            File.AppendAllText(logfilepath, logMessage);

        }

        protected override void OnStop()
        {
            string logDirectory = @"C:\logs";
            string logfilepath = Path.Combine(logDirectory,"MyServicelog.text");
            if (!Directory.Exists(logDirectory)) {
                Directory.CreateDirectory(logDirectory);
            }
            string logMessage = $"Service stopped at [{DateTime.Now}] Service Stopped\n";
            File.AppendAllText(logfilepath, logMessage);




        }
    }
}
