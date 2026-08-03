using System;
using System.Collections.Generic;
using System.Text;
using Serilog;

namespace ReqNRollAutomation.Framework.Logging
{
    public static class SerilogConfiguration
    {
            public static void ConfigureLogger()
            {
                Log.Logger = new LoggerConfiguration()
                    .MinimumLevel.Information()
                    .WriteTo.Console()
                    .WriteTo.File(
                        "Logs/log-.txt",
                        rollingInterval: RollingInterval.Day,
                        retainedFileCountLimit: 10)
                    .CreateLogger();
            }
        
    }
}
