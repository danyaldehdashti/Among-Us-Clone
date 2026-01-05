using Mirror;
using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LobbyHandler : NetworkBehaviour
{
    [SyncVar(hook = nameof(HostRequesterHook))]
    private bool hostRequester = false;

    public bool HostRequester
    {
        get => hostRequester;
        [Server]
        set => hostRequester = value;
    }

    [SyncVar(hook = nameof(MatchIDHook))]
    private string matchID = "";
    public string MatchID
    {
        get => matchID;
        [Server]
        set => matchID = value;
    }

    [SerializeField] private GameObject lobbyUiPrefab = null;

    private GameObject lobbyUi;
    private LobbyMenu myLobbyMenu;

    public override void OnStartClient()
    {
        if (!isLocalPlayer) return;
        SceneManager.sceneLoaded += OnLoadNewScene;
        InitializeLobbyUI();
    }
    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnLoadNewScene;
    }
    private void OnLoadNewScene(Scene arg0, LoadSceneMode arg1)
    {
        SceneEnum sceneEnum = SceneChecker.CheckSceneType(arg0.name);
        if (sceneEnum == SceneEnum.fivePlayerClassic || sceneEnum == SceneEnum.tenPlayerClassic)
        {
            lobbyUi = null;
            myLobbyMenu = null;
        }
    }
    public void InitializeLobbyUI()
    {
        if (lobbyUi == null) lobbyUi = Instantiate(lobbyUiPrefab);


        if (myLobbyMenu == null)
        {
            myLobbyMenu = FindObjectOfType<LobbyMenu>();
            if (myLobbyMenu == null)
            {
                Invoke(nameof(InitializeLobbyUI), 0.1f);
                return;
            }
        }
        myLobbyMenu.GetUiFromPlayer();
    }
    public LobbyUi InstantiateLobbyUI()
    {
        if (lobbyUi == null)
        {
            lobbyUi = Instantiate(lobbyUiPrefab);
        }
        return lobbyUi.GetComponent<LobbyUi>();
    }

    public void HostRequesterHook(bool oldValue, bool newValue)
    {
        if (!isLocalPlayer) return;
        if (myLobbyMenu == null) myLobbyMenu = FindObjectOfType<LobbyMenu>();
        myLobbyMenu.ActiveStartButton(newValue);
    }
    private void MatchIDHook(string oldMatchID, string newMatchID)
    {
        if (!isLocalPlayer) return;
        if (newMatchID == string.Empty) return;
        if (myLobbyMenu == null) myLobbyMenu = FindObjectOfType<LobbyMenu>();
        myLobbyMenu.UpdateMatchID(newMatchID);

    }


}
