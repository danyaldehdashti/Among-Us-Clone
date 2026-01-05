using Serilog;
using Serilog.Events;
using Serilog.Core;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{

    class Program
    {
        private static bool isRunning = false;

        static void Main(string[] args)
        {
            Console.Title = Constants.APP_NAME;
            isRunning = true;
            
            
            //Initialize Items
            MongoCRUD.ConnectToDatabase(Constants.DATABASE_NAME);

            Logger.myLogger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("The_Clue.json", rollingInterval: RollingInterval.Hour)  // log file.
                .CreateLogger();
            Logger.myCaseDebugger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("The_Clue_CaseDebug.json", rollingInterval: RollingInterval.Hour)  // log file.
                .CreateLogger();
            Logger.myAnalyzer = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("The_Clue_Analyizer.json", rollingInterval: RollingInterval.Hour)  // log file.
                .CreateLogger();
            Logger.discordLogger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File("The_Clue_Discord_Bot", rollingInterval: RollingInterval.Hour) // log file.
                .CreateLogger();
            MainThread().GetAwaiter().GetResult();
            //Fix Ports 

        }

        private static async Task MainThread()
        {
            Logger.StoreLog($"Main thread started. Running at {Constants.TICKS_PER_SEC} ticks per second.");
            Server.Start(2000, Constants.PORTNUMBER_FOR_CLIENTS, 100, Constants.PORTNUMBER_FOR_BUILDS);
            DateTime _nextLoop = DateTime.Now;

            while (isRunning)
            {
                while (_nextLoop < DateTime.Now)
                {
                    await Task.Run(() => UpdateLogic.Update());
                    await Task.Delay(Constants.MS_PER_TICK);
                }
            }
        }
    }

}
