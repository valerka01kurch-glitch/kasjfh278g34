using System;
using System.Runtime.Serialization.Formatters;
using Serilog;

namespace Neptunium.Messages.Incoming.ChatServer
{
    internal class R : PacketIn
    {
        public override void Handle()
        {
            string t = XElement.Attribute("t")?.Value;

            var a = t.Split('\t');

            Log.Information("{0}: {1}", "Смена локации", a[0]);

            foreach (string s in a[1].Split(','))
            {
                if (s == "") continue;
                var user = s.Split('/');

                var battleId = user[0];
                var group = user[1];
                var status = user[2];
                var clan = user[3];
                var login = user[4];
                var level = user[5];
                var pvp = user[6];

                Log.Information("{0}: {1} [{2}][{3}]", "Игроки", login, level, clan);
            }
        }
    }
}