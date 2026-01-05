using Mirror;
using System.Collections;
using System.Collections.Generic;
using The_Clue.Networking;
using UnityEngine;

public class PlayerHandler : PlayerBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject joinResetGamePrefab;

    [SerializeField] private GameObject waitForOthersPrefab;


    [Header("Dependencies")]
    [SerializeField] private LightAndCamera myLightAndCamera;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;
    [SerializeField] private PlayerNameHandler myPlayerNameHandler;

    
    public bool IsValidated { get; private set; } = false;
    public string MatchToken { get; private set; } = string.Empty;
    private void Awake() => DontDestroyOnLoad(this);
    public override void OnStartServer()
    {
        base.OnStartServer();
        StartCoroutine(TokenValidation_Coroutine());
    }
    private IEnumerator TokenValidation_Coroutine()
    {
        yield return new WaitForSeconds(60f);
        if (IsValidated == false)
            ((MyNetworkManager)NetworkManager.singleton).ExitGame(inGameID);

    }
    #region SyncVar Hooks


    public override void InGameIdHook(int oldID, int newID)
    {
        if (!isLocalPlayer) return;
        CmdSendToken(newID, Client.Instance.MatchToken);
    }

    #endregion

    public override void ExitGame() => CMDExitGame();
    public override void StartGame() => CMDStartGame();

    public override void ResetGame() => CmdResetGame();

    public override void SetPositionAndFixLight(Vector3 position) => RPCSetPositionAndFixLight(position);
    [ClientRpc]
    public void RPCSetPositionAndFixLight(Vector3 position)
    {
        transform.position = position;
        if (!isLocalPlayer) return;
        Invoke(nameof(SetLightAfterADelay), 1f);

    }
    public void SetLightAfterADelay() => myLightAndCamera.SetLightsToInitialState();





    #region Server_Code

    [Command]
    public void CmdResetGame() => ((MyNetworkManager)NetworkManager.singleton).ResetGame(InGameID);
    [Command]
    public void CMDExitGame() => ((MyNetworkManager)NetworkManager.singleton).ExitGame(InGameID);
    [Command]
    public void CMDStartGame() => ((MyNetworkManager)NetworkManager.singleton).StartGame();

    /// <summary>
    /// Rewrite This Function, Client Shouldn't be able to do this
    /// </summary>
    /// <param name="_username"></param>
    /// <param name="inGameID"></param>
    /// <param name="token"></param>
    [Command]
    public void CmdSendToken(int inGameID, string token)
    {

        //Kick Player If It's Not Validated
        if (Build.Instance.ClientDataManager.ValidateToken(token) == false)
        {
            ((MyNetworkManager)NetworkManager.singleton).ExitGame(inGameID);
            return;
        }
        MatchToken = token;
        IsValidated = true;
        string username;
        if (((MyNetworkManager)NetworkManager.singleton).testScene == false)
            username = Build.Instance.ClientDataManager.GetUsernameByToken(token);
        else
            username = "Player" + Random.Range(0, 1000);
        //Check Where It Sets The Username
        Build.Instance.playersInMatch.Add(username);
        Build.Instance.inGamePlayerIDToUsername.Add(inGameID, username);

        myPlayerNameHandler.SetNameAfterValidation(username);
        if (((MyNetworkManager)NetworkManager.singleton).testScene == true) return;
        //hostRequester
        if (Build.Instance.ClientDataManager.IsUserHostRequester(username))
        {
            ((MyNetworkManager)NetworkManager.singleton).SetHostAsMasterServer(inGameID);
            BuildSend.HostRequesterJoinedBuild(username);
            Debug.Log($"HostRequester {username} joined this game, Finalizing Request");
            return;
        }
        //Normal Ass Client
        BuildSend.ClientJoinedBuild(username);
        Debug.Log($"client {username} joined this game, With In Game ID {inGameID}");
        return;
    }




    #endregion

    public override void WaitForReset() => TargetWaitForReset();
    [TargetRpc]
    public void TargetWaitForReset()
    {
        Instantiate(waitForOthersPrefab, transform);
        myCharacterUIHandler.DestroyEndGameMessage();
    }
    public override void ResetHasCalledSelectWhatToDo() => TargetResetHasCalledSelectWhatToDo();
    [TargetRpc]
    public void TargetResetHasCalledSelectWhatToDo()
    {
        Instantiate(joinResetGamePrefab, transform);
        myCharacterUIHandler.DestroyEndGameMessage();
    }




}

