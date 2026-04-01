using System.Xml.Linq;
using Neptunium.Messages.Outgoing.MainServer;

namespace Neptunium.Messages.Outgoing.GameServer
{
    public class Login : PacketOut
    {
        public Login() : base("LOGIN")
        {
        }

        public Login AddL(string login, string password, string key)
        {
            XElement.Add(new XAttribute("l", login));
            XElement.Add(new XAttribute("p", password));
            
            XElement.Add(new XAttribute("lang", "ru"));
            XElement.Add(new XAttribute("v2", "7.0.1"));
            XElement.Add(new XAttribute("v", "108"));

            return this;
        }
    }
}