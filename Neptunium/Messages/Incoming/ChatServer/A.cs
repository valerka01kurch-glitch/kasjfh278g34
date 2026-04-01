using Serilog;

namespace Neptunium.Messages.Incoming.ChatServer
{
    internal class A : PacketIn
    {
        public override void Handle()
        {
            string t = XElement.Attribute("t")?.Value;

            var user = t.Split('/');

            var battleId = user[0];
            var group = user[1];
            var status = user[2];
            var clan = user[3];
            var login = user[4];
            var level = user[5];
            var pvp = user[6];

            Log.Information("{0}: {1} [{2}][{3}]", "Вход", login, level, clan);
        }
    }
}