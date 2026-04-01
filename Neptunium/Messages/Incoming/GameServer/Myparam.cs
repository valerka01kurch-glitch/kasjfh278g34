using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Serilog;

namespace Neptunium.Messages.Incoming.GameServer
{
    internal class Myparam : PacketIn
    {
        public override void Handle()
        {
            Log.Information("USER INFO");
        }
    }
}