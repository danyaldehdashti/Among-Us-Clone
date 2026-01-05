using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Net.Sockets;

using System.Text.RegularExpressions;
using UnityEngine;
public class Build : BuildBehaviour
{
    public static Build Instance { get; private set; }
    public ClientDataManager ClientDataManager { get; private set; }

    public static int dataBufferSize = 4096;

    public string matchID = string.Empty;
    public int matchPortNumber = 0;

    public bool inGame = false;

    public string hostRequesterUsername = string.Empty;
    /// <summary>
    /// Holds The Clients That Joined This Server
    /// </summary>
    public List<string> playersInMatch = new List<string>();
    /// <summary>
    /// Holds The Clients That Joined This Server and Syncs them with playerIDs From mirror
    /// </summary>
    public Dictionary<int, string> inGamePlayerIDToUsername = new Dictionary<int, string>();



    public int inGamePlayerIDCounter = 0;

    public string ip = "127.0.0.1";
    public int port = 26951;
    public int myID = 0;
    public TCP tcp;


    public bool isConnected = false;

    private delegate void PacketHandler(Packet _packet);
    private static Dictionary<int, PacketHandler> packetHandlers;

    public override void Awake()
    {
        base.Awake();


        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(this);
        }
        else if (Instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
        ClientDataManager = new ClientDataManager();
    }

    private void Start()
    {
        tcp = new TCP();

        string[] args = Environment.GetCommandLineArgs();

        for (int i = 0; i < args.Length; i++)
        {
            if (args[i] == "-MirrorBuild")
            {
                ConnectToServer();
            }
        }
    }


    private void OnApplicationQuit()
    {
        BuildSend.GameEnded();
        Disconnect();
    }



    public void ConnectToServer()
    {
        InitializeBuildData();

        isConnected = true;

        tcp.Connect();
    }
    public class TCP
    {
        public TcpClient socket;

        private NetworkStream stream;
        private Packet receivedData;
        private byte[] receiveBuffer;

        public void Connect()
        {
            socket = new TcpClient
            {
                ReceiveBufferSize = dataBufferSize,
                SendBufferSize = dataBufferSize
            };

            receiveBuffer = new byte[dataBufferSize];
            socket.BeginConnect(Instance.ip, Instance.port, ConnectCallback, socket);
        }

        private void ConnectCallback(IAsyncResult _result)
        {
            socket.EndConnect(_result);

            if (!socket.Connected)
            {
                return;
            }

            stream = socket.GetStream();

            receivedData = new Packet();

            stream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
        }

        public void SendData(Packet _packet)
        {
            try
            {
                if (socket != null)
                {
                    stream.BeginWrite(_packet.ToArray(), 0, _packet.Length(), null, null);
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
                int _byteLength = stream.EndRead(_result);
                if (_byteLength <= 0)
                {
                    Instance.Disconnect();
                    return;
                }

                byte[] _data = new byte[_byteLength];
                Array.Copy(receiveBuffer, _data, _byteLength);

                receivedData.Reset(HandleData(_data));
                stream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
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
                        Debug.Log($"{_packetId}");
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
            Instance.Disconnect();

            stream = null;
            receivedData = null;
            receiveBuffer = null;
            socket = null;
        }
    }

    private void InitializeBuildData()
    {
        packetHandlers = new Dictionary<int, PacketHandler>()
        {
            { (int)ServerToBuildPackets.welcome, BuildHandle.Welcome },
            { (int)ServerToBuildPackets.StartBuildForHostRequester, BuildHandle.StartMirrorWithPort },
            { (int)ServerToBuildPackets.SendClientMatchData,BuildHandle.ReceiveClientMatchData },
            { (int)ServerToBuildPackets.sendClientData,BuildHandle.ReceiveClientData },
            { (int)ServerToBuildPackets.killMatch,BuildHandle.KillMatch }

        };
        Debug.Log("Initialized Build packets.");
    }

    private void Disconnect()
    {
        if (isConnected)
        {
            isConnected = false;
            tcp.socket.Close();

            Debug.Log("Disconnected from Server");
        }
    }

    public int GetANewInGameID()
    {
        inGamePlayerIDCounter++;

        return inGamePlayerIDCounter;
    }

    

}
