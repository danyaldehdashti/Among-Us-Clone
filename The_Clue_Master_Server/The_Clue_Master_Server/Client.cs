using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace The_Clue_Master_Server
{
    public enum ClientMatchStatus
    {
        notInGame,
        connecting,
        connected,
        searching
    }
    class Client
    {
        public static int dataBufferSize = 4096;

        public Player player;

        #region Reset These In Disconnection

        public ClientMatchStatus clientStatus = ClientMatchStatus.notInGame;
        public int buildID = -1;
        public bool isLoggedIn = false;
        public User User { get; set; }
        public UserExperienceAndInventory userExperienceAndInventory;
        public string token = string.Empty;

        #endregion

        public int id;
        public TCP tcp;


        public Client(int _clientId)
        {
            id = _clientId;
            tcp = new TCP(id);
        }

        public class TCP
        {
            public TcpClient socket;

            private readonly int id;
            private SslStream sslStream;
            private Packet receivedData;
            private byte[] receiveBuffer;

            public TCP(int _id)
            {
                id = _id;
            }
            public async Task ConnectAsync(TcpClient _socket, X509Certificate _serverCertificate)
            {

                socket = _socket;
                socket.ReceiveBufferSize = dataBufferSize;
                socket.SendBufferSize = dataBufferSize;
                int timeoutInMillis = 20000;

                socket.ReceiveTimeout = timeoutInMillis;
                sslStream = new SslStream(socket.GetStream(), true);
                try
                {
                    await sslStream.AuthenticateAsServerAsync(_serverCertificate, false, SslProtocols.Tls12, false);
                    
                    receivedData = new Packet();
                    receiveBuffer = new byte[dataBufferSize];
                    sslStream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);


                    ServerSend.WelcomeClient(id, "Welcome to the server!");
                }
                catch (Exception e)
                {
                    Logger.StoreError($"Exception: {e.Message}" );
                    if (e.InnerException != null)
                    {
                        Logger.StoreError($"Inner exception: {e.InnerException.Message}" );
                    }
                    Server.clients[id].Disconnect();

                }


            }
            

            public void SendData(Packet _packet)
            {
                try
                {
                    if (socket != null)
                    {
                        sslStream.BeginWrite(_packet.ToArray(), 0, _packet.Length(), null, null);
                        sslStream.Flush();
                    }
                }
                catch (Exception _ex)
                {
                    Logger.StoreError($"Error sending data to player {id} via TCP: {_ex}");
                }
            }

            private void ReceiveCallback(IAsyncResult _result)
            {
                try
                {
                    int _byteLength = sslStream.EndRead(_result);
                    if (_byteLength <= 0)
                    {
                        Server.clients[id].Disconnect();
                        return;
                    }

                    byte[] _data = new byte[_byteLength];
                    Array.Copy(receiveBuffer, _data, _byteLength);

                    receivedData.Reset(HandleData(_data));
                    sslStream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);

                }

                catch (ObjectDisposedException)
                {
                    Logger.StoreError($"Object Disposed Exception Catched, returning...");
                    return;
                }
                catch (NullReferenceException)
                {
                    Logger.StoreError($"Null Reference Catched, returning...");
                    Server.clients[id].Disconnect();
                    return;
                }
                catch (Exception _ex)
                {
                    Logger.StoreError($"Error receiving TCP data: {_ex}");

                    Server.clients[id].Disconnect();
                    // TODO: Remove All Of the mentions of this ID From Matches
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

                    using (Packet _packet = new Packet(_packetBytes))
                    {
                        int _packetId = _packet.ReadInt();
                        Server.packetHandlers[_packetId](id, _packet);
                    }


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


            public void Disconnect()
            {
                sslStream?.Dispose();
                socket?.Close();
                sslStream = null;
                receivedData = null;
                receiveBuffer = null;
                socket = null;
            }
        }
        public void LogOut()
        {
            if (User != null)
            {
                Logger.StoreLog($"User {User.Username} is Disconnected");
                Server.onlineUsers.Remove(User.Username);

                if (User.IsMarkedForDeletion == false)
                    MongoCRUD.UpsertRecord(Constants.USERS_TABLE, User.Id, User);

                MatchMaker.RemoveClientFromAllMatches(User.Username);
                MatchMaker.RemoveClientFromFindMatch(User.Username);
            }
            clientStatus = ClientMatchStatus.notInGame;
            buildID = -1;
            isLoggedIn = false;
            User = null;




        }
        public void Disconnect()
        {
            LogOut();
            //Called Only On Disconnect
            OnlineCheck.RemoveClientFromChecks(this);
            if (tcp.socket != null) Logger.StoreLog($"{tcp.socket.Client.RemoteEndPoint} has disconnected");
            tcp.Disconnect();
        }
        
    }
}
