using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerNameHandler : NameHandlerBehaviour
{
    [Header("Dependency")]
    [SerializeField] private PlayerBehaviour myPlayerHandler;
    [SerializeField] private CharacterHandlerBehaviour myCharacterHandler;
    public override void OnStartClient()
    {
 
        if (PlayerName != null)
        {
            myNameText.text = PlayerName;
        }
        if (!isLocalPlayer)
            return;

    }
    [Server]
    public void SetNameAfterValidation(string name)
    {
        PlayerName = name;
        myPlayerHandler.PlayerName = PlayerName;

        myNameText.text = PlayerName;
        FindObjectOfType<LobbyMenu>().AddNewPlayerToLobby(myPlayerHandler.InGameID,
                                                        myPlayerHandler.PlayerName,
                                                        myCharacterHandler.CharacterCode);

        RPCSetMyName(name);
    }
    [Command]
    public void CMDSetName(string name)
    {

        PlayerName = name;

        myPlayerHandler.PlayerName = PlayerName;

        myNameText.text = PlayerName;

        FindObjectOfType<LobbyMenu>().AddNewPlayerToLobby(myPlayerHandler.InGameID,
                                                        myPlayerHandler.PlayerName,
                                                        myCharacterHandler.CharacterCode);

        RPCSetMyName(name);
    }

}
