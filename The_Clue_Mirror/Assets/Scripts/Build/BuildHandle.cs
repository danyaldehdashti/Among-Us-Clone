using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuildHandle : MonoBehaviour
{
    

    public static void Welcome(Packet _packet)
    {
        string _msg = _packet.ReadString();
        int _id = _packet.ReadInt();

        Debug.Log($"Message Recieved from the server {_msg}");

        Build.Instance.myID = _id;

        BuildSend.WelcomeReceived();
    }

    public static void StartMirrorWithPort(Packet _packet)
    {
        int _portNumber = _packet.ReadInt();
        string _matchID = _packet.ReadString();
        bool _privateMatch = _packet.ReadBool();

        string _hostRequesterUsername = _packet.ReadString();
        string _token = _packet.ReadString();
        bool _isHost = _packet.ReadBool();

        Build.Instance.matchID = _matchID;
        Build.Instance.matchPortNumber = _portNumber;
        
        Debug.Log($"Starting Mirror With {_portNumber}");

        var _hostRequesterData = new MatchPlayerData
        {
            IsHost = _isHost,
            Token = _token,
            Username = _hostRequesterUsername
        };
        Build.Instance.ClientDataManager.SetHostRequesterData(_hostRequesterData);

        ((MyNetworkManager)NetworkManager.singleton).PublicMatch = !_privateMatch;
        ((MyNetworkManager)NetworkManager.singleton).GetComponent<TelepathyTransport>().port = (ushort)_portNumber;
        
        ((MyNetworkManager)NetworkManager.singleton).StartServer();

    }


    public static void ReceiveClientMatchData(Packet _packet)
    {
        string _username = _packet.ReadString();
        string _matchToken = _packet.ReadString();
        bool _isHost = _packet.ReadBool();

        var _newMatchPlayerData = new MatchPlayerData
        {
            IsHost = _isHost,
            Token = _matchToken,
            Username = _username
        };
        Build.Instance.ClientDataManager.AddNewPlayerData(_newMatchPlayerData);
    }


    public static void KillMatch(Packet _packet)
    {
        int _dummyInt = _packet.ReadInt();
        var _usernames = Build.Instance.ClientDataManager.UsersWhoNeedToLeave();
        for (int i = 0; i < _usernames.Count; i++)
        {
            BuildSend.ClientLeft(_usernames[i]);
        }

        Application.Quit();
    }
    [Obsolete]
    public static void ReceiveClientData(Packet _packet)
    {
        var _clientIDInGame = _packet.ReadInt();
        var _authenticationResult = _packet.ReadBool();
        if(!_authenticationResult)
        {
            //((MyNetworkManager)NetworkManager.singleton).ClientAuthenticator.ClientAuthenticationFailure(_clientIDInGame);
            return;
        }

        //Read The Serialized Data

    }

}