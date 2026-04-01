using System;
using System.Collections.Generic;
using Serilog;

namespace Neptunium.Bot
{
    public static class BotManager
    {
        public static List<Bot> Bots = new List<Bot>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            //Bots.Add(new Bot() {Login = "KPD01", Password = "Pc513975"});
            
            //Bots.Add(new Bot() {Login = "KPD02", Password = "Pc513975"});
            
            Bots.Add(new Bot() {Login = "Кубинас", Password = "Pc513975"});
            
            Log.Information("[{0}] Loaded in {1}", "BOT", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;


            Log.Information("[{0}] Shut down in {1}", "BOT", DateTime.Now - taskStarted);
        }
    }
}