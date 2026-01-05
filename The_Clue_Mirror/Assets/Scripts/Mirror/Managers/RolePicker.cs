using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RolePicker : NetworkBehaviour
{
    [Header("Dependency")]
    [SerializeField] private GameManager gameManager;
    [Header("Insert Rules")]
    [SerializeField] private List<RolePickRule> listOfRolePickRules= new List<RolePickRule>();

    public void PickRolesBasedOnCountOfPlayers()
    {
        int numberOfPlayers = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects.Count;
        

        for (int i = 0; i < listOfRolePickRules.Count; i++)
        {
            if (numberOfPlayers != listOfRolePickRules[i].countOfPlayers) continue;
            List<int> inGameIDs = new List<int>();
            inGameIDs.AddRange(((MyNetworkManager)NetworkManager.singleton).InGameIDs);

            List<int> murdererIDs = new List<int>();
            List<int> venterIDs = new List<int>();
            List<int> detectiveIDs = new List<int>();

            while (murdererIDs.Count < listOfRolePickRules[i].countOfMurderers)
            {
                FillRoleAndRemoveFromAllGameIDs(inGameIDs, murdererIDs);
            }
            while (venterIDs.Count < listOfRolePickRules[i].countOfVenters)
            {
                FillRoleAndRemoveFromAllGameIDs(inGameIDs, venterIDs);
            }
            detectiveIDs.AddRange(inGameIDs);
            //SetRoles
            SetRoleForMurderers(murdererIDs);
            SetRoleForVenters(venterIDs);
            SetRoleForDetectives(detectiveIDs);
        }
    }

    private void PickRolesForAI(int numberOfPlayerAndAis)
    {
        for (int i = 0; i < listOfRolePickRules.Count; i++)
        {
            if (numberOfPlayerAndAis != listOfRolePickRules[i].countOfPlayers) continue;
            List<int> aIInGameIDs, realPlayerIDs;
            SetAIsAndPlayersApart(out aIInGameIDs, out realPlayerIDs);
            List<int> murdererIDs, venterIDs, detectiveIDs;
            SetUpListOfIdsForEachRole(i, aIInGameIDs, realPlayerIDs, out murdererIDs, out venterIDs, out detectiveIDs);
            //SetRoles
            SetRoleForMurderers(murdererIDs);
            SetRoleForVenters(venterIDs);
            SetRoleForDetectives(detectiveIDs);
        }
    }

    private void SetUpListOfIdsForEachRole(int i, List<int> aIInGameIDs, List<int> realPlayerIDs, out List<int> murdererIDs, out List<int> venterIDs, out List<int> detectiveIDs)
    {
        murdererIDs = new List<int>();
        venterIDs = new List<int>();
        detectiveIDs = new List<int>();
        while (murdererIDs.Count < listOfRolePickRules[i].countOfMurderers)
        {
            FillRoleAndRemoveFromAllGameIDs(realPlayerIDs, murdererIDs);
        }
        while (venterIDs.Count < listOfRolePickRules[i].countOfVenters)
        {
            if (realPlayerIDs.Count == 0)
                FillRoleAndRemoveFromAllGameIDs(aIInGameIDs, venterIDs);
            else
                FillRoleAndRemoveFromAllGameIDs(realPlayerIDs, venterIDs);
        }
        detectiveIDs.AddRange(aIInGameIDs);
        detectiveIDs.AddRange(realPlayerIDs);
    }

    private static void SetAIsAndPlayersApart(out List<int> aIInGameIDs, out List<int> realPlayerIDs)
    {
        List<int> inGameIDs = new List<int>();
        aIInGameIDs = new List<int>();
        inGameIDs.AddRange(((MyNetworkManager)NetworkManager.singleton).InGameIDs);
        var realPlayers = ((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections;
        realPlayerIDs = new List<int>();
        foreach (var inGameID in inGameIDs)
        {
            if (realPlayers.ContainsKey(inGameID))
                realPlayerIDs.Add(inGameID);
            else
                aIInGameIDs.Add(inGameID);
        }
    }

    private void SetRoleForDetectives(List<int> detectiveIDs)
    {
        for (int j = 0; j < detectiveIDs.Count; j++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[detectiveIDs[j]];
            var playerComponentManager = playerObject.GetComponent<ComponentManager>();
            var playerHandler = playerComponentManager.playerHandler;
            var roleHandler = playerComponentManager.roleHandler;
            var characterHandler = playerComponentManager.characterHandler;
            roleHandler.IsDetective = true;
            DetectiveInfo newDetective = new DetectiveInfo
            {
                detectiveID = playerHandler.InGameID,
                detectiveName = playerHandler.PlayerName,
                characterID = characterHandler.CharacterCode
            };
            gameManager.detectiveInfos.Add(newDetective);
        }
    }

    private void SetRoleForVenters(List<int> venterIDs)
    {
        for (int j = 0; j < venterIDs.Count; j++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[venterIDs[j]];
            var playerComponentManager = playerObject.GetComponent<ComponentManager>();
            var playerHandler = playerComponentManager.playerHandler;
            var roleHandler = playerComponentManager.roleHandler;
            var characterHandler = playerComponentManager.characterHandler;
            roleHandler.IsVenter = true;
            DetectiveInfo newDetective = new DetectiveInfo
            {
                detectiveID = playerHandler.InGameID,
                detectiveName = playerHandler.PlayerName,
                characterID = characterHandler.CharacterCode
            };
            gameManager.detectiveInfos.Add(newDetective);
        }
    }

    private void SetRoleForMurderers(List<int> murdererIDs)
    {
        for (int j = 0; j < murdererIDs.Count; j++)
        {
            var playerConnection = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[murdererIDs[j]];
            var playerComponentManager = playerConnection.GetComponent<ComponentManager>();
            var playerHandler = playerComponentManager.playerHandler;
            var roleHandler = playerComponentManager.roleHandler;
            var killManager = playerComponentManager.killManager;
            var characterHandler = playerComponentManager.characterHandler;
            roleHandler.IsMurderer = true;
            MurdererInfo newMurderer = new MurdererInfo
            {
                murdererID = playerHandler.InGameID,
                killCooldownRemaining = gameManager.startingMurdererCooldown,///Starting Value
                recentlyKilled = false,
                murdererName = playerHandler.PlayerName,
                characterID = characterHandler.CharacterCode
            };
            gameManager.murdererInfos.Add(newMurderer);

            killManager.KillCooldownRemaining = gameManager.startingMurdererCooldown;
        }
    }

    private static void FillRoleAndRemoveFromAllGameIDs(List<int> inGameIDs, List<int> roleToBeFilled)
    {
        int randomIndex = Random.Range(0, inGameIDs.Count);
        roleToBeFilled.Add(inGameIDs[randomIndex]);
        inGameIDs.RemoveAt(randomIndex);
    }
    
    
}
