using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Neptunium.Messages.Incoming.GameServer
{
    internal class Chat : PacketIn
    {
        public override void Handle()
        {
            string server = XElement.Attribute("server")?.Value;
            
            Connection.bot.ConnectToChat(server);
        }
    }
}