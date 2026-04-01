using Serilog;

namespace Neptunium.Messages.Incoming.ChatServer
{
    internal class Z : PacketIn
    {
        public override void Handle()
        {
            string t = XElement.Attribute("t")?.Value;
            
            Log.Information("{0} {1} {2}", "CHAT", "Z", t);
        }
    }
}