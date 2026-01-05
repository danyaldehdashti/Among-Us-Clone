using Mirror;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BombManager : NetworkBehaviour
{
    [SyncVar(hook = nameof(PlantBombCoolDownRemainingHook))]
    private int plantBombCooldownRemaining = 30;
    public int PlantBombCooldownRemaining { get => plantBombCooldownRemaining; [Server]set => plantBombCooldownRemaining = value; }

    [SyncVar(hook = nameof(IsBombsActiveHook))]
    private bool isBombsActive = false;
    public bool IsBombsActive { get => isBombsActive; [Server]set => isBombsActive = value; }

    [SyncVar]
    private int countOfDormantBombs = 0;
    public int CountOfDormantBombs { get => countOfDormantBombs; [Server]set => countOfDormantBombs = value; }
    [SyncVar(hook = nameof(BombsTimeToGoOffHook))]
    public int bombsTimeToGoOff = 30;
    [Header("Dependency Game Settings")]
    [SerializeField] private int startingPlantBombCooldown = 30;
    [SerializeField] private int bombGoOffCooldown = 5;
    [SerializeField] private int countOfBombsNeededToGoOff = 3;
    [SerializeField] private int bombsTimeToGoOffStartingTime = 30;
    [Header("Dependency Prefab")]
    [SerializeField] private GameObject bombPrefab;
    private RoleHandlerBehaviour localRoleHandler = null;
    private CharacterUIHandler localCharacterUIHandler = null;
    public GameManager GameManager { get; set; }


    private Coroutine bombsGoingOffCoroutine;

    public override void OnStartClient()
    {
        base.OnStartClient();
        localRoleHandler = NetworkClient.connection.identity.GetComponent<RoleHandlerBehaviour>();
        localCharacterUIHandler = localRoleHandler.GetComponent<CharacterUIHandler>();

    }
    public override void OnStartServer()
    {
        base.OnStartServer();
        StartCoroutine(PlantBombCooldownManager());
    }
    IEnumerator BombsGoingOffEnumerator()
    {
        while(true)
        {
            if(GameManager.gameIsRunning && IsBombsActive && bombsTimeToGoOff>=0)
            {
                yield return new WaitForSeconds(1f);
                bombsTimeToGoOff--;
                if (IsBombsActive && bombsTimeToGoOff < 0) GameManager.MurderersWinWithBombs();
            }
            yield return null;
        }
    }
    IEnumerator PlantBombCooldownManager()
    {
        while (true)
        {
            if (GameManager.gameIsRunning && !IsBombsActive && PlantBombCooldownRemaining>= 0)
            {
                yield return new WaitForSeconds(1f);
                PlantBombCooldownRemaining--;
            }
            yield return null;
        }
    }
    public void IsBombsActiveHook(bool oldValue,bool newValue)
    {
        if (localRoleHandler == null) return;
        if (newValue)
        {
            localCharacterUIHandler.ActivateWarningAndTimer();
        }
        else
        {
            localCharacterUIHandler.DectivateWarningAndTimer();
            localCharacterUIHandler.DeactivateDefuseBombButton();
        }
        if (!localRoleHandler.IsMurderer) return;
        if (newValue) localCharacterUIHandler.DeactivatePlantBombButton();

    }
    public void BombsTimeToGoOffHook(int oldValue, int newValue)
    {
        if (localRoleHandler == null) return;
        localCharacterUIHandler.UpdateBombsTimer(newValue);
    }
    public void PlantBombCoolDownRemainingHook(int oldValue, int newValue)
    {
        if (localRoleHandler == null) return;
        if (!localRoleHandler.IsMurderer) return;
        if (newValue > 0) localCharacterUIHandler.DeactivatePlantBombButton();
        if(newValue==0) localCharacterUIHandler.ActivatePlantBombButton();

        localCharacterUIHandler.UpdatePlantBombCooldownButton(newValue);
    }
    [Server]
    public void AddBomb(Vector2 position)
    {
        if (IsBombsActive) return;
        if(CountOfDormantBombs==countOfBombsNeededToGoOff)
        {
            ActivateBombs();
            return;
        }
        if (PlantBombCooldownRemaining > 0) return;
        CountOfDormantBombs++;
        var instantiatedBomb = Instantiate(bombPrefab);
        instantiatedBomb.transform.position = position;
        NetworkServer.Spawn(instantiatedBomb);
        instantiatedBomb.GetComponent<Bomb>().IsDormant = true;

        PlantBombCooldownRemaining = countOfBombsNeededToGoOff == CountOfDormantBombs ?
             bombGoOffCooldown : startingPlantBombCooldown;
    }
    [Server]
    public void ActivateBombs()
    {
        var allBombs = Bomb.allBombs;
        if (allBombs.Count != countOfBombsNeededToGoOff) return;
        for (int i = 0; i < allBombs.Count; i++)
        {
            allBombs[i].ActivateBomb();
        }
        bombsTimeToGoOff = bombsTimeToGoOffStartingTime;
        IsBombsActive = true;
        bombsGoingOffCoroutine = StartCoroutine(BombsGoingOffEnumerator());
        //Implement Stuff:: what?
    }
    [Server]
    public void SetBombTimerToInitialForVote()
    {
        if(IsBombsActive && bombsTimeToGoOff >= 0)
        {
            bombsTimeToGoOff = bombsTimeToGoOffStartingTime;
        }
    }

    [Server]
    public void DefuseSituation()
    {
        IsBombsActive = false;
        CountOfDormantBombs = 0;
        PlantBombCooldownRemaining = 30;
        bombsTimeToGoOff = bombsTimeToGoOffStartingTime;
        StopCoroutine(bombsGoingOffCoroutine);
        //Go Through All Players Implement Stuff 
        var allBombs = Bomb.allBombs;
        for (int i = 0; i < allBombs.Count; i++)
        {
            NetworkServer.Destroy(allBombs[i].gameObject);
        }
    }
}
