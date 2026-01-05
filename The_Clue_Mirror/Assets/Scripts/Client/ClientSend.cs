using System;
using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using UnityEngine;

public class ClientSend : MonoBehaviour
{
    private static void SendTCPData(Packet _packet)
    {
        _packet.WriteLength();
        Client.Instance.tcp.SendData(_packet);
    }

    #region Packets
    public static void WelcomeReceived()
    {
        using (Packet _packet = new Packet((int)ClientPackets.welcomeReceivedClient))
        {
            _packet.Write(Client.Instance.myID);
            

            SendTCPData(_packet);
        }
    }

    public static void SignUp(string _username, string _password, string _email, bool _isRememberedOnThisDevice)
    {
        using (Packet _packet = new Packet((int)ClientPackets.signUpRequest))
        {
            _packet.Write(Client.Instance.myID);

            _packet.Write(_username);
            _packet.Write(_email);
            _packet.Write(_password);
            _packet.Write(_isRememberedOnThisDevice);
            SendTCPData(_packet);

        }
    }
    public static void SignIn(string _username, string _password, bool _isRememberedOnThisDevice)
    {
        using (Packet _packet = new Packet((int)ClientPackets.signInRequest))
        {
            _packet.Write(Client.Instance.myID);

            _packet.Write(_username);
            _packet.Write(_password);
            _packet.Write(_isRememberedOnThisDevice);
            SendTCPData(_packet);
        }
    }

    public static void HostRequest(bool _privateMatch)
    {
        using(Packet _packet = new Packet((int)ClientPackets.hostRequest))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_privateMatch);

            SendTCPData(_packet);

        }
    }



    public static void JoinRoomWithMatchID(string _matchID)
    {
        using (Packet _packet = new Packet((int) ClientPackets.joinRoomWithMatchID))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_matchID);
            
            SendTCPData(_packet);
        }
    }

    public static void FindGame()
    {
        using (Packet _packet = new Packet((int) ClientPackets.findGame))
        {
            _packet.Write(Client.Instance.myID);
            
            
            SendTCPData(_packet);
        }
    }

    public static void CancelSearch()
    {
        using (Packet _packet = new Packet((int)ClientPackets.cancelSearch))
        {
            _packet.Write(Client.Instance.myID);

            SendTCPData(_packet);
        }
    }


    public static void AddFriend(string _username)
    {
        using (Packet _packet = new Packet((int)ClientPackets.addFriend))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_username);

            SendTCPData(_packet);
        }
    }

    public static void ResetPassword(string _email)
    {
        using (Packet _packet = new Packet ((int)ClientPackets.resetPasswrod))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_email);
            SendTCPData(_packet);
        }
    }
    public static void ResetPasswordFinalization(string _password, string _passwordRecoveryID)
    {
        using (Packet _packet = new Packet((int)ClientPackets.resetPasswordFinalization))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_password);
            _packet.Write(_passwordRecoveryID);


            SendTCPData(_packet);
        }
    }
    public static void PerformOnlineCheck()
    {
        using (Packet _packet = new Packet((int)ClientPackets.performOnlineCheck))
        {
            _packet.Write(Client.Instance.myID);
            SendTCPData(_packet);
        }
    }
    public static void SendChatMessageToFriend(string _receiverUsername,string _chatMessage)
    {

    }
    [Obsolete]
    public static void PurchaseItemWithGold(int _itemId)
    {
        //using Packet _packet = new Packet((int)ClientPackets.purchaseItemWithGold);
        //_packet.Write(Client.Instance.myID);
        //_packet.Write(_itemId);

        //SendTCPData(_packet);
    }
    [Obsolete]
    public static void ClaimDailyTrack(int _dailyTrack)
    {
        //using Packet _packet = new Packet((int)ClientPackets.claimDailyTrack);
        //_packet.Write(Client.Instance.myID);
        //_packet.Write(_dailyTrack);

        //SendTCPData(_packet);
    }
    public static void ReportPlayer(string _reportedPlayer,ReportCause _reportCause)
    {
        using Packet _packet = new Packet((int)ClientPackets.reportPlayer);
        _packet.Write(Client.Instance.myID);

        _packet.Write(_reportedPlayer);

        _packet.Write((short)_reportCause);

        SendTCPData(_packet);
    }

    public static void PerformConnectionCheck()
    {
        using (Packet _packet = new Packet((int)ClientPackets.ConnectionCheck))
        {
            _packet.Write(Client.Instance.myID);
            SendTCPData(_packet);
        }
    }

    public static void LogOut()
    {
        using (Packet _packet = new Packet((int)ClientPackets.logOut))
        {
            _packet.Write(Client.Instance.myID);


            SendTCPData(_packet);
        }
    }

    public static void DeleteProfile(string _password)
    {
        using (Packet _packet = new Packet((int)ClientPackets.DeleteProfile))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_password);

            SendTCPData(_packet);
        }
    }

    public static void SignInWithToken(string _token)
    {
        using (Packet _packet = new Packet((int)ClientPackets.signInRequestWithToken))
        {
            _packet.Write(Client.Instance.myID);
            _packet.Write(_token);

            SendTCPData(_packet);
        }
    }
    #endregion
}
