using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AICharacterHandler : CharacterHandlerBehaviour
{
    public override int CharacterCode 
    { 
        get => base.CharacterCode;
        [Server]
        set
        {
            CharacterCodeHook(CharacterCode, value);
            base.CharacterCode = value;
        }
    }
    public override void CharacterCodeHook(int oldCharacterCode, int newCharacterCode)
    {
        if (!isServer) return;
        myPlayerHandler.PlayerName = myPlayerNameHandler.PlayerName;
        myPlayerNameHandler.SetName(myPlayerNameHandler.PlayerName);
        SpawnCharacter(newCharacterCode);
    }
    [Server]
    private void SpawnCharacter(int characterCode)
    {
        GameObject instantiatedCharacter = Instantiate(characters[characterCode], gameObject.transform);
        var movementController = instantiatedCharacter.GetComponent<MoveMentController>();
        movementController.ParentNetId = netId;
        movementController.GetComponent<NetworkAnimator>().clientAuthority = false; 
        myCharacter = instantiatedCharacter;
        NetworkServer.Spawn(instantiatedCharacter);
        
        RPCSetMyCharacter(myCharacter);
    }
    public override void SetMyCharacterLayerAndCharacter() 
    {
        RPCSetMyCharacterLayerAndCharacter(myCharacter);
    }
    public override void SpawnGhostAndDestroyLastCharacter(int characterCode)
    {
        NetworkServer.Destroy(myCharacter);

        GameObject instantiatedGhost = Instantiate(ghosts[characterCode], gameObject.transform);
        instantiatedGhost.GetComponent<MoveMentControllerGhost>().ParentNetId = netId;
        myCharacter = instantiatedGhost;
        NetworkServer.Spawn(instantiatedGhost);

        RPCSetMyCharacter(myCharacter);
    }
    public override void SpawnAliveCharacterAndDestroyGhost(int characterCode)
    {
        NetworkServer.Destroy(myCharacter);
        var isCharacterDestroyed = myCharacter == null ? true : false;
        Debug.Log($"is character destroyed {isCharacterDestroyed}");
        GameObject instantiatedCharacter = Instantiate(characters[characterCode], gameObject.transform);
        instantiatedCharacter.GetComponent<MoveMentController>().ParentNetId = netId;
        myCharacter = instantiatedCharacter;
        NetworkServer.Spawn(instantiatedCharacter);

        RPCSetMyCharacter(myCharacter);
    }

}
