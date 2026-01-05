using System;
using System.Collections.Generic;
using System.Text;

namespace The_Clue_Master_Server
{
    class ServerSend
    {
        public static void SendTCPDataToClient(int _toClient, Packet _packet)
        {
            _packet.WriteLength();
            Server.clients[_toClient].tcp.SendData(_packet);
        }

        private static void SendTCPDataToAllCLients(Packet _packet)
        {
            _packet.WriteLength();
            for (int i = 1; i <= Server.MaxPlayers; i++)
            {
                Server.clients[i].tcp.SendData(_packet);
            }
        }
        private static void SendTCPDataToAllCLients(int _exceptClient, Packet _packet)
        {
            _packet.WriteLength();
            for (int i = 1; i <= Server.MaxPlayers; i++)
            {
                if (i == _exceptClient) continue;
                Server.clients[i].tcp.SendData(_packet);
            }
        }
        private static void SendTCPDataToBuild(int _toBuild, Packet _packet)
        {
            _packet.WriteLength();
            Server.builds[_toBuild].tcp.SendData(_packet);
        }

        #region ClientPackets
        public static void SendCustomMessageToClient(int _toClient,string _message)
        {
            using(Packet _packet = new Packet((int)ServerToClientPackets.CustomMessage))
            {
                _packet.Write(_message);

                SendTCPDataToClient(_toClient, _packet);
            }
        }
        public static void SendCustomMessageWithLinkToClient(int _toClient, string _message, string _link)
        {
            using (Packet _packet = new Packet((int)ServerToClientPackets.CustomMessageWithLink))
            {
                _packet.Write(_message);
                _packet.Write(_link);

                SendTCPDataToClient(_toClient, _packet);
            }
        }
        public static void SendMessageToClient(int _toClient, Message _message)
        {
            using (Packet _packet = new Packet((int)ServerToClientPackets.messagePacket))
            {
                _packet.Write((short)_message);

                SendTCPDataToClient(_toClient, _packet);
            }
        }
        public static void WelcomeClient(int _toClient, string _msg)
        {
            using (Packet _packet = new Packet((int)ServerToClientPackets.welcome))
            {
                _packet.Write(_msg);
                _packet.Write(_toClient);

                SendTCPDataToClient(_toClient, _packet);
            }
        }

        public static void SendMatchInfoAndTokenToClient(int _toClient, int _portNumber, string _matchID,
                                                         string _token)
        {
            using (Packet _packet = new Packet((int)ServerToClientPackets.joinBuildWithPort))
            {
                _packet.Write(_portNumber);
                _packet.Write(_matchID);
                _packet.Write(_token);
                SendTCPDataToClient(_toClient, _packet);
            }
        }


        public static void UserSuccessfullySignedUp(int _toClient, string _token)
        {
            using Packet _packet = new Packet((int)ServerToClientPackets.SignedUpSuccessfuly);
            _packet.Write(_token);

            SendTCPDataToClient(_toClient, _packet);
        }

        public static void UserSuccessfullySignedIn(int _toClient, string _token)
        {
            using Packet _packet = new Packet((int)ServerToClientPackets.SignedInSuccessfuly);
            _packet.Write(_token);

            SendTCPDataToClient(_toClient, _packet);
        }

        [Obsolete]
        public static void PurchaseSuccessfulWithGold(int _toClient, int _itemIdBoughtWithGold, int _goldValue)
        {
            //using Packet _packet = new Packet((int)ServerToClientPackets.ItemPurchaseWithGoldSucces);
            //_packet.Write(_itemIdBoughtWithGold);
            //_packet.Write(_goldValue);
            
            //SendTCPDataToClient(_toClient, _packet);
        }
        [Obsolete]
        public static void DailyTrackClaimedSuccessfuly(int _toClient,int _dailyTrackClaimedDay)
        {
            //using Packet _packet = new Packet((int)ServerToClientPackets.dailyTrackClaimed);
            //_packet.Write(_dailyTrackClaimedDay);

            //SendTCPDataToClient(_toClient, _packet);
        }
        #endregion

        #region Build Packets
        public static void WelcomeBuild(int _toBuild, string _msg)
        {
            using (Packet _packet = new Packet((int)ServerToBuildPackets.welcome))
            {
                _packet.Write(_msg);
                _packet.Write(_toBuild);

                SendTCPDataToBuild(_toBuild, _packet);
            }
        }

        public static void StartBuildForHostRequester(int _toBuild, Match _match,MatchPlayerData _matchPlayerData)
        {
            using (Packet _packet = new Packet((int)ServerToBuildPackets.StartBuildForHostRequester))
            {
                _packet.Write(_match.portNumber);
                _packet.Write(_match.matchID);
                _packet.Write(_match.privateMatch);

                _packet.Write(_matchPlayerData.Username);
                _packet.Write(_matchPlayerData.Token);
                _packet.Write(_matchPlayerData.IsHost);

                SendTCPDataToBuild(_toBuild, _packet);
            }
        }

        public static void SendClientMatchData(int _toBuild, MatchPlayerData _matchPlayerData)
        {
            using(Packet _packet = new Packet((int)ServerToBuildPackets.SendClientMatchData))
            {
                _packet.Write(_matchPlayerData.Username);
                _packet.Write(_matchPlayerData.Token);
                _packet.Write(_matchPlayerData.IsHost);

                SendTCPDataToBuild(_toBuild, _packet);
            }
        }



        /// <summary>
        /// WTF IS THIS?
        /// </summary>
        /// <param name="_toBuild"></param>
        public static void KillMatch(int _toBuild)
        {
            using Packet _packet = new Packet((int)ServerToBuildPackets.killMatch);
            _packet.Write(-1);

            SendTCPDataToBuild(_toBuild, _packet);
        }
        [Obsolete]
        public static void SendClientDataToBuild(int _buildId, int _cliendIdInGame,bool _authenticated, OnlineUserData _userData)
        {
            using Packet _packet = new Packet((int)ServerToBuildPackets.sendClientData);
            _packet.Write(_cliendIdInGame);
            _packet.Write(_authenticated);
            if (!_authenticated)
            {
                SendTCPDataToBuild(_buildId, _packet);
                return;
            }
            //Also Send XP
            //Serialize User Data So I can Send it in a packet
            SendTCPDataToBuild(_buildId, _packet);
        }

  

        #endregion

    }
}
