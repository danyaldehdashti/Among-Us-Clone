using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InfoManager : NetworkBehaviour
{
    private List<int> freeCharacterCodes = new List<int>();

    [SerializeField] private int numberOfCharacters;




    public override void OnStartServer()
    {
        base.OnStartServer();

        for (int i = 0; i < numberOfCharacters; i++)
        {
            freeCharacterCodes.Add(i);
        }

        var inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;
        var playerObjectDictionary = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects;
        for (int i = 0; i < inGameIDs.Count; i++)
        {
            var playerObject = playerObjectDictionary[inGameIDs[i]];
            var characterHandler = playerObject.GetComponent<CharacterHandlerBehaviour>();
            if(freeCharacterCodes.Contains(characterHandler.CharacterCode))
            {
                freeCharacterCodes.Remove(characterHandler.CharacterCode);
            }
        }

    }




    [Server]
    public void AssignNewCharacterCodeToPlayer(NetworkConnection conn)
    {

        int newCharacterCodeIndex;
        Debug.Log($"Remaining Character Codes: {freeCharacterCodes.Count}");
        newCharacterCodeIndex = Random.Range(0, freeCharacterCodes.Count);

        int newCharacterCode = freeCharacterCodes[newCharacterCodeIndex];

        freeCharacterCodes.RemoveAt(newCharacterCodeIndex);

        conn.identity.GetComponent<CharacterHandlerBehaviour>().CharacterCode = newCharacterCode;
    }
    [Server]
    public void AssignNewCharacterCodeToAI(GameObject aiPlayer)
    {
        int newCharacterCodeIndex;
        Debug.Log($"Remaining Character Codes: {freeCharacterCodes.Count}");
        newCharacterCodeIndex = Random.Range(0, freeCharacterCodes.Count);

        int newCharacterCode = freeCharacterCodes[newCharacterCodeIndex];

        freeCharacterCodes.RemoveAt(newCharacterCodeIndex);

        aiPlayer.GetComponent<CharacterHandlerBehaviour>().CharacterCode = newCharacterCode;
    }

    public void SendMatchIDToClient(NetworkConnection conn, string matchID)
    {
        var lobbyHandler = conn.identity.GetComponent<LobbyHandler>();

        lobbyHandler.MatchID = matchID;
    }

    public void ReturnCharacterCode(int characterCode)
    {
        freeCharacterCodes.Add(characterCode);
    }
}
