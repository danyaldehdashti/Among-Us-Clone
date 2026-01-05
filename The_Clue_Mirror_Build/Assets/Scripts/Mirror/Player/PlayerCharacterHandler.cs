using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacterHandler : CharacterHandlerBehaviour
{

    [Header("Dependency")]
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;

    public override void CharacterCodeHook(int oldCharacterCode, int newCharacterCode)
    {
        if (!isLocalPlayer) return;
        if (newCharacterCode != -1)
        {
            myCharacterUIHandler.SpawnPlayerCanvas();
            myCharacterUIHandler.SpawnExitButton();
            myPlayerNameHandler.SetName(myPlayerHandler.PlayerName);

            CMDSpawnCharacter(newCharacterCode);
        }
    }
   
    public override void SetMyCharacterLayerAndCharacter() => CMDSetMyCharacterLayerAndCharacter();
    [Command]
    public void CMDSetMyCharacterLayerAndCharacter() => RPCSetMyCharacterLayerAndCharacter(myCharacter);

    [Command]
    public void CMDSpawnCharacter(int characterCode)
    {
        GameObject instantiatedCharacter = Instantiate(characters[characterCode], gameObject.transform);
        instantiatedCharacter.GetComponent<MoveMentController>().ParentNetId = netId;
        myCharacter = instantiatedCharacter;
        NetworkServer.Spawn(instantiatedCharacter, gameObject);

        TargetSetMyCharacter(instantiatedCharacter);
        RPCSetMyCharacter(myCharacter);
    }
    public override void SpawnGhostAndDestroyLastCharacter(int characterCode) => CMDSpawnGhostAndDestroyLastCharacter(characterCode);
    [Command]
    public void CMDSpawnGhostAndDestroyLastCharacter(int characterCode)
    {
        NetworkServer.Destroy(myCharacter);

        GameObject instantiatedGhost = Instantiate(ghosts[characterCode], gameObject.transform);
        instantiatedGhost.GetComponent<MoveMentControllerGhost>().ParentNetId = netId;
        myCharacter = instantiatedGhost;
        NetworkServer.Spawn(instantiatedGhost, gameObject);


        TargetSetMyCharacter(instantiatedGhost);
        RPCSetMyCharacter(myCharacter);
    }
    public override void SpawnAliveCharacterAndDestroyGhost(int characterCode) => CmdSpawnAliveCharacterAndDestroyGhost(characterCode);
    [Command]
    public void CmdSpawnAliveCharacterAndDestroyGhost(int characterCode)
    {

        NetworkServer.Destroy(myCharacter);
        var isCharacterDestroyed = myCharacter == null ? true : false;
        Debug.Log($"is character destroyed {isCharacterDestroyed}");
        GameObject instantiatedCharacter = Instantiate(characters[characterCode], gameObject.transform);
        instantiatedCharacter.GetComponent<MoveMentController>().ParentNetId = netId;
        myCharacter = instantiatedCharacter;
        NetworkServer.Spawn(instantiatedCharacter, gameObject);

        TargetSetMyCharacter(instantiatedCharacter);
        RPCSetMyCharacter(myCharacter);
    }


    /// <summary>
    /// This Is Being Called At First When The Character itself is being Spawned
    /// </summary>
    /// <param name="instantiatedCharacter"></param>
    [TargetRpc]
    private void TargetSetMyCharacter(GameObject instantiatedCharacter) => myCharacter = instantiatedCharacter;



}
