using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Bomb : NetworkBehaviour , IInteractable  , IAIFinishTask , IAIFinishable
{
    public static List<Bomb> allBombs = new List<Bomb>();
    #region SyncVars
    [SyncVar(hook = nameof(IsDormantHook))]
    private bool isDormant = false;
    public  bool IsDormant
    {
        get => isDormant;
        [Server]
        set => isDormant = value;
    }


    [SyncVar(hook = nameof(IsActiveHook))]
    private bool isActive = false;
    public bool IsActive
    {
        get => isActive;
        [Server]
        set => isActive = value;
    }

    [SyncVar(hook = nameof(IsDefusedHook))]
    private bool isDefused = false;
    public bool IsDefused
    {
        get => isDefused;
        [Server]
        set => isDefused = value;   
    }

    #endregion
    [SerializeField] private GameObject dormantBombInMapPrefab;
    private GameObject dormantBombInMap = null;
    [SerializeField] private GameObject activeBombInMapPrefab;
    private MiniIconInMap myActiveBombInMap = null;
    public void ActivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (isDormant) return;
        if (isDefused) return;
        if (!isActive) return;

        
        characterUIHandler.ActivateDefuseBombButton();
        playerHandler.gameObject.GetComponent<TaskHandlerBehaviour>().CurrentDefuseBomb = gameObject;
        if (!playerHandler.isLocalPlayer) return;
        if (myActiveBombInMap == null) return;
        myActiveBombInMap.ActivateHighlight();
    }

    public void DeactivateCorrespondingUIButton(CharacterUIHandler characterUIHandler, PlayerBehaviour playerHandler)
    {
        if (isDefused) return;
        characterUIHandler.DeactivateDefuseBombButton();
        if (!playerHandler.isLocalPlayer) return;
        if (myActiveBombInMap == null) return;
        myActiveBombInMap.DeactivateHighlight();
    }
    public void IsActiveHook(bool oldValue, bool newValue)
    {
        if(newValue == true)
        {
            myActiveBombInMap = Instantiate(activeBombInMapPrefab).GetComponent<MiniIconInMap>();
            myActiveBombInMap.transform.position = transform.position;
            myActiveBombInMap.ActivateMiniGame();
        }
    }
    public void IsDormantHook(bool oldValue,bool newValue)
    {
        var localPlayerHandler = NetworkClient.localPlayer.GetComponent<PlayerBehaviour>();
        var localRoleHandler = NetworkClient.localPlayer.GetComponent<RoleHandlerBehaviour>();
        if (!localPlayerHandler.isLocalPlayer) return;
        if (!localRoleHandler.IsMurderer) return;
        if (newValue)
        {
            dormantBombInMap = Instantiate(dormantBombInMapPrefab);
            dormantBombInMap.transform.position = transform.position;
        }
        else
        {
            if(dormantBombInMap!= null)
            {
                Destroy(dormantBombInMap);
                dormantBombInMap = null;
            }
        }
    }
    public void IsDefusedHook(bool oldValue, bool newValue)
    {
        if(newValue == true)
        {
            if (myActiveBombInMap == null) return;
            
            myActiveBombInMap.DeactivateMiniGame();
        }
    }
    [Server]
    public void ActivateBomb()
    {
        IsDormant = false;
        IsActive = true;
        IsDefused = false;
    }
    [Server]
    public void DefuseBomb()
    {
        if (isDefused) return;
        IsDefused = true;
        var allDone = true;
        for (int i = 0; i < allBombs.Count; i++)
        {
            if (!allBombs[i].isDefused)
            {
                allDone = false;
                break;
            }
        }
        if (!allDone) return;
        FindObjectOfType<BombManager>().DefuseSituation();
    }

    public void Awake() => allBombs.Add(this);
    public void OnDestroy()
    {
        allBombs.Remove(this);
        if (myActiveBombInMap != null) Destroy(myActiveBombInMap.gameObject);
        if (dormantBombInMap != null) Destroy(dormantBombInMap);
    }


    public void ActOnTask() => DefuseBomb();

    public bool IsFinished() => isDefused;
}
