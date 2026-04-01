using Serilog;

namespace Neptunium.Messages.Incoming.ChatServer
{
    internal class D : PacketIn
    {
        public override void Handle()
        {
            string t = XElement.Attribute("t")?.Value;
            
            Log.Information("{0}: {1}", "Выход", t);
        }
    }
}