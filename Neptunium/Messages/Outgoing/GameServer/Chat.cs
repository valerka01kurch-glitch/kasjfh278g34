using System.Xml.Linq;
using Neptunium.Messages.Outgoing.MainServer;

namespace Neptunium.Messages.Outgoing.GameServer
{
    public class Chat : PacketOut
    {
        public Chat() : base("CHAT")
        {
        }

        public Chat AddL(string login, string ses)
        {
            XElement.Add(new XAttribute("l", login));
            XElement.Add(new XAttribute("ses", ses));

            return this;
        }
    }
}