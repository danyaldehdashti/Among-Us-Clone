using System;
using System.Collections.Generic;
using Mirror;
using The_Clue.Utils;
using UnityEngine;

namespace The_Clue.Networking
{
    public class ClientHandle : ClientBehaviour
    {
        public static event Action OnWelcomeReceived;
        public static event Action<Message> OnMessageReceived;
        public static event Action OnSignUpSuccess;
        public static event Action OnSignInSuccess;
        public static event Action<string> OnCustomMessageRecieved;

        public static void Welcome(Packet _packet)
        {
            string _msg = _packet.ReadString();
            int _myId = _packet.ReadInt();

            Debug.Log($"Message from server: {_msg}");
            Client.Instance.myID = _myId;

            Client.Instance.SetConnected();
            OnWelcomeReceived?.Invoke();

            ClientSend.WelcomeReceived();
        }
        public static void HandleMessage(Packet _packet)
        {
            short _messageCode = _packet.ReadShort();
            Message _message = (Message)_messageCode;
            switch (_message)
            {


                case Message.LoggedOutSuccessful:
                    Client.Instance.IsLoggedIn = false;
                    break;
                case Message.DeleteAccountSuccessful:
                    Client.Instance.IsLoggedIn = false;
                    break;
                case Message.ClientConnection:
                    ClientConnectionManager.Instance.ClientConnectionSuccess();
                    break;
                case Message.OnlineClientCheck:

                    ClientSend.PerformOnlineCheck();
                    return;
            }
            OnMessageReceived?.Invoke(_message);
        }
        public static void JoinBuildWithPort(Packet _packet)
        {
            int _portNumber = _packet.ReadInt();
            string _matchID = _packet.ReadString();
            string _matchToken = _packet.ReadString();
            Debug.Log($"{_portNumber} Recieved From Server, Joining That Build With Mirror");
            Debug.Log($"{_matchID} is the matchID for this Match");

            Client.Instance.searching = false;
            Client.Instance.matchID = _matchID;
            Client.Instance.MatchToken = _matchToken;
            ((MyNetworkManager)NetworkManager.singleton).GetComponent<TelepathyTransport>().port = (ushort)_portNumber;

            ((MyNetworkManager)NetworkManager.singleton).StartClient();

        }


        public static void SignedUpSuccessfully(Packet _packet)
        {
            string _token = _packet.ReadString();
            if (_token != string.Empty)
            {
                string _encryptedToken = Encryptor.EncryptString(_token);
                PlayerPrefs.SetString(Constants.AUTHENTICAION_TOKEN, _encryptedToken);
            }
            Client.Instance.IsLoggedIn = true;
            Client.Instance.MyUserName = PlayerPrefs.GetString(Constants.USERNAME);
            OnSignUpSuccess?.Invoke();
        }
        /// <summary>
        /// Should Move To Handle Message
        /// </summary>
        /// <param name="_packet"></param>
        public static void SignedInSuccessfully(Packet _packet)
        {
            string _token = _packet.ReadString();
            if (_token != string.Empty)
            {
                string _encryptedToken = Encryptor.EncryptString(_token);
                PlayerPrefs.SetString(Constants.AUTHENTICAION_TOKEN, _encryptedToken);
            }
            Client.Instance.IsLoggedIn = true;
            Client.Instance.MyUserName = PlayerPrefs.GetString(Constants.USERNAME);
            OnSignInSuccess?.Invoke();
        }

        public static void HandleCustomMessage(Packet _packet)
        {
            string _msg = _packet.ReadString();
            OnCustomMessageRecieved?.Invoke(_msg);
        }

        public static void HandleCustomMessageWithLink(Packet _packet) => Debug.LogError("Custom Messages With Links Are Not Supported");

        //public static void HandleInitialInventoryData(Packet _packet)
        //{
        //    int _experience = _packet.ReadInt();
        //    int _level = _packet.ReadInt();
        //    int _gem = _packet.ReadInt();
        //    int _gold = _packet.ReadInt();
        //    int _dailyTrack = _packet.ReadInt();
        //    bool _isDailyTrackClaimed = _packet.ReadBool();
        //    int _countOfItems = _packet.ReadInt();
        //    var _itemsDictionary = new Dictionary<int, string>();
        //    for (int i = 0; i < _countOfItems; i++)
        //    {
        //        int key = _packet.ReadInt();
        //        string value = _packet.ReadString();
        //        _itemsDictionary.Add(key, value);
        //    }

        //    var _inventoryManager = Client.Instance.InventoryManager;
        //    _inventoryManager.Experience = _experience;
        //    _inventoryManager.Level = _level;
        //    _inventoryManager.Gem = _gem;
        //    _inventoryManager.Gold = _gold;
        //    _inventoryManager.DailyTrack = _dailyTrack;
        //    _inventoryManager.IsDailyTrackClaimed = _isDailyTrackClaimed;
        //    _inventoryManager.TokenToItems = _itemsDictionary;
        //}

        //public static void PurchaseItemWithGoldSuccessful(Packet _packet)
        //{
        //    var _itemId = _packet.ReadInt();
        //    var _newGoldValue = _packet.ReadInt();

        //    Client.Instance.InventoryManager.Gold = _newGoldValue;
        //    var _itemName = ItemsManager.Instance.GetItemNameWithId(_itemId);
        //    //This If Checks if it's an item, if it's currency don't add it
        //    if (_itemName != string.Empty)
        //        Client.Instance.InventoryManager.TokenToItems.Add(_itemId, _itemName);
        //    
        //}

        //public static void DailyTrackClaimed(Packet _packet)
        //{
        //    var _dailyTrackDay = _packet.ReadInt();

        //    Client.Instance.InventoryManager.IsDailyTrackClaimed = true;
        //    //Tell UI That the daily track was claimed
        //}
    }
}