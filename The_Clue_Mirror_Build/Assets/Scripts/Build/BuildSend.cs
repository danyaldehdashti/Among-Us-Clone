using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildSend : MonoBehaviour
{
    private static void SendTCPData(Packet _packet)
    {
        _packet.WriteLength();
        Build.Instance.tcp.SendData(_packet);
    }

    #region Packets
    public static void WelcomeReceived()
    {
        using (Packet _packet = new Packet((int)BuildPackets.welcomeReceivedBuild))
        {
            _packet.Write(Build.Instance.myID);
            

            SendTCPData(_packet);
        }
    }

    public static void MirrorStartedWithPort(int _portNumber)
    {
        
        using (Packet _packet = new Packet((int) BuildPackets.MirrorStartedForHostRequester))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(_portNumber);
            _packet.Write(Build.Instance.ClientDataManager.GetHostRequesterUsername());
            
            SendTCPData(_packet);
        }
    }

    public static void GameStarted()
    {
        using (Packet _packet = new Packet((int) BuildPackets.gameStarted))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write("GameStarted");

            SendTCPData(_packet);
        }
    }

    public static void GameEnded()
    {
        using (Packet _packet = new Packet((int) BuildPackets.gameEnded))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write("GameEnded");

            SendTCPData(_packet);

        }
    }
    public static void GameIsResetting()
    {
        using(Packet _packet = new Packet((int) BuildPackets.gameResetting))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(3);

            SendTCPData(_packet);
        }
    }

    public static void FetchClientData(int id,string _token)
    {
        using(Packet _packet = new Packet((int)BuildPackets.requestToFetchData))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(id);
            _packet.Write(_token);

            SendTCPData(_packet);
        }
    }

    public static void HostRequesterJoinedBuild(string _username)
    {
        using(Packet _packet = new Packet((int)BuildPackets.HostRequesterJoinedBuild))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(_username);
            _packet.Write(Build.Instance.matchPortNumber);
            SendTCPData(_packet);
        }
    }

    public static void FailedToAuthenticateWithToken(string token)
    {

    }

    public static void ClientJoinedBuild(string _username)
    {
        using(Packet _packet = new Packet((int)BuildPackets.ClientJoinedBuild))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(_username);
            _packet.Write(Build.Instance.matchPortNumber);
            SendTCPData(_packet);
        }
    }

    public static void ClientLeft(string _username)
    {
        using(Packet _packet = new Packet((int)BuildPackets.ClientLeftBuild))
        {
            _packet.Write(Build.Instance.myID);
            _packet.Write(_username);
            _packet.Write(Build.Instance.matchPortNumber);
            SendTCPData(_packet);
        }
    }


    #endregion
}
