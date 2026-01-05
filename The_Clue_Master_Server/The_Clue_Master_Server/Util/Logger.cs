using Serilog;
using System;
using System.Collections.Generic;
using System.Text;
using Serilog.Events;
using Serilog.Core;
namespace The_Clue_Master_Server
{
    class Logger
    {
        public static Serilog.Core.Logger myLogger;
        public static Serilog.Core.Logger myAnalyzer;
        public static Serilog.Core.Logger myCaseDebugger;
        public static Serilog.Core.Logger discordLogger;

        public static void StoreLog(string log)
        {
            myLogger.Information(log);
            Console.WriteLine(log);
        }
        public static void StoreError(string log)
        {
            myLogger.Error(log);
            Console.WriteLine(log);
        }
        public static void AnalyzieLog(string log)
        {
            myAnalyzer.Information(log);
        }
        public static void CaseDebugger(string log)
        {
            myCaseDebugger.Information(log);
        }
        
    }
}
