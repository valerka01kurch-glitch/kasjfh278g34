using System;
using System.Data;
using MySql.Data.MySqlClient;
using Serilog;

namespace Neptunium.Database
{
    public static class DatabaseManager
    {
        private static string ConnectionString;

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;
            
            ConnectionString = Neptunium.Configuration["connectionStrings:neptuniumDb"];

            Log.Information("[{0}] Loaded in {1}", "DB", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;
            

            Log.Information("[{0}] Shut down in {1}", "DB", DateTime.Now - taskStarted);
        }

        public static MySqlCommand GetMySqlCommand()
        {
            return new MySqlConnection(ConnectionString).CreateCommand();
        }

        public static bool PrepareMySqlCommand(MySqlCommand mySqlCommand)
        {
            if (mySqlCommand.Connection.State == ConnectionState.Closed)
                mySqlCommand.Connection.Open();

            mySqlCommand.Prepare();
            return true;
        }
    }
}