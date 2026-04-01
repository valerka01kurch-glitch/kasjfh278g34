using System;
using System.Collections.Generic;
using Neptunium.Messages.Incoming.ChatServer;
using Neptunium.Messages.Incoming.GameServer;
using Neptunium.Messages.Incoming.MainServer;
using Neptunium.Net;
using Serilog;

namespace Neptunium.Messages
{
    public static class PacketManager
    {
        private static Dictionary<string, Type> _chatRequestHandlers;
        private static Dictionary<string, Type> _gameRequestHandlers;
        private static Dictionary<string, Type> _mainRequestHandlers;

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            _mainRequestHandlers = new Dictionary<string, Type>
            {
                {"LIST", typeof(List)},
                /*{"CHAT", typeof(Chat)},
                {"LOGIN", typeof(Login)}*/
            };

            _chatRequestHandlers = new Dictionary<string, Type>
            {
                {"R", typeof(R)},
                {"A", typeof(A)},
                {"D", typeof(D)},
                {"S", typeof(S)},
                {"Z", typeof(Z)},
            };

            _gameRequestHandlers = new Dictionary<string, Type>
            {
                {"KEY", typeof(Key)},
                {"ERROR", typeof(Error)},
                {"OK", typeof(Ok)},
                {"CHAT", typeof(Chat)},
                {"MYPARAM", typeof(Myparam)},
                /*
                                {"CHAT", typeof(Chat)},
                                {"N", typeof(N)},
                                {"GETME", typeof(GetMe)},
                                {"GOLOC", typeof(GoLoc)},
                                {"GOBLD", typeof(GoBld)},
                                {"GOROOM", typeof(GoRoom)},
                                {"MMP", typeof(Mmp)},
                                {"CHANGE", typeof(Change)},
                                {"CHECK_REG", typeof(CheckReg)},
                                {"SKILL", typeof(Skill)},
                                {"ACTION", typeof(Action)},
                                {"REP", typeof(Rep)},
                                {"TRANSFER", typeof(Transfer)},
                                {"EX", typeof(Ex)},
                                {"ED_TASK", typeof(EdTask)},
                                {"RESET_CHIPS", typeof(ResetChips)},
                                {"BGD", typeof(Bgd)},
                                {"REFERAL", typeof(Referal)},
                                {"BG", typeof(Bg)},
                                {"PERK", typeof(Perk)},
                                {"BUYPERKS", typeof(BuyPerks)},
                                {"QUEST", typeof(Quest)},
                                {"BIGMAP", typeof(BigMap)},
                                {"TO_SECTION", typeof(ToSection)},
                                {"TAKE_ON", typeof(TakeOn)},
                                {"TAKE_OFF", typeof(TakeOff)},
                                {"RECEIPT", typeof(Receipt)},
                                {"STATUS", typeof(Status)},
                                {"PSERVICE", typeof(Pservice)},
                                {"ACCEPT_LICENSE", typeof(AcceptLicense)},
                                {"GETINFO", typeof(GetInfo)},
                                {"SILUET", typeof(Siluet)},
                                {"TUTORIAL", typeof(Tutorial)},
                                {"SPLIT", typeof(Split)},
                                {"JOIN", typeof(Join)},
                                {"DROP", typeof(Drop)},
                                {"IN", typeof(Insert)},
                                {"UN", typeof(Unload)},
                                {"KICKASS", typeof(Kickass)},
                                {"TELEPORT", typeof(Teleport)},
                                {"BSTART", typeof(Bstart)},
                                {"BEND", typeof(Bend)},
                                {"PICKUP", typeof(Pickup)},
                                {"BPET", typeof(Bpet)},
                                {"FIRE", typeof(Fire)},
                                {"BGO", typeof(Bgo)},
                                {"RUN", typeof(Run)},
                                {"BLOCK", typeof(Block)},
                                {"NOP", typeof(Nop)},
                                {"ESC", typeof(Esc)},
                                {"GETALL", typeof(GetAll)},
                                {"TURN", typeof(Turn)},
                                {"RUPOR", typeof(Rupor)},
                
                                //arena
                                {"GETCHALLENGES", typeof(GetChallenges)},
                                {"FIND", typeof(Find)},
                                {"AR", typeof(Arsenal)},
                                {"SH", typeof(Shop)},
                                {"BK", typeof(Bank)},
                                {"HL", typeof(Hospital)},
                                {"MR", typeof(CityHall)},
                                {"OF", typeof(Office)},
                                {"PT", typeof(Post)},
                                {"LB", typeof(Lab)},
                                {"PR", typeof(Portal)},
                                {"FC", typeof(Factory)},
                                {"MN", typeof(Mine)},
                                {"PB", typeof(Pub)},
                                {"HD", typeof(Mine2)},
                                {"UNI", typeof(University)},
                                {"GH", typeof(Greenhouse)},
                                {"RF", typeof(Refinery)},
                                {"MI", typeof(Military)},
                                {"FP", typeof(PublicPlant)},
                                {"SB", typeof(RatingShop)},
                                {"PH", typeof(Pharmancy)},
                                {"CS", typeof(Casino)},
                                {"NOF", typeof(OfficeCenter)},
                                {"TPK", typeof(TPK)},
                
                                {"GETH", typeof(GetH)},
                                {"GETMYBATTLE", typeof(GetMyBattle)}
                                */
            };


            Log.Information("[{0}] Loaded in {1}", "MSG", DateTime.Now - taskStarted);
        }


        public static Type GetPacketHandler(string packet, ServerEnum serverType)
        {
            switch (serverType)
            {
                case ServerEnum.Main:
                    return _mainRequestHandlers.ContainsKey(packet)
                        ? _mainRequestHandlers[packet]
                        : null;
                case ServerEnum.Game:
                    return _gameRequestHandlers.ContainsKey(packet)
                        ? _gameRequestHandlers[packet]
                        : null;
                case ServerEnum.Chat:
                    return _chatRequestHandlers.ContainsKey(packet)
                        ? _chatRequestHandlers[packet]
                        : null;
                default:
                    return null;
            }
        }
    }
}