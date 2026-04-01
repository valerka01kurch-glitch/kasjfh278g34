using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;

namespace Neptunium.Messages.Incoming.GameServer
{
    internal class Error : PacketIn
    {
        public override void Handle()
        {
            int code = Convert.ToInt32(XElement.Attribute("code")?.Value);

            switch (code)
            {
                case 1:
                    Console.WriteLine("Попытка соединения не удалась, попробуйте еще раз.");
                    Connection.bot.ConnectToGame();
                    break;
                case 2:
                    Console.WriteLine("Неверный пароль.");
                    break;
                case 3:
                    Console.WriteLine("Этим персонажем вошли с другого компьютера.");
                    break;
                case 4:
                    Console.WriteLine("Персонаж заблокирован, причина: '%s'.");
                    break;
                case 5:
                    Console.WriteLine("У вас загружена старая версия игры. Зайдите в игру через титульную страницу сайта. Если вы играете через клиент, запустите обновление.");
                    break;
                case 6:
                    Console.WriteLine("Для входа этим персонажем необходимо запустить электронный ключ.\n<a href=\"http://www.timezero.ru/manual/sprice.ru.html\" target=\"_blank\" ><u>Действия в случае утраты электронного ключа</u></a>");
                    break;
                case 7:
                    Console.WriteLine("Неверный электронный ключ.\nВ случае потери электронного ключа, необходимо обратиться по электронному адресу %s");
                    break;
                case 8:
                    Console.WriteLine("Открыто еще одно окно с игрой, закройте все окна браузера и попробуйте снова.");
                    break;
                case 9:
                    Console.WriteLine("В данный момент игровой сервер недоступен. Ведутся работы по устранению проблемы. Пожалуйста, зайдите через некоторое время.");
                    break;
                case 10:
                    Console.WriteLine("В данный момент игровой сервер перегружен. Пожалуйста, зайдите через некоторое время.");
                    break;
                case 11:
                    Console.WriteLine("Язык Вашей версии клиента не соответствует языку игрового сервера");
                    break;
                case 12:
                    Console.WriteLine("MAILRU");
                    break;
                case 22:
                    Console.WriteLine("MAILRU");
                    break;
            }
        }
    }
}