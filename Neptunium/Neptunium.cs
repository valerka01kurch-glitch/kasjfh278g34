using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Neptunium.Bot;
using Neptunium.Database;
using Neptunium.Messages;
using Serilog;

namespace Neptunium
{
    public static class Neptunium
    {   
        public const string Build = "Neptunium (Build 001)";
        public static DateTime ServerStarted;
        public static IConfigurationRoot Configuration { get; set; }
        public static bool Working;

        public static void Initialize()
        {
            ServerStarted = DateTime.Now;

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(Build);
            Console.ResetColor();

            Configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("config.json")
                .Build();

            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Information()
                .WriteTo.Console()
                .WriteTo.File("logs\\.txt", rollingInterval: RollingInterval.Day)
                .CreateLogger();

            DatabaseManager.Initialize();

            PacketManager.Initialize();

            BotManager.Initialize();

            Working = true;

            new Task(Process).Start();

            Log.Information("[{0}] Loaded in {1}", "SERVER", DateTime.Now - ServerStarted);

            Console.Beep();

            foreach (Bot.Bot bot in BotManager.Bots)
            {
                bot.Start();
                Console.Beep();
            }
        }

        public static void Shutdown()
        {
            Log.Information("Сервер выключается");

            BotManager.Shutdown();

            DatabaseManager.Shutdown();

            Log.Information("Uninitialized successfully. Closing.");
            Log.Information("Press any key to exit");
            
            Working = false;
            Environment.Exit(0);
        }

        public static void Process()
        {
            while (Working)
            {
                var timeSpan = DateTime.Now - ServerStarted;

                Console.Title = $"{Build} | Connections: {/*BotManager*/999} | Uptime: {timeSpan.Days} days, {timeSpan.Hours} hours and {timeSpan.Minutes} minutes";

                Thread.Sleep(5 * 1000);
            }
        }

        public static string RandomString(int length)
        {
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            var random = new Random();
            return new string(Enumerable.Repeat(chars, length)
                .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        public static double GetUnixTimestamp()
        {
            return (DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0)).TotalSeconds;
        }

        public static string FilterString(string input)
        {
            return Regex.Replace(input, @"[^a-zA-Zа-яА-ЯёЁ0-9 !""#$%&'()*+, \-./:;<=>?@ [\\\]^_`{|}~]", string.Empty);
        }

        public static bool IsValidAlphaNumeric(string inputStr)
        {
            return !string.IsNullOrEmpty(inputStr) && inputStr.All(t => char.IsLetter(t) || char.IsNumber(t));
        }
    }
}