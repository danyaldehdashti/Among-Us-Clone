using Mirror;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using The_Clue;
using UnityEngine;

public class GameManager : NetworkBehaviour
{

    private MapColliderHandler mapColliderHandler;

    private int positionCounter;

    [Header("Dependency")]
    [SerializeField] private WinChecker winChecker;
    [SerializeField] private TaskManager taskManager;
    [SerializeField] private RolePicker rolePicker;
    [SerializeField] private GuestBookManager guestBookManager;
    [Header("Dependency Prefabs")]
    [SerializeField] private GameObject lightSabotageManagerPrefab;
    [SerializeField] private GameObject bombManagerPrefab;
    [Header("Dependency Game Settings")]
    [SerializeField] public int murdererCooldown = 30;

    [SerializeField] public int startingMurdererCooldown = 20;
    [SerializeField] private int voteButtonStartingCooldown = 30;
    //Add HideInInspector or Add Property
     public bool gameIsRunning = false;
    [HideInInspector] public bool gameIsDone = false;

    public List<MurdererInfo> murdererInfos = new List<MurdererInfo>();
    public List<DetectiveInfo> detectiveInfos = new List<DetectiveInfo>();

    public VoteButton voteButton;
    private BombManager bombManager;


    public override void OnStartServer()
    {
        base.OnStartServer();

        mapColliderHandler = FindObjectOfType<MapColliderHandler>();

        var lightSabotageManager =Instantiate(lightSabotageManagerPrefab);
        lightSabotageManager.GetComponent<LightSabotageManager>().gameManager = this;
        NetworkServer.Spawn(lightSabotageManager);

        var bombManager = Instantiate(bombManagerPrefab);
        bombManager.GetComponent<BombManager>().GameManager = this;
        this.bombManager = bombManager.GetComponent<BombManager>();
        NetworkServer.Spawn(bombManager);

        StartCoroutine(CheckIfClientsAreReady());
        StartCoroutine(CooldownManagerCoRoutine());



        ((MyNetworkManager)NetworkManager.singleton).hasRequestedToReset = false;
    }
    private void CacheVoteButton() => voteButton = VoteButton.voteButton;
    private void SpawnCharactersAtSpawnPositions()
    {
        foreach (var playerObject in ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects)
        {
            var playerBehaviour = playerObject.Value.GetComponent<PlayerBehaviour>();
            playerBehaviour.SetPositionAndFixLight(SpawnPoint.allSpawnPoints[positionCounter].transform.position);
            positionCounter++;
            if (positionCounter >= SpawnPoint.allSpawnPoints.Count)
                positionCounter = 0;
        }

    }

    public void ResetCoolDownForVoteButtonAndCheckForWin()
    {
        voteButton.VoteButtonTimeRemaining = voteButtonStartingCooldown;

        winChecker.WinCheck();
    }

    IEnumerator CooldownManagerCoRoutine()
    {
        while(true)
        {
            if(gameIsRunning)
            {
                yield return new WaitForSeconds(1f);
                HandleCooldownsForMurderers();

                voteButton.VoteButtonTimeRemaining -= 1;
            }
            yield return null;
        }
    }

    private void HandleCooldownsForMurderers()
    {
        if (gameIsDone) return;
        if (!gameIsRunning) return;
        for (int i = 0; i < murdererInfos.Count; i++)
        {
            var murdererGameObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[murdererInfos[i].murdererID];
            var murdererKillManager = murdererGameObject.GetComponent<ComponentManager>().killManager;
            if (murdererInfos[i].recentlyKilled)
            {
                murdererInfos[i].recentlyKilled = false;
                murdererInfos[i].killCooldownRemaining = murdererCooldown;
            }
            if (murdererInfos[i].killCooldownRemaining >= 0)
            {

                murdererInfos[i].killCooldownRemaining -= 1;

                murdererKillManager.KillCooldownRemaining = murdererInfos[i].killCooldownRemaining;
            }
            if (murdererInfos[i].killCooldownRemaining < 0)
            {
                murdererInfos[i].killCooldownRemaining = 0;

                murdererKillManager.KillCooldownRemaining = 0;
            }
        }
    }

    public void KickPlayer(int playerID)
    {
        guestBookManager.RemovePlayerInGuestBook(playerID);
        for (int i = 0; i < murdererInfos.Count; i++)
        {
            if (murdererInfos[i].murdererID == playerID)
            {
                murdererInfos[i].alive = false;
                return;
            }
        }

        for (int i = 0; i < detectiveInfos.Count; i++)
        {
            if (detectiveInfos[i].detectiveID == playerID)
            {
                detectiveInfos[i].alive = false;
                return;
            }
        }

    }



    public bool KillPlayer(int murdererId, int targetID)
    {

        var targetGameObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[targetID];
        DeathBehaviour targetDeathBeahaviour = targetGameObject.GetComponent<DeathBehaviour>();

        if (targetDeathBeahaviour.IsDead == true) return false;
        
        var murdererCharacterHandler = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[murdererId];
        var murdererCharacterCode = murdererCharacterHandler.GetComponent<CharacterHandlerBehaviour>().CharacterCode;
        targetDeathBeahaviour.IsDead = true;
        targetDeathBeahaviour.DieByMurderer(murdererCharacterCode);
        targetDeathBeahaviour.SpawnDeadPrefabAndDie();
        
        guestBookManager.KillPlayerInGuestBook(targetID);
        for (int i = 0; i < detectiveInfos.Count; i++)
        {
            if (detectiveInfos[i].detectiveID == targetID)
            {
                detectiveInfos[i].alive = false;
                break;
            }
        }
        for (int i = 0; i < murdererInfos.Count; i++)
        {
            if (murdererInfos[i].murdererID == murdererId)
            {
                murdererInfos[i].recentlyKilled = true;
            }
        }

        winChecker.WinCheck();

        return true;
     
    }

    public void UpdateTasks(int detectiveID)
    {
        taskManager.UpdateDoneTasks(detectiveID);
        
        winChecker.WinCheck();
    }

    public void MurderersWinWithBombs()
    {
        for (int i = 0; i < murdererInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[murdererInfos[i].murdererID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();

            endGame.Win = true;
        }

        for (int i = 0; i < detectiveInfos.Count; i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[detectiveInfos[i].detectiveID];
            var endGame = playerObject.GetComponent<EndOfGameStatus>();

            endGame.Lose = true;

        }


        gameIsDone = true;
        winChecker.EndGameWithBomb();
    }

    public void PlayerDisconnected(int inGameID)
    {
        guestBookManager.RemovePlayerInGuestBook(inGameID);
        for (int i = 0; i < detectiveInfos.Count; i++)
        {
            if (detectiveInfos[i].detectiveID == inGameID)
            {
                for (int j = 0; j < detectiveInfos[i].tasks.Count; j++)
                {
                    if (!detectiveInfos[i].tasks[j].IsCompleted)
                    {
                        detectiveInfos[i].tasks[j].IsCompleted = true;
                        taskManager.tasksDoneCount++;
                    }
                }
                detectiveInfos.RemoveAt(i);
                taskManager.IncreaseDoneTasksForAllPlayers();
                winChecker.WinCheck();
                return;
            }
        }
        for (int i = 0; i < murdererInfos.Count; i++)
        {
            if (murdererInfos[i].murdererID == inGameID)
            {
                murdererInfos.RemoveAt(i);
                return;
            }
        }
    }

    public void SetPlayerPositionsToStartingPositions()
    {
        mapColliderHandler.DeactivateWalls();
        mapColliderHandler.gameObject.SetActive(false);



        SpawnCharactersAtSpawnPositions();

        mapColliderHandler.gameObject.SetActive(true);
        mapColliderHandler.ActivateWalls();
    }
    public void StopGameForVote()
    {
        gameIsRunning = false;
        if (bombManager == null) return;
        bombManager.SetBombTimerToInitialForVote();
    }
    public void StartGameAfterVote()
    {
        gameIsRunning = true;


        for(int i=0;i<murdererInfos.Count;i++)
        {
            var playerObject = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects[murdererInfos[i].murdererID];
            var murdererKillManager = playerObject.GetComponent<ComponentManager>().killManager;

            murdererInfos[i].killCooldownRemaining = murdererCooldown;

            murdererKillManager.KillCooldownRemaining = murdererInfos[i].killCooldownRemaining;
        }
    }
    IEnumerator CheckIfClientsAreReady()
    {
        while (true)
        {
            bool allReady = true;

            List<int> inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;

            for (int i = 0; i < inGameIDs.Count; i++)
            {
                if (!((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections.ContainsKey(inGameIDs[i])) continue;
                var playerConnection = ((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections[inGameIDs[i]];

                if (!playerConnection.isReady)
                {
                    allReady = false;
                    break;
                }
            }
            if (allReady)
            {
                break;
            }

            yield return null;

        }
        yield return new WaitForSeconds(1f);

        mapColliderHandler.DeactivateWalls();
        mapColliderHandler.gameObject.SetActive(false);

        rolePicker.PickRolesBasedOnCountOfPlayers();

        yield return new WaitForSeconds(0.5f);

        SpawnCharactersAtSpawnPositions();

        mapColliderHandler.gameObject.SetActive(true);
        mapColliderHandler.ActivateWalls();

        yield return new WaitForSeconds(0.5f);

        CacheVoteButton();

        taskManager.InitializeTasks();

        gameIsRunning = true;


    }

    public void StopEndGame()
    {
        winChecker.StopEndGameCall();
        Invoke(nameof(ResetPlayerSyncVars),6f);
    }
    public void TellPlayersToJoinResetGame(int playerIDOfWhoRequestedToReset)
    {
        List<int> inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;
        for (int i = 0; i < inGameIDs.Count; i++)
        {
            var playerConnection = ((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections[inGameIDs[i]];
            var playerHandler = playerConnection.identity.GetComponent<PlayerBehaviour>();
            if(playerIDOfWhoRequestedToReset == inGameIDs[i])
            {
                //Tell Player to wait
                playerHandler.WaitForReset();
                continue;
            }
            playerHandler.ResetHasCalledSelectWhatToDo();
        }
    }

    public void ResetPlayerSyncVars()
    {
        var inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;
        var playerConnections = ((MyNetworkManager)NetworkManager.singleton).InGameIDtoConnections;
        for (int i = 0; i < inGameIDs.Count; i++)
        {
            var playerObject = playerConnections[inGameIDs[i]];
            var playerComponentManager = playerObject.identity.GetComponent<ComponentManager>();

            playerComponentManager.death.KickedByVote= false;
            playerComponentManager.death.IsDead= false;
      
            playerComponentManager.endOfGameStatus.Lose = false;
            playerComponentManager.endOfGameStatus.Win = false;

            playerComponentManager.lobbyHandler.HostRequester = false;
            playerComponentManager.lobbyHandler.MatchID = string.Empty;


            playerComponentManager.roleHandler.IsMurderer = false;
            playerComponentManager.roleHandler.IsDetective = false;
            playerComponentManager.roleHandler.IsVenter = false;

            playerComponentManager.playerVoteManager.HasUsedVoteButton = false;

            playerComponentManager.ventHandler.IsVenting = false;
            playerComponentManager.ventHandler.GetOutOfVentForReset();
        }
    }

}
