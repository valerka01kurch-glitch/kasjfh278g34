using System.Security.Authentication;
using Neptunium.Messages.Outgoing.GameServer;
using Serilog;

namespace Neptunium.Messages.Incoming.GameServer
{
    internal class Ok : PacketIn
    {
        public override void Handle()
        {
            var ses = XElement.Attribute("ses")?.Value;
            
            Log.Information("{0}: {1}", Connection.bot.Login, "Вход удался");

            Connection.bot.Ses = ses;
            
            Connection.SendData(new Outgoing.GameServer.Chat());
        }
    }
}