using System;
using System.Collections;
using System.Collections.Generic;
using Mirror;
using TMPro;
using UnityEngine;

using UnityEngine.UI;

public class PlayerData
{
    public int PlayerId = 0;
    public string PlayerName = null;
    public int CharacterCode = 0;
}


public class LobbyMenu : NetworkBehaviour
{
    [HideInInspector] public LobbyUi lobbyUi = null;
    
    private readonly SyncList<PlayerData> _players = new SyncList<PlayerData>();

    [SerializeField] private List<PlayerData> players = new List<PlayerData>();
    
    private Button _startButton = null;

    private Button _shareButton = null;

    private Button _exitButton = null;
    
    private Button _settingButton = null;
    
    private bool _partyOwner = false;

    private GameObject _hower = null;

    private GameObject _setting = null;
        
    [SerializeField] private int limitPlayerNeedToStartGame = 5;


    private Coroutine GetPlayerHandlerCoroutine;


    public override void OnStartServer()
    {
        base.OnStartServer();
        //This Delay Is a Band Aid because clients couldn't find Lobby object
        Invoke(nameof(InitializePlayers),0.5f);

    }

    private void InitializePlayers()
    {
        var inGameIDs = ((MyNetworkManager)NetworkManager.singleton).InGameIDs;
        var gameObjectDictionary = ((MyNetworkManager)NetworkManager.singleton).InGameIDToPlayerObjects;
        bool foundHostRequester = false;
        for (int i = 0; i < inGameIDs.Count; i++)
        {
            var playerObject = gameObjectDictionary[inGameIDs[i]];
            var playerComponentManager = playerObject.GetComponent<ComponentManager>();
            var lobbyHandler = playerComponentManager.lobbyHandler;
            var playerHandler = playerComponentManager.playerHandler;
            var playerCharacter = playerComponentManager.characterHandler;
            lobbyHandler.MatchID = Build.Instance.matchID; 
            if (lobbyHandler.HostRequester == true) foundHostRequester = true;
            bool foundSamePlayer = false;
            for (int j = 0; j < _players.Count; j++)
            {
                if (_players[j].PlayerId == playerHandler.InGameID)
                {
                    foundSamePlayer = true;
                    break;
                }
            }
            if (foundSamePlayer) continue;
            PlayerData newPlayerData = new PlayerData
            {
                CharacterCode = playerCharacter.CharacterCode,
                PlayerId = playerHandler.InGameID,
                PlayerName = playerHandler.PlayerName
            };
            _players.Add(newPlayerData);
        }
        if(!foundHostRequester && inGameIDs.Count >=1)
        {
            int randomHostRequester = UnityEngine.Random.Range(0, inGameIDs.Count);
            gameObjectDictionary[inGameIDs[randomHostRequester]].GetComponent<LobbyHandler>().HostRequester = true;
            ((MyNetworkManager)NetworkManager.singleton).hostRequesterHandler = gameObjectDictionary[inGameIDs[randomHostRequester]].GetComponent<PlayerBehaviour>();
        }
    }

    private void OnButtonLeaveLobby()
    {
        NetworkClient.localPlayer.gameObject.GetComponent<PlayerBehaviour>().ExitGame();
        
    }

    private void OnButtonStartGame()
    {
        NetworkClient.localPlayer.gameObject.GetComponent<PlayerBehaviour>().StartGame();
    }

    private void OnButtonSettingOpen()
    {
        _setting.SetActive(true);
        
    }

    public void ActiveStartButton(bool state)
    {
        _partyOwner = state;
        _startButton.gameObject.SetActive(state);
    }
    
    public void GetUiFromPlayer()
    {
        lobbyUi = FindObjectOfType<LobbyUi>();
        if(GetPlayerHandlerCoroutine == null)
            GetPlayerHandlerCoroutine = StartCoroutine(WaitForLobbyCoRoutine());

    }
    IEnumerator WaitForLobbyCoRoutine()
    {
        while (lobbyUi == null)
        {
            if (NetworkClient.localPlayer == null)
                yield return null;
            lobbyUi = NetworkClient.localPlayer.gameObject.GetComponent<LobbyHandler>().InstantiateLobbyUI();
        }
        if (lobbyUi == null) lobbyUi = NetworkClient.localPlayer.gameObject.GetComponent<LobbyHandler>().InstantiateLobbyUI();
        _startButton = lobbyUi.startButton;
        _exitButton = lobbyUi.exitButton;
        _settingButton = lobbyUi.settingButton;
        _shareButton = lobbyUi.shareButton;
        _hower = lobbyUi.hower;
        _setting = lobbyUi.setting;

        _startButton.onClick.AddListener(OnButtonStartGame);
        _exitButton.onClick.AddListener(OnButtonLeaveLobby);
        _settingButton.onClick.AddListener(OnButtonSettingOpen);
        _shareButton.onClick.AddListener(OnButtonShare);
 
    }

    private void OnButtonShare()
    {
        NetworkClient.localPlayer.gameObject.GetComponent<ShareButton>().ShareRoomCode();
    }

    public void UpdateMatchID(string matchId)
    {
        lobbyUi.mathIdText.text = matchId;
    }

    public override void OnStartClient()
    {
        base.OnStartClient();

        _players.Callback += HandlePlayerList;

        for (int index = 0; index < _players.Count; index++)
        {
            HandlePlayerList(SyncList<PlayerData>.Operation.OP_ADD, index, new PlayerData(), _players[index]);
        }
    }

    private void HandlePlayerList(SyncList<PlayerData>.Operation op, int itemindex, PlayerData olditem, PlayerData newitem)
    {
        switch (op)
        {
            case SyncList<PlayerData>.Operation.OP_ADD:
                UpdateUi();
               
                break;
            
            case SyncList<PlayerData>.Operation.OP_REMOVEAT:
                UpdateUi();
                break;
        }
    }
    
    public void AddNewPlayerToLobby( int playerInGameId, string playerName , int characterCode)
    {
        bool foundSamePlayer = false;
        for (int i = 0; i < _players.Count; i++)
        {
            if(_players[i].PlayerId == playerInGameId)
            {
                foundSamePlayer = true;
                break;
            }
        }
        if (foundSamePlayer) return;
        PlayerData playerDeta = new PlayerData();
        playerDeta.PlayerId = playerInGameId;
        playerDeta.PlayerName = playerName;
        playerDeta.CharacterCode = characterCode;
    
        _players.Add(playerDeta);
    }
    
    public void LeaveOnePlayerFromLobby( int playerId)
    {
        for (int i = 0; i < _players.Count; i++)
        {
            if (_players[i].PlayerId == playerId)
            {
                _players.RemoveAt(i);
            }
        }
    }
    
    private void UpdateUi()
    {
        if (lobbyUi == null)
        {
            lobbyUi = FindObjectOfType<LobbyUi>();
        }
        
        if (_partyOwner)
        {
            if (_players.Count >= limitPlayerNeedToStartGame)
            {
                _startButton.GetComponent<Button>().interactable = true;
            }
            else
            {
                _startButton.GetComponent<Button>().interactable = false;
            }
        }

        
        players.Clear();

        foreach (var data in _players)
        {
            players.Add(data);
        }
        StartCoroutine(UpdateLobbyCoRoutine(players));
    }
    IEnumerator UpdateLobbyCoRoutine(List<PlayerData> players)
    {
        while (lobbyUi == null) yield return null;
        lobbyUi.UpdateAllLobby(players);
    }
}

