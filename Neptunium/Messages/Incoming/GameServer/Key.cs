using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Neptunium.Messages.Incoming.GameServer
{
    internal class Key : PacketIn
    {
        public override void Handle()
        {
            var s = XElement.Attribute("s")?.Value;

            Connection.bot.TryLogin(s);
        }
    }
}