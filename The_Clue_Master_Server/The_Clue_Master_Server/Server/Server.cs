using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public class PasswordRequestInfo
    {
        public string Email { get; set; }
        //issued at
        public DateTime IAT { get; set; }
    }
    class Server
    {
        public static int MaxPlayers { get; private set; }

        public static int ClientPort { get; private set; }

        public static int MaxBuilds { get; private set; }

        public static int BuildPort { get; private set; }

        public static Dictionary<int, Build> builds = new Dictionary<int, Build>();

        public static Dictionary<int, Client> clients = new Dictionary<int, Client>();
        /// <summary>
        /// Holds Online Users Data
        /// !!!the key is username string
        /// </summary>
        public static Dictionary<string, OnlineUserData> onlineUsers = new Dictionary<string, OnlineUserData>();

        /// <summary>
        /// This is added because I need to have access to data of users, and have them somewhere stored with quick access with a token
        /// So builds can fetch the data off of this dictionary
        /// The Key is Online Token
        /// </summary>
        [Obsolete]
        public static Dictionary<string, OnlineUserData> onlineUsersWithToken = new Dictionary<string, OnlineUserData>();
        /// <summary>
        /// Holds The Users That Requested To Change Their Password
        /// The Key is Password Recovery ID, The Value Is email
        /// </summary>
        public static Dictionary<string, PasswordRequestInfo> passwordRequestsUsers = new Dictionary<string, PasswordRequestInfo>();


        public delegate Task PacketHandler(int _fromEntity, Packet _packet);
        public static Dictionary<int, PacketHandler> packetHandlers;

        private static TcpListener clienttcpListener;

        private static TcpListener buildtcpListener;

        private static X509Certificate serverCertificate;
        public static void Start(int _maxPlayers, int _clientPort, int _maxBuilds, int _buildPort)
        {
            MaxPlayers = _maxPlayers;
            MaxBuilds = _maxBuilds;
            ClientPort = _clientPort;
            BuildPort = _buildPort;

            Logger.StoreLog("Starting server...");
            InitializeServerData();

            serverCertificate = new X509Certificate2(Constants.SSL_CERTIFICATE_PATH, Constants.SSL_CERTIFICATE_PASSWORD);
            MatchMaker.InitializeMatchMakerData();



            buildtcpListener = new TcpListener(IPAddress.Any, BuildPort);

            buildtcpListener.Start();
            buildtcpListener.BeginAcceptTcpClient(TCPBuildConnectCallback, null);



            clienttcpListener = new TcpListener(IPAddress.Any, ClientPort);

            clienttcpListener.Start();
            clienttcpListener.BeginAcceptTcpClient(TCPClientConnectCallback, null);


            Logger.StoreLog($"Server started on port {ClientPort} & {BuildPort}.");
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="_result"></param>
        private static void TCPClientConnectCallback(IAsyncResult _result)
        {
            TcpClient _client = clienttcpListener.EndAcceptTcpClient(_result);
            clienttcpListener.BeginAcceptTcpClient(TCPClientConnectCallback, null);
            Logger.StoreLog($"Incoming connection from {_client.Client.RemoteEndPoint}...");

            for (int i = 1; i <= MaxPlayers; i++)
            {
                if (clients[i].tcp.socket == null)
                {
                    clients[i].tcp.ConnectAsync(_client, serverCertificate);

                    return;
                }
            }

            Logger.StoreLog($"{_client.Client.RemoteEndPoint} failed to connect: Server full!");
        }
        private static void TCPBuildConnectCallback(IAsyncResult _result)
        {
            TcpClient _build = buildtcpListener.EndAcceptTcpClient(_result);
            buildtcpListener.BeginAcceptTcpClient(TCPBuildConnectCallback, null);
            Logger.StoreLog($"Incoming connection from {_build.Client.RemoteEndPoint}...");

            for (int i = 1; i <= MaxBuilds; i++)
            {
                if (builds[i].tcp.socket == null)
                {
                    builds[i].tcp.Connect(_build);
                    return;
                }
            }

            Logger.StoreLog($"{_build.Client.RemoteEndPoint} failed to connect: Server full!");
        }

        private static void InitializeServerData()
        {

            for (int i = 1; i <= MaxPlayers; i++)
            {
                clients.Add(i, new Client(i));
            }

            for (int i = 1; i <= MaxBuilds; i++)
            {
                builds.Add(i, new Build(i, 0));
            }

            packetHandlers = new Dictionary<int, PacketHandler>()
            {
                { (int)ClientPackets.welcomeReceivedClient, ServerClientHandle.WelcomeReceivedClient },
                { (int)ClientPackets.hostRequest, ServerClientHandle.HostRequestReceived },
                { (int)ClientPackets.joinRoomWithMatchID,ServerClientHandle.JoinRoomWithMatchIDReceived },
                { (int)ClientPackets.findGame,ServerClientHandle.FindGame },
                { (int)ClientPackets.signUpRequest,ServerClientHandle.HandleSignUpRequest },
                { (int)ClientPackets.signInRequest,ServerClientHandle.HandleSignInRequest },
                { (int)ClientPackets.cancelSearch,ServerClientHandle.CancelSearch },
                { (int)ClientPackets.resetPasswrod,ServerClientHandle.ClientPasswordResetRequest },
                { (int)ClientPackets.resetPasswordFinalization,ServerClientHandle.ClientPasswordRequestFinalization },
                { (int)ClientPackets.performOnlineCheck,ServerClientHandle.UpdateOnlineCheck },
                { (int)ClientPackets.reportPlayer,ServerClientHandle.ReportPlayer },
                { (int)ClientPackets.ConnectionCheck,ServerClientHandle.HandleConnectionCheck},
                { (int)ClientPackets.logOut,ServerClientHandle.LogOutRequest },
                { (int)ClientPackets.DeleteProfile,ServerClientHandle.DeleteProfileRequest },
                { (int)ClientPackets.signInRequestWithToken,ServerClientHandle.HandleSignInRequestByAuthToken },
                { (int)BuildPackets.gameResetting,ServerBuildHandle.GameResetting },
                { (int)BuildPackets.welcomeReceivedBuild,ServerBuildHandle.WelcomeReceivedBuild  },
                { (int)BuildPackets.gameStarted, ServerBuildHandle.MatchStarted},
                { (int)BuildPackets.gameEnded,ServerBuildHandle.MatchEnded },
                { (int)BuildPackets.MirrorStartedForHostRequester,ServerBuildHandle.MirrorStartedWithPort },
                { (int)BuildPackets.HostRequesterJoinedBuild,ServerBuildHandle.HostRequesterJoinedBuild },
                { (int)BuildPackets.ClientJoinedBuild,ServerBuildHandle.ClientJoinedBuild },
                { (int)BuildPackets.ClientLeftBuild,ServerBuildHandle.ClientLeftBuild },
                { (int)BuildPackets.requestToFetchData,ServerBuildHandle.RequestToFetchData },

            };
            Logger.StoreLog("Initialized packets.");
        }


        public static void ValidateOnlineUsers()
        {
            foreach (KeyValuePair<string, OnlineUserData> keyValuePair in onlineUsers)
            {
                if (!keyValuePair.Value.client.isLoggedIn)
                {
                    keyValuePair.Value.client.Disconnect();
                }
            }
        }
        public static void ValidatePasswordRequests()
        {
            foreach (var (pass,data) in passwordRequestsUsers)
            {
                var IAT = data.IAT;
                IAT.AddMinutes(5);
                if(IAT  < DateTime.Now)
                {
                    passwordRequestsUsers.Remove(pass);
                }
            }
        }
        public static void ResetClientStatus(string _username)
        {
            Client _client = onlineUsers[_username].client;
            _client.clientStatus = ClientMatchStatus.notInGame;
            _client.buildID = -1;
        }
        public static bool IsUserOnline(string _username)
        {
            if (onlineUsers.ContainsKey(_username)) return true;
            return false;
        }
    }
}
