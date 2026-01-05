using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AINameHandler : NameHandlerBehaviour
{
    [Header("Dependency")]
    [SerializeField] private PlayerBehaviour _playerBehaviour;
    [SerializeField] private CharacterHandlerBehaviour _characterHandler;
    public override void OnStartServer()
    {
        base.OnStartServer();


    }
    public override void SetName(string name)
    {
        base.SetName(name);
        RPCSetMyName(name);
    }
    public void  AddMyselfToLobby()
    {
        var lobbyManager = FindObjectOfType<LobbyMenu>();

        var myId = _playerBehaviour.InGameID;
        var myName = PlayerName;

        var myCharacterCode = _characterHandler.CharacterCode;
        Debug.Log(myCharacterCode);
        lobbyManager.AddNewPlayerToLobby(myId, myName, myCharacterCode);
    }
}
