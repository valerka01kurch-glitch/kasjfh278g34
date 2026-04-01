using System.Xml.Linq;
using Neptunium.Net;

namespace Neptunium.Messages
{
    public class PacketIn
    {
        public XElement XElement { get; set; }
        public Connection Connection { get; set; }

        public PacketIn Load(Connection connection, XElement root)
        {
            Connection = connection;
            XElement = root;

            return this;
        }

        public virtual void Handle()
        {
        }
    }
}