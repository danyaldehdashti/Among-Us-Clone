using Mirror;
using System;
using System.Collections;
using System.Collections.Generic;
using The_Clue;
using The_Clue.Networking;
using UnityEngine;
using UnityEngine.SceneManagement;
using Random = UnityEngine.Random;

public class MyNetworkManager : NetworkManager
{
    [Header("Set This To True For Testing The Game In Lan")]

    [SerializeField] public bool testScene;
    [Header("Prefab Dependency")]
    [SerializeField] private InfoManager infoManagerPrefab = null;
    [SerializeField] private GameManager gameManagerPrefab = null;
    [SerializeField] private VoteManager voteManagerPrefab = null;
    [SerializeField] private LobbyMenu lobbyPrefab = null;

    [SerializeField] private GameObject AIPrefab;
    [Header("Dependency")]
    [SerializeField] private AIManager _aIManager;
    

    
    public Dictionary<int, GameObject> InGameIDToPlayerObjects { get; } = new Dictionary<int, GameObject>();
    public List<GameObject> AIGameObjects { get; set; } = new List<GameObject>();
    public List<int> playerIDs = new List<int>();
    public Dictionary<int, NetworkConnection> InGameIDtoConnections { get; } = new Dictionary<int, NetworkConnection>();
    public List<int> InGameIDs = new List<int>();
    public Dictionary<int, int> InGameIDsToClientIDs = new Dictionary<int, int>();

    private Coroutine _aIAdderCoroutine;

    public bool PublicMatch { get; set; } = false;
    public int CountOfAIs { get; set; }
    

    private int inGameIdCounter = 0;

    private InfoManager infoManager;
    private GameManager gameManager;
    private VoteManager voteManager;
    private LobbyMenu lobbyMenu;


    public PlayerBehaviour hostRequesterHandler;
    [Header("Scene Dependency")]
    [SerializeField] private string FivePlayerMap;
    [SerializeField] private string TenPlayerMap;
    [SerializeField] private string LobbySceneName;

    [HideInInspector] public bool hasRequestedToReset = false;
    [Header("Debugging Stuff")]
    public bool StarGame = false;
    public bool EndMatch = false;
    public bool AddAI = false;
    public bool StartVote = false;

    public override void Start()
    {
        base.Start();

#if UNITY_ANDROID && !UNITY_EDITOR
        testScene = false;
#endif
        if (testScene)
        {
            gameObject.AddComponent<NetworkManagerHUD>();
            networkAddress = "127.0.0.1";


#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
            string[] args = System.Environment.GetCommandLineArgs();
            bool foundArgument = false;
            for (int i = 0; i < args.Length; i++)
            {

                if (args[i] == "-MirrorBuild")
                {
                    foundArgument = true;
                }
            }
            if (!foundArgument)
            {
                StartClient();
            }
#endif
        }


    }
    public override void LateUpdate()
    {
        base.LateUpdate();

        if (StarGame)
        {
            StarGame = false;

            StartGame();
        }
        if (EndMatch)
        {
            EndMatch = false;
            gameManager.MurderersWinWithBombs();
        }
        if (AddAI)
        {
            AddAI = false;
            AddANewAI();
        }
        if (StartVote)
        {
            StartVote = false;
            SpawnVoteManager(false, 2);
        }
    }

    public override void OnStartServer()
    {
        base.OnStartServer();
        int _portNumber = GetComponent<TelepathyTransport>().port;

        Debug.Log($"Build Started On Port = {_portNumber} Tell Server...");

        if (!testScene)
        {
            BuildSend.MirrorStartedWithPort(_portNumber);

        }
        else
        {
            PublicMatch = true;
        }
    }


    public override void OnClientDisconnect(NetworkConnection conn)
    {
        base.OnClientDisconnect(conn);

        if (!testScene)
        {
            Client.Instance.matchID = string.Empty;
            Client.Instance.buildPortNumber = -1;
            Client.Instance.hostRequester = false;   
        }
    }

    public override void OnClientConnect(NetworkConnection conn)
    {
        base.OnClientConnect(conn);

        int _portNumber = GetComponent<TelepathyTransport>().port;
        Client.Instance.buildPortNumber = _portNumber;

    }

    public override void OnServerAddPlayer(NetworkConnection conn)
    {
        base.OnServerAddPlayer(conn);

        if (SceneManager.GetActiveScene().name.StartsWith(LobbySceneName))
        {
            AssignANewGameIDToThisPlayer(conn, out int newID);
            
            infoManager.AssignNewCharacterCodeToPlayer(conn);

            if (!testScene)
            {
                string matchID = Build.Instance.matchID;

                infoManager.SendMatchIDToClient(conn, matchID);
            }

        }



    }
    /// <summary>
    /// Only Gets Called In Lobby
    /// Assigns a New Id To the Player
    /// </summary>
    /// <param name="conn"></param>
    private void AssignANewGameIDToThisPlayer(NetworkConnection conn, out int newID)
    {
        var playerHandler = conn.identity.GetComponent<PlayerBehaviour>();
        newID = GetNewInGameID();
        playerHandler.InGameID = newID;
        InGameIDtoConnections.Add(newID, conn);
        InGameIDToPlayerObjects.Add(newID, conn.identity.gameObject);
        playerIDs.Add(newID);
        InGameIDs.Add(newID);
        var lobbyHandler = conn.identity.GetComponent<LobbyHandler>();


        if (InGameIDs.Count == 1)
        {
            lobbyHandler.HostRequester = true;
            hostRequesterHandler = playerHandler;
        }

    }
    private void AssignANewGameIDToThisPlayer(GameObject ai)
    {
        var playerHandler = ai.GetComponent<PlayerBehaviour>();
        int newID = GetNewInGameID();
        playerHandler.InGameID = newID;

        InGameIDToPlayerObjects.Add(newID, ai);
        _aIManager.AddNewAIID(newID);
        InGameIDs.Add(newID);
    }
    /// <summary>
    /// This Function is Pretty Basic, Should Test this functionality, and developed further
    /// </summary>
    /// <param name="exception"></param>
    public override void OnClientError(Exception exception)
    {
        base.OnClientError(exception);
        Analytics.Instance.TransportException(exception);
        if (UIManager.Instance != null)
            UIManager.Instance.ShowMessage("There was a problem connecting to the game server, please try again.");
    }
    public override void OnServerDisconnect(NetworkConnection conn)
    {


        PlayerHandler playerHandler = conn.identity.GetComponent<PlayerHandler>();
        var characterHandler = conn.identity.GetComponent<CharacterHandlerBehaviour>();

        
        InGameIDtoConnections.Remove(playerHandler.InGameID);
        InGameIDToPlayerObjects.Remove(playerHandler.InGameID);
        InGameIDs.Remove(playerHandler.InGameID);
        playerIDs.Remove(playerHandler.InGameID);
        if (lobbyMenu == null) lobbyMenu.LeaveOnePlayerFromLobby(playerHandler.InGameID);


        infoManager.ReturnCharacterCode(characterHandler.CharacterCode);
        if (!testScene)
        {
            if(playerHandler.IsValidated == true)
            {
                string username = Build.Instance.ClientDataManager.GetUsernameByToken(playerHandler.MatchToken);
                BuildSend.ClientLeft(username);
                Build.Instance.ClientDataManager.UserIsLeaving(username);
            }

        }


        if (playerIDs.Count == 0)
        {
            if (!testScene)
                BuildSend.GameEnded();
            Application.Quit();
        }

        PickANewHostRequester(playerHandler);
        if (SceneManager.GetActiveScene().name.StartsWith(FivePlayerMap))
        {
            gameManager.PlayerDisconnected(playerHandler.InGameID);
        }
        if (voteManager != null)
        {
            voteManager.PlayerDisconnected(playerHandler.InGameID);
        }
        base.OnServerDisconnect(conn);
    }
    /// <summary>
    /// This Function Might Be Tricky, Requires Testing And Stuff 
    /// </summary>
    /// <param name="playerHandler"></param>
    private void PickANewHostRequester(PlayerBehaviour playerHandler)
    {
        if (hostRequesterHandler == playerHandler)
        {
            for (int i = 0; i < InGameIDs.Count; i++)
            {
                if (!InGameIDtoConnections.ContainsKey(InGameIDs[i])) continue;
                PlayerBehaviour newHostRequester = InGameIDtoConnections[InGameIDs[i]].identity.GetComponent<PlayerBehaviour>();
                if (hostRequesterHandler == newHostRequester)
                    continue;
                var lobbyHandler = playerHandler.gameObject.GetComponent<LobbyHandler>();
                lobbyHandler.HostRequester = true;

                hostRequesterHandler = newHostRequester;
                return;
            }
        }
    }

    public override void OnClientSceneChanged(NetworkConnection conn)
    {
        base.OnClientSceneChanged(conn);
        if (SceneManager.GetActiveScene().name.StartsWith(FivePlayerMap))
        {
            Analytics.Instance.StartGameEvent();
        }
    }
    public override void OnClientChangeScene(string newSceneName, SceneOperation sceneOperation, bool customHandling)
    {
        base.OnClientChangeScene(newSceneName, sceneOperation, customHandling);

    }
    public override void OnServerSceneChanged(string sceneName)
    {

        if (SceneManager.GetActiveScene().name.StartsWith(LobbySceneName))
        {
            if (PublicMatch) _aIAdderCoroutine = StartCoroutine(AIAdder());

            SpawnInfoManager();
            lobbyMenu = FindObjectOfType<LobbyMenu>();

        }

        if (SceneManager.GetActiveScene().name.StartsWith(FivePlayerMap) || SceneManager.GetActiveScene().name.StartsWith(TenPlayerMap))
        {
            SpawnGameManager();

            if (!testScene)
            {
                BuildSend.GameStarted();
                Build.Instance.inGame = true;
                if (SceneManager.GetActiveScene().name.StartsWith(FivePlayerMap)) Analytics.Instance.FivePlayerMapStarted();
                if (SceneManager.GetActiveScene().name.StartsWith(TenPlayerMap)) Analytics.Instance.TenPlayerMapStarted();
            }

        }
    }
    IEnumerator AIAdder()
    {
        yield return new WaitForSeconds(Random.Range(5f,8f));
        while (true)
        {
            if (CountOfAIs > 4)
            {
                yield return new WaitForSeconds(Random.Range(5f, 8f));
                continue;
            }
            AddANewAI();
            yield return new WaitForSeconds(Random.Range(5f, 8f));
        }
    }
    private void SpawnGameManager()
    {
        GameManager gameManagerInstance = Instantiate(gameManagerPrefab);

        gameManager = gameManagerInstance;

        NetworkServer.Spawn(gameManagerInstance.gameObject);
    }

    private void SpawnInfoManager()
    {
        InfoManager infoManagerInstance = Instantiate(infoManagerPrefab);

        infoManager = infoManagerInstance;

        NetworkServer.Spawn(infoManagerInstance.gameObject);
    }

    private void SpawnLobby()
    {
        LobbyMenu lobbyInstance = Instantiate(lobbyPrefab);

        lobbyMenu = lobbyInstance;

        NetworkServer.Spawn(lobbyInstance.gameObject);
    }
    public void ResetGame(int inGameID)
    {
        if (hasRequestedToReset) return;
        hasRequestedToReset = true;
        gameManager.StopEndGame();
        _aIManager.RemoveAllAIsFromGame();
        gameManager.TellPlayersToJoinResetGame(inGameID);
        Invoke(nameof(ResetGameAfterDelay), 20f);

    }
    public void SpawnVoteManager(bool corpseReport, int votestarterInGameID)
    {
        if (voteManager != null) return;
        VoteManager voteManagerInstance = Instantiate(voteManagerPrefab);

        voteManager = voteManagerInstance;
        voteManager.IsCorpseReport = corpseReport;
        voteManager.voteStarterInGameID = votestarterInGameID;
        NetworkServer.Spawn(voteManagerInstance.gameObject);
    }

    public int GetNewInGameID()
    {
        inGameIdCounter++;

        return inGameIdCounter;
    }
    public void ResetGameAfterDelay()
    {
        if (!testScene)
        {
            BuildSend.GameIsResetting();
        }
        ServerChangeScene(LobbySceneName);
    }
    public void StartGame()
    {
        if (_aIAdderCoroutine != null)
        {
            StopCoroutine(_aIAdderCoroutine);
            _aIAdderCoroutine = null;
        }
        if (InGameIDs.Count <= 5) ServerChangeScene(FivePlayerMap);
        else if (InGameIDs.Count > 5 && InGameIDs.Count <= 10) ServerChangeScene(TenPlayerMap);
    }
    public void AddANewAI()
    {
        if (!SceneManager.GetActiveScene().name.StartsWith(LobbySceneName)) return;
        CountOfAIs++;
        var newAI = Instantiate(AIPrefab);
        NetworkServer.Spawn(newAI);
        AIGameObjects.Add(newAI);
        var aINameHandler = newAI.GetComponent<AINameHandler>();
        aINameHandler.PlayerName = _aIManager.GetANewAIName();
        AssignANewGameIDToThisPlayer(newAI);
        infoManager.AssignNewCharacterCodeToAI(newAI);

        aINameHandler.AddMyselfToLobby();
    }

    /// <summary>
    /// Disconnects All Players In The Game
    /// </summary>
    public void EndGame()
    {
        for (int i = 0; i < InGameIDs.Count; i++)
        {
            InGameIDtoConnections[InGameIDs[i]].Disconnect();
        }
    }
    public void HandleAuthenticationForThisClientAndFetchData(int inGameID, string _token)
    {
        if (testScene) return;
        
    }
    public void ExitGame(int InGameID) => InGameIDtoConnections[InGameID].Disconnect();
    /// <summary>
    /// This Only Gets Called If A Wrong Host Was Chosen 
    /// this has failsafe options if the same player is the host
    /// </summary>
    /// <param name="inGameID"></param>
    public void SetHostAsMasterServer(int inGameID)
    {
        if (hostRequesterHandler != null)
        {
            hostRequesterHandler.GetComponent<LobbyHandler>().HostRequester = false;
        }
        InGameIDtoConnections[inGameID].identity.GetComponent<LobbyHandler>().HostRequester = true;
        hostRequesterHandler = InGameIDtoConnections[inGameID].identity.GetComponent<PlayerHandler>();
    }
}
