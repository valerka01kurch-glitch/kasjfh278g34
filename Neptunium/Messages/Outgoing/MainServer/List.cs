using System.Xml.Linq;

namespace Neptunium.Messages.Outgoing.MainServer
{
    public class List : PacketOut
    {
        public List() : base("LIST")
        {
        }

        public List AddL(string login)
        {
            XElement.Add(new XAttribute("l", login));

            return this;
        }
    }
}