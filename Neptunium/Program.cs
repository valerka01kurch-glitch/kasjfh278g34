using System;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Threading;

namespace Neptunium
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Thread.CurrentThread.CurrentCulture = CultureInfo.CreateSpecificCulture("en-GB");
                
                Directory.SetCurrentDirectory(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location));

                Neptunium.Initialize();
			
                AppDomain.CurrentDomain.ProcessExit += (s, e) => { Neptunium.Shutdown(); };

                while (Neptunium.Working)
                    Console.ReadKey();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
                Console.ReadLine();
            }
        }
    }
}