using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public class ServerBuildHandle
    {
        public static async Task WelcomeReceivedBuild(int _fromBuild, Packet _packet)
        {
            int _buildIDCheck = _packet.ReadInt();


            Logger.StoreLog($"{Server.builds[_fromBuild].tcp.socket.Client.RemoteEndPoint} connected successfully and is now Build {_fromBuild}.");
            if (_fromBuild != _buildIDCheck)
            {
                Logger.StoreLog($"Build (ID: {_fromBuild}) has assumed the wrong client ID ({_buildIDCheck})!");
            }


            MatchMaker.AssignBuild(_fromBuild);

        }

        public static async Task MirrorStartedWithPort(int _fromBuild, Packet _packet)
        {
            int _buildID = _packet.ReadInt();
            int _portNumber = _packet.ReadInt();
            string _hostRequesterUsername = _packet.ReadString();

            MatchMaker.AssignPortToMatch(_buildID, _portNumber, _hostRequesterUsername);
        }



        /// <summary>
        /// Replace With Message Packets
        /// </summary>
        /// <param name="_fromBuild"></param>
        /// <param name="_packet"></param>
        /// <returns></returns>
        public static async Task MatchStarted(int _fromBuild, Packet _packet)
        {
            int _buildID = _packet.ReadInt();

            string msg = _packet.ReadString();
            if (msg == "GameStarted")
            {
                MatchMaker.MatchStarted(_buildID);
            }
        }
        /// <summary>
        /// Replace With Message Packets
        /// </summary>
        /// <param name="_fromBuild"></param>
        /// <param name="_packet"></param>
        /// <returns></returns>
        public static async Task MatchEnded(int _fromBuild, Packet _packet)
        {
            int _buildID = _packet.ReadInt();

            string msg = _packet.ReadString();

            if (msg == "GameEnded")
            {
                MatchMaker.MatchEnded(_buildID);
            }
        }

        public static async Task GameResetting(int _fromBuild, Packet _packet)
        {
            int _buildID = _packet.ReadInt();

            int _message = _packet.ReadInt();

            MatchMaker.MatchReset(_buildID);
        }
        /// <summary>
        /// This Function Should Be ReWritten To Be Functional
        /// Currently Not Used
        /// </summary>
        /// <param name="_fromBuild"></param>
        /// <param name="_packet"></param>
        /// <returns></returns>
        public static async Task RequestToFetchData(int _fromBuild, Packet _packet)
        {
            int _buildId = _packet.ReadInt();

            int _clientIdInGame = _packet.ReadInt();

            string _clientToken = _packet.ReadString();

            ClientDataFetch.ValidateAndFetchData(_buildId, _clientIdInGame, _clientToken);

        }

        public static async Task HostRequesterJoinedBuild(int _fromBuild, Packet _packet)
        {
            int _buildId = _packet.ReadInt();
            string _hostRequesterUsername = _packet.ReadString();
            int _portNumber = _packet.ReadInt();
            MatchMaker.CompleteHostRequesterRequest(_hostRequesterUsername, _portNumber);

        }

        public static async Task ClientJoinedBuild(int _fromBuild, Packet _packet)
        {
            int _buildId = _packet.ReadInt();
            string _clientUsername = _packet.ReadString();
            int _portNumber = _packet.ReadInt();

            MatchMaker.UserJoinedBuild(_clientUsername,_portNumber);
        }

        public static async Task ClientLeftBuild(int _fromBuild, Packet _packet)
        {
            int _buildId = _packet.ReadInt();
            string _clientUsername = _packet.ReadString();
            int _portNumber = _packet.ReadInt();    

            MatchMaker.RemoveClientFromMatch(_clientUsername, _portNumber);
        }
    }
}
