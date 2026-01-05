using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AIManager : MonoBehaviour
{
    private List<int> _aiIDs = new List<int>();
    private List<string> _aINames = new List<string>
    { 
        "samin", "Lich" , "Punisher031" , "dervish_2" , "demonKing" , "camelCase",
        "Cyrus", "Eagle", "LoneWolf", "DarkHunter" , "Dork" , "Camilla" , "Evelyn",
        "Ramin", "Hunter", "Susan", "viper", "venomancer", "manicepisode" , "Hatred" , "MiaXX",
        "Alexandra" , "sugma" , "Mark", "Deez","ligma", "Oshin" , "Tasmanian", "DRHouse", "Lucifer",
        "saber" , "TSMPunk" , "amir" , "CMDave"
    };
    public void AddNewAIID(int aIID) => _aiIDs.Add(aIID);
    public  void RemoveAllAIsFromGame()
    {
        var playerObjects = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects;
        for (int i = 0; i < _aiIDs.Count; i++)
        {
            var aiID = _aiIDs[i];
            playerObjects.Remove(aiID);
        }
        var inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;
        for (int i = 0; i < _aiIDs.Count; i++)
        {
            var aiID = _aiIDs[i];
            if(inGameIDs.Contains(aiID))
            {
                inGameIDs.Remove(aiID);
            }
        }
        _aiIDs.Clear();
        var aIGameObjects = ((MyNetworkManager)NetworkManager.singleton).AIGameObjects;
        foreach (var AI in aIGameObjects)
        {
            NetworkServer.Destroy(AI);
        }
        aIGameObjects.Clear();
        ((MyNetworkManager)NetworkManager.singleton).CountOfAIs = 0;
    }

    public string GetANewAIName()
    {
        var randomIndex = Random.Range(0, _aINames.Count);
        var randomName = _aINames[randomIndex];
        _aINames.RemoveAt(randomIndex);
        return randomName;
    }
}
