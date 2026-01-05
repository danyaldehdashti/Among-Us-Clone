using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EndOfGameStatus : NetworkBehaviour
{
    [SyncVar(hook = nameof(WinGameHook))]
    private bool win = false;
    public bool Win
    {
        get => win;
        [Server]
        set => win = value;
    }

    [SyncVar(hook = nameof(LoseGameHook))]
    private bool lose = false;

    public bool Lose
    {
        get => lose;
        [Server]
        set => lose = value;
    }

    [Header("Dependency")]
    [SerializeField] private RoleHandlerBehaviour myRoleHandler;
    [SerializeField] private CharacterUIHandler myCharacterUIHandler;
    public void WinGameHook(bool oldValue, bool newValue)
    {
        if (!isLocalPlayer) return;
        //moveD Logic To RPC Call
        

    }
    public void LoseGameHook(bool oldValue, bool newValue)
    {
        if (!isLocalPlayer) return;
        //moveD Logic To RPC Call

    }
    
    public void SendGameResult(GameResultDNTO gameResultDNTO)
    {
        //This If is basically checking if the object is AI or not, For more functionality split this class later
        if (myCharacterUIHandler == null) return;
        TargetReceiveGameResult(gameResultDNTO);
    }
    [TargetRpc]
    private void TargetReceiveGameResult(GameResultDNTO gameResultDNTO)
    {
        myCharacterUIHandler.ShowEndGameMessage(gameResultDNTO);
    }
}
