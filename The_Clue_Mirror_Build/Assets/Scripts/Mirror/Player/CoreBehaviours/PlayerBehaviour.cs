using UnityEngine;
using Mirror;
using System.Collections;


public class PlayerBehaviour : NetworkBehaviour
{
    [SyncVar(hook = nameof(InGameIdHook))]
    protected int inGameID;

    public virtual int InGameID
    {
        get => inGameID;
        [Server]
        set => inGameID = value;
    }
    [SyncVar]
    private string playerName = "";
    public string PlayerName
    {
        get => playerName;
        [Server]
        set => playerName = value;
    }


    public float StartGameTime { get; set; }

    private void Awake() => DontDestroyOnLoad(this);
    
    #region SyncVar Hooks


    public virtual void InGameIdHook(int oldID, int newID)
    {
        if (!isLocalPlayer) return;
    }

    #endregion

    public virtual void ExitGame() { }
    public virtual void StartGame() { }

    public virtual void ResetGame() { }

    public virtual void SetPositionAndFixLight(Vector3 position) { }


    public virtual void WaitForReset() { }

    public virtual void ResetHasCalledSelectWhatToDo() { }




}
