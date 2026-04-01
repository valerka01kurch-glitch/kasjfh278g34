using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Neptunium.Messages.Outgoing.GameServer;
using Neptunium.Messages.Outgoing.MainServer;
using Neptunium.Net;
using Serilog;

namespace Neptunium.Bot
{
    public class Bot
    {
        public string Login { get; set; }
        public string Password { get; set; }
        private Connection _gameConnection;
        private Connection _chatConnection;
        public List<string> GameServers;
        private int _serverId = 0;
        public string Ses = "";
        public int X { get; set; } = 0;
        public int Y { get; set; } = 0;
        public int Z { get; set; } = 0;
        public int Room { get; set; } = 0;
        public int Hz { get; set; } = 0;

        public void Start()
        {
            Log.Information("Starting {0}", Login);

            Connection connection = new Connection("main", this);

            connection.SendData(new List().AddL(Login));

            Log.Information("Started {0}", Login);
        }

        public void ConnectToGame()
        {
            if (GameServers.Count == _serverId) return;

            _gameConnection = new Connection(GameServers[_serverId], this);
            _serverId++;
        }

        public void TryLogin(string s)
        {
            _gameConnection.SendData(new Login().AddL(Login, Util.Security.EncodePassword(Password, s), ""));
        }

        public void ConnectToChat(string server)
        {
            _chatConnection = new Connection(server, this);
            _chatConnection.SendData(new Chat().AddL(Login, Ses));
        }

        public void SetLocation(int x, int y, int z, int room)
        {
            X = x;
            Y = y;
            Z = z;
            Room = room;
            Hz = Hz;
        }
    }
}