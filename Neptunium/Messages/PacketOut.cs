using System.Xml.Linq;

namespace Neptunium.Messages
{
    public class PacketOut
    {
        public PacketOut(string name)
        {
            XElement = new XElement(name);
        }

        public XElement XElement { get; set; }
    }
}