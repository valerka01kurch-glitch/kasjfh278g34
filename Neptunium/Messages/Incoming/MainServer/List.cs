using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Neptunium.Messages.Incoming.MainServer
{
    internal class List : PacketIn
    {
        public override void Handle()
        {
            List<string> servers =
                (from XElement xNode in XElement.Nodes() select xNode.Attribute("host")?.Value).ToList();

            Bot.Bot bot = Connection.bot;
            bot.GameServers = servers;
            Connection.Shutdown();
            
            bot.ConnectToGame();
        }
    }
}