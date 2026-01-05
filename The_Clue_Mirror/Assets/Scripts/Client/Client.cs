using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net;
using System.Net.Sockets;
using System;
using System.Threading;
using System.Net.Security;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;


namespace The_Clue.Networking
{
    public class Client : ClientBehaviour
    {
        private static CancellationTokenSource cancellationTokenSource;
        public static int dataBufferSize = 4096;
        public static Client Instance { get; private set; }


        #region Reset These In Disconnect
        public bool searching = false;
        public bool hostRequester = false;
        public string matchID = string.Empty;
        public int buildPortNumber = -1;
        

        public string MatchToken { get; set; } = string.Empty;
        public bool IsTryingToConnect { get; private set; } = false;
        public string MyUserName { get; set; } = string.Empty;
        public bool IsLoggedIn { get; set; } = false;

        #endregion


        public string ip = "127.0.0.1";
        public int port = 26950;
        public int myID = 0;
        public TCP tcp;

        private bool _isConnected = false;

        public event Action<bool> OnConnectionStatus;
        private delegate void PacketHandler(Packet _packet);
        private static Dictionary<int, PacketHandler> packetHandlers;

        public override void Awake()
        {
            base.Awake();

            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(this);
                InitializeTCP();
            }
            else if (Instance != this)
            {
                Debug.Log("Instance already exists, destroying object!");
                Destroy(this);
            }

        }


        private void InitializeTCP() => tcp = new TCP();
        private void OnDestroy() => cancellationTokenSource?.Cancel();

        private void OnApplicationQuit()
        {
            tcp.CleanUp();
            Disconnect();
        }



        public void ConnectToServer()
        {
            InitializeClientData();

            tcp.Connect();
            IsTryingToConnect = true;

        }

        public class TCP
        {
            public TcpClient socket;

            private SslStream sslStream;

            private Packet receivedData;
            private byte[] receiveBuffer;

            private IAsyncResult result;
            public void Connect()
            {
                result?.AsyncWaitHandle.Close();
                result = null;

                socket = new TcpClient
                {
                    ReceiveBufferSize = dataBufferSize,
                    SendBufferSize = dataBufferSize,

                };
                int timeout = 9000;
                receiveBuffer = new byte[dataBufferSize];

                result = socket.BeginConnect(Instance.ip, Instance.port, ConnectCallback, socket);

                bool success = result.AsyncWaitHandle.WaitOne(timeout, true);
                if (!success)
                    socket.Close();
            }
            private async void ConnectCallback(IAsyncResult _result)
            {
                socket.EndConnect(_result);

                if (!socket.Connected)
                {
                    return;
                }
                cancellationTokenSource = new CancellationTokenSource();
                SslStream _sslStream = new SslStream(
                   socket.GetStream(),
                   false,
                   new RemoteCertificateValidationCallback(ValidateServerCertificate),
                   null
                   );
                try
                {

                    var authenticationTask = System.Threading.Tasks.Task.Run(() => _sslStream.AuthenticateAsClientAsync(Constants.SSL_SERVERNAME), cancellationTokenSource.Token);

                    await authenticationTask;

                }
                catch (AuthenticationException e)
                {
                    Debug.Log(e.Message);
                    if (e.InnerException != null)
                    {
                        Debug.Log(e.InnerException.Message);
                    }
                    Console.WriteLine("Authentication failed - closing the connection.");
                    socket.Close();
                    return;
                }
                catch
                {
                    Debug.LogWarning("Task was cancelled!");
                    return;
                }
                finally
                {
                    cancellationTokenSource.Dispose();
                    cancellationTokenSource = null;
                }
                sslStream = _sslStream;
                receivedData = new Packet();

                sslStream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
            }

            private bool ValidateServerCertificate(object sender, X509Certificate certificate, X509Chain chain, SslPolicyErrors sslPolicyErrors)
            {
                return true;
            }
            public void SendData(Packet _packet)
            {
                try
                {
                    if (socket != null)
                    {
                        sslStream.BeginWrite(_packet.ToArray(), 0, _packet.Length(), null, null);
                    }
                }
                catch (Exception _ex)
                {
                    Debug.Log($"Error sending data to server via TCP: {_ex}");
                }
            }

            private void ReceiveCallback(IAsyncResult _result)
            {
                try
                {
                    int _byteLength = sslStream.EndRead(_result);
                    if (_byteLength <= 0)
                    {
                        Disconnect();
                        return;
                    }

                    byte[] _data = new byte[_byteLength];
                    Array.Copy(receiveBuffer, _data, _byteLength);

                    receivedData.Reset(HandleData(_data));
                    sslStream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
                }
                catch
                {
                    Disconnect();
                }
            }

            private bool HandleData(byte[] _data)
            {
                int _packetLength = 0;

                receivedData.SetBytes(_data);

                if (receivedData.UnreadLength() >= 4)
                {
                    _packetLength = receivedData.ReadInt();
                    if (_packetLength <= 0)
                    {
                        return true;
                    }
                }

                while (_packetLength > 0 && _packetLength <= receivedData.UnreadLength())
                {
                    byte[] _packetBytes = receivedData.ReadBytes(_packetLength);
                    ThreadManager.ExecuteOnMainThread(() =>
                    {
                        using (Packet _packet = new Packet(_packetBytes))
                        {
                            int _packetId = _packet.ReadInt();
                            packetHandlers[_packetId](_packet);
                        }
                    });

                    _packetLength = 0;
                    if (receivedData.UnreadLength() >= 4)
                    {
                        _packetLength = receivedData.ReadInt();
                        if (_packetLength <= 0)
                        {
                            return true;
                        }
                    }
                }

                if (_packetLength <= 1)
                {
                    return true;
                }

                return false;
            }

            private void Disconnect()
            {
                sslStream?.Dispose();
                socket?.Close();
                sslStream = null;
                receivedData = null;
                receiveBuffer = null;
                socket = null;
                Instance.Disconnect();
            }
            public void CleanUp()
            {
                sslStream?.Dispose();
                socket?.Close();
                sslStream = null;
                receivedData = null;
                receiveBuffer = null;
                socket = null;
                result?.AsyncWaitHandle.Close();
            }
        }

        private void InitializeClientData()
        {
            packetHandlers = new Dictionary<int, PacketHandler>()
        {
            { (int)ServerToClientPackets.welcome, ClientHandle.Welcome },
            { (int)ServerToClientPackets.joinBuildWithPort,ClientHandle.JoinBuildWithPort},
            { (int)ServerToClientPackets.SignedUpSuccessfuly,ClientHandle.SignedUpSuccessfully },
            { (int)ServerToClientPackets.SignedInSuccessfuly,ClientHandle.SignedInSuccessfully },
            { (int)ServerToClientPackets.messagePacket,ClientHandle.HandleMessage },
            { (int)ServerToClientPackets.CustomMessage,ClientHandle.HandleCustomMessage },
            { (int)ServerToClientPackets.CustomMessageWithLink,ClientHandle.HandleCustomMessageWithLink },
            //{ (int)ServerToClientPackets.InitialInventory, ClientHandle.HandleInitialInventoryData },
            //{ (int)ServerToClientPackets.ItemPurchaseWithGoldSucces,ClientHandle.PurchaseItemWithGoldSuccessful },
            //{ (int)ServerToClientPackets.dailyTrackClaimed,ClientHandle.DailyTrackClaimed }
        };
            Debug.Log("Initialized packets.");



        }

        private void Disconnect()
        {

            IsTryingToConnect = false;
            tcp?.socket?.Close();
            _isConnected = false;
            IsLoggedIn = false;
            hostRequester = false;
            matchID = string.Empty;
            buildPortNumber = -1;
            Debug.Log("Disconnected From Server");
            Debug.Log($"Trying To Reconnect To Server");
            OnConnectionStatus?.Invoke(false);

        }
        public bool GetConnected()
        {
            return _isConnected;
        }
        public void SetConnected()
        {
            _isConnected = true;
            OnConnectionStatus?.Invoke(true);
        }
        /// <summary>
        /// This Is Different From The Friend Class On The Server
        /// This Holds only the data that the client needs to interact with each other
        /// </summary>
        public class Friend
        {
            public string username;

            public bool online = false;

        }
    }
}